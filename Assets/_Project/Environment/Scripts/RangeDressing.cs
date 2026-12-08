using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Archery.Environment
{
    /// <summary>
    /// Habillage du terrain, construit au lancement (comme les tribunes) :
    /// - ligne de tir blanche, lignes entre les couloirs, distance peinte au sol devant chaque cible ;
    /// - numéro au-dessus de chaque cible, avec un drapeau de vent sur le dessus ;
    /// - manches à air aux quatre coins du terrain ;
    /// - banderoles sur le mur pare-flèches et panneaux le long du terrain (couleurs des anneaux olympiques) ;
    /// - fanions au-dessus des tribunes.
    /// Tout est fait de formes simples sans ombres portées : léger pour le Quest.
    /// À mettre sur un objet vide de Main, à l'origine.
    /// </summary>
    public class RangeDressing : MonoBehaviour
    {
        [Tooltip("Matériau de base (URP Lit sans texture, ex. Decor_Mat). Chaque élément en fait une copie colorée.")]
        [SerializeField] Material baseMaterial;

        [Header("Terrain")]
        [SerializeField] float shootingLineZ = 0.2f;
        [Tooltip("Demi-largeur du terrain (m).")]
        [SerializeField] float halfWidth = 18f;
        [Tooltip("Face avant du mur pare-flèches (z, m) et sa hauteur.")]
        [SerializeField] float wallFrontZ = 37.75f;
        [SerializeField] float wallHeight = 4f;

        [Header("Panneaux")]
        [SerializeField] string[] bannerTexts = { "INFO 4900", "RÉALITÉ VIRTUELLE", "TIR À L'ARC VR", "UMONCTON", "AUTOMNE 2026" };
        [Tooltip("x des panneaux le long du terrain (0 = pas de panneaux).")]
        [SerializeField] float sideBoardsX = 20f;

        // Couleurs des anneaux olympiques, plus un blanc.
        static readonly Color[] Palette =
        {
            new Color(0.00f, 0.51f, 0.78f), // bleu
            new Color(0.99f, 0.69f, 0.19f), // jaune
            new Color(0.10f, 0.10f, 0.10f), // noir
            new Color(0.00f, 0.62f, 0.24f), // vert
            new Color(0.93f, 0.20f, 0.31f), // rouge
        };

        readonly Dictionary<Color, Material> materials = new Dictionary<Color, Material>();

        void Start()
        {
            BuildGroundMarks();
            BuildTargetSigns();
            BuildWindsocks();
            BuildWallBanners();
            if (sideBoardsX > 0f)
                BuildSideBoards();
            foreach (var stand in FindObjectsByType<Grandstand>(FindObjectsSortMode.None))
                BuildPennants(stand);
        }

        // ---------- Sol ----------

        void BuildGroundMarks()
        {
            var faces = SortedFaces();
            // Ligne de tir.
            Stripe("Ligne_de_tir", new Vector3(0f, 0.012f, shootingLineZ), new Vector2(halfWidth * 2f, 0.12f), Color.white);
            // Lignes entre les couloirs (à mi-chemin entre deux cibles, et sur les bords).
            var xs = new List<float>();
            for (int i = 0; i < faces.Count; i++)
                xs.Add(faces[i].transform.position.x);
            if (xs.Count > 0)
            {
                float laneHalf = xs.Count > 1 ? (xs[1] - xs[0]) / 2f : 4f;
                var borders = new List<float> { xs[0] - laneHalf };
                for (int i = 0; i < xs.Count; i++)
                    borders.Add(xs[i] + laneHalf);
                float length = wallFrontZ - 1f - shootingLineZ;
                foreach (float x in borders)
                    Stripe("Couloir", new Vector3(x, 0.011f, shootingLineZ + length / 2f), new Vector2(0.06f, length), new Color(1f, 1f, 1f));
            }
            // Distance peinte au sol, 2 m devant chaque cible, et numéro du poste devant la ligne de tir.
            for (int i = 0; i < faces.Count; i++)
            {
                Vector3 p = faces[i].transform.position;
                int meters = Mathf.RoundToInt((p.z - shootingLineZ) / 5f) * 5;
                GroundText($"{meters} m", new Vector3(p.x, 0.02f, p.z - 2.2f), 1.6f, Color.white);
                GroundText((i + 1).ToString(), new Vector3(p.x, 0.02f, shootingLineZ + 1.4f), 1.2f, Palette[1]);
            }
        }

        void Stripe(string name, Vector3 position, Vector2 size, Color color)
        {
            var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = name;
            Destroy(quad.GetComponent<Collider>());
            quad.transform.SetParent(transform, false);
            quad.transform.localPosition = position;
            quad.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            quad.transform.localScale = new Vector3(size.x, size.y, 1f);
            Paint(quad, color);
        }

        void GroundText(string text, Vector3 position, float height, Color color)
        {
            var label = Text(text, height, color);
            label.transform.localPosition = position;
            label.transform.localRotation = Quaternion.Euler(90f, 0f, 0f); // à plat, lisible depuis la ligne de tir
        }

        TextMeshPro Text(string text, float height, Color color)
        {
            var go = new GameObject("Texte_" + text);
            go.transform.SetParent(transform, false);
            var label = go.AddComponent<TextMeshPro>();
            label.text = text;
            label.alignment = TextAlignmentOptions.Center;
            label.fontStyle = FontStyles.Bold;
            label.color = color;
            label.fontSize = 10f;   // ~1 m de haut à l'échelle 1
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.rectTransform.sizeDelta = new Vector2(20f, 2f);
            go.transform.localScale = Vector3.one * height;
            return label;
        }

        // ---------- Cibles ----------

        void BuildTargetSigns()
        {
            var faces = SortedFaces();
            for (int i = 0; i < faces.Count; i++)
            {
                var face = faces[i].transform;
                float radius = 0.5f * face.lossyScale.x;
                Vector3 top = face.position + Vector3.up * (radius + 0.3f);
                // Plaque jaune avec le numéro.
                var plate = GameObject.CreatePrimitive(PrimitiveType.Cube);
                plate.name = "Numero_Cible_" + (i + 1);
                plate.transform.SetParent(transform, false);
                plate.transform.position = top;
                plate.transform.localScale = new Vector3(0.5f, 0.4f, 0.04f);
                Paint(plate, Palette[1]);
                var number = Text((i + 1).ToString(), 0.3f, Palette[2]);
                number.transform.position = top + new Vector3(0f, -0.02f, -0.03f);
                // Drapeau de vent sur la plaque.
                var flag = new GameObject("Drapeau_Cible_" + (i + 1)).AddComponent<WindFlag>();
                flag.transform.SetParent(transform, false);
                flag.transform.position = top + Vector3.up * 0.2f;
                flag.Setup(WindFlag.Kind.Flag, 0.8f, 0.4f, 0.28f, i % 2 == 0 ? Palette[1] : Palette[4], Color.white, baseMaterial);
            }
        }

        void BuildWindsocks()
        {
            float x = halfWidth - 1f;
            float[] zs = { shootingLineZ + 2f, wallFrontZ - 3f };
            foreach (float z in zs)
                for (int side = -1; side <= 1; side += 2)
                {
                    var sock = new GameObject("Manche_a_air").AddComponent<WindFlag>();
                    sock.transform.SetParent(transform, false);
                    sock.transform.localPosition = new Vector3(side * x, 0f, z);
                    sock.Setup(WindFlag.Kind.Windsock, 4.5f, 1.4f, 0.4f, Palette[4], Color.white, baseMaterial);
                }
        }

        // ---------- Banderoles et panneaux ----------

        void BuildWallBanners()
        {
            if (bannerTexts == null || bannerTexts.Length == 0)
                return;
            int count = bannerTexts.Length;
            float total = halfWidth * 2f + 1f;
            float w = total / count;
            for (int i = 0; i < count; i++)
            {
                float x = -total / 2f + w * (i + 0.5f);
                Panel(bannerTexts[i], new Vector3(x, wallHeight - 0.9f, wallFrontZ - 0.03f), new Vector2(w - 0.15f, 1.1f),
                      Palette[i % Palette.Length], Quaternion.identity, false);
            }
        }

        void BuildSideBoards()
        {
            float start = shootingLineZ + 3f, end = wallFrontZ - 2f;
            int count = 5;
            float w = (end - start) / count;
            int k = 0;
            for (int side = -1; side <= 1; side += 2)
                for (int i = 0; i < count; i++, k++)
                {
                    float z = start + w * (i + 0.5f);
                    // Le panneau regarde le centre du terrain : sa face avant (-Z local) est tournée vers lui.
                    Quaternion rot = Quaternion.LookRotation(new Vector3(side, 0f, 0f), Vector3.up);
                    string text = bannerTexts.Length > 0 ? bannerTexts[k % bannerTexts.Length] : "";
                    Panel(text, new Vector3(side * sideBoardsX, 0.5f, z), new Vector2(w - 0.3f, 0.9f),
                          Palette[(k + 2) % Palette.Length], rot, true);
                }
        }

        void Panel(string text, Vector3 position, Vector2 size, Color color, Quaternion rotation, bool solid)
        {
            var board = GameObject.CreatePrimitive(PrimitiveType.Cube);
            board.name = "Panneau_" + text;
            board.transform.SetParent(transform, false);
            board.transform.localPosition = position;
            board.transform.localRotation = rotation;
            board.transform.localScale = new Vector3(size.x, size.y, solid ? 0.1f : 0.02f);
            if (!solid)
                Destroy(board.GetComponent<Collider>()); // sur le mur : la flèche se plante dans le mur derrière
            Paint(board, color);
            if (string.IsNullOrEmpty(text))
                return;
            bool dark = color.r + color.g + color.b > 1.8f; // fond clair (jaune) : texte foncé
            var label = Text(text, size.y * 0.55f, dark ? Palette[2] : Color.white);
            label.transform.SetParent(board.transform.parent, false);
            label.transform.localRotation = rotation;
            label.transform.localPosition = position + rotation * new Vector3(0f, -size.y * 0.04f, -(solid ? 0.06f : 0.02f));
        }

        // ---------- Fanions ----------

        void BuildPennants(Grandstand stand)
        {
            // Guirlande au-dessus de la tribune, d'un bout à l'autre, avec un peu de mou.
            Transform t = stand.transform;
            float h = stand.TopHeight + 2.6f;
            Vector3 a = t.TransformPoint(new Vector3(-stand.Width / 2f, h, 0.2f));
            Vector3 b = t.TransformPoint(new Vector3(stand.Width / 2f, h, 0.2f));
            BuildPoles(a, b);
            Garland(a, b, 0.6f, 28);
        }

        void BuildPoles(Vector3 a, Vector3 b)
        {
            foreach (var p in new[] { a, b })
            {
                var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                pole.name = "Mat_Fanions";
                Destroy(pole.GetComponent<Collider>());
                pole.transform.SetParent(transform, false);
                pole.transform.position = new Vector3(p.x, p.y / 2f, p.z);
                pole.transform.localScale = new Vector3(0.08f, p.y / 2f, 0.08f);
                Paint(pole, new Color(0.85f, 0.85f, 0.88f));
            }
        }

        /// <summary>Une guirlande = un maillage par couleur (5 objets au total, quel que soit le nombre de fanions).</summary>
        void Garland(Vector3 a, Vector3 b, float sag, int count)
        {
            var verts = new List<Vector3>[Palette.Length];
            var tris = new List<int>[Palette.Length];
            for (int c = 0; c < Palette.Length; c++) { verts[c] = new List<Vector3>(); tris[c] = new List<int>(); }
            Vector3 along = (b - a) / count;
            for (int i = 0; i < count; i++)
            {
                float u0 = (float)i / count, u1 = (i + 0.7f) / count, um = (i + 0.35f) / count;
                Vector3 p0 = Rope(a, b, sag, u0), p1 = Rope(a, b, sag, u1);
                Vector3 tip = Rope(a, b, sag, um) + Vector3.down * 0.45f;
                int c = i % Palette.Length;
                int n = verts[c].Count;
                verts[c].Add(transform.InverseTransformPoint(p0));
                verts[c].Add(transform.InverseTransformPoint(p1));
                verts[c].Add(transform.InverseTransformPoint(tip));
                tris[c].AddRange(new[] { n, n + 1, n + 2 });
            }
            for (int c = 0; c < Palette.Length; c++)
            {
                var go = new GameObject("Fanions", typeof(MeshFilter), typeof(MeshRenderer));
                go.transform.SetParent(transform, false);
                var mesh = new Mesh { name = "Fanions" };
                mesh.SetVertices(verts[c]);
                mesh.SetTriangles(tris[c], 0);
                mesh.RecalculateNormals();
                go.GetComponent<MeshFilter>().sharedMesh = mesh;
                Paint(go, Palette[c], doubleSided: true);
            }
        }

        static Vector3 Rope(Vector3 a, Vector3 b, float sag, float u) => Vector3.Lerp(a, b, u) + Vector3.down * (sag * 4f * u * (1f - u));

        // ---------- Utilitaires ----------

        static List<TargetFace> SortedFaces()
        {
            var faces = new List<TargetFace>(TargetFace.All);
            faces.Sort((p, q) => p.transform.position.x.CompareTo(q.transform.position.x));
            return faces;
        }

        void Paint(GameObject go, Color color, bool doubleSided = false)
        {
            var r = go.GetComponent<Renderer>();
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            if (baseMaterial == null)
            {
                r.material.color = color;
                return;
            }
            // Une copie de matériau par couleur, partagée : moins d'appels de rendu.
            Color key = doubleSided ? new Color(color.r, color.g, color.b, 0.999f) : color;
            if (!materials.TryGetValue(key, out var m))
            {
                m = new Material(baseMaterial) { color = color };
                if (doubleSided && m.HasProperty("_Cull"))
                    m.SetFloat("_Cull", 0f);
                materials[key] = m;
            }
            r.sharedMaterial = m;
        }
    }
}
