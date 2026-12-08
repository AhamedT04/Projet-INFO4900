using System.Collections.Generic;
using UnityEngine;

namespace Archery.Environment
{
    /// <summary>
    /// Fait vivre le public d'une tribune (à mettre sur le même objet que Grandstand) :
    /// - murmure de foule en continu ;
    /// - un 9 ou un 10 : applaudissements, et le public saute (plus fort pour un 10) ;
    /// - une flèche manquée : « ohhh » déçu ;
    /// - fin de manche : applaudissements et ola qui traverse la tribune (et acclamation si record).
    /// Les spectateurs restent figés (pas d'Animator) : on déplace seulement leur racine, ce qui coûte très peu.
    /// </summary>
    [RequireComponent(typeof(Grandstand))]
    public class CrowdReactions : MonoBehaviour
    {
        [Header("Sons (optionnels)")]
        [SerializeField] AudioClip murmurLoop;
        [SerializeField] AudioClip applauseClip;
        [SerializeField] AudioClip cheerClip;
        [SerializeField] AudioClip disappointedClip;
        [SerializeField, Range(0f, 1f)] float murmurVolume = 0.35f;

        [Tooltip("Décalage entre les deux tribunes pour la ola (s). Mettre 0 sur une tribune et ~1,5 sur l'autre.")]
        [SerializeField] float olaDelay = 0f;

        struct Person { public Transform root; public Vector3 basePosition; public float along; public float phase; }
        readonly List<Person> people = new List<Person>();

        AudioSource murmur, reactions;
        float jumpTimer = -1f, jumpDuration, jumpHeight;
        bool jumping, waving;
        float olaTimer;
        float olaSpan = 24f;

        void Start()
        {
            murmur = MakeSource(true);
            if (murmurLoop != null)
            {
                murmur.clip = murmurLoop;
                murmur.volume = murmurVolume;
                murmur.time = Random.value * murmurLoop.length;
                murmur.Play();
            }
            reactions = MakeSource(false);
        }

        AudioSource MakeSource(bool loop)
        {
            var source = gameObject.AddComponent<AudioSource>();
            source.loop = loop;
            source.playOnAwake = false;
            source.spatialBlend = 1f;
            source.minDistance = 14f;  // une foule s'entend de loin
            source.maxDistance = 90f;
            return source;
        }

        void OnEnable() => RoundLog.Changed += OnChanged;
        void OnDisable() => RoundLog.Changed -= OnChanged;

        // Les spectateurs sont créés par Grandstand dans son Start : on les cherche au premier besoin.
        void Collect()
        {
            if (people.Count > 0)
                return;
            float minZ = float.MaxValue, maxZ = float.MinValue;
            foreach (Transform child in transform)
            {
                if (child.GetComponentInChildren<Animator>(true) == null)
                    continue; // une marche, pas un spectateur
                float z = child.position.z;
                minZ = Mathf.Min(minZ, z);
                maxZ = Mathf.Max(maxZ, z);
                people.Add(new Person { root = child, basePosition = child.localPosition, along = z, phase = Random.value * 6.28f });
            }
            // La vague part du bout de la tribune le plus proche des postes de tir (le plus petit z).
            for (int i = 0; i < people.Count; i++)
            {
                var p = people[i];
                p.along -= minZ;
                people[i] = p;
            }
            olaSpan = Mathf.Max(1f, maxZ - minZ);
        }

        void OnChanged(RoundLog.Change change)
        {
            Collect();
            switch (change)
            {
                case RoundLog.Change.Hit:
                    int points = RoundLog.LastHitPoints;
                    if (points == 10)      { Jump(2.5f, 0.35f); Play(cheerClip, 1f); Play(applauseClip, 0.8f); }
                    else if (points == 9)  { Jump(1.8f, 0.2f); Play(applauseClip, 0.9f); }
                    else if (points >= 7)  { Play(applauseClip, 0.45f); }
                    break;
                case RoundLog.Change.Miss:
                    Play(disappointedClip, 0.6f);
                    break;
                case RoundLog.Change.RoundEnded:
                    Play(applauseClip, 1f);
                    if (RoundLog.NewRecord)
                    {
                        Play(cheerClip, 1f);
                        Jump(3f, 0.35f);
                    }
                    olaTimer = -olaDelay; // la ola démarre après le délai
                    waving = true;
                    break;
            }
        }

        void Jump(float duration, float height)
        {
            jumping = true;
            jumpTimer = 0f;
            jumpDuration = duration;
            jumpHeight = height;
        }

        void Play(AudioClip clip, float volume)
        {
            if (clip != null)
                reactions.PlayOneShot(clip, volume);
        }

        void Update()
        {
            if (people.Count == 0 || (!jumping && !waving))
                return;

            float dt = Time.deltaTime;
            const float olaSpeed = 9f, olaLength = 2.2f;
            if (jumping)
            {
                jumpTimer += dt;
                if (jumpTimer > jumpDuration)
                    jumping = false;
            }
            if (waving)
            {
                olaTimer += dt;
                if (olaTimer > olaSpan / olaSpeed + olaLength / olaSpeed + 0.5f)
                    waving = false;
            }

            float fade = jumping ? Mathf.Clamp01((jumpDuration - jumpTimer) / 0.5f) : 0f;
            foreach (var p in people)
            {
                float y = 0f;
                if (jumping)
                    y += jumpHeight * fade * Mathf.Abs(Mathf.Sin(jumpTimer * 7f + p.phase));
                if (waving && olaTimer >= 0f)
                {
                    float u = (olaTimer - p.along / olaSpeed) / (olaLength / olaSpeed);
                    if (u > 0f && u < 1f)
                        y += 0.45f * Mathf.Sin(u * Mathf.PI);
                }
                if (p.root != null)
                    p.root.localPosition = p.basePosition + Vector3.up * y;
            }
        }
    }
}
