using UnityEngine;
using UnityEngine.InputSystem;

public class CameraLook : MonoBehaviour
{
    public float sensitivity = 0.15f;

    private float rotationX;
    private float rotationY;

    void Start()
    {
        Vector3 angles = transform.localEulerAngles;
        rotationX = angles.x;
        rotationY = angles.y;

        if (rotationX > 180f)
            rotationX -= 360f;

        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if (Mouse.current != null)
        {
            Vector2 mouseDelta = Mouse.current.delta.ReadValue();

            rotationY += mouseDelta.x * sensitivity;
            rotationX -= mouseDelta.y * sensitivity;

            rotationX = Mathf.Clamp(rotationX, -85f, 85f);

            transform.localRotation = Quaternion.Euler(rotationX, rotationY, 0f);
        }

        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
        }
    }
}