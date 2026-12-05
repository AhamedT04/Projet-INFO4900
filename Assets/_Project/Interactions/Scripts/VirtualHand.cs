using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

/// <summary>
/// Main virtuelle réaliste à la place du modèle de manette.
/// Utilise le modèle de main de Unity (exemple HandVisualizer de XR Hands, copié dans ThirdParty/Hands : LeftHand.fbx / RightHand.fbx)
/// et plie ses doigts quand on appuie sur le grip, ou une main ouverte au repos.
/// L'axe de flexion de chaque phalange est calculé au démarrage à partir du modèle lui-même
/// (direction du doigt et normale de la paume), donc pas besoin de régler chaque os à la main.
/// À mettre sur « Left Controller » ou « Right Controller » du XR Origin.
/// </summary>
public class VirtualHand : MonoBehaviour
{
    [Tooltip("Modèle de main (ThirdParty/Hands/Models : LeftHand.fbx ou RightHand.fbx).")]
    [SerializeField] GameObject handModel;
    [Tooltip("Matériau de la main (ThirdParty/Hands/Materials/Unity_Hand_Light). Vide = celui du modèle.")]
    [SerializeField] Material handMaterial;
    [Tooltip("Cacher le modèle 3D de la manette des Starter Assets.")]
    [SerializeField] bool hideControllerModel = true;

    [Header("Placement sur la manette")]
    [SerializeField] Vector3 positionOffset = new Vector3(0f, -0.02f, -0.08f);
    [SerializeField] Vector3 rotationOffset = new Vector3(0f, 0f, 0f);
    [SerializeField, Range(0.5f, 1.5f)] float handScale = 1f;

    [Header("Doigts")]
    [Tooltip("Pli maximal de chaque phalange (degrés) quand la main est fermée.")]
    [SerializeField] float fingerCurl = 75f;
    [Tooltip("Pli maximal du pouce (degrés).")]
    [SerializeField] float thumbCurl = 35f;
    [Tooltip("Légère flexion des doigts au repos (0 = main à plat, 0,2 = naturel).")]
    [SerializeField, Range(0f, 0.5f)] float restCurl = 0.2f;
    [Tooltip("Cocher si les doigts se plient vers l'arrière.")]
    [SerializeField] bool invertCurl;
    [SerializeField] float curlSpeed = 10f;

    static readonly string[] Fingers = { "Index", "Middle", "Ring", "Little" };
    static readonly string[] Phalanges = { "Proximal", "Intermediate", "Distal" };
    static readonly string[] ThumbPhalanges = { "Proximal", "Distal" };

    struct Bone { public Transform t; public Quaternion rest; public Vector3 axis; public float max; }

    XRBaseInputInteractor[] interactors;
    Bone[] bones = new Bone[0];
    float curl;
    bool controllerHidden;

    void Start()
    {
        interactors = GetComponentsInChildren<XRBaseInputInteractor>(true);
        if (handModel == null)
        {
            Debug.LogWarning("[VirtualHand] Aucun modèle de main assigné.", this);
            return;
        }

        var hand = Instantiate(handModel, transform);
        hand.name = "Main_Virtuelle";
        hand.transform.localPosition = positionOffset;
        hand.transform.localRotation = Quaternion.Euler(rotationOffset);
        hand.transform.localScale = Vector3.one * handScale;

        foreach (var r in hand.GetComponentsInChildren<Renderer>(true))
        {
            if (handMaterial != null)
                r.sharedMaterial = handMaterial;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        foreach (var c in hand.GetComponentsInChildren<Collider>(true))
            Destroy(c);
        foreach (var a in hand.GetComponentsInChildren<Animator>(true))
            a.enabled = false;

        SetupBones(hand.transform);
    }

    Transform FindBone(Transform root, string suffix)
    {
        foreach (var t in root.GetComponentsInChildren<Transform>(true))
            if (t.name.EndsWith(suffix))
                return t;
        return null;
    }

    void SetupBones(Transform root)
    {
        Transform wrist = FindBone(root, "_Wrist");
        Transform index = FindBone(root, "_IndexProximal");
        Transform little = FindBone(root, "_LittleProximal");
        if (wrist == null || index == null || little == null)
        {
            Debug.LogWarning("[VirtualHand] Os de la main introuvables : vérifier le modèle (XR Hands > HandVisualizer).", this);
            return;
        }

        // Normale de la paume. Pas d'inversion à faire pour la main gauche : son modèle est le miroir
        // de la main droite, donc ce produit vectoriel change déjà de sens tout seul.
        // (L'ancienne inversion « main gauche » s'ajoutait à celle-ci : les doigts gauches se pliaient vers l'arrière.)
        Vector3 palmNormal = Vector3.Cross(index.position - wrist.position, little.position - wrist.position).normalized;

        var list = new System.Collections.Generic.List<Bone>();
        foreach (var finger in Fingers)
            foreach (var phalanx in Phalanges)
                AddBone(list, root, finger + phalanx, palmNormal, fingerCurl);
        foreach (var phalanx in ThumbPhalanges)
            AddBone(list, root, "Thumb" + phalanx, palmNormal, thumbCurl);
        bones = list.ToArray();
    }

    void AddBone(System.Collections.Generic.List<Bone> list, Transform root, string name, Vector3 palmNormal, float max)
    {
        Transform t = FindBone(root, "_" + name);
        if (t == null || t.childCount == 0)
            return;
        Vector3 direction = (t.GetChild(0).position - t.position).normalized;
        Vector3 worldAxis = Vector3.Cross(direction, palmNormal).normalized;
        if (worldAxis.sqrMagnitude < 0.5f)
            return;
        list.Add(new Bone
        {
            t = t,
            rest = t.localRotation,
            axis = Quaternion.Inverse(t.rotation) * worldAxis, // axe exprimé dans le repère de l'os
            max = max
        });
    }

    void HideControllerModel()
    {
        foreach (var t in GetComponentsInChildren<Transform>(true))
        {
            if (!t.name.StartsWith("XR Controller") && !t.name.Contains("UniversalController"))
                continue;
            foreach (var r in t.GetComponentsInChildren<Renderer>(true))
            {
                r.enabled = false;
                controllerHidden = true;
            }
        }
    }

    void Update()
    {
        if (hideControllerModel && !controllerHidden)
            HideControllerModel();

        bool closed = false;
        if (interactors != null)
            foreach (var interactor in interactors)
                if (interactor != null && interactor.isActiveAndEnabled && (interactor.isSelectActive || interactor.hasSelection))
                    closed = true;

        curl = Mathf.MoveTowards(curl, closed ? 1f : restCurl, Time.deltaTime * curlSpeed);
        float sign = invertCurl ? -1f : 1f;
        foreach (var bone in bones)
            bone.t.localRotation = bone.rest * Quaternion.AngleAxis(sign * bone.max * curl, bone.axis);
    }
}
