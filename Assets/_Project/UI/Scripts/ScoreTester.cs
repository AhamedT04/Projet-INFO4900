using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// OUTIL DE TEST (sandbox seulement, jamais dans le prefab) pour le tableau de score (fiche 014).
/// T = +10 points, comme une cible touchée.
/// N = lance une manche (GameManager.StartRound), à la place du premier tir quand il n'y a pas d'arc.
/// J = simule un clic sur le bouton « Rejouer » (déclenche son On Click, comme le rayon de la manette).
/// </summary>
public class ScoreTester : MonoBehaviour
{
    [Tooltip("Bouton « Rejouer » du tableau de score.")]
    [SerializeField] private Button replayButton;

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        if (keyboard.tKey.wasPressedThisFrame)
            ScoreEvents.ReportHit(10, Vector3.zero);

        if (keyboard.nKey.wasPressedThisFrame && GameManager.Instance != null)
            GameManager.Instance.StartRound();

        if (keyboard.jKey.wasPressedThisFrame && replayButton != null)
            replayButton.onClick.Invoke();
    }
}