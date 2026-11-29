using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Écran géant de stade (inspiré des graphiques télé de World Archery) :
/// les 6 flèches de la volée avec la couleur de leur zone, le total, le record, une ligne de messages,
/// et (format Large) un blason où apparaissent les impacts, comme le système Falco-eye des compétitions.
/// L'écran se construit tout seul au lancement : mettre le script sur un objet vide placé là où on veut l'écran
/// (le bas de l'écran est à la position de l'objet). Il ne fait que lire RoundLog : il ne compte rien lui-même.
/// Interface en Unlit (canvas) : bien lisible quelle que soit la lumière, et peu coûteuse pour le Quest.
/// </summary>
public class StadiumScreen : MonoBehaviour
{
    public enum Layout { Large, Compact }

    [Tooltip("Large : grand écran avec blason (au-dessus du mur). Compact : petit écran sans blason (tribunes).")]
    [SerializeField] Layout layout = Layout.Large;

    [Tooltip("Largeur de l'écran en mètres (la hauteur suit).")]
    [SerializeField] float widthMeters = 16f;

    [Tooltip("Texture du blason (Blason.png). Format Large seulement.")]
    [SerializeField] Texture blasonTexture;

    [Tooltip("Matériau du cadre et des pieds (n'importe quel matériau URP ; la couleur est remplacée).")]
    [SerializeField] Material frameMaterial;

    [Tooltip("Pieds jusqu'au sol sous l'écran.")]
    [SerializeField] bool legsToGround = true;

    [Tooltip("Coché : l'écran se tourne au lancement vers « Face Point » (utile sur les tribunes).")]
    [SerializeField] bool facePoint = false;
    [SerializeField] Vector3 facePointPosition = new Vector3(0f, 1.6f, 0f);

    [Tooltip("Titre affiché en haut.")]
    [SerializeField] string title = "TIR À L'ARC  ·  INFO 4900";

    [Header("Sons (optionnels)")]
    [SerializeField] AudioClip tenClip;
    [SerializeField] AudioClip endClip;

    // Couleurs
    static readonly Color Navy = new Color(0.035f, 0.06f, 0.15f);
    static readonly Color Band = new Color(0.02f, 0.30f, 0.72f);
    static readonly Color Gold = new Color(1f, 0.82f, 0.10f);
    static readonly Color Frame = new Color(0.10f, 0.11f, 0.14f);

    RectTransform canvasRect;
    TextMeshProUGUI statusText, totalText, bestText, tickerText, overlayText, distanceText;
    Image frameGlow;
    readonly Image[] cells = new Image[6];
    readonly TextMeshProUGUI[] cellTexts = new TextMeshProUGUI[6];
    readonly Image[] dotsOuter = new Image[6];
    readonly Image[] dotsInner = new Image[6];
    RectTransform blasonRect;
    AudioSource audioSource;

    float totalPulse = -1f, overlayTimer = -1f, flashTimer = -1f, cellPopTimer = -1f;
    int cellPopIndex = -1;
    static Sprite circle;

    void Start()
    {
        if (facePoint)
        {
            Vector3 away = transform.position - facePointPosition;
            away.y = 0f;
            if (away.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.LookRotation(away.normalized, Vector3.up);
        }
        Build();
        if (tenClip != null || endClip != null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.spatialBlend = 1f;
            audioSource.minDistance = 25f;
            audioSource.maxDistance = 120f;
            audioSource.playOnAwake = false;
        }
        Refresh(RoundLog.Change.Reset);
    }

    void OnEnable() => RoundLog.Changed += OnChanged;
    void OnDisable() => RoundLog.Changed -= OnChanged;

    // ---------- Construction ----------

    void Build()
    {
        bool large = layout == Layout.Large;
        Vector2 size = large ? new Vector2(1600f, 800f) : new Vector2(900f, 520f);
        float scale = widthMeters / size.x;   // mètres par unité de canvas
        float heightMeters = size.y * scale;

        // Cadre 3D (un peu plus grand que l'image) et pieds.
        var frame = GameObject.CreatePrimitive(PrimitiveType.Cube);
        frame.name = "Cadre";
        frame.transform.SetParent(transform, false);
        frame.transform.localPosition = new Vector3(0f, heightMeters / 2f, 0.15f);
        frame.transform.localScale = new Vector3(widthMeters + 0.5f, heightMeters + 0.5f, 0.3f);
        Paint(frame, Frame);
        if (legsToGround && transform.position.y > 0.1f)
        {
            float h = transform.position.y;
            for (int side = -1; side <= 1; side += 2)
            {
                var leg = GameObject.CreatePrimitive(PrimitiveType.Cube);
                leg.name = "Pied";
                leg.transform.SetParent(transform, false);
                leg.transform.localPosition = new Vector3(side * widthMeters * 0.35f, -h / 2f, 0.3f);
                leg.transform.localScale = new Vector3(0.4f, h, 0.4f);
                Paint(leg, Frame);
                Destroy(leg.GetComponent<Collider>());
            }
        }

        // Canvas juste devant le cadre (côté -Z, celui que regardent les joueurs).
        var canvasGo = new GameObject("Ecran", typeof(RectTransform), typeof(Canvas));
        canvasGo.transform.SetParent(transform, false);
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvasRect = canvasGo.GetComponent<RectTransform>();
        canvasRect.sizeDelta = size;
        canvasRect.localScale = Vector3.one * scale;
        canvasRect.localPosition = new Vector3(0f, heightMeters / 2f, -0.02f);
        canvasRect.localRotation = Quaternion.identity;

        frameGlow = Box(canvasRect, "Lueur", Vector2.zero, size + new Vector2(24f, 24f), Gold);
        Box(canvasRect, "Fond", Vector2.zero, size, Navy);

        float top = size.y / 2f;
        float headerH = large ? 120f : 100f;
        float tickerH = large ? 110f : 84f;

        // Bandeau du haut : titre à gauche, état à droite.
        Box(canvasRect, "Bandeau", new Vector2(0f, top - headerH / 2f), new Vector2(size.x, headerH), Band);
        var titleText = Label(canvasRect, "Titre", new Vector2(-size.x / 4f + 20f, top - headerH / 2f),
                              new Vector2(size.x / 2f, headerH), large ? 62f : 46f, Color.white, TextAlignmentOptions.Left);
        titleText.text = large ? title : "SCORE";
        statusText = Label(canvasRect, "Etat", new Vector2(size.x / 4f - 20f, top - headerH / 2f),
                           new Vector2(size.x / 2f - 40f, headerH), large ? 60f : 46f, Gold, TextAlignmentOptions.Right);
        AutoSize(statusText);

        // Ligne de messages en bas.
        Box(canvasRect, "Bandeau_Bas", new Vector2(0f, -top + tickerH / 2f), new Vector2(size.x, tickerH), Gold);
        tickerText = Label(canvasRect, "Message", new Vector2(0f, -top + tickerH / 2f),
                           new Vector2(size.x - 60f, tickerH), large ? 64f : 46f, Navy, TextAlignmentOptions.Center);
        AutoSize(tickerText);

        // Zone centrale.
        float midTop = top - headerH, midBottom = -top + tickerH;
        float midY = (midTop + midBottom) / 2f;
        float rightCenterX = large ? 300f : 0f;
        float rightWidth = large ? 960f : size.x - 60f;

        if (large)
        {
            // Blason à gauche, avec les impacts.
            float blasonSize = midTop - midBottom - 40f;
            var blasonGo = new GameObject("Blason", typeof(RectTransform), typeof(RawImage));
            blasonRect = blasonGo.GetComponent<RectTransform>();
            blasonRect.SetParent(canvasRect, false);
            blasonRect.sizeDelta = new Vector2(blasonSize, blasonSize);
            blasonRect.anchoredPosition = new Vector2(-size.x / 2f + 40f + blasonSize / 2f, midY);
            var raw = blasonGo.GetComponent<RawImage>();
            raw.texture = blasonTexture;
            raw.raycastTarget = false;
            if (blasonTexture == null)
                raw.color = new Color(1f, 1f, 1f, 0.1f);
            for (int i = 0; i < 6; i++)
            {
                dotsOuter[i] = Dot(blasonRect, 40f, Color.white);
                dotsInner[i] = Dot(blasonRect, 28f, new Color(0.05f, 0.05f, 0.05f));
            }
        }

        // Total et record.
        float totalY = large ? midTop - 175f : midTop - 105f;
        var totalLabel = Label(canvasRect, "Total_Titre", new Vector2(rightCenterX - rightWidth / 2f + (large ? 140f : 110f), totalY + (large ? 70f : 55f)),
                               new Vector2(300f, 60f), large ? 48f : 36f, new Color(0.7f, 0.78f, 0.95f), TextAlignmentOptions.Center);
        totalLabel.text = "TOTAL";
        totalText = Label(canvasRect, "Total", new Vector2(rightCenterX - rightWidth / 2f + (large ? 140f : 110f), totalY - (large ? 30f : 20f)),
                          new Vector2(large ? 320f : 240f, large ? 220f : 130f), large ? 200f : 120f, Color.white, TextAlignmentOptions.Center);
        bestText = Label(canvasRect, "Record", new Vector2(rightCenterX + rightWidth / 4f, totalY),
                         new Vector2(rightWidth / 2f, 120f), large ? 60f : 44f, Gold, TextAlignmentOptions.Right);
        if (large)
            distanceText = Label(canvasRect, "Distance", new Vector2(rightCenterX + rightWidth / 4f, totalY - 80f),
                                 new Vector2(rightWidth / 2f, 70f), 46f, new Color(0.7f, 0.78f, 0.95f), TextAlignmentOptions.Right);

        // Les 6 cases de la volée.
        float cell = large ? 136f : 118f, gap = large ? 16f : 14f;
        float rowY = midBottom + (large ? 105f : 72f);
        float startX = rightCenterX - (6 * cell + 5 * gap) / 2f + cell / 2f;
        for (int i = 0; i < 6; i++)
        {
            var pos = new Vector2(startX + i * (cell + gap), rowY);
            cells[i] = Box(canvasRect, "Case_" + (i + 1), pos, new Vector2(cell, cell), Color.white);
            cellTexts[i] = Label(cells[i].rectTransform, "Valeur", Vector2.zero, new Vector2(cell, cell), large ? 84f : 70f, Color.white, TextAlignmentOptions.Center);
        }

        overlayText = Label(canvasRect, "Annonce", new Vector2(0f, midY), new Vector2(size.x, midTop - midBottom), large ? 230f : 150f, Gold, TextAlignmentOptions.Center);
        overlayText.outlineWidth = 0.25f;
        overlayText.outlineColor = new Color32(0, 0, 0, 255);
        overlayText.gameObject.SetActive(false);
    }

    Image Box(RectTransform parent, string name, Vector2 position, Vector2 size, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        var rt = go.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.sizeDelta = size;
        rt.anchoredPosition = position;
        var image = go.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    TextMeshProUGUI Label(RectTransform parent, string name, Vector2 position, Vector2 size, float fontSize, Color color, TextAlignmentOptions align)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var rt = go.GetComponent<RectTransform>();
        rt.SetParent(parent, false);
        rt.sizeDelta = size;
        rt.anchoredPosition = position;
        var text = go.AddComponent<TextMeshProUGUI>();
        text.fontSize = fontSize;
        text.fontStyle = FontStyles.Bold;
        text.color = color;
        text.alignment = align;
        text.raycastTarget = false;
        text.textWrappingMode = TextWrappingModes.NoWrap;
        text.overflowMode = TextOverflowModes.Overflow;
        return text;
    }

    static void AutoSize(TextMeshProUGUI text)
    {
        // Message trop long : la police rétrécit au lieu de déborder de l'écran.
        text.enableAutoSizing = true;
        text.fontSizeMax = text.fontSize;
        text.fontSizeMin = text.fontSize * 0.5f;
    }

    Image Dot(RectTransform parent, float diameter, Color color)
    {
        if (circle == null)
            circle = MakeCircle();
        var image = Box(parent, "Impact", Vector2.zero, new Vector2(diameter, diameter), color);
        image.sprite = circle;
        image.gameObject.SetActive(false);
        return image;
    }

    static Sprite MakeCircle()
    {
        const int n = 64;
        var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
        var pixels = new Color32[n * n];
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float d = Vector2.Distance(new Vector2(x + 0.5f, y + 0.5f), new Vector2(n / 2f, n / 2f));
                byte a = (byte)(Mathf.Clamp01(n / 2f - d) * 255f); // bord adouci
                pixels[y * n + x] = new Color32(255, 255, 255, a);
            }
        tex.SetPixels32(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f));
    }

    void Paint(GameObject go, Color color)
    {
        var r = go.GetComponent<Renderer>();
        if (frameMaterial != null)
            r.sharedMaterial = frameMaterial;
        r.material.color = color;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    // ---------- Mise à jour ----------

    void OnChanged(RoundLog.Change change)
    {
        if (canvasRect != null)
            Refresh(change);
    }

    void Refresh(RoundLog.Change change)
    {
        var shots = RoundLog.Shots;
        int perRound = Mathf.Min(6, RoundLog.ArrowsPerRound);

        totalText.text = RoundLog.Total.ToString();
        bestText.text = RoundLog.Best > 0 ? "RECORD  " + RoundLog.Best : "RECORD  -";

        for (int i = 0; i < 6; i++)
        {
            bool used = i < perRound;
            cells[i].gameObject.SetActive(used);
            if (!used)
                continue;
            if (i < shots.Count)
                StyleCell(i, shots[i]);
            else
            {
                cells[i].color = new Color(1f, 1f, 1f, 0.08f);
                cellTexts[i].text = "";
            }
        }

        if (blasonRect != null)
        {
            float radius = blasonRect.sizeDelta.x / 2f;
            int last = -1;
            for (int i = 0; i < 6; i++)
            {
                bool show = i < shots.Count && shots[i].Points > 0;
                dotsOuter[i].gameObject.SetActive(show);
                dotsInner[i].gameObject.SetActive(show);
                if (!show)
                    continue;
                Vector2 p = Vector2.ClampMagnitude(shots[i].FacePosition, 1.05f) * radius;
                dotsOuter[i].rectTransform.anchoredPosition = p;
                dotsInner[i].rectTransform.anchoredPosition = p;
                dotsInner[i].color = new Color(0.05f, 0.05f, 0.05f);
                last = i;
            }
            if (last >= 0 && change == RoundLog.Change.Hit)
            {
                dotsInner[last].color = new Color(0.1f, 1f, 0.35f); // la dernière flèche en vert
                dotsOuter[last].transform.SetAsLastSibling();
                dotsInner[last].transform.SetAsLastSibling();
            }
            var lastShot = RoundLog.LastShot;
            distanceText.text = shots.Count > 0 && lastShot.Distance > 0 ? "Cible à " + lastShot.Distance + " m" : "";
        }

        int count = shots.Count;
        switch (change)
        {
            case RoundLog.Change.Reset:
                statusText.text = "PRÊT";
                tickerText.text = $"Prends une flèche et tire : {perRound} flèches, {perRound * 10} points max";
                break;
            case RoundLog.Change.Fired:
                statusText.text = $"FLÈCHE {count} / {perRound}";
                tickerText.text = "Flèche en vol...";
                Pop(count - 1);
                break;
            case RoundLog.Change.Miss:
                if (RoundLog.State == GameState.Partie)
                    tickerText.text = "Manquée !";
                break;
            case RoundLog.Change.Hit:
                int hitIndex = LastHitIndex();
                var s = hitIndex >= 0 ? shots[hitIndex] : RoundLog.LastShot;
                Pop(hitIndex);
                totalPulse = 0f;
                string where = s.Distance > 0 ? $" à {s.Distance} m" : "";
                tickerText.text = s.Points == 10 ? "DIX ! En plein centre" + where
                                : s.Points >= 9 ? "Superbe : " + s.Points + where
                                : s.Points + (s.Points > 1 ? " points" : " point") + where;
                if (s.Points == 10)
                {
                    Announce("10 !");
                    flashTimer = 0f;
                    Play(tenClip);
                }
                break;
            case RoundLog.Change.RoundEnded:
                statusText.text = "TERMINÉ";
                int max = perRound * 10;
                tickerText.text = $"Manche terminée : {RoundLog.Total} / {max}  ·  Rejouer au pupitre";
                if (RoundLog.NewRecord)
                {
                    Announce("NOUVEAU RECORD !");
                    flashTimer = 0f;
                }
                else if (RoundLog.Total >= max * 2 / 3)
                    Announce("BRAVO !");
                Play(endClip);
                break;
        }
    }

    int LastHitIndex()
    {
        var shots = RoundLog.Shots;
        for (int i = shots.Count - 1; i >= 0; i--)
            if (shots[i].Points > 0)
                return i;
        return -1;
    }

    void StyleCell(int i, RoundLog.Shot shot)
    {
        Color bg, fg = Color.white;
        string text;
        if (shot.Pending)      { bg = new Color(1f, 1f, 1f, 0.25f); text = "•"; }
        else if (shot.Points == 0) { bg = new Color(0.32f, 0.33f, 0.36f); text = "M"; }
        else
        {
            text = shot.Points.ToString();
            if (shot.Points >= 9)      { bg = Gold; fg = Navy; }
            else if (shot.Points >= 7) { bg = new Color(0.88f, 0.13f, 0.15f); }
            else if (shot.Points >= 5) { bg = new Color(0.10f, 0.55f, 0.95f); }
            else if (shot.Points >= 3) { bg = new Color(0.08f, 0.08f, 0.09f); }
            else                       { bg = Color.white; fg = Navy; }
        }
        cells[i].color = bg;
        cellTexts[i].color = fg;
        cellTexts[i].text = text;
    }

    void Pop(int index)
    {
        cellPopIndex = index;
        cellPopTimer = 0f;
    }

    void Announce(string message)
    {
        overlayText.text = message;
        overlayText.gameObject.SetActive(true);
        overlayTimer = 0f;
    }

    void Play(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip);
    }

    void Update()
    {
        if (canvasRect == null)
            return;
        float dt = Time.deltaTime;

        if (totalPulse >= 0f)
        {
            totalPulse += dt / 0.4f;
            float k = totalPulse < 1f ? 1f + 0.25f * Mathf.Sin(totalPulse * Mathf.PI) : 1f;
            totalText.rectTransform.localScale = Vector3.one * k;
            if (totalPulse >= 1f) totalPulse = -1f;
        }

        if (cellPopTimer >= 0f && cellPopIndex >= 0 && cellPopIndex < 6)
        {
            cellPopTimer += dt / 0.35f;
            float k = cellPopTimer < 1f ? 1f + 0.3f * Mathf.Sin(cellPopTimer * Mathf.PI) : 1f;
            cells[cellPopIndex].rectTransform.localScale = Vector3.one * k;
            if (cellPopTimer >= 1f) cellPopTimer = -1f;
        }

        // Case « en vol » qui clignote doucement.
        var shots = RoundLog.Shots;
        if (shots.Count > 0 && shots[shots.Count - 1].Pending && shots.Count <= 6)
        {
            float a = 0.15f + 0.2f * (0.5f + 0.5f * Mathf.Sin(Time.time * 8f));
            cells[shots.Count - 1].color = new Color(1f, 1f, 1f, a);
        }

        if (overlayTimer >= 0f)
        {
            overlayTimer += dt;
            const float duration = 2.2f;
            float t = overlayTimer / duration;
            float scale = t < 0.15f ? Mathf.Lerp(0.3f, 1.1f, t / 0.15f) : t < 0.25f ? Mathf.Lerp(1.1f, 1f, (t - 0.15f) / 0.1f) : 1f;
            overlayText.rectTransform.localScale = Vector3.one * scale;
            overlayText.alpha = t > 0.8f ? 1f - (t - 0.8f) / 0.2f : 1f;
            if (t >= 1f)
            {
                overlayText.gameObject.SetActive(false);
                overlayTimer = -1f;
            }
        }

        // Cadre qui clignote (10 ou record).
        if (flashTimer >= 0f)
        {
            flashTimer += dt;
            bool on = Mathf.FloorToInt(flashTimer * 6f) % 2 == 0;
            frameGlow.color = on ? Color.white : Gold;
            if (flashTimer > 1.5f)
            {
                frameGlow.color = Gold;
                flashTimer = -1f;
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        // Aperçu de la taille dans l'éditeur (l'écran n'est construit qu'en Play).
        float h = widthMeters * (layout == Layout.Large ? 0.5f : 520f / 900f);
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = new Color(1f, 0.8f, 0.1f, 0.8f);
        Gizmos.DrawWireCube(new Vector3(0f, h / 2f, 0f), new Vector3(widthMeters, h, 0.3f));
    }
}
