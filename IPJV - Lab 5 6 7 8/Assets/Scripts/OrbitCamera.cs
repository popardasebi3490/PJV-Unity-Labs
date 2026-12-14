using UnityEngine;
using UnityEngine.InputSystem;

public class OrbitCamera : MonoBehaviour
{
    [SerializeField]
    private Transform target;
    [SerializeField]
    private float distance = 5.0f;
    [SerializeField]
    private float sensitivity = 0.2f;

    private Vector2 orbitAngles = Vector2.zero;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        var lookRotation = Quaternion.Euler(orbitAngles);
        var lookDirection = lookRotation * Vector3.forward; 
        
        transform.position = target.position - lookDirection * distance;
        transform.rotation = lookRotation;
    }

    public void OnCameraLook(InputAction.CallbackContext context)
    {
        var mouseDelta = context.ReadValue<Vector2>();
        orbitAngles += new Vector2(-mouseDelta.y, mouseDelta.x) * sensitivity;
    }
}
