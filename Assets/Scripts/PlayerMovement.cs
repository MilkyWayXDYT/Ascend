using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Tooltip("Скорость передвижения")]
    [SerializeField] private float moveSpeed = 2f;

    private CharacterController playerController;
    private Vector2 moveInput;

    private void Start()
    {
        playerController = GetComponent<CharacterController>();
    }

    public void OnMovement(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
        Debug.Log(context.ReadValue<Vector2>());
    }

    private void Update()
    {
        Vector3 move = new Vector3(moveInput.x, 0, moveInput.y).normalized;

        playerController.Move(move * moveSpeed * Time.deltaTime);
    }
}
