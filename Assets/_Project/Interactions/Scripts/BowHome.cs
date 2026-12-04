using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// <summary>
/// Support de l'arc (issue #61). À mettre sur l'arc, à côté de son XRGrabInteractable.
/// - Au lancement, un petit support est construit à chaque poste de tir (Station_1, 2, 3) et l'arc est posé
///   sur celui du poste le plus proche du joueur.
/// - Quand on lâche l'arc, il revient tout seul se poser sur le support du poste où se trouve le joueur
///   (il ne tombe pas au sol et ne se perd pas).
/// - Si le joueur se téléporte à un autre poste pendant que l'arc est posé, l'arc le suit sur le support de ce poste.
/// L'arc est cinématique (pas de gravité) : on le déplace en douceur, sans physique.
/// </summary>
[RequireComponent(typeof(XRGrabInteractable))]
public class BowHome : MonoBehaviour
{
    [Tooltip("Noms des postes de tir (objets du prefab Range).")]
    [SerializeField] string[] stationNames = { "Station_1", "Station_2", "Station_3" };
    [Tooltip("Position du support par rapport au poste (m) : à droite et un peu devant le joueur.")]
    [SerializeField] Vector3 standOffset = new Vector3(0.4f, 0f, 0.4f);
    [Tooltip("Hauteur du centre de l'arc posé (m).")]
    [SerializeField] float restHeight = 1.1f;
    [Tooltip("Durée du retour de l'arc sur son support (s).")]
    [SerializeField] float returnTime = 0.35f;
    [Tooltip("Matériau du support (ex. Mur_Mat, aspect bois).")]
    [SerializeField] Material standMaterial;

    XRGrabInteractable grab;
    readonly List<Transform> stations = new List<Transform>();
    Quaternion restRotation;
    int currentStation = -1;
    Coroutine moving;

    void Awake()
    {
        grab = GetComponent<XRGrabInteractable>();
        restRotation = transform.rotation; // l'orientation de départ de la scène : l'arc vertical, face aux cibles
    }

    void OnEnable()
    {
        grab.selectEntered.AddListener(OnGrabbed);
        grab.selectExited.AddListener(OnReleased);
    }

    void OnDisable()
    {
        grab.selectEntered.RemoveListener(OnGrabbed);
        grab.selectExited.RemoveListener(OnReleased);
    }

    void Start()
    {
        foreach (var name in stationNames)
        {
            var station = GameObject.Find(name);
            if (station == null)
            {
                Debug.LogWarning($"[BowHome] Poste « {name} » introuvable : pas de support à cet endroit.", this);
                continue;
            }
            stations.Add(station.transform);
            BuildStand(station.transform);
        }
        if (stations.Count == 0)
            return;
        currentStation = NearestStation();
        transform.SetPositionAndRotation(RestPosition(currentStation), restRotation);
    }

    void Update()
    {
        // Arc posé et joueur passé à un autre poste : l'arc le suit.
        if (grab.isSelected || moving != null || stations.Count == 0)
            return;
        int nearest = NearestStation();
        if (nearest != currentStation)
            ReturnTo(nearest);
    }

    void OnGrabbed(SelectEnterEventArgs args)
    {
        if (moving != null)
        {
            StopCoroutine(moving);
            moving = null;
        }
    }

    void OnReleased(SelectExitEventArgs args)
    {
        if (grab.isSelected || stations.Count == 0)
            return; // encore tenu par l'autre main
        ReturnTo(NearestStation());
    }

    void ReturnTo(int station)
    {
        if (moving != null)
            StopCoroutine(moving);
        currentStation = station;
        moving = StartCoroutine(Glide(RestPosition(station), restRotation));
    }

    System.Collections.IEnumerator Glide(Vector3 target, Quaternion rotation)
    {
        yield return null; // laisse l'XRGrabInteractable finir le lâcher avant de déplacer l'arc
        Vector3 start = transform.position;
        Quaternion startRotation = transform.rotation;
        for (float t = 0f; t < 1f; t += Time.deltaTime / Mathf.Max(returnTime, 0.01f))
        {
            if (grab.isSelected)
            {
                moving = null;
                yield break; // repris en main pendant le retour
            }
            float k = Mathf.SmoothStep(0f, 1f, t);
            transform.SetPositionAndRotation(Vector3.Lerp(start, target, k), Quaternion.Slerp(startRotation, rotation, k));
            yield return null;
        }
        transform.SetPositionAndRotation(target, rotation);
        moving = null;
    }

    Vector3 RestPosition(int station) =>
        stations[station].position + stations[station].rotation * standOffset + Vector3.up * restHeight;

    int NearestStation()
    {
        var cam = Camera.main;
        Vector3 player = cam != null ? cam.transform.position : transform.position;
        int best = 0;
        float bestDistance = float.MaxValue;
        for (int i = 0; i < stations.Count; i++)
        {
            Vector3 d = stations[i].position - player;
            d.y = 0f;
            if (d.sqrMagnitude < bestDistance)
            {
                bestDistance = d.sqrMagnitude;
                best = i;
            }
        }
        return best;
    }

    /// <summary>Support simple : un poteau et une petite traverse où repose la poignée de l'arc (sans collider).</summary>
    void BuildStand(Transform station)
    {
        Vector3 basePosition = station.position + station.rotation * standOffset;
        float pegHeight = restHeight - 0.12f; // la traverse est juste sous la poignée
        var root = new GameObject("Support_Arc_" + station.name).transform;
        root.SetPositionAndRotation(basePosition, station.rotation);
        Part(root, "Poteau", new Vector3(0f, pegHeight / 2f, 0.05f), new Vector3(0.05f, pegHeight, 0.05f));
        Part(root, "Traverse", new Vector3(0f, pegHeight, 0.02f), new Vector3(0.14f, 0.03f, 0.08f));
        Part(root, "Socle", new Vector3(0f, 0.015f, 0.05f), new Vector3(0.25f, 0.03f, 0.25f));
    }

    void Part(Transform parent, string name, Vector3 localPosition, Vector3 scale)
    {
        var part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        Destroy(part.GetComponent<Collider>()); // pas de collision : le support ne gêne ni la main ni les flèches
        part.transform.SetParent(parent, false);
        part.transform.localPosition = localPosition;
        part.transform.localScale = scale;
        var r = part.GetComponent<Renderer>();
        if (standMaterial != null)
            r.sharedMaterial = standMaterial;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }
}
