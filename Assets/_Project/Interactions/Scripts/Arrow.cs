using Archery.Systems;
using UnityEngine;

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

    /// <summary>Affiche la distance à l'impact dans la Console (réglé par l'ArrowLauncher).</summary>
    public bool LogImpact { get; set; } = true;

    /// <summary>Vrai tant que la flèche est dans une main ou encochée (pas encore tirée).</summary>
    public bool IsHeld { get; private set; }

    Rigidbody body;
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
            body.MoveRotation(Quaternion.LookRotation(body.linearVelocity));
    }

    void OnCollisionEnter(Collision collision)
    {
        if (!isFlying)
            return;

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
    }

    // --- ArrowPool (IPoolable) ---

    public void OnTakenFromPool()
    {
        isFlying = false;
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
