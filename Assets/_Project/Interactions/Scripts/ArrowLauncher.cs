using Unity.XR.CoreUtils;
using UnityEngine;

/// <summary>
/// Placé sur l'arc. Écoute la corde : au relâchement, décoche la flèche encochée
/// dans la direction de tir, avec une vitesse proportionnelle à la tension.
/// Sans flèche encochée, rien ne part (tâche 010), sauf si « Require Nocked Arrow » est décoché.
/// </summary>
public class ArrowLauncher : MonoBehaviour
{
    [SerializeField] BowString bowString;
    [SerializeField] Arrow arrowPrefab;

    [Tooltip("Vitesse de la flèche (m/s) à tension maximale.")]
    [SerializeField] float maxSpeed = 60f;

    [Tooltip("En dessous de cette tension, on ne tire pas (évite les tirs accidentels). La flèche reste encochée.")]
    [SerializeField, Range(0f, 1f)] float minPullToFire = 0.1f;

    [Tooltip("Coché : il faut une flèche encochée pour tirer (jeu normal). Décoché : une flèche est créée au relâchement, comme avant la tâche 010.")]
    [SerializeField] bool requireNockedArrow = true;

    [Tooltip("Affiche la tension, la vitesse et la distance de chaque tir dans la Console. À décocher dans Main.")]
    [SerializeField] bool logShots = true;

    XROrigin playerRig;
    ShootingLine shootingLine;

    /// <summary>Une flèche vient de partir (flèche, tension 0..1). Écouté par le GameManager pour compter les tirs.</summary>
    public static event System.Action<Arrow, float> Fired;

    /// <summary>Faux pendant la fin de manche : la corde se tend, mais rien ne part (la flèche reste encochée).</summary>
    public bool CanFire { get; set; } = true;

    // Le rechargement de domaine est désactivé dans l'éditeur : on vide l'événement statique à chaque Play.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => Fired = null;

    /// <summary>Corde de cet arc (utilisée par le carquois pour encocher).</summary>
    public BowString String => bowString;

    /// <summary>Prefab de flèche (utilisé par le carquois pour dessiner les flèches qu'il contient).</summary>
    public Arrow ArrowPrefab => arrowPrefab;

    /// <summary>Vitesse à tension maximale et tension minimale de tir (utilisées par l'aide à la visée).</summary>
    public float MaxSpeed => maxSpeed;
    public float MinPullToFire => minPullToFire;

    void OnEnable()  { if (bowString != null) bowString.Released += Fire; }
    void OnDisable() { if (bowString != null) bowString.Released -= Fire; }

    void Fire(float pull)
    {
        if (!CanFire || pull < minPullToFire)
            return; // fin de manche ou trop peu tendu : la flèche encochée reste en place

        // Joueur avancé au-delà de la ligne de tir (#74) : pas de tir, la flèche reste encochée.
        if (shootingLine == null)
            shootingLine = GetComponent<ShootingLine>();
        if (shootingLine != null && !shootingLine.IsPlayerOnLine())
        {
            shootingLine.ShowWarning(bowString.LastStringHand);
            return;
        }

        Vector3 direction = bowString.ShotDirection;
        Vector3 position = bowString.transform.position;
        Quaternion rotation = Quaternion.LookRotation(direction, transform.up);

        Arrow arrow = bowString.TakeNockedArrow();
        if (arrow == null)
        {
            if (requireNockedArrow)
                return; // corde tendue à vide : rien ne part
            arrow = CreateArrow(position, rotation);
            if (arrow == null)
                return;
        }

        arrow.transform.SetPositionAndRotation(position, rotation);
        arrow.SetHeld(false); // réactive ses colliders avant de régler les collisions ignorées

        // La flèche part "dans" l'arc : on ignore les collisions avec lui pour qu'elle ne rebondisse pas dessus.
        // Idem avec le joueur (CharacterController du XR Origin) : à pleine tension, l'arrière
        // de la flèche est près du corps et elle se planterait dans le joueur lui-même.
        var arrowColliders = arrow.GetComponentsInChildren<Collider>();
        IgnoreCollisions(arrowColliders, GetComponentsInChildren<Collider>());
        if (playerRig == null)
            playerRig = FindAnyObjectByType<XROrigin>();
        if (playerRig != null)
            IgnoreCollisions(arrowColliders, playerRig.GetComponentsInChildren<Collider>());
        // Le carquois est tout près du joueur : la flèche ne doit pas se planter dedans au départ.
        foreach (var quiver in FindObjectsByType<Quiver>(FindObjectsSortMode.None))
            IgnoreCollisions(arrowColliders, quiver.GetComponentsInChildren<Collider>());

        // v = direction * vitesseMax * tension
        float speed = maxSpeed * pull;
        if (logShots)
            Debug.Log($"[ArrowLauncher] Tir : tension {pull * 100f:F0} %, vitesse {speed:F1} m/s");
        arrow.LogImpact = logShots;
        arrow.Launch(direction * speed);
        bowString.SendBowHandKick(pull); // le recul ne se sent que si une flèche part vraiment
        Fired?.Invoke(arrow, pull);
    }

    /// <summary>
    /// Fournit une flèche : prise dans l'ArrowPool s'il y en a un dans la scène (évite Instantiate/Destroy sur Quest),
    /// sinon instanciée à partir du prefab. Utilisé par le carquois et par l'outil de test au clavier.
    /// </summary>
    public Arrow CreateArrow(Vector3 position, Quaternion rotation)
    {
        var pool = Archery.Systems.ArrowPool.Instance;
        if (pool == null)
            return arrowPrefab != null ? Instantiate(arrowPrefab, position, rotation) : null;

        GameObject pooled = pool.Get(position, rotation);
        if (pooled == null)
            return null;

        if (pooled.TryGetComponent(out Arrow arrow))
            return arrow;

        // Le prefab du pool n'est pas une flèche avec le script Arrow : on le rend et on retombe sur l'ancien comportement.
        Debug.LogWarning("[ArrowLauncher] Le prefab de l'ArrowPool n'a pas de script Arrow : flèche instanciée à la place.", this);
        pool.Release(pooled);
        return arrowPrefab != null ? Instantiate(arrowPrefab, position, rotation) : null;
    }

    static void IgnoreCollisions(Collider[] a, Collider[] b)
    {
        foreach (var ca in a)
            foreach (var cb in b)
                Physics.IgnoreCollision(ca, cb);
    }
}
