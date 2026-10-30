using System.Collections.Generic;
using UnityEngine;

namespace Archery.Systems
{
    /// <summary>
    /// Réserve de flèches réutilisables : évite Instantiate/Destroy pendant le jeu,
    /// qui provoquent des saccades sur le Quest 3.
    ///
    /// Utilisation (ex. depuis l'arc ou le carquois) :
    ///     GameObject arrow = ArrowPool.Instance.Get(position, rotation);
    ///     ...
    ///     ArrowPool.Instance.Release(arrow);
    ///     // ou : arrow.GetComponent&lt;PooledArrow&gt;().ReturnToPool();
    /// </summary>
    [DisallowMultipleComponent]
    public class ArrowPool : MonoBehaviour
    {
        public static ArrowPool Instance { get; private set; }

        [Header("Flèche")]
        [Tooltip("Prefab de flèche à réutiliser (flèche de test en sandbox, celle d'Ahamed ensuite).")]
        [SerializeField] GameObject arrowPrefab;

        [Header("Taille")]
        [Tooltip("Nombre de flèches créées au chargement de la scène.")]
        [SerializeField, Min(0)] int prewarmCount = 20;

        [Tooltip("Nombre maximal de flèches en jeu en même temps. Au-delà, la plus ancienne est recyclée.")]
        [SerializeField, Min(1)] int maxActiveArrows = 30;

        [Header("Retour automatique")]
        [Tooltip("Secondes avant qu'une flèche en jeu retourne seule dans le pool (0 = jamais).")]
        [SerializeField, Min(0f)] float autoReturnDelay = 20f;

        readonly Stack<PooledArrow> available = new Stack<PooledArrow>();
        readonly LinkedList<PooledArrow> active = new LinkedList<PooledArrow>(); // du plus ancien au plus récent

        Vector3 prefabScale = Vector3.one;

        /// <summary>Flèches actuellement en jeu.</summary>
        public int ActiveCount => active.Count;

        /// <summary>Flèches rangées, prêtes à être réutilisées.</summary>
        public int AvailableCount => available.Count;

        /// <summary>Nombre total de flèches instanciées depuis le début.</summary>
        public int TotalCreated { get; private set; }

        /// <summary>Nombre de fois où la flèche la plus ancienne a été recyclée de force.</summary>
        public int RecycledCount { get; private set; }

        public GameObject ArrowPrefab => arrowPrefab;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Debug.LogWarning("[ArrowPool] Il y a déjà un ArrowPool dans la scène. Celui-ci est ignoré.", this);
                enabled = false;
                return;
            }
            Instance = this;

            if (arrowPrefab == null)
            {
                Debug.LogError("[ArrowPool] Aucun prefab de flèche assigné.", this);
                return;
            }

            prefabScale = arrowPrefab.transform.localScale;
            for (int i = 0; i < prewarmCount; i++)
                available.Push(CreateArrow());
        }

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        void Update()
        {
            if (autoReturnDelay <= 0f)
                return;

            // La liste est triée par ancienneté : on s'arrête dès la première flèche non expirée.
            float now = Time.time;
            while (active.First != null && now - active.First.Value.SpawnTime >= autoReturnDelay)
                ReturnArrow(active.First.Value);
        }

        /// <summary>Sort une flèche du pool, active et placée à la position donnée.</summary>
        public GameObject Get(Vector3 position, Quaternion rotation)
        {
            if (arrowPrefab == null)
            {
                Debug.LogError("[ArrowPool] Impossible de fournir une flèche : aucun prefab assigné.", this);
                return null;
            }

            if (active.Count >= maxActiveArrows)
            {
                ReturnArrow(active.First.Value);
                RecycledCount++;
            }

            PooledArrow arrow = null;
            while (arrow == null && available.Count > 0)
                arrow = available.Pop(); // ignore les flèches détruites entre-temps
            if (arrow == null)
                arrow = CreateArrow();

            Transform t = arrow.transform;
            t.SetParent(null);
            t.SetPositionAndRotation(position, rotation);
            t.localScale = prefabScale;

            arrow.SpawnTime = Time.time;
            arrow.Node = active.AddLast(arrow);
            arrow.gameObject.SetActive(true);
            arrow.OnTaken();

            return arrow.gameObject;
        }

        /// <summary>Range une flèche dans le pool.</summary>
        public void Release(GameObject arrowObject)
        {
            if (arrowObject == null)
                return;

            PooledArrow arrow = arrowObject.GetComponent<PooledArrow>();
            if (arrow == null || arrow.Pool != this)
            {
                Debug.LogWarning($"[ArrowPool] {arrowObject.name} ne vient pas de ce pool : il est détruit à la place.", arrowObject);
                Destroy(arrowObject);
                return;
            }

            ReturnArrow(arrow);
        }

        /// <summary>Range toutes les flèches en jeu (ex. réinitialisation du champ de tir).</summary>
        public void ReleaseAll()
        {
            while (active.First != null)
                ReturnArrow(active.First.Value);
        }

        internal void ReturnArrow(PooledArrow arrow)
        {
            if (arrow.Node == null)
                return; // déjà rangée

            active.Remove(arrow.Node);
            arrow.Node = null;

            if (arrow == null)
                return; // GameObject détruit entre-temps

            arrow.OnReturned();
            arrow.gameObject.SetActive(false);
            arrow.transform.SetParent(transform, true); // la détache d'une éventuelle cible
            available.Push(arrow);
        }

        internal void Forget(PooledArrow arrow)
        {
            if (arrow.Node != null)
            {
                active.Remove(arrow.Node);
                arrow.Node = null;
            }
        }

        PooledArrow CreateArrow()
        {
            GameObject go = Instantiate(arrowPrefab, transform);
            go.name = $"{arrowPrefab.name} ({TotalCreated:00})";
            go.SetActive(false);

            // Ajouté sur l'instance seulement : le prefab d'origine n'est pas modifié.
            if (!go.TryGetComponent(out PooledArrow pooled))
                pooled = go.AddComponent<PooledArrow>();
            pooled.Init(this);

            TotalCreated++;
            return pooled;
        }
    }
}
