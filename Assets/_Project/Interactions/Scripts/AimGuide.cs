using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Aide à la visée (option d'accessibilité, désactivée au lancement) : pendant que la corde est tendue
/// avec une flèche encochée, une ligne montre la trajectoire que prendra la flèche et un disque marque
/// le point où elle arrivera (vert sur une cible, orange ailleurs).
/// La trajectoire est calculée comme le moteur physique la calculera au tir : même vitesse
/// (vitesse max × tension), même gravité, même résistance de l'air, même pas de temps.
/// On l'active ou la désactive avec le bouton B ou Y de la manette (V au clavier dans l'éditeur) ;
/// un court message confirme le choix devant le joueur.
/// </summary>
public class AimGuide : MonoBehaviour
{
    [Tooltip("Arc à suivre. Vide = le premier trouvé.")]
    [SerializeField] ArrowLauncher bow;
    [Tooltip("Matériau de la ligne et du marqueur (URP Particles Unlit, ex. Trail_Mat).")]
    [SerializeField] Material lineMaterial;
    [Tooltip("Coché : toute la trajectoire avec le point d'arrivée. Décoché : seulement les premiers mètres (aide plus discrète).")]
    [SerializeField] bool fullTrajectory = true;
    [SerializeField] float shortLength = 6f;
    [Tooltip("Activée dès le lancement (décoché par défaut : c'est une option).")]
    [SerializeField] bool startEnabled = false;

    [SerializeField] Color lineColor = new Color(1f, 1f, 1f, 0.8f);
    [SerializeField] Color onTargetColor = new Color(0.2f, 1f, 0.4f, 1f);
    [SerializeField] Color offTargetColor = new Color(1f, 0.55f, 0.2f, 1f);
    [Tooltip("Nom de l'objet qui porte la face de la cible (le disque du prefab Target).")]
    [SerializeField] string targetFaceName = "Target_Disc";

    const int MaxPoints = 200;
    const float MaxTime = 3f;

    /// <summary>Option activée ou non.</summary>
    public bool On { get; private set; }

    LineRenderer line;
    Transform marker;
    Renderer markerRenderer;
    readonly Vector3[] points = new Vector3[MaxPoints];
    float airDrag = 0.1f;
    InputAction toggleAction;
    TextMeshPro message;
    float messageTimer = -1f;

    void Awake()
    {
        On = startEnabled;
        if (bow == null)
            bow = FindAnyObjectByType<ArrowLauncher>();
        if (bow != null && bow.ArrowPrefab != null)
            airDrag = bow.ArrowPrefab.AirDrag;

        line = gameObject.AddComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.positionCount = 0;
        line.widthCurve = new AnimationCurve(new Keyframe(0f, 0.006f), new Keyframe(1f, 0.04f)); // plus épaisse au loin
        line.numCapVertices = 2;
        line.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        line.receiveShadows = false;
        if (lineMaterial != null)
            line.sharedMaterial = lineMaterial;
        var gradient = new Gradient();
        gradient.SetKeys(new[] { new GradientColorKey(lineColor, 0f), new GradientColorKey(lineColor, 1f) },
                         new[] { new GradientAlphaKey(0.15f, 0f), new GradientAlphaKey(lineColor.a, 0.15f), new GradientAlphaKey(lineColor.a * 0.6f, 1f) });
        line.colorGradient = gradient;

        // Marqueur : petit disque posé sur la surface visée.
        var disc = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        disc.name = "Marqueur_Visee";
        Destroy(disc.GetComponent<Collider>());
        marker = disc.transform;
        marker.SetParent(transform, false);
        markerRenderer = disc.GetComponent<Renderer>();
        markerRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        if (lineMaterial != null)
            markerRenderer.sharedMaterial = lineMaterial;
        disc.SetActive(false);

        // Message de confirmation, affiché 2 s devant le joueur.
        var go = new GameObject("Message_Visee");
        go.transform.SetParent(transform, false);
        message = go.AddComponent<TextMeshPro>();
        message.alignment = TextAlignmentOptions.Center;
        message.fontSize = 10f;
        message.fontStyle = FontStyles.Bold;
        message.outlineWidth = 0.2f;
        message.outlineColor = new Color32(0, 0, 0, 200);
        message.rectTransform.sizeDelta = new Vector2(30f, 3f);
        go.transform.localScale = Vector3.one * 0.06f; // ~6 cm de haut à 1,5 m
        go.SetActive(false);

        // Bouton B (manette droite) ou Y (manette gauche), V au clavier pour l'éditeur.
        toggleAction = new InputAction("Aide a la visee", InputActionType.Button);
        toggleAction.AddBinding("<XRController>{RightHand}/secondaryButton");
        toggleAction.AddBinding("<XRController>{LeftHand}/secondaryButton");
        toggleAction.AddBinding("<Keyboard>/v");
        toggleAction.performed += _ => Toggle();
    }

    void OnEnable() => toggleAction?.Enable();
    void OnDisable() => toggleAction?.Disable();
    void OnDestroy() => toggleAction?.Dispose();

    public void Toggle()
    {
        On = !On;
        ShowMessage(On ? "Aide à la visée : OUI" : "Aide à la visée : NON");
    }

    void ShowMessage(string text)
    {
        var cam = Camera.main;
        if (cam == null)
            return;
        Vector3 forward = cam.transform.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.01f)
            forward = Vector3.forward;
        forward.Normalize();
        message.text = text;
        message.color = On ? onTargetColor : Color.white;
        message.transform.position = cam.transform.position + forward * 1.5f + Vector3.down * 0.2f;
        message.transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
        message.gameObject.SetActive(true);
        messageTimer = 2f;
    }

    void LateUpdate()
    {
        if (messageTimer >= 0f)
        {
            messageTimer -= Time.deltaTime;
            if (messageTimer < 0f)
                message.gameObject.SetActive(false);
        }

        var s = bow != null ? bow.String : null;
        bool aiming = On && s != null && bow.CanFire && s.NockedArrow != null && s.PullAmount >= bow.MinPullToFire;
        if (!aiming)
        {
            Hide();
            return;
        }

        // Même calcul que le moteur physique : à chaque pas, gravité, puis résistance de l'air, puis déplacement.
        Vector3 p = s.transform.position;
        Vector3 v = s.ShotDirection * bow.MaxSpeed * s.PullAmount;
        float dt = Time.fixedDeltaTime;
        float damping = 1f / (1f + dt * airDrag);
        float maxLength = fullTrajectory ? float.MaxValue : shortLength;
        float travelled = 0f;
        int count = 0;
        points[count++] = p;
        bool hit = false;
        RaycastHit info = default;

        for (float t = 0f; t < MaxTime && count < MaxPoints; t += dt)
        {
            v += Physics.gravity * dt;
            v *= damping;
            Vector3 next = p + v * dt;
            Vector3 step = next - p;
            // Les 60 premiers centimètres traversent l'arc et les mains : on ne teste pas les collisions là.
            if (travelled > 0.6f && Physics.Raycast(p, step.normalized, out info, step.magnitude, ~0, QueryTriggerInteraction.Ignore))
            {
                points[count++] = info.point;
                hit = true;
                break;
            }
            travelled += step.magnitude;
            p = next;
            points[count++] = p;
            if (travelled > maxLength)
                break;
        }

        line.positionCount = count;
        line.SetPositions(points);

        if (hit && fullTrajectory)
        {
            bool onTarget = info.collider.name == targetFaceName; // la face de la cible, pas son support
            marker.gameObject.SetActive(true);
            marker.position = info.point + info.normal * 0.01f;
            marker.rotation = Quaternion.FromToRotation(Vector3.up, info.normal);
            // Taille qui suit la distance : toujours visible, même à 30 m.
            float size = Mathf.Clamp(Vector3.Distance(info.point, s.transform.position) * 0.006f, 0.05f, 0.25f);
            marker.localScale = new Vector3(size, 0.002f, size);
            markerRenderer.material.color = onTarget ? onTargetColor : offTargetColor;
        }
        else
            marker.gameObject.SetActive(false);
    }

    void Hide()
    {
        if (line.positionCount != 0)
            line.positionCount = 0;
        if (marker.gameObject.activeSelf)
            marker.gameObject.SetActive(false);
    }
}
