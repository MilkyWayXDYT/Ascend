using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLook : MonoBehaviour
{
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float mouseSensitivity = 50f;
    [SerializeField] private float gamepadSensitivity = 200f;

    private Vector2 rotateInput;
    private float xRotation = 0f;

    private float inputSensitivity;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void OnCameraRotate(InputAction.CallbackContext context)
    {
        rotateInput = context.ReadValue<Vector2>();
        if (context.control.device.displayName == "Mouse")
            inputSensitivity = mouseSensitivity;
        else
            inputSensitivity = gamepadSensitivity;
        Debug.Log(inputSensitivity);
    }

    public void OnPause(InputAction.CallbackContext context)
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Update()
    {
        float mouseX = rotateInput.x * inputSensitivity * Time.deltaTime;
        float mouseY = rotateInput.y * inputSensitivity * Time.deltaTime;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);

        cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        transform.Rotate(Vector3.up * mouseX);
    }
}
