using System.Collections;
using UnityEngine;

namespace Archery.Environment
{
    /// <summary>
    /// Fête de fin de manche : feux d'artifice derrière le mur (plus le score est haut, plus il y en a)
    /// et confettis lancés depuis les tribunes pour un bon score ou un record.
    /// Deux systèmes de particules réutilisés (pas d'Instantiate), au plus ~1 000 particules à la fois.
    /// À mettre sur un objet vide de Main.
    /// </summary>
    public class Celebration : MonoBehaviour
    {
        [Tooltip("Matériau des particules (URP Particles Unlit, ex. Trail_Mat).")]
        [SerializeField] Material particleMaterial;
        [Tooltip("Zone où éclatent les feux d'artifice (centre et demi-taille), derrière le mur.")]
        [SerializeField] Vector3 fireworksCenter = new Vector3(0f, 18f, 46f);
        [SerializeField] Vector3 fireworksHalfSize = new Vector3(14f, 4f, 3f);
        [Tooltip("Points de départ des confettis (fronts des tribunes). Vide = au-dessus de chaque Grandstand.")]
        [SerializeField] Transform[] confettiPoints;
        [Tooltip("Total minimal (sur 60) pour lancer les confettis (toujours lancés pour un record).")]
        [SerializeField] int confettiThreshold = 40;

        [SerializeField] AudioClip fireworkClip;

        ParticleSystem fireworks, confetti;
        Vector3[] confettiOrigins;
        readonly AudioSource[] booms = new AudioSource[3];
        int nextBoom;

        static readonly Color[] Colors =
        {
            new Color(1f, 0.82f, 0.1f), new Color(1f, 0.25f, 0.3f), new Color(0.2f, 0.6f, 1f),
            new Color(0.2f, 1f, 0.45f), new Color(1f, 1f, 1f), new Color(0.85f, 0.35f, 1f)
        };

        void Start()
        {
            fireworks = MakeSystem("Feux_artifice", 900, 0.25f, new Vector2(1.4f, 2.2f), 0.5f, false);
            confetti = MakeSystem("Confettis", 600, 0.09f, new Vector2(3f, 4.5f), 0.25f, true);
            // Trois sources réutilisées : un feu d'artifice doit s'entendre à 50 m (Min Distance 40 m).
            for (int i = 0; i < booms.Length; i++)
            {
                var go = new GameObject("Son_Feu_" + (i + 1));
                go.transform.SetParent(transform, false);
                booms[i] = go.AddComponent<AudioSource>();
                booms[i].spatialBlend = 1f;
                booms[i].minDistance = 40f;
                booms[i].maxDistance = 200f;
                booms[i].playOnAwake = false;
            }

            if (confettiPoints != null && confettiPoints.Length > 0)
            {
                confettiOrigins = new Vector3[confettiPoints.Length];
                for (int i = 0; i < confettiPoints.Length; i++)
                    confettiOrigins[i] = confettiPoints[i] != null ? confettiPoints[i].position : Vector3.zero;
            }
            else
            {
                var stands = FindObjectsByType<Grandstand>(FindObjectsSortMode.None);
                confettiOrigins = new Vector3[stands.Length];
                for (int i = 0; i < stands.Length; i++)
                    confettiOrigins[i] = stands[i].transform.TransformPoint(new Vector3(0f, stands[i].TopHeight + 1.5f, -1f));
            }
        }

        ParticleSystem MakeSystem(string name, int max, float size, Vector2 lifetime, float gravity, bool spin)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.maxParticles = max;
            main.startSize = new ParticleSystem.MinMaxCurve(size * 0.7f, size * 1.3f);
            main.startLifetime = new ParticleSystem.MinMaxCurve(lifetime.x, lifetime.y);
            main.gravityModifier = gravity;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            if (spin)
            {
                main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
                var rot = ps.rotationOverLifetime;
                rot.enabled = true;
                rot.z = new ParticleSystem.MinMaxCurve(-6f, 6f);
            }
            var emission = ps.emission;
            emission.rateOverTime = 0f;
            var shape = ps.shape;
            shape.enabled = false; // la direction est donnée à chaque émission
            // Les étincelles s'éteignent en fin de vie.
            var col = ps.colorOverLifetime;
            col.enabled = true;
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                      new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0f, 1f) });
            col.color = g;
            var limit = ps.limitVelocityOverLifetime;
            limit.enabled = true;
            limit.drag = spin ? 1.5f : 0.8f;   // freinage de l'air
            var r = go.GetComponent<ParticleSystemRenderer>();
            if (particleMaterial != null)
                r.sharedMaterial = particleMaterial;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            return ps;
        }

        void OnEnable() => RoundLog.Changed += OnChanged;
        void OnDisable() => RoundLog.Changed -= OnChanged;

        void OnChanged(RoundLog.Change change)
        {
            if (change != RoundLog.Change.RoundEnded || fireworks == null)
                return;
            int total = RoundLog.Total;
            int rockets = Mathf.Clamp(total / 10, 1, 6) + (RoundLog.NewRecord ? 4 : 0);
            StopAllCoroutines();
            StartCoroutine(Show(rockets, RoundLog.NewRecord || total >= confettiThreshold));
        }

        IEnumerator Show(int rockets, bool withConfetti)
        {
            if (withConfetti)
                foreach (var origin in confettiOrigins)
                    Confetti(origin);
            for (int i = 0; i < rockets; i++)
            {
                Vector3 p = fireworksCenter + Vector3.Scale(fireworksHalfSize, new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f)));
                Burst(p, Colors[Random.Range(0, Colors.Length)]);
                if (fireworkClip != null)
                {
                    var source = booms[nextBoom];
                    nextBoom = (nextBoom + 1) % booms.Length;
                    source.transform.position = p;
                    source.pitch = Random.Range(0.85f, 1.15f);
                    source.PlayOneShot(fireworkClip);
                }
                yield return new WaitForSeconds(Random.Range(0.35f, 0.8f));
            }
        }

        void Burst(Vector3 position, Color color)
        {
            var emit = new ParticleSystem.EmitParams { position = position, applyShapeToPosition = false };
            float speed = Random.Range(7f, 10f);
            for (int i = 0; i < 110; i++)
            {
                emit.velocity = Random.onUnitSphere * speed * Random.Range(0.85f, 1f);
                emit.startColor = Color.Lerp(color, Color.white, Random.value * 0.3f);
                fireworks.Emit(emit, 1);
            }
        }

        void Confetti(Vector3 origin)
        {
            var emit = new ParticleSystem.EmitParams { applyShapeToPosition = false };
            for (int i = 0; i < 220; i++)
            {
                emit.position = origin + new Vector3(Random.Range(-3f, 3f), 0f, Random.Range(-10f, 10f)); // le long de la tribune
                emit.velocity = new Vector3(Random.Range(-1.5f, 1.5f), Random.Range(4f, 8f), Random.Range(-1.5f, 1.5f));
                emit.startColor = Colors[Random.Range(0, Colors.Length)];
                confetti.Emit(emit, 1);
            }
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.5f, 0.1f, 0.6f);
            Gizmos.DrawWireCube(fireworksCenter, fireworksHalfSize * 2f);
        }
    }
}
