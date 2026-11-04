using UnityEngine;

/// <summary>
/// Flèche. Une fois lancée :
/// - la gravité la fait retomber (Rigidbody.useGravity),
/// - une résistance de l'air fixe la ralentit (Rigidbody.linearDamping),
/// - elle s'oriente dans le sens de sa vitesse (la pointe "suit" la trajectoire),
/// - au premier contact, elle se plante et s'immobilise.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class Arrow : MonoBehaviour
{
    [Tooltip("Résistance de l'air fixe (amortissement linéaire du Rigidbody).")]
    [SerializeField] float airDrag = 0.1f;

    [Tooltip("Durée de vie en secondes avant de disparaître (évite d'accumuler les flèches).")]
    [SerializeField] float lifetime = 20f;

    Rigidbody body;
    bool isFlying;

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.isKinematic = true; // immobile tant qu'elle n'est pas tirée
    }

    public void Launch(Vector3 velocity)
    {
        body.isKinematic = false;
        body.useGravity = true;
        body.linearDamping = airDrag;
        // Détection continue : une flèche rapide pourrait sinon traverser une cible fine entre deux images physiques.
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        body.linearVelocity = velocity;
        isFlying = true;

        // Flèche venant de l'ArrowPool : c'est le pool qui la range (autoReturnDelay), on ne la détruit pas.
        if (!TryGetComponent<Archery.Systems.PooledArrow>(out _))
            Destroy(gameObject, lifetime);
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
        Debug.Log($"[Arrow] Plantée dans « {collision.collider.name} »");
        body.linearVelocity = Vector3.zero;
        body.angularVelocity = Vector3.zero;
        body.collisionDetectionMode = CollisionDetectionMode.Discrete;
        body.isKinematic = true; // la flèche reste plantée là où elle a touché
    }
}
