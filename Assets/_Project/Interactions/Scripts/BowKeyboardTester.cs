using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// OUTIL DE TEST (sans casque) : maintenir F tend la corde progressivement, relâcher F tire.
/// Permet de valider la balistique de la flèche au clavier. À retirer de la scène finale.
/// (F n'est pas utilisée par le XR Device Simulator.)
/// </summary>
public class BowKeyboardTester : MonoBehaviour
{
    [SerializeField] BowString bowString;
    [Tooltip("Temps (s) pour atteindre la tension maximale en maintenant la touche.")]
    [SerializeField] float timeToFullDraw = 1f;

    float pull;

    void Reset() => bowString = GetComponentInChildren<BowString>();

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null || bowString == null)
            return;

        if (keyboard.fKey.isPressed)
        {
            pull = Mathf.Min(1f, pull + Time.deltaTime / timeToFullDraw);
            bowString.DebugSetPull(pull);
        }
        else if (keyboard.fKey.wasReleasedThisFrame)
        {
            bowString.DebugRelease();
            pull = 0f;
        }
    }
}
