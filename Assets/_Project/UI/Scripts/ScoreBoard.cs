using UnityEngine;
using TMPro;

/// <summary>
/// Tableau de score physique (fiche 014, issue #22).
/// Avec un GameManager dans la scène : affiche son score (GameManager.ScoreChanged).
/// C'est lui qui compte les points, donc le tableau revient à 0 tout seul au « Rejouer ».
/// Le bouton « Rejouer » n'apparaît qu'en fin de manche et appelle GameManager.ResetGame().
/// Sans GameManager (sandbox) : compte lui-même les points de ScoreEvents.TargetHit, pour tester seul.
/// </summary>
public class ScoreBoard : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _totalText;
    [SerializeField] private TextMeshProUGUI _lastHitText;

    [Tooltip("Bouton « Rejouer », affiché seulement en fin de manche.")]
    [SerializeField] private GameObject _replayButton;

    private int _total = 0;

    void OnEnable()
    {
        GameManager.ScoreChanged += OnScoreChanged;
        GameManager.StateChanged += OnStateChanged;
        ScoreEvents.TargetHit += OnTargetHit;

        // Si le tableau s'active en cours de partie, afficher tout de suite l'état actuel.
        bool hasManager = GameManager.Instance != null;
        Show(hasManager ? GameManager.Instance.Score : _total, 0);
        OnStateChanged(hasManager ? GameManager.Instance.State : GameState.Accueil);
    }

    void OnDisable()
    {
        GameManager.ScoreChanged -= OnScoreChanged;
        GameManager.StateChanged -= OnStateChanged;
        ScoreEvents.TargetHit -= OnTargetHit;
    }

    void OnScoreChanged(int total, int lastPoints) => Show(total, lastPoints);

    void OnStateChanged(GameState state)
    {
        if (_replayButton != null)
            _replayButton.SetActive(state == GameState.FinDeManche);
    }

    void OnTargetHit(int points, Vector3 hitPoint)
    {
        if (GameManager.Instance != null)
            return; // le GameManager compte : on attend son ScoreChanged

        _total += points;
        Show(_total, points);
    }

    /// <summary>Appelé par le bouton « Rejouer » (On Click dans l'Inspector).</summary>
    public void OnReplayClicked()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.ResetGame();
        else
            ResetScore();
    }

    /// <summary>Remise à zéro manuelle (utile seulement sans GameManager).</summary>
    public void ResetScore()
    {
        _total = 0;
        Show(0, 0);
    }

    void Show(int total, int lastPoints)
    {
        _total = total;
        if (_totalText != null)
            _totalText.text = total.ToString();
        if (_lastHitText != null)
            _lastHitText.text = lastPoints > 0 ? "+" + lastPoints : "";
    }
}