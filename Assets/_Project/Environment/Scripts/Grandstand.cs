using UnityEngine;

namespace Archery.Environment
{
    /// <summary>
    /// Tribune de spectateurs, construite au lancement :
    /// - des gradins en marches (cubes, un seul matériau) ;
    /// - des spectateurs debout sur chaque marche, pris au hasard dans une liste de prefabs humanoïdes.
    /// Chaque spectateur est mis en pose (bras le long du corps, quelques-uns qui applaudissent bras levés),
    /// puis figé : Animator coupé et pas d'ombres, pour rester léger sur le Quest.
    /// Placer l'objet derrière les postes de tir : l'axe Z bleu de l'objet pointe vers les cibles.
    /// Graine fixe : la tribune est la même à chaque lancement.
    /// </summary>
    public class Grandstand : MonoBehaviour
    {
        [Header("Gradins")]
        [SerializeField, Min(1)] int rows = 4;
        [Tooltip("Largeur de la tribune (m).")]
        [SerializeField] float width = 14f;
        [Tooltip("Profondeur d'une marche (m).")]
        [SerializeField] float rowDepth = 0.9f;
        [Tooltip("Hauteur d'une marche (m).")]
        [SerializeField] float rowHeight = 0.45f;
        [SerializeField] Material stepMaterial;

        [Header("Spectateurs")]
        [Tooltip("Prefabs humanoïdes (rig Humanoid). Pris au hasard.")]
        [SerializeField] GameObject[] spectatorPrefabs;
        [Tooltip("Écart entre deux spectateurs sur une marche (m).")]
        [SerializeField] float spacing = 1.1f;
        [Tooltip("Part des places occupées (0 à 1).")]
        [SerializeField, Range(0f, 1f)] float fill = 0.5f;
        [Tooltip("Coché : spectateurs assis sur le bord de leur marche, pieds sur la marche du dessous. Décoché : debout.")]
        [SerializeField] bool seated = true;
        [Tooltip("Part des spectateurs qui lèvent les bras.")]
        [SerializeField, Range(0f, 1f)] float cheering = 0.2f;
        [SerializeField] int seed = 4900;
        [Tooltip("Nombre maximal de spectateurs dans cette tribune (performances du Quest).")]
        [SerializeField, Min(0)] int maxSpectators = 60;

        int placedCount;

        /// <summary>Largeur (m), hauteur de la dernière marche (m) et profondeur totale (m) : pour placer le décor autour.</summary>
        public float Width => width;
        public float TopHeight => rows * rowHeight;
        public float Depth => rows * rowDepth;

        void Start()
        {
            var random = new System.Random(seed);
            BuildSteps();
            // Sécurité : seulement de vrais prefabs (pas d'objet de la scène, ni une tribune : elle se recopierait à l'infini).
            if (spectatorPrefabs != null)
                spectatorPrefabs = System.Array.FindAll(spectatorPrefabs, p =>
                    p != null && !p.scene.IsValid() && p.GetComponentInChildren<Grandstand>(true) == null);
            if (spectatorPrefabs != null && spectatorPrefabs.Length > 0)
                PlaceSpectators(random);
        }

        // La marche 0 est devant (la plus basse) ; les suivantes reculent (-Z) et montent.
        Vector3 RowTop(int row) => new Vector3(0f, (row + 1) * rowHeight, -row * rowDepth);

        void BuildSteps()
        {
            for (int row = 0; row < rows; row++)
            {
                float height = (row + 1) * rowHeight;
                var step = GameObject.CreatePrimitive(PrimitiveType.Cube);
                step.name = $"Gradin_{row + 1}";
                step.transform.SetParent(transform, false);
                step.transform.localPosition = new Vector3(0f, height / 2f, -row * rowDepth);
                step.transform.localScale = new Vector3(width, height, rowDepth);
                if (stepMaterial != null)
                    step.GetComponent<MeshRenderer>().sharedMaterial = stepMaterial;
            }
        }

        void PlaceSpectators(System.Random random)
        {
            int perRow = Mathf.Max(1, Mathf.FloorToInt(width / spacing));
            for (int row = 0; row < rows; row++)
            {
                for (int i = 0; i < perRow; i++)
                {
                    if (random.NextDouble() > fill)
                        continue;
                    if (placedCount >= maxSpectators)
                        return; // plafond : on protège les performances du Quest
                    float x = -width / 2f + spacing * (i + 0.5f) + (float)(random.NextDouble() - 0.5) * 0.15f;
                    Vector3 local = RowTop(row) + new Vector3(x, 0f, 0f);
                    float yaw = (float)(random.NextDouble() - 0.5) * 30f;
                    var prefab = spectatorPrefabs[random.Next(spectatorPrefabs.Length)];
                    bool cheer = random.NextDouble() < cheering;
                    SpawnFrozen(prefab, row, local, yaw, cheer);
                    placedCount++;
                }
            }
        }

        void SpawnFrozen(GameObject prefab, int row, Vector3 localPosition, float yaw, bool cheer)
        {
            var person = Instantiate(prefab, transform);
            person.transform.localPosition = localPosition;
            person.transform.localRotation = Quaternion.identity;

            var animator = person.GetComponentInChildren<Animator>();
            bool human = animator != null && animator.avatar != null && animator.avatar.isHuman;
            if (human)
            {
                FaceField(person.transform, animator, yaw);
                Pose(animator, cheer, seated);
                if (seated)
                    SitOnStep(person.transform, animator, row, localPosition.x);
            }
            else
                person.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);

            Freeze(person);
        }

        /// <summary>
        /// Tourne le spectateur vers le terrain (+Z de la tribune), quel que soit le sens du modèle :
        /// on mesure où regarde son bassin (de la hanche gauche vers la droite, puis produit vectoriel avec le haut).
        /// </summary>
        void FaceField(Transform person, Animator animator, float yaw)
        {
            Transform left = animator.GetBoneTransform(HumanBodyBones.LeftUpperLeg);
            Transform right = animator.GetBoneTransform(HumanBodyBones.RightUpperLeg);
            if (left == null || right == null)
                return;
            Vector3 bodyForward = Vector3.Cross(right.position - left.position, Vector3.up);
            bodyForward.y = 0f;
            if (bodyForward.sqrMagnitude < 1e-6f)
                return;
            Vector3 target = Quaternion.Euler(0f, yaw, 0f) * transform.forward;
            float angle = Vector3.SignedAngle(bodyForward.normalized, target, Vector3.up);
            person.rotation = Quaternion.AngleAxis(angle, Vector3.up) * person.rotation;
        }

        /// <summary>Assis : bassin juste au-dessus du bord avant de la marche, pieds vers la marche du dessous.</summary>
        void SitOnStep(Transform person, Animator animator, int row, float x)
        {
            Transform hips = animator.GetBoneTransform(HumanBodyBones.Hips);
            if (hips == null)
                return;
            Vector3 seat = transform.TransformPoint(new Vector3(x, (row + 1) * rowHeight + 0.1f, -row * rowDepth + rowDepth / 2f - 0.2f));
            person.position += seat - hips.position;
        }

        /// <summary>Pose par « muscles » humanoïdes : marche avec n'importe quel personnage Humanoid.</summary>
        static void Pose(Animator animator, bool cheer, bool seated)
        {
            var handler = new HumanPoseHandler(animator.avatar, animator.transform);
            var pose = new HumanPose();
            handler.GetHumanPose(ref pose);

            Vector3 position = animator.transform.position;
            Quaternion rotation = animator.transform.rotation;

            float arm = cheer ? 0.9f : -0.9f;   // bras levés ou le long du corps
            SetMuscle(ref pose, "Left Arm Down-Up", arm);
            SetMuscle(ref pose, "Right Arm Down-Up", arm);
            SetMuscle(ref pose, "Left Forearm Stretch", cheer ? 0.6f : 0.9f);
            SetMuscle(ref pose, "Right Forearm Stretch", cheer ? 0.6f : 0.9f);
            SetMuscle(ref pose, "Left Arm Front-Back", 0.2f);
            SetMuscle(ref pose, "Right Arm Front-Back", 0.2f);

            if (seated)
            {
                // Cuisses vers l'avant, genoux pliés : position assise.
                SetMuscle(ref pose, "Left Upper Leg Front-Back", 1f);
                SetMuscle(ref pose, "Right Upper Leg Front-Back", 1f);
                SetMuscle(ref pose, "Left Lower Leg Stretch", -1f);
                SetMuscle(ref pose, "Right Lower Leg Stretch", -1f);
            }

            handler.SetHumanPose(ref pose);
            // SetHumanPose peut déplacer la racine : on la remet à sa place.
            animator.transform.SetPositionAndRotation(position, rotation);
            handler.Dispose();
        }

        static void SetMuscle(ref HumanPose pose, string muscle, float value)
        {
            int index = System.Array.IndexOf(HumanTrait.MuscleName, muscle);
            if (index >= 0)
                pose.muscles[index] = value;
        }

        /// <summary>
        /// Garde la pose et coupe ce qui coûte à chaque image : plus d'Animator, pas d'ombres portées,
        /// et le maillage n'est plus recalculé quand le spectateur est hors du champ de vision.
        /// (Une première version « cuisait » le maillage en statique, mais l'échelle des modèles du pack
        /// donnait des spectateurs géants : on garde le maillage d'origine, simplement figé.)
        /// </summary>
        static void Freeze(GameObject person)
        {
            foreach (var animator in person.GetComponentsInChildren<Animator>())
                animator.enabled = false;
            foreach (var smr in person.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                smr.updateWhenOffscreen = false;
                smr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
        }

        void OnDrawGizmosSelected()
        {
            // Aperçu de l'emprise dans l'éditeur (la tribune n'est construite qu'en Play).
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.color = new Color(0.2f, 0.6f, 1f, 0.6f);
            float depth = rows * rowDepth;
            float height = rows * rowHeight;
            Gizmos.DrawWireCube(new Vector3(0f, height / 2f + 0.9f, -depth / 2f + rowDepth / 2f), new Vector3(width, height + 1.8f, depth));
        }
    }
}
