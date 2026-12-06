using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

/// <summary>
/// Corde de l'arc. C'est un "interactable" que la deuxième main attrape (grip) et tire vers l'arrière.
/// - Calcule la tension (0 = repos, 1 = tension max) en projetant la main sur l'axe de tir.
/// - Déplace le point d'encoche et redessine la corde.
/// - Envoie des vibrations de plus en plus fortes pendant la tension.
/// - Au relâchement, déclenche l'événement Released(tension) que l'ArrowLauncher écoute.
/// </summary>
[DefaultExecutionOrder(-100)] // doit s'initialiser avant l'arc parent (voir Awake)
public class BowString : XRBaseInteractable
{
    [Header("Géométrie de la corde")]
    [Tooltip("Position de l'encoche quand la corde est au repos.")]
    [SerializeField] Transform restPoint;
    [Tooltip("Position de l'encoche à la tension maximale.")]
    [SerializeField] Transform fullDrawPoint;
    [SerializeField] Transform topTip;
    [SerializeField] Transform bottomTip;
    [SerializeField] LineRenderer stringLine;

    [Header("Retour haptique")]
    [Tooltip("Force du « cran » ressenti tous les 10 % de tension (en plus de 0,2).")]
    [SerializeField, Range(0f, 1f)] float maxPullAmplitude = 0.5f;
    [Tooltip("Durée d'un cran (s).")]
    [SerializeField] float hapticInterval = 0.02f;
    [Tooltip("Choc dans la main de corde au lâcher (multiplié par la tension).")]
    [SerializeField, Range(0f, 1f)] float releaseAmplitude = 0.8f;
    [Tooltip("Choc dans la main qui tient l'arc au lâcher (0,5 + 0,5 × tension, réduit par ce facteur).")]
    [SerializeField, Range(0f, 1f)] float bowHandReleaseAmplitude = 1f;

    /// <summary>Appelé au relâchement de la corde, avec la tension (0..1).</summary>
    public event Action<float> Released;

    /// <summary>Tension actuelle, entre 0 et 1.</summary>
    public float PullAmount { get; private set; }

    /// <summary>Direction de tir : de la position tendue vers la position de repos.</summary>
    public Vector3 ShotDirection => (restPoint.position - fullDrawPoint.position).normalized;

    /// <summary>Flèche encochée sur la corde (null s'il n'y en a pas). Tâche 010.</summary>
    public Arrow NockedArrow
    {
        get
        {
            // Si le pool a repris la flèche entre-temps (recyclage), elle n'est plus sur la corde.
            if (nockedArrow != null && (!nockedArrow.gameObject.activeInHierarchy || nockedArrow.transform.parent != transform))
                nockedArrow = null;
            return nockedArrow;
        }
        private set => nockedArrow = value;
    }
    Arrow nockedArrow;

    /// <summary>
    /// Encoche une flèche : elle se place sur la corde, pointée dans la direction de tir,
    /// et suit la corde quand on la tend.
    /// </summary>
    public void Nock(Arrow arrow)
    {
        if (arrow == null)
            return;

        if (NockedArrow != null && NockedArrow != arrow)
            ReturnArrow(NockedArrow); // une seule flèche à la fois

        Transform bow = transform.parent != null ? transform.parent : transform;
        arrow.SetHeld(true);
        arrow.transform.SetPositionAndRotation(transform.position, Quaternion.LookRotation(ShotDirection, bow.up));
        arrow.transform.SetParent(transform, true);
        NockedArrow = arrow;
    }

    /// <summary>Retire la flèche encochée (pour la tirer) et la rend à l'appelant.</summary>
    public Arrow TakeNockedArrow()
    {
        Arrow arrow = NockedArrow;
        NockedArrow = null;
        if (arrow != null)
            arrow.transform.SetParent(null, true);
        return arrow;
    }

    /// <summary>Range une flèche dans le pool (ou la détruit s'il n'y a pas de pool).</summary>
    public static void ReturnArrow(Arrow arrow)
    {
        if (arrow == null)
            return;
        if (arrow.TryGetComponent(out Archery.Systems.PooledArrow pooled))
            pooled.ReturnToPool();
        else
            Destroy(arrow.gameObject);
    }

    int lastNotch;              // dernier cran de 10 % ressenti
    XRGrabInteractable bowGrab; // la poignée de l'arc (parent) : la corde ne se tend que si l'arc est tenu

    [Header("Règle des deux mains")]
    [Tooltip("Coché (jeu normal) : la corde ne se prend que si l'arc est tenu par l'autre main. " +
             "Décocher seulement pour tester au simulateur, où tenir l'arc et la corde en même temps est difficile.")]
    [SerializeField] bool requireBowHeld = true;

    [Tooltip("Distance max (m) entre la main et l'encoche pour attraper la corde (empêche la prise de loin au rayon).")]
    [SerializeField] float maxGrabDistance = 0.25f;

    /// <summary>Dernière main qui a lâché la corde (pour la vibration d'avertissement de la ligne de tir).</summary>
    public XRBaseInputInteractor LastStringHand { get; private set; }

    /// <summary>Vrai si l'arc est tenu par une main (ou si la règle est désactivée pour les tests).</summary>
    public bool IsBowHeld => !requireBowHeld || bowGrab == null || bowGrab.isSelected;

    protected override void Awake()
    {
        // Un XRGrabInteractable dont la liste "Colliders" est vide récupère TOUS les colliders enfants.
        // L'arc (parent) prendrait alors aussi le collider de la corde, et la main attraperait l'arc
        // au lieu de la corde. On remplit donc la liste de l'arc nous-mêmes, sans notre collider.
        var myCollider = GetComponent<Collider>();
        var bow = transform.parent != null ? transform.parent.GetComponentInParent<XRBaseInteractable>() : null;
        if (bow != null && bow.colliders.Count == 0)
        {
            foreach (var c in bow.GetComponentsInChildren<Collider>())
                if (c != myCollider && !c.isTrigger)
                    bow.colliders.Add(c);
        }

        bowGrab = bow as XRGrabInteractable;
        base.Awake();
    }

    /// <summary>
    /// La corde ne peut être prise que si l'arc est tenu, et par l'AUTRE main.
    /// XRI réévalue cette condition à chaque image : lâcher l'arc libère aussi la corde.
    /// </summary>
    public override bool IsSelectableBy(IXRSelectInteractor interactor) =>
        base.IsSelectableBy(interactor) &&
        // La main doit être sur la corde pour l'attraper : pas de prise à distance avec le rayon (audit M6).
        // Une fois la corde tenue, la main peut reculer librement (sinon la corde serait lâchée en tendant).
        (IsSelectedBy(interactor) || Vector3.Distance(interactor.transform.position, transform.position) <= maxGrabDistance) &&
        (!requireBowHeld || bowGrab == null || (bowGrab.isSelected && !bowGrab.interactorsSelecting.Contains(interactor)));

    bool IsSelectedBy(IXRSelectInteractor interactor) => isSelected && interactorsSelecting.Contains(interactor);

    /// <summary>Retire la flèche encochée sans la tirer et la range (réinitialisation de partie).</summary>
    public void ClearNock() => ReturnArrow(TakeNockedArrow());

    public override void ProcessInteractable(XRInteractionUpdateOrder.UpdatePhase updatePhase)
    {
        base.ProcessInteractable(updatePhase);

        // La phase Dynamic est appelée une fois par image (comme Update).
        if (updatePhase != XRInteractionUpdateOrder.UpdatePhase.Dynamic || !isSelected)
            return;

        Vector3 handPosition = firstInteractorSelecting.GetAttachTransform(this).position;
        PullAmount = ComputePull(handPosition);
        transform.position = Vector3.Lerp(restPoint.position, fullDrawPoint.position, PullAmount);
        SendPullHaptics();
    }

    /// <summary>
    /// Projection scalaire de la main sur l'axe repos → tension max, ramenée entre 0 et 1.
    /// t = ((main - repos) · axe) / |axe|²
    /// </summary>
    float ComputePull(Vector3 handPosition)
    {
        Vector3 axis = fullDrawPoint.position - restPoint.position;
        float t = Vector3.Dot(handPosition - restPoint.position, axis) / axis.sqrMagnitude;
        return Mathf.Clamp01(t);
    }

    /// <summary>
    /// Un petit « cran » à chaque palier de 10 % de tension, de plus en plus fort, au lieu d'un bourdonnement continu :
    /// on sent la corde se tendre par étapes (recommandation Meta : impulsions courtes et distinctes).
    /// </summary>
    void SendPullHaptics()
    {
        int notch = Mathf.FloorToInt(PullAmount * 10f);
        if (notch > lastNotch && notch > 0 && firstInteractorSelecting is XRBaseInputInteractor controller)
            controller.SendHapticImpulse(0.2f + PullAmount * maxPullAmplitude, hapticInterval);
        lastNotch = notch;
    }

    /// <summary>Choc dans la main qui tient l'arc, au moment où la flèche part (appelé par l'ArrowLauncher, seulement quand il tire vraiment).</summary>
    public void SendBowHandKick(float pull)
    {
        if (bowGrab == null || !bowGrab.isSelected)
            return;
        if (bowGrab.interactorsSelecting[0] is XRBaseInputInteractor bowHand)
            bowHand.SendHapticImpulse(Mathf.Clamp01((0.5f + 0.5f * pull) * bowHandReleaseAmplitude), 0.06f);
    }

    protected override void OnSelectExited(SelectExitEventArgs args)
    {
        base.OnSelectExited(args);
        LastStringHand = args.interactorObject as XRBaseInputInteractor;

        // Sélection annulée (perte de suivi, code) ou arc lâché pendant la tension : on ne tire pas.
        if (args.isCanceled || !IsBowHeld)
        {
            PullAmount = 0f;
            transform.position = restPoint.position;
            return;
        }

        if (PullAmount > 0.01f && args.interactorObject is XRBaseInputInteractor controller)
            controller.SendHapticImpulse(releaseAmplitude * PullAmount, 0.1f);

        ReleaseString();
    }

    void ReleaseString()
    {
        // On prévient l'ArrowLauncher AVANT de remettre la corde au repos,
        // pour que la flèche parte de la position tendue.
        if (PullAmount > 0.01f)
            Released?.Invoke(PullAmount);

        PullAmount = 0f;
        lastNotch = 0;
        transform.position = restPoint.position;
    }

    // --- Test sans casque (utilisé par BowKeyboardTester) ---

    /// <summary>Force une tension (0..1) comme si une main tirait la corde.</summary>
    public void DebugSetPull(float pull)
    {
        if (isSelected) return; // une vraie main tient déjà la corde
        PullAmount = Mathf.Clamp01(pull);
        transform.position = Vector3.Lerp(restPoint.position, fullDrawPoint.position, PullAmount);
    }

    /// <summary>Relâche la corde tendue par DebugSetPull.</summary>
    public void DebugRelease()
    {
        if (isSelected) return;
        ReleaseString();
    }

    void LateUpdate()
    {
        // La corde est redessinée à chaque image : sommet → encoche → bas.
        if (stringLine == null || topTip == null || bottomTip == null)
            return;

        stringLine.positionCount = 3;
        stringLine.SetPosition(0, topTip.position);
        stringLine.SetPosition(1, transform.position);
        stringLine.SetPosition(2, bottomTip.position);
    }
}
