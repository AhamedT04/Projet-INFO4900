using UnityEngine;

namespace Archery.Environment
{
    /// <summary>
    /// Drapeau de vent ou manche à air, construit au lancement : un mât et un tissu animé par le vent (Wind).
    /// Dans les vraies compétitions, il y a un petit drapeau au-dessus de chaque cible et des manches à air
    /// au bord du terrain : l'archer voit d'où vient le vent.
    /// Le tissu est un petit maillage (moins de 50 points) déformé à chaque image : très léger pour le Quest.
    /// </summary>
    public class WindFlag : MonoBehaviour
    {
        public enum Kind { Flag, Windsock }

        [SerializeField] Kind kind = Kind.Flag;
        [Tooltip("Hauteur du mât (m).")]
        [SerializeField] float poleHeight = 1f;
        [Tooltip("Longueur du drapeau ou de la manche (m).")]
        [SerializeField] float length = 0.3f;
        [Tooltip("Hauteur du drapeau / diamètre de la manche à l'entrée (m).")]
        [SerializeField] float height = 0.25f;
        [SerializeField] Color color = new Color(1f, 0.85f, 0.1f);
        [SerializeField] Color secondColor = Color.white;
        [Tooltip("Matériau de base (URP). La couleur est remplacée, le tissu est vu des deux côtés.")]
        [SerializeField] Material material;

        public void Setup(Kind k, float pole, float len, float h, Color c, Color c2, Material m)
        {
            kind = k; poleHeight = pole; length = len; height = h; color = c; secondColor = c2; material = m;
        }

        Transform pivot;          // tourne autour du mât, suit la direction du vent
        Mesh mesh;
        Vector3[] baseVertices, vertices;
        Transform[] sockRings;
        float phase;

        const int Columns = 8, Rows = 4;

        void Start()
        {
            phase = Random.value * 10f;
            var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pole.name = "Mat";
            Destroy(pole.GetComponent<Collider>());
            pole.transform.SetParent(transform, false);
            pole.transform.localPosition = new Vector3(0f, poleHeight / 2f, 0f);
            pole.transform.localScale = new Vector3(0.03f, poleHeight / 2f, 0.03f);
            Paint(pole.GetComponent<Renderer>(), new Color(0.85f, 0.85f, 0.88f), false);

            pivot = new GameObject("Pivot").transform;
            pivot.SetParent(transform, false);
            pivot.localPosition = new Vector3(0f, poleHeight, 0f);

            if (kind == Kind.Flag)
                BuildFlag();
            else
                BuildSock();
        }

        void BuildFlag()
        {
            var go = new GameObject("Drapeau", typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(pivot, false);
            mesh = new Mesh { name = "Drapeau" };
            baseVertices = new Vector3[(Columns + 1) * (Rows + 1)];
            var uv = new Vector2[baseVertices.Length];
            for (int r = 0; r <= Rows; r++)
                for (int c = 0; c <= Columns; c++)
                {
                    int i = r * (Columns + 1) + c;
                    // Le drapeau part du mât (z = 0) et flotte vers +Z (sens du vent), du haut du mât vers le bas.
                    baseVertices[i] = new Vector3(0f, -height * r / Rows, length * c / Columns);
                    uv[i] = new Vector2((float)c / Columns, (float)r / Rows);
                }
            var tris = new int[Columns * Rows * 6];
            int t = 0;
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Columns; c++)
                {
                    int i = r * (Columns + 1) + c;
                    tris[t++] = i; tris[t++] = i + 1; tris[t++] = i + Columns + 1;
                    tris[t++] = i + 1; tris[t++] = i + Columns + 2; tris[t++] = i + Columns + 1;
                }
            vertices = (Vector3[])baseVertices.Clone();
            mesh.vertices = vertices;
            mesh.uv = uv;
            mesh.triangles = tris;
            mesh.RecalculateNormals();
            mesh.MarkDynamic();
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            Paint(go.GetComponent<MeshRenderer>(), color, true);
        }

        void BuildSock()
        {
            // Manche à air : 5 anneaux coniques alternés (rouge et blanc), qui pendent quand le vent faiblit.
            const int count = 5;
            sockRings = new Transform[count];
            Transform parent = pivot;
            float segment = length / count;
            for (int i = 0; i < count; i++)
            {
                var joint = new GameObject("Anneau_" + (i + 1)).transform;
                joint.SetParent(parent, false);
                joint.localPosition = i == 0 ? Vector3.zero : new Vector3(0f, 0f, segment);
                var ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                Destroy(ring.GetComponent<Collider>());
                ring.transform.SetParent(joint, false);
                float d = height * Mathf.Lerp(1f, 0.55f, (float)i / count);
                ring.transform.localPosition = new Vector3(0f, 0f, segment / 2f);
                ring.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
                ring.transform.localScale = new Vector3(d, segment / 2f, d);
                Paint(ring.GetComponent<Renderer>(), i % 2 == 0 ? color : secondColor, false);
                sockRings[i] = joint;
                parent = joint;
            }
        }

        void Paint(Renderer r, Color c, bool doubleSided)
        {
            if (material != null)
                r.sharedMaterial = material;
            var m = r.material;
            m.color = c;
            if (doubleSided && m.HasProperty("_Cull"))
                m.SetFloat("_Cull", 0f);
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }

        void Update()
        {
            if (pivot == null)
                return;
            float s = Wind.Strength;
            float t = Time.time + phase;

            // Le tissu se tourne là où souffle le vent, avec un léger battement.
            Vector3 dir = Wind.Direction;
            Quaternion target = Quaternion.LookRotation(dir, Vector3.up) * Quaternion.Euler(0f, Mathf.Sin(t * 1.7f) * 8f * (1.2f - s), 0f);
            pivot.rotation = Quaternion.Slerp(pivot.rotation, target, Time.deltaTime * 2f);

            if (kind == Kind.Flag && mesh != null)
            {
                float droop = (1f - s) * 0.7f; // vent faible : le drapeau pend
                for (int i = 0; i < baseVertices.Length; i++)
                {
                    Vector3 b = baseVertices[i];
                    float u = b.z / length;                          // 0 au mât, 1 au bout
                    float wave = Mathf.Sin(u * 7f - t * (6f + 8f * s)) * 0.06f * length * (0.4f + s) * u;
                    float fall = droop * u * u;
                    vertices[i] = new Vector3(wave, b.y - fall * length, b.z * Mathf.Cos(fall));
                }
                mesh.vertices = vertices;
                mesh.RecalculateNormals();
            }
            else if (sockRings != null)
            {
                // Pend à 70° par vent calme, presque à l'horizontale par vent fort.
                float bend = Mathf.Lerp(16f, 1f, s);
                for (int i = 0; i < sockRings.Length; i++)
                {
                    float wiggle = Mathf.Sin(t * 5f + i * 0.9f) * (3f + 4f * s);
                    sockRings[i].localRotation = Quaternion.Euler(bend, wiggle, 0f);
                }
            }
        }
    }
}
