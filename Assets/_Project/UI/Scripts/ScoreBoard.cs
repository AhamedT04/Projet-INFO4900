using UnityEngine;
using TMPro;

public class ScoreBoard : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _totalText;
    [SerializeField] private TextMeshProUGUI _lastHitText;

    private int _total = 0;

    void OnEnable() => ScoreEvents.TargetHit += OnTargetHit;
    void OnDisable() => ScoreEvents.TargetHit -= OnTargetHit;

    void OnTargetHit(int points, Vector3 hitPoint)
    {
        _total += points;
        _totalText.text = _total.ToString();
        _lastHitText.text = "+" + points;
    }

    public void ResetScore()
    {
        _total = 0;
        _totalText.text = "0";
        _lastHitText.text = "";
    }
}