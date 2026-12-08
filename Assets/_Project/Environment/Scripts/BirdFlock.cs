using UnityEngine;

namespace Archery.Environment
{
    /// <summary>
    /// Quelques oiseaux qui volent au-dessus du terrain (voir Bird). Ils rendent le décor vivant.
    /// Par défaut, ce ne sont que du décor : les flèches les traversent sans effet (le score n'en dépend pas).
    /// Option « Obstacles » : une flèche qui touche un oiseau ricoche et compte comme manquée.
    /// À mettre sur un objet vide de Main. Peu d'oiseaux (4 par défaut) : chacun est fait de 7 formes simples.
    /// </summary>
    public class BirdFlock : MonoBehaviour
    {
        [SerializeField, Range(0, 10)] int count = 4;
        [Tooltip("Coché : une flèche qui touche un oiseau ricoche (compte manquée). Décoché (par défaut) : décor seulement.")]
        [SerializeField] bool obstacles = false;
        [Tooltip("Centre des cercles de vol (au-dessus des couloirs de tir).")]
        [SerializeField] Vector3 center = new Vector3(0f, 0f, 18f);
        [SerializeField] Vector2 radiusRange = new Vector2(6f, 13f);
        [Tooltip("Hauteur moyenne de vol (m) et amplitude : ici entre ~2 m (un tir trop haut) et ~10 m.")]
        [SerializeField] float height = 6f;
        [SerializeField] float heightAmplitude = 3f;
        [SerializeField] Material material;
        [Tooltip("Particules de plumes quand un oiseau est touché (même matériau que les autres particules).")]
        [SerializeField] Material featherMaterial;

        [Header("Sons (optionnels)")]
        [SerializeField] AudioClip chirpClip;
        [SerializeField] AudioClip scaredClip;

        public AudioClip ChirpClip => chirpClip;
        public AudioClip ScaredClip => scaredClip;

        ParticleSystem feathers;

        static readonly Color[] Colors =
        {
            new Color(0.15f, 0.15f, 0.18f), new Color(0.45f, 0.32f, 0.22f), new Color(0.9f, 0.9f, 0.92f), new Color(0.2f, 0.3f, 0.55f)
        };

        void Start()
        {
            for (int i = 0; i < count; i++)
            {
                var go = new GameObject("Oiseau_" + (i + 1));
                go.transform.SetParent(transform, false);
                var bird = go.AddComponent<Bird>();
                float radius = Random.Range(radiusRange.x, radiusRange.y);
                float speed = Random.Range(0.25f, 0.45f) * (i % 2 == 0 ? 1f : -1f); // rad/s, dans les deux sens
                bird.Init(this, center + new Vector3(Random.Range(-3f, 3f), 0f, Random.Range(-3f, 3f)), radius, speed,
                          height + Random.Range(-0.8f, 0.8f), heightAmplitude, material, Colors[i % Colors.Length], obstacles);
            }
            BuildFeathers();
        }

        void BuildFeathers()
        {
            var go = new GameObject("Plumes");
            go.transform.SetParent(transform, false);
            feathers = go.AddComponent<ParticleSystem>();
            feathers.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = feathers.main;
            main.playOnAwake = false;
            main.loop = false;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1.5f, 2.5f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.5f, 2f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.04f, 0.08f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            main.gravityModifier = 0.08f;
            main.startColor = new Color(0.95f, 0.95f, 0.95f);
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.maxParticles = 40;
            var emission = feathers.emission;
            emission.rateOverTime = 0f;
            var shape = feathers.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.15f;
            var noise = feathers.noise;
            noise.enabled = true;
            noise.strength = 0.6f;
            noise.frequency = 0.8f;
            var r = go.GetComponent<ParticleSystemRenderer>();
            if (featherMaterial != null)
                r.sharedMaterial = featherMaterial;
        }

        public void OnBirdHit(Bird bird, Vector3 point)
        {
            if (feathers == null)
                return;
            feathers.transform.position = point;
            feathers.Emit(16);
        }

        void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.4f, 0.8f, 1f, 0.6f);
            Gizmos.DrawWireSphere(center + Vector3.up * height, radiusRange.y);
        }
    }
}
