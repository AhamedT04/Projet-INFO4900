using UnityEngine;

namespace Archery.Environment
{
    /// <summary>
    /// Décor autour du champ de tir, construit au lancement :
    /// - un grand sol d'herbe (200 m x 200 m) sous le terrain, pour qu'on ne voie plus le vide ;
    /// - des arbres et buissons dispersés hors de la zone de tir (côtés et derrière le mur).
    /// Rien n'est placé entre les postes et les cibles. Graine fixe : même décor à chaque lancement.
    /// Les arbres n'ont pas de collider : une flèche perdue les traverse (pas de calcul de collision en plus).
    /// </summary>
    public class DecorScatter : MonoBehaviour
    {
        [Header("Sol")]
        [SerializeField] Material groundMaterial;
        [Tooltip("Taille du sol (m).")]
        [SerializeField] float groundSize = 200f;

        [Header("Végétation")]
        [SerializeField] GameObject[] prefabs;
        [Tooltip("Nombre d'éléments à placer.")]
        [SerializeField, Min(0)] int count = 60;
        [Tooltip("Zone de tir à garder vide : |x| < demi-largeur et z entre zMin et zMax.")]
        [SerializeField] float clearHalfWidth = 22f;
        [SerializeField] float clearZMin = -14f;
        [SerializeField] float clearZMax = 41f;
        [Tooltip("Distance max du centre pour placer la végétation (m).")]
        [SerializeField] float maxDistance = 70f;
        [SerializeField] Vector2 scaleRange = new Vector2(0.9f, 1.4f);
        [SerializeField] int seed = 2026;

        void Start()
        {
            BuildGround();
            Scatter();
        }

        void BuildGround()
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Sol_Herbe";
            ground.transform.SetParent(transform, false);
            ground.transform.localPosition = new Vector3(0f, -0.02f, 0f); // juste sous le sol du champ de tir
            ground.transform.localScale = Vector3.one * (groundSize / 10f); // un Plane fait 10 m
            if (groundMaterial != null)
                ground.GetComponent<MeshRenderer>().sharedMaterial = groundMaterial;
        }

        void Scatter()
        {
            if (prefabs == null || prefabs.Length == 0)
                return;

            // Sécurité : seulement de vrais prefabs (pas d'objet de la scène, ni un objet qui contient
            // lui-même un DecorScatter : il se recopierait à l'infini et saturerait la mémoire).
            prefabs = System.Array.FindAll(prefabs, p =>
                p != null && !p.scene.IsValid() && p.GetComponentInChildren<DecorScatter>(true) == null);
            if (prefabs.Length == 0)
                return;

            var random = new System.Random(seed);
            int placed = 0, tries = 0;
            while (placed < count && tries < count * 20)
            {
                tries++;
                float x = Range(random, -maxDistance, maxDistance);
                float z = Range(random, -maxDistance * 0.5f, maxDistance);
                bool inShootingArea = Mathf.Abs(x) < clearHalfWidth && z > clearZMin && z < clearZMax;
                if (inShootingArea)
                    continue;

                var prefab = prefabs[random.Next(prefabs.Length)];
                var item = Instantiate(prefab, transform);
                item.transform.localPosition = new Vector3(x, 0f, z);
                item.transform.localRotation = Quaternion.Euler(0f, Range(random, 0f, 360f), 0f);
                item.transform.localScale *= Range(random, scaleRange.x, scaleRange.y);
                foreach (var c in item.GetComponentsInChildren<Collider>())
                    Destroy(c);
                placed++;
            }
        }

        static float Range(System.Random random, float min, float max) => min + (float)random.NextDouble() * (max - min);
    }
}
