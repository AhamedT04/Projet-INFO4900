using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

/// <summary>
/// Carquois (tâche 010). Déroulé pour le joueur :
/// 1. il approche la main du carquois et appuie sur le grip : une flèche (prise dans l'ArrowPool) apparaît dans sa main ;
/// 2. sans lâcher le grip, il amène la main sur la corde : la flèche s'encoche et la main tient maintenant la corde ;
/// 3. il tend puis relâche : c'est cette flèche qui part (ArrowLauncher).
/// S'il lâche le grip avant d'encocher, la flèche retourne dans le pool.
/// </summary>
[RequireComponent(typeof(XRSimpleInteractable))]
public class Quiver : MonoBehaviour
{
    [Tooltip("Arc dont on encoche la corde. Vide = le premier arc trouvé dans la scène.")]
    [SerializeField] ArrowLauncher bow;

    [Tooltip("Distance max (m) entre la main et le carquois pour prendre une flèche. Évite de « piocher » de loin avec le rayon.")]
    [SerializeField] float maxGrabDistance = 0.4f;

    [Tooltip("Distance (m) entre la main et la corde à partir de laquelle la flèche s'encoche.")]
    [SerializeField] float nockDistance = 0.12f;

    [Tooltip("Place le carquois du côté de la main qui tire (HandPreference) : à droite pour un droitier, à gauche pour un gaucher.")]
    [SerializeField] bool followDominantHand = true;

    XRSimpleInteractable interactable;
    IXRSelectInteractor hand;   // main qui tient le carquois (grip appuyé)
    Arrow heldArrow;            // flèche dans cette main
    bool transferring;          // vrai pendant le passage de la main du carquois à la corde
    float baseLocalX;

    void Awake()
    {
        interactable = GetComponent<XRSimpleInteractable>();
        baseLocalX = Mathf.Abs(transform.localPosition.x);
    }

    void OnEnable()
    {
        interactable.selectEntered.AddListener(OnGrab);
        interactable.selectExited.AddListener(OnLetGo);
        HandPreference.Changed += ApplySide;
        ApplySide(HandPreference.Current);
    }

    void OnDisable()
    {
        interactable.selectEntered.RemoveListener(OnGrab);
        interactable.selectExited.RemoveListener(OnLetGo);
        HandPreference.Changed -= ApplySide;
        DropArrow();
        hand = null;
    }

    void OnGrab(SelectEnterEventArgs args) => hand = args.interactorObject;

    void OnLetGo(SelectExitEventArgs args)
    {
        if (transferring)
            return; // la main passe à la corde : la flèche est encochée, on ne la range pas
        DropArrow();
        hand = null;
    }

    void Update()
    {
        if (hand == null)
            return;

        Transform handTransform = hand.transform;

        // 1. Main qui vient de saisir le carquois : on lui donne une flèche (ou on refuse si c'est un rayon lointain).
        if (heldArrow == null)
        {
            if (Vector3.Distance(handTransform.position, transform.position) > maxGrabDistance)
            {
                ReleaseHand();
                return;
            }
            TakeArrow(handTransform);
            return;
        }

        // 2. Main proche de la corde : on encoche et la main attrape la corde à la place du carquois.
        BowString bowString = bow != null ? bow.String : null;
        if (bowString != null && !bowString.isSelected &&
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
        heldArrow = null;

        bowString.Nock(arrow);
        // Le grip est toujours appuyé : la même main tient maintenant la corde et peut la tendre.
        manager.SelectEnter(nockingHand, (IXRSelectInteractable)bowString);
    }

    void ReleaseHand()
    {
        if (hand != null && interactable.isSelected)
            interactable.interactionManager.SelectExit(hand, (IXRSelectInteractable)interactable);
        hand = null;
    }

    void DropArrow()
    {
        if (heldArrow != null)
            BowString.ReturnArrow(heldArrow);
        heldArrow = null;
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
