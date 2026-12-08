using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Panneau « Comment jouer », posé sur deux pieds comme un tableau d'affichage, à gauche du poste de départ :
/// le but, comment tirer, les règles et les boutons.
/// - Visible tant que la partie n'a pas commencé (état Accueil du GameManager) : il sort du sol en grandissant.
/// - Au premier tir, il rentre dans le sol ; il revient après « Recommencer » ou « Rejouer » (chaque visiteur le voit).
/// - Animé pendant qu'il est visible : les 4 étapes du tir s'allument l'une après l'autre, la consigne du bas « respire ».
/// L'objet est placé au sol ; le panneau se tourne vers le joueur au lancement. Pas de collider : il ne gêne ni les mains ni les flèches.
/// </summary>
public class HowToPlayPanel : MonoBehaviour
{
    [Tooltip("Largeur du tableau (m).")]
    [SerializeField] float widthMeters = 1.5f;
    [Tooltip("Hauteur du centre du tableau au-dessus du sol (m).")]
    [SerializeField] float boardHeight = 1.45f;
    [Tooltip("Matériau des pieds et du cadre (ex. Mur_Mat, aspect bois).")]
    [SerializeField] Material woodMaterial;
    [Tooltip("Tourner le panneau vers le joueur au lancement.")]
    [SerializeField] bool facePlayer = true;
    [Tooltip("Durée de l'animation d'apparition / disparition (s).")]
    [SerializeField] float popTime = 0.5f;
    [Tooltip("Temps passé sur chaque étape du tir (s).")]
    [SerializeField] float stepTime = 1.6f;

    static readonly Color Navy = new Color(0.035f, 0.06f, 0.15f, 1f);
    static readonly Color Gold = new Color(0.95f, 0.72f, 0.02f);

    static readonly string[] Steps =
    {
        "Prends l'arc avec le grip (bouton sur le côté de la manette).",
        "Avec l'autre main, grip près du carquois : une flèche apparaît.",
        "Amène la flèche sur la corde : elle s'accroche toute seule.",
        "Recule la main pour tendre, vise, puis relâche le grip."
    };

    Transform sign;               // tout le panneau (pieds compris), pivot au sol
    TextMeshProUGUI body, footer;
    bool visible;
    float anim = 1f;              // 0 = rentré dans le sol, 1 = sorti
    int step = -1;
    float stepTimer;

    void Start()
    {
        if (facePlayer && Camera.main != null)
        {
            Vector3 away = transform.position - Camera.main.transform.position;
            away.y = 0f;
            if (away.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.LookRotation(away.normalized, Vector3.up);
        }
        Build();
        visible = GameManager.Instance == null || GameManager.Instance.State == GameState.Accueil;
        anim = 0f; // il sort du sol au lancement
        sign.localScale = new Vector3(1f, 0.001f, 1f);
        sign.gameObject.SetActive(visible);
    }

    void OnEnable() => GameManager.StateChanged += OnState;
    void OnDisable() => GameManager.StateChanged -= OnState;

    void OnState(GameState state)
    {
        visible = state == GameState.Accueil;
        if (visible && sign != null)
            sign.gameObject.SetActive(true);
    }

    void Update()
    {
        if (sign == null)
            return;

        // Sortir du sol / y rentrer.
        float target = visible ? 1f : 0f;
        anim = Mathf.MoveTowards(anim, target, Time.deltaTime / Mathf.Max(popTime, 0.01f));
        float k = visible ? EaseOutBack(anim) : anim * anim;
        sign.localScale = new Vector3(1f, Mathf.Max(0.001f, k), 1f);
        if (!visible && anim <= 0f && sign.gameObject.activeSelf)
            sign.gameObject.SetActive(false);
        if (!sign.gameObject.activeSelf)
            return;

        // Les étapes du tir s'allument l'une après l'autre.
        stepTimer -= Time.deltaTime;
        if (stepTimer <= 0f)
        {
            stepTimer = stepTime;
            step = (step + 1) % Steps.Length;
            body.text = BodyText(step);
        }

        // La consigne du bas « respire ».
        float pulse = 1f + 0.04f * Mathf.Sin(Time.time * 4f);
        footer.rectTransform.localScale = Vector3.one * pulse;
    }

    static float EaseOutBack(float t)
    {
        const float c1 = 1.70158f, c3 = c1 + 1f;
        float x = t - 1f;
        return 1f + c3 * x * x * x + c1 * x * x;
    }

    static string BodyText(int current)
    {
        var sb = new System.Text.StringBuilder();
        sb.Append("<color=#F2B705><b>LE BUT</b></color>\n");
        sb.Append("6 flèches par manche, 60 points au maximum.\n");
        sb.Append("2 flèches à chaque poste : 10 m, puis 20 m, puis 30 m.\n\n");
        sb.Append("<color=#F2B705><b>TIRER</b></color>\n");
        for (int i = 0; i < Steps.Length; i++)
        {
            if (i == current)
                sb.Append("<color=#F2B705><b>> ").Append(i + 1).Append(". ").Append(Steps[i]).Append("</b></color>\n");
            else
                sb.Append("<color=#B8C4D6>   ").Append(i + 1).Append(". ").Append(Steps[i]).Append("</color>\n");
        }
        sb.Append("\n<color=#F2B705><b>LES RÈGLES</b></color>\n");
        sb.Append("Reste derrière la ligne blanche de ton poste.\n");
        sb.Append("Centre de la cible = 10 points, bord = 1, à côté = M (manquée).\n");
        sb.Append("Plus tu tends la corde, plus la flèche va loin : à 30 m, vise un peu plus haut.\n\n");
        sb.Append("<color=#F2B705><b>LES BOUTONS</b></color>\n");
        sb.Append("Joystick gauche : marcher.   Joystick droit : tourner, vers l'avant pour se téléporter.\n");
        sb.Append("B ou Y : aide à la visée.   Maintenir A ou X : recommencer la partie.");
        return sb.ToString();
    }

    void Build()
    {
        Vector2 size = new Vector2(1600f, 1180f);
        float scale = widthMeters / size.x;
        float boardH = size.y * scale;

        sign = new GameObject("Panneau").transform;
        sign.SetParent(transform, false);

        // Deux pieds en bois du sol jusqu'en haut du tableau, et un cadre derrière le tableau.
        float legHeight = boardHeight + boardH / 2f + 0.04f;
        for (int side = -1; side <= 1; side += 2)
            Wood("Pied", new Vector3(side * (widthMeters / 2f - 0.06f), legHeight / 2f, 0.05f), new Vector3(0.06f, legHeight, 0.06f));
        Wood("Cadre", new Vector3(0f, boardHeight, 0.02f), new Vector3(widthMeters + 0.08f, boardH + 0.08f, 0.04f));

        var canvasGo = new GameObject("Comment_Jouer", typeof(RectTransform), typeof(Canvas));
        canvasGo.transform.SetParent(sign, false);
        canvasGo.GetComponent<Canvas>().renderMode = RenderMode.WorldSpace;
        var rt = canvasGo.GetComponent<RectTransform>();
        rt.sizeDelta = size;
        rt.localScale = Vector3.one * scale;
        rt.localPosition = new Vector3(0f, boardHeight, -0.005f);

        Box(rt, Vector2.zero, size, Navy);
        Box(rt, new Vector2(0f, size.y / 2f - 75f), new Vector2(size.x, 150f), new Color(0.02f, 0.30f, 0.72f));
        var title = Text(rt, new Vector2(0f, size.y / 2f - 75f), new Vector2(size.x - 80f, 150f), 88f, TextAlignmentOptions.Center);
        title.text = "<b>COMMENT JOUER</b>";
        body = Text(rt, new Vector2(0f, -15f), new Vector2(size.x - 120f, size.y - 330f), 40f, TextAlignmentOptions.TopLeft);
        body.lineSpacing = 6f;
        body.enableAutoSizing = true;
        body.fontSizeMax = 40f;
        body.fontSizeMin = 24f;
        body.text = BodyText(0);
        Box(rt, new Vector2(0f, -size.y / 2f + 60f), new Vector2(size.x, 120f), Gold);
        footer = Text(rt, new Vector2(0f, -size.y / 2f + 60f), new Vector2(size.x - 80f, 120f), 52f, TextAlignmentOptions.Center);
        footer.text = "<b>Tire ta première flèche pour commencer !</b>";
        footer.color = Navy;
    }

    void Wood(string name, Vector3 localPosition, Vector3 scale)
    {
        var part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        Destroy(part.GetComponent<Collider>());
        part.transform.SetParent(sign, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = scale;
        var r = part.GetComponent<Renderer>();
        if (woodMaterial != null)
            r.sharedMaterial = woodMaterial;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    static void Box(RectTransform parent, Vector2 position, Vector2 size, Color color)
    {
        var go = new GameObject("Fond", typeof(RectTransform), typeof(Image));
        var rt = go.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.sizeDelta = size;
        rt.anchoredPosition = position;
        var image = go.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
    }

    static TextMeshProUGUI Text(RectTransform parent, Vector2 position, Vector2 size, float fontSize, TextAlignmentOptions align)
    {
        var go = new GameObject("Texte", typeof(RectTransform));
        var rt = go.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.sizeDelta = size;
        rt.anchoredPosition = position;
        var t = go.AddComponent<TextMeshProUGUI>();
        t.fontSize = fontSize;
        t.color = Color.white;
        t.alignment = align;
        t.raycastTarget = false;
        t.textWrappingMode = TextWrappingModes.Normal;
        return t;
    }

    void OnDrawGizmosSelected()
    {
        // Aperçu dans l'éditeur (le panneau n'est construit qu'en Play).
        float h = widthMeters * 1180f / 1600f;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = new Color(0.95f, 0.72f, 0.02f, 0.8f);
        Gizmos.DrawWireCube(new Vector3(0f, boardHeight, 0f), new Vector3(widthMeters, h, 0.04f));
        Gizmos.DrawLine(new Vector3(-widthMeters / 2f, 0f, 0f), new Vector3(-widthMeters / 2f, boardHeight - h / 2f, 0f));
        Gizmos.DrawLine(new Vector3(widthMeters / 2f, 0f, 0f), new Vector3(widthMeters / 2f, boardHeight - h / 2f, 0f));
    }
}
