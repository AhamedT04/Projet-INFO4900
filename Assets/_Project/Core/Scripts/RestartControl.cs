using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Recommencer la partie à tout moment, même en pleine manche : maintenir le bouton A (manette droite) ou X (manette gauche)
/// pendant 1 seconde (R au clavier dans l'éditeur). Un appui long évite de tout effacer par erreur.
/// Pendant l'appui, une barre se remplit devant le joueur ; au bout, GameManager.ResetGame() remet tout en place
/// (flèches rangées, carquois remplis, score à 0) et la manche suivante commence au premier tir.
/// À mettre sur un objet vide de Main.
/// </summary>
public class RestartControl : MonoBehaviour
{
    [Tooltip("Durée de l'appui pour recommencer (s).")]
    [SerializeField] float holdTime = 1f;

    InputAction action;
    float held;
    bool done;
    TextMeshPro label;
    Transform view;

    void Awake()
    {
        action = new InputAction("Recommencer", InputActionType.Button);
        action.AddBinding("<XRController>{RightHand}/primaryButton");
        action.AddBinding("<XRController>{LeftHand}/primaryButton");
        action.AddBinding("<Keyboard>/r");

        var go = new GameObject("Message_Recommencer");
        go.transform.SetParent(transform, false);
        label = go.AddComponent<TextMeshPro>();
        label.alignment = TextAlignmentOptions.Center;
        label.fontSize = 10f;
        label.fontStyle = FontStyles.Bold;
        label.outlineWidth = 0.2f;
        label.outlineColor = new Color32(0, 0, 0, 200);
        label.rectTransform.sizeDelta = new Vector2(40f, 6f);
        go.transform.localScale = Vector3.one * 0.05f;
        go.SetActive(false);
    }

    void OnEnable() => action.Enable();
    void OnDisable() => action.Disable();
    void OnDestroy() => action.Dispose();

    void Update()
    {
        bool pressed = action.IsPressed();
        if (!pressed)
        {
            held = 0f;
            done = false;
            if (label.gameObject.activeSelf && messageTimer <= 0f)
                label.gameObject.SetActive(false);
        }
        else if (!done)
        {
            held += Time.deltaTime;
            float k = Mathf.Clamp01(held / holdTime);
            int filled = Mathf.RoundToInt(k * 20f);
            // Barre de progression en caractères simples (présents dans la police par défaut).
            Show($"Recommencer la partie\n<color=#F2B705>{new string('|', filled)}</color><color=#777777>{new string('|', 20 - filled)}</color>", Color.white);
            if (k >= 1f)
            {
                done = true;
                if (GameManager.Instance != null)
                    GameManager.Instance.ResetGame();
                Show("Partie recommencée", new Color(0.2f, 1f, 0.4f));
                messageTimer = 1.5f;
            }
        }

        if (messageTimer > 0f)
        {
            messageTimer -= Time.deltaTime;
            if (messageTimer <= 0f && !pressed)
                label.gameObject.SetActive(false);
        }
    }

    float messageTimer;

    void Show(string text, Color color)
    {
        if (view == null && Camera.main != null)
            view = Camera.main.transform;
        if (view == null)
            return;
        Vector3 forward = view.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.01f)
            forward = Vector3.forward;
        forward.Normalize();
        label.text = text;
        label.color = color;
        label.transform.SetPositionAndRotation(view.position + forward * 1.4f + Vector3.down * 0.1f, Quaternion.LookRotation(forward, Vector3.up));
        label.gameObject.SetActive(true);
    }
}
