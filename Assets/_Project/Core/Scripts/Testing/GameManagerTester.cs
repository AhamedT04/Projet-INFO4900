using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// OUTIL DE TEST (sandbox seulement, jamais dans Main) : affiche l'état du GameManager dans la Console
/// et permet de le piloter au clavier en attendant les boutons de l'interface.
/// R = Rejouer (ResetGame), P = +7 points comme si une cible était touchée.
/// </summary>
public class GameManagerTester : MonoBehaviour
{
    void OnEnable()
    {
        GameManager.StateChanged += OnState;
        GameManager.ScoreChanged += OnScore;
        GameManager.ArrowsChanged += OnArrows;
    }

    void OnDisable()
    {
        GameManager.StateChanged -= OnState;
        GameManager.ScoreChanged -= OnScore;
        GameManager.ArrowsChanged -= OnArrows;
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null)
            return;
        if (keyboard.rKey.wasPressedThisFrame && GameManager.Instance != null)
            GameManager.Instance.ResetGame();
        if (keyboard.pKey.wasPressedThisFrame)
            ScoreEvents.ReportHit(7, Vector3.zero);
    }

    void OnState(GameState state) => Debug.Log($"[GameManager] État : {state}");
    void OnScore(int total, int last) => Debug.Log($"[GameManager] Score : {total} (dernier tir : {last})");
    void OnArrows(int shot, int perRound) => Debug.Log($"[GameManager] Flèches : {shot} / {perRound}");
}
