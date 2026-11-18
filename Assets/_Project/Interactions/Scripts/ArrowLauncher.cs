using Unity.XR.CoreUtils;
using UnityEngine;

/// <summary>
/// Placé sur l'arc. Écoute la corde : au relâchement, crée une flèche à l'encoche
/// et la lance dans la direction de tir, avec une vitesse proportionnelle à la tension.
/// </summary>
public class ArrowLauncher : MonoBehaviour
{
    [SerializeField] BowString bowString;
    [SerializeField] Arrow arrowPrefab;

    [Tooltip("Vitesse de la flèche (m/s) à tension maximale.")]
    [SerializeField] float maxSpeed = 40f;

    [Tooltip("En dessous de cette tension, on ne tire pas (évite les tirs accidentels).")]
    [SerializeField, Range(0f, 1f)] float minPullToFire = 0.1f;

    XROrigin playerRig;

    void OnEnable()  { if (bowString != null) bowString.Released += Fire; }
    void OnDisable() { if (bowString != null) bowString.Released -= Fire; }

    void Fire(float pull)
    {
        if (pull < minPullToFire || arrowPrefab == null)
            return;

        Vector3 direction = bowString.ShotDirection;
        Arrow arrow = SpawnArrow(bowString.transform.position,
                                 Quaternion.LookRotation(direction, transform.up));
        if (arrow == null)
            return;

        // La flèche apparaît "dans" l'arc : on ignore les collisions avec lui pour qu'elle ne rebondisse pas dessus.
        // Idem avec le joueur (CharacterController du XR Origin) : à pleine tension, l'arrière
        // de la flèche est près du corps et elle se planterait dans le joueur lui-même.
        var arrowColliders = arrow.GetComponentsInChildren<Collider>();
        IgnoreCollisions(arrowColliders, GetComponentsInChildren<Collider>());
        if (playerRig == null)
            playerRig = FindAnyObjectByType<XROrigin>();
        if (playerRig != null)
            IgnoreCollisions(arrowColliders, playerRig.GetComponentsInChildren<Collider>());

        // v = direction * vitesseMax * tension
        float speed = maxSpeed * pull;
        Debug.Log($"[ArrowLauncher] Tir : tension {pull * 100f:F0} %, vitesse {speed:F1} m/s");
        arrow.Launch(direction * speed);
    }

    /// <summary>
    /// Prend la flèche dans l'ArrowPool s'il y en a un dans la scène (évite Instantiate/Destroy sur Quest).
    /// Sans pool (autres scènes), on instancie comme avant.
    /// </summary>
    Arrow SpawnArrow(Vector3 position, Quaternion rotation)
    {
        var pool = Archery.Systems.ArrowPool.Instance;
        if (pool == null)
            return Instantiate(arrowPrefab, position, rotation);

        GameObject pooled = pool.Get(position, rotation);
        if (pooled == null)
            return null;

        if (pooled.TryGetComponent(out Arrow arrow))
            return arrow;

        // Le prefab du pool n'est pas une flèche avec le script Arrow : on le rend et on retombe sur l'ancien comportement.
        Debug.LogWarning("[ArrowLauncher] Le prefab de l'ArrowPool n'a pas de script Arrow : flèche instanciée à la place.", this);
        pool.Release(pooled);
        return Instantiate(arrowPrefab, position, rotation);
    }

    static void IgnoreCollisions(Collider[] a, Collider[] b)
    {
        foreach (var ca in a)
            foreach (var cb in b)
                Physics.IgnoreCollision(ca, cb);
    }
}
