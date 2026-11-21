using UnityEngine;
using UnityEngine.UI;

public class HandednessPanel : MonoBehaviour
{
    [SerializeField] private Button _rightHandButton;
    [SerializeField] private Button _leftHandButton;

    private void Awake()
    {
        _rightHandButton.onClick.AddListener(() =>
    HandPreference.Set(DominantHand.Right));

        _leftHandButton.onClick.AddListener(() =>
            HandPreference.Set(DominantHand.Left));
    }
}