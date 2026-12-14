using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

[RequireComponent(typeof(Rigidbody))]
public class PlayerCharacterController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float maxSpeed = 10.0f;
    [SerializeField] private float maxAcceleration = 10.0f;
    [SerializeField] private float runFactor = 2.0f;
    [SerializeField] private float jumpForce = 5.0f;
    [SerializeField] private Transform playerInputSpace;
    [SerializeField] private Transform characterTransform;
    [SerializeField] private Animator animator;

    [Header("Combat & Gun")]
    [SerializeField] private LayerMask shootLayerMask = -1;
    [SerializeField] private float shootDistance = 100.0f;
    [SerializeField] private int shootDamage = 5;
    [SerializeField] private float shootAnimationTime = 0.2f;
    [SerializeField] private float gunAnimationRotationDegrees = 10.0f;
    [SerializeField] private Transform gun;
    [SerializeField, Min(1)] private int maxAmmo = 10;
    [SerializeField] private TMP_Text ammoTextLabel;

    private Rigidbody rb;
    private Vector2 inputDirection = Vector2.zero;
    private Vector3 PlaneNormal => Vector3.up;
    
    private Vector3 InputSpaceRight => playerInputSpace == null 
        ? Vector3.right 
        : Vector3.ProjectOnPlane(playerInputSpace.right, PlaneNormal).normalized;
        
    private Vector3 InputSpaceForward => playerInputSpace == null 
        ? Vector3.forward 
        : Vector3.ProjectOnPlane(playerInputSpace.forward, PlaneNormal).normalized;

    private Vector3 PlaneVelocity => Vector3.ProjectOnPlane(rb.linearVelocity, PlaneNormal);

    private bool isWalking;
    private bool isRunning;
    private bool isGrounded;
    private bool playingShootAnimation;
    private float accumulatedShootAnimationTime;
    private Quaternion initialGunRotation = Quaternion.identity;
    private int ammo;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        
        rb.freezeRotation = true; 

        if (gun != null)
        {
            initialGunRotation = gun.localRotation;
        }

        ammo = maxAmmo;
        UpdateAmmoTextLabel();
    }

    void Update()
    {
        CheckGrounded();

        var planeVelocity = PlaneVelocity.magnitude;
        if (animator != null)
        {
            if (planeVelocity > 0.01f && isWalking && isGrounded)
            {
                animator.SetFloat("WalkingSpeed", planeVelocity * 0.2f);
            }
            animator.SetBool("IsJumping", !isGrounded);
        }

        // Animatia de recul a armei
        if (playingShootAnimation && gun != null)
        {
            accumulatedShootAnimationTime += Time.deltaTime;
            float t = Mathf.Clamp01(accumulatedShootAnimationTime / shootAnimationTime);

            // Sin(t * PI) merge lin de la 0 -> 1 -> 0
            float recoilAngle = Mathf.Lerp(0f, -gunAnimationRotationDegrees, Mathf.Sin(t * Mathf.PI));
            gun.localRotation = initialGunRotation * Quaternion.Euler(recoilAngle, 0f, 0f);

            if (accumulatedShootAnimationTime >= shootAnimationTime)
            {
                playingShootAnimation = false;
                accumulatedShootAnimationTime = 0.0f;
                gun.localRotation = initialGunRotation; // Resetare exacta
            }
        }
    }

    void FixedUpdate()
    {
        var currentVelocity = PlaneVelocity;
        var moveDirection = InputSpaceRight * inputDirection.x + InputSpaceForward * inputDirection.y;
        var targetVelocity = moveDirection * maxSpeed * (isRunning ? runFactor : 1.0f);

        var newVelocity = Vector3.MoveTowards(currentVelocity, targetVelocity, maxAcceleration * Time.fixedDeltaTime);
        var deltaVelocity = newVelocity - currentVelocity;

        var force = (deltaVelocity * rb.mass) / Time.fixedDeltaTime;
        rb.AddForce(force);
    }

    void LateUpdate()
    {
        if (characterTransform != null && InputSpaceForward.sqrMagnitude > 0.001f)
        {
            characterTransform.rotation = Quaternion.LookRotation(InputSpaceForward, PlaneNormal);
        }
    }

    private void CheckGrounded()
    {
        isGrounded = Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, 1.1f);
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        inputDirection = context.ReadValue<Vector2>();
        isWalking = inputDirection.magnitude > Mathf.Epsilon;
        
        if (animator != null)
            animator.SetBool("IsWalking", isWalking);
    }

    public void OnRunning(InputAction.CallbackContext context)
    {
        isRunning = context.ReadValueAsButton();
        
        if (animator != null)
            animator.SetBool("IsRunning", isRunning);
    }

    public void OnShoot(InputAction.CallbackContext context)
    {
        if (!context.started || ammo <= 0)
            return;

        playingShootAnimation = true;
        accumulatedShootAnimationTime = 0.0f;

        Transform shootOrigin = playerInputSpace != null ? playerInputSpace : transform;
        Ray ray = new Ray(shootOrigin.position, shootOrigin.forward);
        
        if (Physics.Raycast(ray, out var hitInfo, shootDistance, shootLayerMask))
        {
            var character = hitInfo.transform.GetComponent<Character>();
            if (character != null)
            {
                character.Health -= shootDamage;
            }
        }

        ammo--;
        UpdateAmmoTextLabel();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.started && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
            
            if (animator != null)
                animator.SetBool("IsJumping", true);
        }
    }

    public void UpdateAmmoTextLabel()
    {
        if (ammoTextLabel == null) return;
        ammoTextLabel.text = "Ammo: " + ammo;
    }
}