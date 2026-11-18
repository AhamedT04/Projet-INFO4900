using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Archery.Systems
{
    /// <summary>
    /// Script de TEST pour la sandbox uniquement : tire des flèches depuis la tête, sans arc.
    ///   Espace / bouton A (manette droite) : une flèche
    ///   B (clavier) / bouton B (manette droite) : rafale pour tester le recyclage
    /// </summary>
    public class ArrowPoolTester : MonoBehaviour
    {
        [Tooltip("Vide = ArrowPool.Instance.")]
        [SerializeField] ArrowPool pool;

        [Tooltip("Point de tir. Vide = caméra principale (la tête).")]
        [SerializeField] Transform spawnPoint;

        [SerializeField] float launchSpeed = 40f;

        [Header("Rafale")]
        [SerializeField, Min(1)] int burstCount = 50;
        [SerializeField, Min(0f)] float burstInterval = 0.04f;
        [SerializeField, Range(0f, 10f)] float burstSpreadDegrees = 4f;

        InputAction fireAction;
        InputAction burstAction;
        Coroutine burstRoutine;
        WaitForSeconds burstWait;

        void Awake()
        {
            fireAction = new InputAction("TestFire", InputActionType.Button);
            fireAction.AddBinding("<Keyboard>/space");
            fireAction.AddBinding("<XRController>{RightHand}/{PrimaryButton}");

            burstAction = new InputAction("TestBurst", InputActionType.Button);
            burstAction.AddBinding("<Keyboard>/b");
            burstAction.AddBinding("<XRController>{RightHand}/{SecondaryButton}");

            burstWait = new WaitForSeconds(burstInterval);
        }

        void OnEnable()
        {
            fireAction.performed += OnFire;
            burstAction.performed += OnBurst;
            fireAction.Enable();
            burstAction.Enable();
        }

        void OnDisable()
        {
            fireAction.performed -= OnFire;
            burstAction.performed -= OnBurst;
            fireAction.Disable();
            burstAction.Disable();
        }

        void OnDestroy()
        {
            fireAction?.Dispose();
            burstAction?.Dispose();
        }

        void OnFire(InputAction.CallbackContext _) => Fire(0f);

        void OnBurst(InputAction.CallbackContext _)
        {
            if (burstRoutine != null)
                StopCoroutine(burstRoutine);
            burstRoutine = StartCoroutine(BurstRoutine());
        }

        IEnumerator BurstRoutine()
        {
            for (int i = 0; i < burstCount; i++)
            {
                Fire(burstSpreadDegrees);
                yield return burstWait;
            }
            burstRoutine = null;
        }

        public void Fire(float spreadDegrees)
        {
            ArrowPool p = pool != null ? pool : ArrowPool.Instance;
            if (p == null)
            {
                Debug.LogWarning("[ArrowPoolTester] Aucun ArrowPool dans la scène.", this);
                return;
            }

            Transform origin = spawnPoint;
            if (origin == null && Camera.main != null)
                origin = Camera.main.transform;
            if (origin == null)
                return;

            Quaternion rotation = origin.rotation;
            if (spreadDegrees > 0f)
                rotation *= Quaternion.Euler(Random.Range(-spreadDegrees, spreadDegrees),
                                             Random.Range(-spreadDegrees, spreadDegrees), 0f);

            Vector3 position = origin.position + origin.forward * 0.5f;

            GameObject arrow = p.Get(position, rotation);
            if (arrow == null)
                return;

            Vector3 velocity = rotation * Vector3.forward * launchSpeed;

            // La flèche d'Ahamed sort du pool en kinematic : c'est Launch() qui la libère (gravité, collisions...).
            if (arrow.TryGetComponent(out Arrow arrowScript))
                arrowScript.Launch(velocity);
            else if (arrow.TryGetComponent(out Rigidbody rb) && !rb.isKinematic)
                rb.linearVelocity = velocity; // prefab de test sans script Arrow
        }
    }
}
