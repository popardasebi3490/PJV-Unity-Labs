using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class TestPlayerControl : MonoBehaviour
{
    private Vector2 inputDirection = Vector2.zero;
    private CharacterController characterController;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
    }

    void Update()
    {
       var velocity = (Vector3.right * inputDirection.x + Vector3.forward * inputDirection.y) * 10.0f;
       characterController.SimpleMove(velocity);
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        inputDirection = context.ReadValue<Vector2>();
    }
}
