using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Tooltip("Скорость передвижения")]
    [SerializeField] private float moveSpeed = 2f;

    [Tooltip("Гравитация")]
    [SerializeField] private float gravity = -20f;

    [Tooltip("Сила прыжка")]
    [SerializeField] private float jumpForce = 5f;

    [Tooltip("Скорость бега")]
    [SerializeField] private float runSpeed = 10f;

    private CharacterController playerController;
    private Vector2 moveInput;

    private float verticalVelocity;

    private bool inJump = false;
    private bool isRunning = false;

    private void Start()
    {
        playerController = GetComponent<CharacterController>();
    }

    public void OnMovement(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed && playerController.isGrounded)
            inJump = true;
    }

    public void OnRun(InputAction.CallbackContext context)
    {
        if (context.performed)
            isRunning = true;
        else if (context.canceled)
            isRunning = false;
    }

    private void Update()
    {
        Vector3 move = moveInput.x * transform.right + moveInput.y * transform.forward;

        float currentSpeed = isRunning ? runSpeed : moveSpeed;
        Debug.Log(currentSpeed);
        move = Vector3.ClampMagnitude(move, 1f) * currentSpeed;

        if (playerController.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        if (inJump)
        {
            verticalVelocity = jumpForce;
            inJump = false;
        }

        verticalVelocity += gravity * Time.deltaTime;
        move.y = verticalVelocity;

        playerController.Move(move * Time.deltaTime);
    }
}
