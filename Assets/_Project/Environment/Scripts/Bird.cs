using UnityEngine;

namespace Archery.Environment
{
    /// <summary>
    /// Un oiseau du décor (créé par BirdFlock). Il tourne en grands cercles au-dessus du terrain, monte et descend,
    /// et passe parfois devant les cibles.
    /// En mode obstacle seulement (option de BirdFlock) : touché, il n'est pas blessé ; la flèche ricoche et retombe
    /// (elle compte comme manquée), l'oiseau perd quelques plumes, s'enfuit en piaillant et revient plus tard.
    /// Sinon il n'a pas de collider : les flèches le traversent.
    /// </summary>
    public class Bird : MonoBehaviour, IArrowDeflector
    {
        BirdFlock flock;
        Vector3 center;
        float radius, speed, angle, baseHeight, heightAmp, heightFreq, phase;
        Transform leftWing, rightWing;
        Vector3 lastPosition;

        float fleeTimer = -1f;
        Vector3 fleeVelocity;
        float nextChirp;
        AudioSource voice;

        public void Init(BirdFlock owner, Vector3 pathCenter, float pathRadius, float angularSpeed, float height, float amp,
                         Material material, Color color, bool obstacle)
        {
            flock = owner;
            center = pathCenter;
            radius = pathRadius;
            speed = angularSpeed;
            baseHeight = height;
            heightAmp = amp;
            heightFreq = Random.Range(0.15f, 0.3f);
            phase = Random.value * 100f;
            angle = Random.value * Mathf.PI * 2f;
            BuildBody(material, color);
            transform.position = PathPoint(angle, 0f);
            lastPosition = transform.position;
            nextChirp = Time.time + Random.Range(2f, 8f);

            voice = gameObject.AddComponent<AudioSource>();
            voice.spatialBlend = 1f;
            voice.minDistance = 4f;
            voice.maxDistance = 40f;
            voice.playOnAwake = false;

            if (!obstacle)
                return; // décor seulement : pas de collider, les flèches le traversent
            // Collider (pas un trigger) + Rigidbody cinématique : la flèche, en détection continue, ne peut pas le traverser.
            var col = gameObject.AddComponent<SphereCollider>();
            col.radius = 0.35f;
            var body = gameObject.AddComponent<Rigidbody>();
            body.isKinematic = true;
            body.useGravity = false;
        }

        void BuildBody(Material material, Color color)
        {
            Part(PrimitiveType.Sphere, transform, new Vector3(0f, 0f, 0f), new Vector3(0.16f, 0.14f, 0.34f), material, color);
            Part(PrimitiveType.Sphere, transform, new Vector3(0f, 0.05f, 0.17f), new Vector3(0.11f, 0.11f, 0.12f), material, color);
            Part(PrimitiveType.Cube, transform, new Vector3(0f, 0.04f, 0.25f), new Vector3(0.03f, 0.025f, 0.07f), material, new Color(1f, 0.6f, 0.1f));
            Part(PrimitiveType.Cube, transform, new Vector3(0f, 0.01f, -0.2f), new Vector3(0.12f, 0.015f, 0.1f), material, color);
            leftWing = Wing(-1, material, color);
            rightWing = Wing(1, material, color);
        }

        Transform Wing(int side, Material material, Color color)
        {
            var hinge = new GameObject(side < 0 ? "Aile_G" : "Aile_D").transform;
            hinge.SetParent(transform, false);
            hinge.localPosition = new Vector3(side * 0.06f, 0.03f, 0.02f);
            Part(PrimitiveType.Cube, hinge, new Vector3(side * 0.2f, 0f, 0f), new Vector3(0.4f, 0.015f, 0.16f), material, color);
            return hinge;
        }

        static void Part(PrimitiveType type, Transform parent, Vector3 pos, Vector3 scale, Material material, Color color)
        {
            var go = GameObject.CreatePrimitive(type);
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            var r = go.GetComponent<Renderer>();
            if (material != null)
                r.sharedMaterial = material;
            r.material.color = color;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        Vector3 PathPoint(float a, float t)
        {
            // Cercle un peu aplati, hauteur qui varie : il passe tantôt haut, tantôt à hauteur des cibles.
            float h = baseHeight + heightAmp * Mathf.Sin(t * heightFreq * Mathf.PI * 2f + phase);
            return center + new Vector3(Mathf.Cos(a) * radius, h, Mathf.Sin(a) * radius * 0.75f);
        }

        void Update()
        {
            float dt = Time.deltaTime;
            float flapSpeed = 14f;

            if (fleeTimer >= 0f)
            {
                fleeTimer += dt;
                flapSpeed = 30f;
                fleeVelocity += Vector3.up * 2f * dt;
                transform.position += fleeVelocity * dt;
                if (fleeTimer > 6f)
                {
                    fleeTimer = -1f;
                    angle += Mathf.PI; // revient de l'autre côté du terrain
                    transform.position = PathPoint(angle, Time.time) + Vector3.up * 12f;
                    lastPosition = transform.position;
                }
            }
            else
            {
                angle += speed * dt;
                Vector3 target = PathPoint(angle, Time.time);
                // Retour en douceur vers la trajectoire (après une fuite, il redescend).
                transform.position = Vector3.MoveTowards(transform.position, target, Mathf.Max(6f, radius * Mathf.Abs(speed) * 1.5f) * dt);
                // Planés de temps en temps : il arrête de battre des ailes.
                if (Mathf.Sin(Time.time * 0.7f + phase) > 0.55f)
                    flapSpeed = 0f;

                if (Time.time > nextChirp)
                {
                    nextChirp = Time.time + Random.Range(5f, 12f);
                    if (flock != null && flock.ChirpClip != null)
                    {
                        voice.pitch = Random.Range(0.85f, 1.25f);
                        voice.PlayOneShot(flock.ChirpClip, 0.5f);
                    }
                }
            }

            Vector3 velocity = (transform.position - lastPosition) / Mathf.Max(dt, 1e-4f);
            lastPosition = transform.position;
            if (velocity.sqrMagnitude > 0.05f)
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(velocity.normalized, Vector3.up), dt * 6f);

            float flap = flapSpeed > 0f ? Mathf.Sin(Time.time * flapSpeed + phase) * 40f : 8f;
            leftWing.localRotation = Quaternion.Euler(0f, 0f, flap);
            rightWing.localRotation = Quaternion.Euler(0f, 0f, -flap);
        }

        public void OnArrowHit(Arrow arrow, Vector3 point)
        {
            if (fleeTimer >= 0f)
                return;
            fleeTimer = 0f;
            Vector3 away = transform.position - arrow.transform.position;
            away.y = 0f;
            fleeVelocity = away.normalized * 9f + Vector3.up * 6f;
            if (flock != null)
                flock.OnBirdHit(this, point);
            if (flock != null && flock.ScaredClip != null)
            {
                voice.pitch = Random.Range(1f, 1.2f);
                voice.PlayOneShot(flock.ScaredClip, 1f);
            }
        }
    }
}
