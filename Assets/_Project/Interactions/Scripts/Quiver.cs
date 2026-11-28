using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

/// <summary>
/// Carquois (tâche 010). Déroulé pour le joueur :
/// 1. il approche la main du carquois et appuie sur le grip : une flèche (prise dans l'ArrowPool) apparaît dans sa main ;
/// 2. sans lâcher le grip, il amène la main sur la corde : la flèche s'encoche et la main tient maintenant la corde ;
/// 3. il tend puis relâche : c'est cette flèche qui part (ArrowLauncher).
/// S'il lâche le grip avant d'encocher, la flèche retourne dans le carquois.
///
/// Le carquois contient un nombre limité de flèches, visibles dedans : il en reste une de moins à chaque flèche prise.
/// Vide, il se remplit tout seul après un délai, ou quand le GameManager appelle Refill() (nouvelle manche).
/// </summary>
[RequireComponent(typeof(XRSimpleInteractable))]
public class Quiver : MonoBehaviour
{
    [Tooltip("Arc dont on encoche la corde. Vide = le premier arc trouvé dans la scène.")]
    [SerializeField] ArrowLauncher bow;

    [Header("Contenu")]
    [Tooltip("Nombre de flèches dans le carquois plein (6 = une volée en compétition).")]
    [SerializeField, Min(1)] int capacity = 6;

    [Tooltip("Secondes avant que le carquois vide se remplisse tout seul. 0 = jamais (c'est le GameManager qui appelle Refill).")]
    [SerializeField, Min(0f)] float autoRefillDelay = 3f;

    [Header("Prise et encochage")]
    [Tooltip("Distance max (m) entre la main et le carquois pour prendre une flèche. Évite de « piocher » de loin avec le rayon.")]
    [SerializeField] float maxGrabDistance = 0.4f;

    [Tooltip("Distance (m) entre la main et la corde à partir de laquelle la flèche s'encoche.")]
    [SerializeField] float nockDistance = 0.12f;

    [Tooltip("Place le carquois du côté de la main qui tire (HandPreference) : à droite pour un droitier, à gauche pour un gaucher.")]
    [SerializeField] bool followDominantHand = true;

    [Header("Flèches visibles")]
    [Tooltip("Hauteur (m) de l'ouverture du carquois par rapport à son centre (cylindre de 40 cm = 0,2).")]
    [SerializeField] float topHeight = 0.2f;

    [Tooltip("Longueur (m) des flèches qui dépassent au-dessus de l'ouverture.")]
    [SerializeField] float visibleLength = 0.3f;

    [Tooltip("Rayon (m) du cercle sur lequel les flèches sont rangées.")]
    [SerializeField] float spreadRadius = 0.025f;

    /// <summary>Flèches restantes dans le carquois.</summary>
    public int Remaining { get; private set; }

    /// <summary>Appelé quand le nombre de flèches change (pour une interface, un son…).</summary>
    public event Action<int> RemainingChanged;

    /// <summary>Remplissage automatique quand il est vide. Le GameManager le coupe pendant une partie.</summary>
    public bool AutoRefill { get; set; } = true;

    /// <summary>Fin de manche : le carquois refuse de donner une flèche.</summary>
    public bool Locked { get; set; }

    /// <summary>Tous les carquois actifs de la scène (utilisé par le GameManager).</summary>
    public static readonly List<Quiver> All = new List<Quiver>();

    // Le rechargement de domaine est désactivé dans l'éditeur : on vide la liste statique à chaque Play.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => All.Clear();

    XRSimpleInteractable interactable;
    IXRSelectInteractor hand;   // main qui tient le carquois (grip appuyé)
    Arrow heldArrow;            // flèche dans cette main
    bool transferring;          // vrai pendant le passage de la main du carquois à la corde
    float baseLocalX;
    float emptySince = -1f;
    readonly List<GameObject> visuals = new List<GameObject>();

    void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();
        baseLocalX = Mathf.Abs(transform.localPosition.x);
        Remaining = capacity;
    }

    void Start()
    {
        if (bow == null)
            bow = FindAnyObjectByType<ArrowLauncher>();
        BuildVisuals();
        UpdateVisuals();
    }

    void OnEnable()
    {
        interactable.selectEntered.AddListener(OnGrab);
        interactable.selectExited.AddListener(OnLetGo);
        HandPreference.Changed += ApplySide;
        ApplySide(HandPreference.Current);
        All.Add(this);
    }

    void OnDisable()
    {
        interactable.selectEntered.RemoveListener(OnGrab);
        interactable.selectExited.RemoveListener(OnLetGo);
        HandPreference.Changed -= ApplySide;
        All.Remove(this);
        PutArrowBack();
        hand = null;
    }

    /// <summary>Remplit le carquois (nouvelle manche). Une flèche tenue en main compte déjà comme sortie.</summary>
    public void Refill()
    {
        SetRemaining(capacity - (heldArrow != null ? 1 : 0));
    }

    /// <summary>Annule une prise en cours : la flèche retourne dans le carquois et la main est libérée.</summary>
    public void CancelHold()
    {
        PutArrowBack();
        ReleaseHand();
    }

    void OnGrab(SelectEnterEventArgs args) => hand = args.interactorObject;

    void OnLetGo(SelectExitEventArgs args)
    {
        if (transferring)
            return; // la main passe à la corde : la flèche est encochée, on ne la range pas
        PutArrowBack();
        hand = null;
    }

    void Update()
    {
        // Carquois vide : remplissage automatique après le délai (si activé).
        if (Remaining == 0 && AutoRefill && autoRefillDelay > 0f && heldArrow == null)
        {
            if (emptySince < 0f)
                emptySince = Time.time;
            else if (Time.time - emptySince >= autoRefillDelay)
                Refill();
        }

        if (hand == null)
            return;

        Transform handTransform = hand.transform;

        // 1. Main qui vient de saisir le carquois : on lui donne une flèche (ou on refuse : trop loin, ou carquois vide).
        if (heldArrow == null)
        {
            if (Locked || Remaining == 0 || Vector3.Distance(handTransform.position, transform.position) > maxGrabDistance)
            {
                ReleaseHand();
                return;
            }
            TakeArrow(handTransform);
            return;
        }

        // 2. Main proche de la corde : on encoche et la main attrape la corde à la place du carquois.
        BowString bowString = bow != null ? bow.String : null;
        // On n'encoche que sur un arc tenu par l'autre main (pas sur un arc posé ou qui flotte).
        if (bowString != null && !bowString.isSelected && bowString.IsBowHeld &&
            Vector3.Distance(handTransform.position, bowString.transform.position) <= nockDistance)
        {
            NockOnString(bowString);
        }
    }

    void TakeArrow(Transform handTransform)
    {
        if (bow == null)
            bow = FindAnyObjectByType<ArrowLauncher>();
        if (bow == null)
        {
            Debug.LogWarning("[Quiver] Aucun arc (ArrowLauncher) dans la scène.", this);
            ReleaseHand();
            return;
        }

        heldArrow = bow.CreateArrow(handTransform.position, handTransform.rotation);
        if (heldArrow == null)
        {
            ReleaseHand();
            return;
        }

        // La flèche suit la main, pointée vers l'avant de la manette.
        heldArrow.SetHeld(true);
        heldArrow.transform.SetParent(handTransform, false);
        heldArrow.transform.localPosition = Vector3.zero;
        heldArrow.transform.localRotation = Quaternion.identity;

        SetRemaining(Remaining - 1);
    }

    void NockOnString(BowString bowString)
    {
        var manager = interactable.interactionManager;
        IXRSelectInteractor nockingHand = hand;
        Arrow arrow = heldArrow;

        transferring = true;
        manager.SelectExit(nockingHand, (IXRSelectInteractable)interactable);
        transferring = false;
        hand = null;

        if (bowString.NockedArrow != null)
            PutArrowBack();        // une flèche est déjà encochée : on la garde et celle de la main retourne au carquois
        else
        {
            heldArrow = null;
            bowString.Nock(arrow);
        }
        // Le grip est toujours appuyé : la même main tient maintenant la corde et peut la tendre.
        manager.SelectEnter(nockingHand, (IXRSelectInteractable)bowString);
    }

    void ReleaseHand()
    {
        if (hand != null && interactable.isSelected)
            interactable.interactionManager.SelectExit(hand, (IXRSelectInteractable)interactable);
        hand = null;
    }

    /// <summary>Grip lâché avant d'encocher : la flèche retourne dans le carquois.</summary>
    void PutArrowBack()
    {
        if (heldArrow == null)
            return;
        BowString.ReturnArrow(heldArrow);
        heldArrow = null;
        SetRemaining(Remaining + 1);
    }

    void SetRemaining(int value)
    {
        int clamped = Mathf.Clamp(value, 0, capacity);
        if (clamped > 0)
            emptySince = -1f;
        if (clamped == Remaining)
            return;
        Remaining = clamped;
        UpdateVisuals();
        RemainingChanged?.Invoke(Remaining);
    }

    // --- Flèches visibles dans le carquois ---

    /// <summary>
    /// Dessine une copie (seulement les maillages, sans physique ni script) de la flèche
    /// pour chaque place du carquois, pointe vers le bas et empennage qui dépasse.
    /// </summary>
    void BuildVisuals()
    {
        if (bow == null || bow.ArrowPrefab == null)
            return;

        if (!Mathf.Approximately(transform.lossyScale.x, transform.lossyScale.y) ||
            !Mathf.Approximately(transform.lossyScale.y, transform.lossyScale.z))
        {
            Debug.LogWarning("[Quiver] Garder l'échelle de l'objet Quiver à 1 (mettre l'échelle sur le cylindre), sinon les flèches visibles sont déformées.", this);
        }

        Transform prefab = bow.ArrowPrefab.transform;
        // Flèche pointe en bas : son axe avant (Z) vers le bas, son haut (Y) vers l'avant du carquois.
        Quaternion pointDown = Quaternion.LookRotation(Vector3.down, Vector3.forward);

        for (int i = 0; i < capacity; i++)
        {
            float angle = i * Mathf.PI * 2f / capacity;
            Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * spreadRadius;

            var root = new GameObject($"ArrowVisual_{i + 1}").transform;
            root.SetParent(transform, false);
            root.localPosition = offset + Vector3.up * (topHeight + visibleLength);
            root.localRotation = pointDown * Quaternion.Euler(0f, 0f, i * 37f); // petite variation d'une flèche à l'autre

            foreach (var filter in prefab.GetComponentsInChildren<MeshFilter>(true))
            {
                var source = filter.transform;
                var part = new GameObject(source.name).transform;
                part.SetParent(root, false);
                part.localPosition = prefab.InverseTransformPoint(source.position);
                part.localRotation = Quaternion.Inverse(prefab.rotation) * source.rotation;
                part.localScale = source.lossyScale;
                part.gameObject.AddComponent<MeshFilter>().sharedMesh = filter.sharedMesh;
                if (source.TryGetComponent(out MeshRenderer renderer))
                    part.gameObject.AddComponent<MeshRenderer>().sharedMaterials = renderer.sharedMaterials;
            }

            visuals.Add(root.gameObject);
        }
    }

    void UpdateVisuals()
    {
        for (int i = 0; i < visuals.Count; i++)
            visuals[i].SetActive(i < Remaining);
    }

    void ApplySide(DominantHand dominant)
    {
        if (!followDominantHand)
            return;
        Vector3 p = transform.localPosition;
        p.x = dominant == DominantHand.Right ? baseLocalX : -baseLocalX;
        transform.localPosition = p;
    }
}
