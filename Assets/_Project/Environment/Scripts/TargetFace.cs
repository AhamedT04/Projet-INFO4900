using System.Collections.Generic;
using UnityEngine;

namespace Archery.Environment
{
    /// <summary>
    /// Face de la cible (fiche 012, issue #19). Calcule les points selon la zone touchée
    /// et les annonce par ScoreEvents.
    /// À mettre sur Target_Disc : c'est lui qui a le collider, donc lui qui reçoit OnCollisionEnter
    /// (la racine Target n'a pas de collider et ne serait jamais appelée).
    /// Blason World Archery : 10 zones de même largeur, 10 au centre, 1 au bord, 0 en dehors ;
    /// une flèche qui touche une ligne compte pour la zone supérieure.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class TargetFace : MonoBehaviour
    {
        // Rayon de la flèche : la ligne touchée compte pour la zone supérieure.
        const float ShaftRadius = 0.0075f;

        [Tooltip("Son d'impact. La cible crée elle-même une source audio en 3D (audible à 30 m) au démarrage.")]
        [SerializeField] AudioClip hitClip;

        [Tooltip("Volume du son d'impact.")]
        [SerializeField, Range(0f, 1f)] float hitVolume = 0.9f;

        AudioSource hitSound;

        /// <summary>Toutes les cibles actives (pour retrouver laquelle a été touchée).</summary>
        public static readonly List<TargetFace> All = new List<TargetFace>();

        void OnEnable() => All.Add(this);
        void OnDisable() => All.Remove(this);

        [Tooltip("Effet au point d'impact (un seul, déplacé et rejoué : pas d'Instantiate). Optionnel.")]
        [SerializeField] ParticleSystem hitEffect;

        [Tooltip("Affiche les points de chaque touche dans la Console (tests).")]
        [SerializeField] bool logHits = false;

        void Awake()
        {
            if (hitClip == null)
                return;
            // Source audio 3D : on entend l'impact venir de la cible. Min Distance 10 m, sinon inaudible à 30 m.
            hitSound = gameObject.AddComponent<AudioSource>();
            hitSound.clip = hitClip;
            hitSound.playOnAwake = false;
            hitSound.spatialBlend = 1f;
            hitSound.rolloffMode = AudioRolloffMode.Logarithmic;
            hitSound.minDistance = 10f;
            hitSound.maxDistance = 60f;
            hitSound.volume = hitVolume;
        }

        /// <summary>Points pour un point d'impact en coordonnées monde (0 = hors du blason).</summary>
        public int PointsAt(Vector3 worldPoint)
        {
            // Le disque est un cylindre Unity tourné de 90° : sa face est le plan X-Z local, de rayon local 0,5.
            Vector3 local = transform.InverseTransformPoint(worldPoint);
            float r = new Vector2(local.x * transform.lossyScale.x, local.z * transform.lossyScale.z).magnitude;
            float radius = 0.5f * transform.lossyScale.x;   // rayon réel du blason (m)
            float d = Mathf.Max(0f, r - ShaftRadius);
            if (d >= radius)
                return 0;
            return 10 - Mathf.FloorToInt(d / (radius / 10f));
        }

        /// <summary>Position d'un point sur le blason, de -1 à 1 (1 = bord du blason), vue de face par le tireur.</summary>
        public Vector2 FacePosition(Vector3 worldPoint)
        {
            Vector3 local = transform.InverseTransformPoint(worldPoint);
            Vector2 p = new Vector2(local.x, local.z) / 0.5f;
            // Le sens des axes locaux dépend de la rotation du disque : on le mesure en monde.
            Vector3 right = transform.TransformDirection(Vector3.right);
            Vector3 up = transform.TransformDirection(Vector3.forward);
            float sx = Vector3.Dot(right, Vector3.right) >= 0f ? 1f : -1f;
            float sy = Vector3.Dot(up, Vector3.up) >= 0f ? 1f : -1f;
            return new Vector2(p.x * sx, p.y * sy);
        }

        void OnCollisionEnter(Collision collision)
        {
            if (collision.collider.GetComponentInParent<Arrow>() == null)
                return; // pas une flèche

            Vector3 point = collision.GetContact(0).point;
            int points = PointsAt(point);

            if (hitSound != null)
            {
                hitSound.pitch = Random.Range(0.92f, 1.08f); // petite variation : deux impacts ne sonnent pas pareil
                hitSound.Play();
            }
            if (hitEffect != null)
            {
                hitEffect.transform.position = point;
                hitEffect.Play();
            }

            if (logHits)
                Debug.Log($"[TargetFace] {name} : {points} point(s)");

            if (points > 0)
                ScoreEvents.ReportHit(points, point);
        }
    }
}
