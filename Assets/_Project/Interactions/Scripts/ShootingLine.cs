using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

/// <summary>
/// Ligne de tir (issue #74). À mettre sur l'arc, à côté de l'ArrowLauncher.
/// Depuis le retour de la marche, le joueur peut avancer vers la cible : au moment du tir, on vérifie que sa tête
/// est bien au poste (pas plus de 0,5 m devant la ligne du poste, pas plus de 1 m sur le côté).
/// Sinon l'ArrowLauncher ne tire pas (la flèche reste encochée), un message s'affiche 2 s devant le joueur
/// et la main de corde reçoit deux petites vibrations.
/// Pas de mur invisible ni de téléportation forcée : on refuse seulement le tir.
/// </summary>
public class ShootingLine : MonoBehaviour
{
    [Tooltip("Noms des postes de tir (objets du prefab Range).")]
    [SerializeField] string[] stationNames = { "Station_1", "Station_2", "Station_3" };
    [Tooltip("Distance maximale de la tête devant la ligne du poste, vers les cibles (m).")]
    [SerializeField] float maxForward = 0.5f;
    [Tooltip("Distance maximale de la tête sur le côté du poste (m).")]
    [SerializeField] float maxSide = 1f;
    [SerializeField] string warningText = "Revenez derrière la ligne de tir";

    readonly List<Transform> stations = new List<Transform>();
    TextMeshPro message;
    float messageTimer = -1f;

    void Start()
    {
        foreach (var name in stationNames)
        {
            var station = GameObject.Find(name);
            if (station != null)
                stations.Add(station.transform);
            else
                Debug.LogWarning($"[ShootingLine] Poste « {name} » introuvable.", this);
        }

        var go = new GameObject("Message_Ligne_De_Tir");
        message = go.AddComponent<TextMeshPro>();
        message.text = warningText;
        message.alignment = TextAlignmentOptions.Center;
        message.fontSize = 10f;
        message.fontStyle = FontStyles.Bold;
        message.color = new Color(1f, 0.55f, 0.2f);
        message.outlineWidth = 0.2f;
        message.outlineColor = new Color32(0, 0, 0, 200);
        message.rectTransform.sizeDelta = new Vector2(40f, 3f);
        go.transform.localScale = Vector3.one * 0.06f; // environ 6 cm de haut à 1,5 m
        go.SetActive(false);
    }

    /// <summary>Vrai si la tête du joueur est au poste le plus proche (ou s'il n'y a ni poste ni caméra).</summary>
    public bool IsPlayerOnLine()
    {
        var cam = Camera.main;
        if (cam == null || stations.Count == 0)
            return true;
        Vector3 head = cam.transform.position;

        Transform nearest = null;
        float best = float.MaxValue;
        foreach (var s in stations)
        {
            Vector3 d = s.position - head;
            d.y = 0f;
            if (d.sqrMagnitude < best)
            {
                best = d.sqrMagnitude;
                nearest = s;
            }
        }
        // Dans le repère du poste : z vers les cibles, x sur le côté.
        Vector3 local = nearest.InverseTransformPoint(head);
        return local.z <= maxForward && Mathf.Abs(local.x) <= maxSide;
    }

    /// <summary>Message devant le joueur pendant 2 s et deux petites vibrations dans la main de corde.</summary>
    public void ShowWarning(XRBaseInputInteractor stringHand)
    {
        var cam = Camera.main;
        if (cam != null && message != null)
        {
            Vector3 forward = cam.transform.forward;
            forward.y = 0f;
            if (forward.sqrMagnitude < 0.01f)
                forward = Vector3.forward;
            forward.Normalize();
            message.transform.SetPositionAndRotation(cam.transform.position + forward * 1.5f + Vector3.down * 0.15f,
                                                     Quaternion.LookRotation(forward, Vector3.up));
            message.gameObject.SetActive(true);
            messageTimer = 2f;
        }
        if (stringHand != null)
            StartCoroutine(DoubleBuzz(stringHand));
    }

    IEnumerator DoubleBuzz(XRBaseInputInteractor hand)
    {
        yield return new WaitForSeconds(0.12f); // après la vibration du lâcher de corde
        hand.SendHapticImpulse(0.7f, 0.08f);
        yield return new WaitForSeconds(0.16f);
        hand.SendHapticImpulse(0.7f, 0.08f);
    }

    void Update()
    {
        if (messageTimer < 0f)
            return;
        messageTimer -= Time.deltaTime;
        if (messageTimer < 0f)
            message.gameObject.SetActive(false);
    }
}
