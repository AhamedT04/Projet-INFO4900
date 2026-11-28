using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// OUTIL DE TEST (sandbox seulement, jamais dans le prefab) pour le tableau de score (fiche 014).
/// T = +10 points, comme une cible touchée.
/// N = lance une manche (GameManager.StartRound), à la place du premier tir quand il n'y a pas d'arc.
/// </summary>
public class ScoreTester : MonoBehaviour
{
    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        if (keyboard.tKey.wasPressedThisFrame)
            ScoreEvents.ReportHit(10, Vector3.zero);

        if (keyboard.nKey.wasPressedThisFrame && GameManager.Instance != null)
            GameManager.Instance.StartRound();
    }
}