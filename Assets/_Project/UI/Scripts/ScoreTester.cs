using UnityEngine;
using UnityEngine.InputSystem;

public class ScoreTester : MonoBehaviour
{
    void Update()
    {
        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            ScoreEvents.ReportHit(10, Vector3.zero);
        }
    }
}