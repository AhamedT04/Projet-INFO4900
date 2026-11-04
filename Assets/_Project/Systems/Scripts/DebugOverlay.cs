using System.Collections.Generic;
using System.Text;
using TMPro;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.XR;

namespace Archery.Systems
{
    /// <summary>
    /// Panneau de debug visible en VR : FPS, temps par frame, draw calls, mémoire et état de l'ArrowPool.
    /// Le panneau est construit automatiquement : il suffit de mettre ce script sur un GameObject vide.
    /// Afficher/masquer : bouton Menu de la manette gauche, ou F1 dans l'éditeur.
    /// </summary>
    [DisallowMultipleComponent]
    public class DebugOverlay : MonoBehaviour
    {
        [Header("Affichage")]
        [SerializeField] bool visibleOnStart = true;

        [Tooltip("Si coché, le panneau n'existe pas dans les builds qui ne sont pas 'Development Build'.")]
        [SerializeField] bool developmentBuildsOnly = false;

        [Tooltip("Fréquence de mise à jour du texte, en secondes.")]
        [SerializeField, Range(0.1f, 2f)] float refreshInterval = 0.5f;

        [Header("Position")]
        [Tooltip("Si assigné (ex. le poignet), le panneau y est attaché. Sinon, il suit la tête en douceur.")]
        [SerializeField] Transform anchor;
        [SerializeField] float distance = 1.2f;
        [SerializeField] float heightOffset = -0.25f;
        [Tooltip("Négatif = à gauche, positif = à droite.")]
        [SerializeField] float sideOffset = -0.35f;
        [SerializeField, Min(0.1f)] float followSpeed = 4f;

        [Header("Contrôle")]
        [Tooltip("Action pour afficher/masquer. Vide = bouton Menu de la manette gauche + touche F1.")]
        [SerializeField] InputActionReference toggleAction;

        [Header("Seuils")]
        [Tooltip("FPS visés si le casque ne donne pas sa fréquence (ex. dans l'éditeur).")]
        [SerializeField] float fallbackTargetFps = 72f;

        const string Green = "#5CFF5C";
        const string Yellow = "#FFD24C";
        const string Red = "#FF5C5C";

        GameObject panel;
        TextMeshProUGUI label;
        Transform head;
        bool snapToHead = true;

        InputAction fallbackToggle;
        InputAction ActiveToggle => toggleAction != null && toggleAction.action != null ? toggleAction.action : fallbackToggle;

        ProfilerRecorder drawCallsRecorder;
        ProfilerRecorder trianglesRecorder;

        readonly StringBuilder sb = new StringBuilder(512);
        readonly List<XRDisplaySubsystem> displays = new List<XRDisplaySubsystem>();
        int frames;
        float elapsed;
        float worstFrame;

        public bool IsVisible => panel != null && panel.activeSelf;

        void Awake()
        {
            if (developmentBuildsOnly && !Debug.isDebugBuild)
            {
                gameObject.SetActive(false);
                return;
            }

            fallbackToggle = new InputAction("ToggleDebugOverlay", InputActionType.Button);
            fallbackToggle.AddBinding("<XRController>{LeftHand}/{MenuButton}");
            fallbackToggle.AddBinding("<Keyboard>/f1");

            BuildPanel();

            if (anchor != null)
            {
                transform.SetParent(anchor, false);
                transform.localPosition = Vector3.zero;
                transform.localRotation = Quaternion.identity;
            }

            panel.SetActive(visibleOnStart);
        }

        void OnEnable()
        {
            drawCallsRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
            trianglesRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count");

            InputAction action = ActiveToggle;
            if (action != null)
            {
                action.performed += OnTogglePerformed;
                action.Enable();
            }
        }

        void OnDisable()
        {
            drawCallsRecorder.Dispose();
            trianglesRecorder.Dispose();

            InputAction action = ActiveToggle;
            if (action != null)
            {
                action.performed -= OnTogglePerformed;
                if (action == fallbackToggle)
                    action.Disable(); // on ne désactive pas une action partagée par l'équipe
            }
        }

        void OnDestroy()
        {
            fallbackToggle?.Dispose();
        }

        void Update()
        {
            float dt = Time.unscaledDeltaTime;
            frames++;
            elapsed += dt;
            if (dt > worstFrame)
                worstFrame = dt;

            if (elapsed >= refreshInterval)
            {
                if (IsVisible)
                    RefreshText();

                frames = 0;
                elapsed = 0f;
                worstFrame = 0f;
            }
        }

        void LateUpdate()
        {
            if (anchor == null && IsVisible)
                FollowHead();
        }

        public void SetVisible(bool visible)
        {
            if (panel == null)
                return;

            panel.SetActive(visible);
            if (visible)
            {
                snapToHead = true;
                RefreshText();
            }
        }

        public void Toggle() => SetVisible(!IsVisible);

        void OnTogglePerformed(InputAction.CallbackContext _) => Toggle();

        void FollowHead()
        {
            if (head == null)
            {
                Camera cam = Camera.main;
                if (cam == null)
                    return;
                head = cam.transform;
                snapToHead = true;
            }

            Vector3 forward = Vector3.ProjectOnPlane(head.forward, Vector3.up);
            if (forward.sqrMagnitude < 0.001f)
                forward = Vector3.ProjectOnPlane(head.up, Vector3.up); // on regarde droit en bas/haut
            forward.Normalize();
            Vector3 right = Vector3.Cross(Vector3.up, forward);

            Vector3 target = head.position
                           + forward * distance
                           + Vector3.up * heightOffset
                           + right * sideOffset;

            float t = snapToHead ? 1f : 1f - Mathf.Exp(-followSpeed * Time.unscaledDeltaTime);
            snapToHead = false;

            transform.position = Vector3.Lerp(transform.position, target, t);

            Vector3 look = transform.position - head.position;
            if (look.sqrMagnitude > 0.0001f)
                transform.rotation = Quaternion.LookRotation(look, Vector3.up);
        }

        void RefreshText()
        {
            if (label == null)
                return;

            float targetFps = TargetFps();
            float fps = elapsed > 0f ? frames / elapsed : 0f;
            float avgMs = frames > 0 ? elapsed / frames * 1000f : 0f;
            float worstMs = worstFrame * 1000f;
            float budgetMs = 1000f / targetFps;

            sb.Clear();
            sb.Append("<b>DEBUG</b>\n");

            sb.Append("FPS : <color=").Append(ColorFor(fps / targetFps)).Append('>')
              .Append(Mathf.RoundToInt(fps)).Append("</color> / ").Append(Mathf.RoundToInt(targetFps)).Append('\n');

            sb.Append("Frame : ").Append(avgMs.ToString("0.0")).Append(" ms moy. | <color=")
              .Append(ColorFor(budgetMs / Mathf.Max(worstMs, 0.01f))).Append('>')
              .Append(worstMs.ToString("0.0")).Append(" ms max</color>\n");

            sb.Append("Draw calls : ");
            if (drawCallsRecorder.Valid) sb.Append(drawCallsRecorder.LastValue); else sb.Append("n/a");
            sb.Append(" | Tris : ");
            if (trianglesRecorder.Valid) sb.Append((trianglesRecorder.LastValue / 1000f).ToString("0.0")).Append('k'); else sb.Append("n/a");
            sb.Append('\n');

            sb.Append("Mémoire C# : ").Append((System.GC.GetTotalMemory(false) / (1024f * 1024f)).ToString("0.0"))
              .Append(" Mo | GC : ").Append(System.GC.CollectionCount(0)).Append('\n');

            ArrowPool pool = ArrowPool.Instance;
            if (pool != null)
            {
                sb.Append("Flèches : ").Append(pool.ActiveCount).Append(" en jeu | ")
                  .Append(pool.AvailableCount).Append(" dispo | ")
                  .Append(pool.TotalCreated).Append(" créées | ")
                  .Append(pool.RecycledCount).Append(" recyclées");
            }
            else
            {
                sb.Append("Flèches : <color=").Append(Yellow).Append(">pas d'ArrowPool dans la scène</color>");
            }

            label.SetText(sb);
        }

        float TargetFps()
        {
            displays.Clear();
            SubsystemManager.GetSubsystems(displays);
            foreach (XRDisplaySubsystem display in displays)
            {
                if (display.running && display.TryGetDisplayRefreshRate(out float rate) && rate > 1f)
                    return rate;
            }
            return fallbackTargetFps;
        }

        static string ColorFor(float ratio)
        {
            if (ratio >= 0.95f) return Green;
            if (ratio >= 0.8f) return Yellow;
            return Red;
        }

        void BuildPanel()
        {
            panel = new GameObject("Panel", typeof(RectTransform), typeof(Canvas));
            panel.transform.SetParent(transform, false);

            Canvas canvas = panel.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.sortingOrder = 100;

            RectTransform panelRect = (RectTransform)panel.transform;
            panelRect.sizeDelta = new Vector2(460f, 230f);
            panelRect.localScale = Vector3.one * 0.001f; // 460 x 230 px => 46 x 23 cm
            panelRect.localPosition = Vector3.zero;
            panelRect.localRotation = Quaternion.identity;

            GameObject background = new GameObject("Background", typeof(RectTransform), typeof(Image));
            background.transform.SetParent(panel.transform, false);
            Stretch((RectTransform)background.transform);
            Image image = background.GetComponent<Image>();
            image.color = new Color(0f, 0f, 0f, 0.75f);
            image.raycastTarget = false;

            GameObject textObject = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            textObject.transform.SetParent(panel.transform, false);
            RectTransform textRect = (RectTransform)textObject.transform;
            Stretch(textRect);
            textRect.offsetMin = new Vector2(16f, 12f);
            textRect.offsetMax = new Vector2(-16f, -12f);

            label = textObject.GetComponent<TextMeshProUGUI>();
            label.fontSize = 22f;
            label.color = Color.white;
            label.richText = true;
            label.raycastTarget = false;
            label.alignment = TextAlignmentOptions.TopLeft;

            if (label.font == null)
                Debug.LogWarning("[DebugOverlay] Aucune police TextMeshPro par défaut : importe les « TMP Essential Resources ».", this);
        }

        static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
