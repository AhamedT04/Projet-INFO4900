using Archery.Systems;
using UnityEngine;

/// <summary>Objet qui fait dévier une flèche au lieu de l'arrêter (les oiseaux, s'ils sont réglés en obstacles).</summary>
public interface IArrowDeflector
{
    void OnArrowHit(Arrow arrow, Vector3 point);
}

/// <summary>
/// Flèche. Une fois lancée :
/// - la gravité la fait retomber (Rigidbody.useGravity),
/// - une résistance de l'air fixe la ralentit (Rigidbody.linearDamping),
/// - elle s'oriente dans le sens de sa vitesse (la pointe "suit" la trajectoire),
/// - au premier contact, elle se plante et s'immobilise.
/// Avant le tir, elle peut être tenue en main (carquois) ou encochée sur la corde :
/// ses colliders sont alors coupés pour qu'elle ne bouscule rien.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class Arrow : MonoBehaviour, IPoolable
{
    [Tooltip("Résistance de l'air fixe (amortissement linéaire du Rigidbody).")]
    [SerializeField] float airDrag = 0.1f;

    [Tooltip("Durée de vie en secondes avant de disparaître (évite d'accumuler les flèches).")]
    [SerializeField] float lifetime = 20f;

    [Header("Rendu")]
    [Tooltip("Matériau de la traînée en vol (URP Unlit, transparent). Vide = pas de traînée.")]
    [SerializeField] Material trailMaterial;
    [Tooltip("Distance entre l'arrière de la flèche (encoche) et la pointe (m).")]
    [SerializeField] float tipDistance = 0.75f;
    [Tooltip("Profondeur à laquelle la pointe s'enfonce dans ce qu'elle touche (m).")]
    [SerializeField] float penetration = 0.08f;
    [Tooltip("Ajoute 3 ailettes (empennage) à l'arrière de la flèche.")]
    [SerializeField] bool addFletching = true;

    /// <summary>Résistance de l'air (utilisée par l'aide à la visée pour prévoir la trajectoire).</summary>
    public float AirDrag => airDrag;

    /// <summary>Affiche la distance à l'impact dans la Console (réglé par l'ArrowLauncher).</summary>
    public bool LogImpact { get; set; } = true;

    /// <summary>Une flèche tirée vient de se planter quelque part (cible, mur, sol...). Écouté par l'écran géant.</summary>
    public static event System.Action<Arrow, Collider> Landed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => Landed = null;

    /// <summary>Vrai tant que la flèche est dans une main ou encochée (pas encore tirée).</summary>
    public bool IsHeld { get; private set; }

    Rigidbody body;
    TrailRenderer trail;
    Vector3 lastVelocity;   // vitesse juste avant l'impact (pour planter la flèche dans son axe)
    Collider[] colliders;
    PooledArrow pooled;
    bool isFlying;

    // Mesure de portée (diagnostic, issue #10) : point de départ et vitesse au tir.
    Vector3 launchPosition;
    float launchSpeed;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.isKinematic = true; // immobile tant qu'elle n'est pas tirée
        colliders = GetComponentsInChildren<Collider>(true);
        pooled = GetComponent<PooledArrow>();
        if (addFletching)
            BuildFletching();
        if (trailMaterial != null)
            BuildTrail();
    }

    /// <summary>Trois ailettes fines à 120° près de l'encoche, sans collider (purement visuel).</summary>
    void BuildFletching()
    {
        var tip = transform.Find("Tip");
        Material material = tip != null && tip.TryGetComponent(out Renderer r) ? r.sharedMaterial : null;
        for (int i = 0; i < 3; i++)
        {
            var fin = GameObject.CreatePrimitive(PrimitiveType.Cube);
            fin.name = "Ailette_" + (i + 1);
            DestroyImmediate(fin.GetComponent<Collider>());
            fin.transform.SetParent(transform, false);
            Quaternion around = Quaternion.Euler(0f, 0f, i * 120f);
            fin.transform.localRotation = around;
            fin.transform.localPosition = around * new Vector3(0f, 0.016f, 0f) + new Vector3(0f, 0f, 0.09f);
            fin.transform.localScale = new Vector3(0.002f, 0.022f, 0.1f);
            if (material != null)
                fin.GetComponent<MeshRenderer>().sharedMaterial = material;
            fin.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
    }

    /// <summary>Fine traînée derrière la flèche en vol : on la suit des yeux jusqu'à 30 m.</summary>
    void BuildTrail()
    {
        trail = gameObject.AddComponent<TrailRenderer>();
        trail.sharedMaterial = trailMaterial;
        trail.time = 0.2f;
        trail.minVertexDistance = 0.1f;
        trail.widthMultiplier = 0.012f;
        trail.widthCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);
        var gradient = new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0.6f, 0f), new GradientAlphaKey(0f, 1f) });
        trail.colorGradient = gradient;
        trail.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        trail.emitting = false;
    }

    /// <summary>
    /// Flèche tenue (main ou encoche) : immobile, sans collisions.
    /// Appeler SetHeld(false) avant de la lancer.
    /// </summary>
    public void SetHeld(bool held)
    {
        IsHeld = held;
        if (held)
        {
            isFlying = false;
            body.interpolation = RigidbodyInterpolation.None; // tenue en main : elle suit la main, pas la physique
            body.collisionDetectionMode = CollisionDetectionMode.Discrete;
            body.isKinematic = true;
        }
        foreach (var c in colliders)
            c.enabled = !held;
    }

    public void Launch(Vector3 velocity)
    {
        if (IsHeld)
            SetHeld(false);

        body.isKinematic = false;
        body.useGravity = true;
        body.linearDamping = airDrag;
        // Détection continue : une flèche rapide pourrait sinon traverser une cible fine entre deux images physiques.
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.linearVelocity = velocity;
        // Interpolation pendant le vol : la physique tourne moins vite que l'affichage du Quest (72 Hz),
        // sans elle la flèche avance par sauts visibles (audit I6).
        body.interpolation = RigidbodyInterpolation.Interpolate;
        isFlying = true;
        lastVelocity = velocity;
        if (trail != null)
        {
            trail.Clear();
            trail.emitting = true;
        }
        launchPosition = transform.position;
        launchSpeed = velocity.magnitude;

        if (pooled == null)
            pooled = GetComponent<PooledArrow>();

        // Flèche venant de l'ArrowPool : c'est le pool qui la range (autoReturnDelay), on ne la détruit pas.
        if (pooled != null)
            pooled.SpawnTime = Time.time; // le délai de retour au pool compte à partir du tir
        else
            Destroy(gameObject, lifetime);
    }

    void Update()
    {
        // Tant qu'elle est tenue, le pool ne doit pas la reprendre (son délai part de la sortie du pool).
        if (!IsHeld)
            return;
        if (pooled == null)
            pooled = GetComponent<PooledArrow>(); // ajouté par le pool après Awake
        if (pooled != null)
            pooled.SpawnTime = Time.time;
    }

    void FixedUpdate()
    {
        if (isFlying && body.linearVelocity.sqrMagnitude > 0.01f)
        {
            lastVelocity = body.linearVelocity;
            body.MoveRotation(Quaternion.LookRotation(body.linearVelocity));
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!isFlying)
            return;

        // Obstacle qui fait dévier la flèche au lieu de l'arrêter (oiseau) : elle perd sa vitesse et retombe.
        var deflector = collision.collider.GetComponentInParent<IArrowDeflector>();
        if (deflector != null)
        {
            foreach (var c in colliders)
                Physics.IgnoreCollision(c, collision.collider);
            body.linearVelocity = lastVelocity * 0.2f + Random.insideUnitSphere * 1.5f;
            deflector.OnArrowHit(this, collision.GetContact(0).point);
            return;
        }

        isFlying = false;
        if (LogImpact)
        {
            // Distance horizontale (au sol) entre le point de départ et l'impact : c'est la « portée ».
            Vector3 impact = collision.GetContact(0).point;
            Vector3 travel = impact - launchPosition;
            float range = new Vector2(travel.x, travel.z).magnitude;
            Debug.Log($"[Arrow] Plantée dans « {collision.collider.name} » à {range:F1} m " +
                      $"(vitesse au départ {launchSpeed:F1} m/s, hauteur de départ {launchPosition.y:F2} m)");
        }
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.collisionDetectionMode = CollisionDetectionMode.Discrete;
        body.interpolation = RigidbodyInterpolation.None;
        body.isKinematic = true; // la flèche reste plantée là où elle a touché
        if (trail != null)
            trail.emitting = false;

        // Plantée dans l'axe d'arrivée, la pointe enfoncée de quelques centimètres (et non arrêtée net en surface).
        if (lastVelocity.sqrMagnitude > 1f)
        {
            Vector3 direction = lastVelocity.normalized;
            Vector3 impact = collision.GetContact(0).point;
            transform.SetPositionAndRotation(impact - direction * (tipDistance - penetration),
                                             Quaternion.LookRotation(direction, transform.up));
        }
        Landed?.Invoke(this, collision.collider);
    }

    // --- ArrowPool (IPoolable) ---

    public void OnTakenFromPool()
    {
        isFlying = false;
        if (trail != null)
        {
            trail.emitting = false;
            trail.Clear();
        }
        SetHeld(false);
    }

    public void OnReturnedToPool()
    {
        isFlying = false;
        IsHeld = false;
        // Rangée en plein vol (réinitialisation) : on remet la physique au repos.
        if (!body.isKinematic)
        {
            body.linearVelocity = Vector3.zero;
            body.angularVelocity = Vector3.zero;
        }
        body.collisionDetectionMode = CollisionDetectionMode.Discrete;
        body.isKinematic = true;
        foreach (var c in colliders)
            c.enabled = true;
    }
}
