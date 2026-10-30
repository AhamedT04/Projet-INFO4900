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
        Arrow arrow = Instantiate(arrowPrefab, bowString.transform.position,
                                  Quaternion.LookRotation(direction, transform.up));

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
        arrow.Launch(direction * maxSpeed * pull);
    }

    static void IgnoreCollisions(Collider[] a, Collider[] b)
    {
        foreach (var ca in a)
            foreach (var cb in b)
                Physics.IgnoreCollision(ca, cb);
    }
}
