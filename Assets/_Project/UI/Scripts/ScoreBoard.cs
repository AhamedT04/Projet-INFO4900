using UnityEngine;
using TMPro;

/// <summary>
/// Tableau de score physique (fiche 014, issue #22).
/// Avec un GameManager dans la scène : affiche son score (GameManager.ScoreChanged).
/// C'est lui qui compte les points, donc le tableau revient à 0 tout seul au « Rejouer »
/// (ResetGame envoie ScoreChanged(0, 0)).
/// Sans GameManager (sandbox) : compte lui-même les points de ScoreEvents.TargetHit, pour tester seul.
/// </summary>
public class ScoreBoard : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _totalText;
    [SerializeField] private TextMeshProUGUI _lastHitText;

    private int _total = 0;

    void OnEnable()
    {
        GameManager.ScoreChanged += OnScoreChanged;
        ScoreEvents.TargetHit += OnTargetHit;

        // Si le tableau s'active en cours de partie, afficher tout de suite le score actuel.
        Show(GameManager.Instance != null ? GameManager.Instance.Score : _total, 0);
    }

    void OnDisable()
    {
        GameManager.ScoreChanged -= OnScoreChanged;
        ScoreEvents.TargetHit -= OnTargetHit;
    }

    void OnScoreChanged(int total, int lastPoints) => Show(total, lastPoints);

    void OnTargetHit(int points, Vector3 hitPoint)
    {
        if (GameManager.Instance != null)
            return; // le GameManager compte : on attend son ScoreChanged

        _total += points;
        Show(_total, points);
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