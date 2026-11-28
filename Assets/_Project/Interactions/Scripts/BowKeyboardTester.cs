using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// OUTIL DE TEST (sans casque) : maintenir F tend la corde progressivement, relâcher F tire.
/// Permet de valider la balistique de la flèche au clavier. À retirer de la scène finale.
/// (F n'est pas utilisée par le XR Device Simulator.)
/// Depuis la tâche 010, il faut une flèche encochée pour tirer : l'outil en encoche une
/// automatiquement au début de la tension (case « Auto Nock »).
/// </summary>
public class BowKeyboardTester : MonoBehaviour
{
    [SerializeField] BowString bowString;
    [Tooltip("Temps (s) pour atteindre la tension maximale en maintenant la touche.")]
    [SerializeField] float timeToFullDraw = 1f;
    [Tooltip("Tension maximale atteinte en maintenant F (0,25 / 0,5 / 0,75 / 1). Sert à remplir le tableau tension -> distance.")]
    [SerializeField, Range(0.1f, 1f)] float maxTestPull = 1f;
    [Tooltip("Encoche une flèche automatiquement quand on appuie sur F (sinon, il faut passer par le carquois).")]
    [SerializeField] bool autoNock = true;

    float pull;
    ArrowLauncher launcher;

    void Reset() => bowString = GetComponentInChildren<BowString>();

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null || bowString == null)
            return;

        if (keyboard.fKey.wasPressedThisFrame && autoNock && bowString.NockedArrow == null)
            NockTestArrow();

        if (keyboard.fKey.isPressed)
        {
            pull = Mathf.Min(maxTestPull, pull + Time.deltaTime / timeToFullDraw);
            bowString.DebugSetPull(pull);
        }
        else if (keyboard.fKey.wasReleasedThisFrame)
        {
            bowString.DebugRelease();
            pull = 0f;
        }
    }

    void NockTestArrow()
    {
        if (launcher == null)
            launcher = bowString.GetComponentInParent<ArrowLauncher>();
        if (launcher == null)
            return;

        Arrow arrow = launcher.CreateArrow(bowString.transform.position, bowString.transform.rotation);
        bowString.Nock(arrow);
    }
}
