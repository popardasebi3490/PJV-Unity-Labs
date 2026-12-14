using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

[RequireComponent(typeof(NavMeshAgent))]
public class PlayerController : MonoBehaviour
{
    [Header("Cameras")]
    [SerializeField] Camera topDownCamera;
    [SerializeField] Camera thirdPersonCamera;

    [Header("Movement Settings")]
    [SerializeField] float reachTargetRadius = 0.5f;
    [SerializeField] LayerMask groundLayers = -1;
    [SerializeField] float thirdPersonSpeed = 3.0f;
    [SerializeField] float rotationSpeed = 5.0f;

    [Header("Attack Settings")]
    [SerializeField] ParticleSystem attackParticles;
    [SerializeField] float attackRadius = 2.0f;
    [SerializeField] LayerMask enemyLayers = -1;
    [SerializeField] int attackDamage = 50;
    [SerializeField] float attackCooldown = 0.8f;

    [Header("Stats & State")]
    [SerializeField] int experiencePoints = 0;
    [SerializeField] bool isThirdPerson = false;

    NavMeshAgent navMeshAgent;
    Vector2 screenPosition;
    Vector2 moveInput;
    Vector3 targetDestination;
    bool goingToDestination;
    float lastAttackTime = -Mathf.Infinity;

    Vector3 PlaneNormal => Vector3.up;

    void Awake()
    {
        UpdateCameraState();
    }

    void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (!isThirdPerson)
        {
            HandleTopDownMovement();
        }
        else
        {
            HandleThirdPersonMovement();
        }
    }

    private void HandleTopDownMovement()
    {
        if (!goingToDestination) return;

        navMeshAgent.SetDestination(targetDestination);

        var projectedTarget = Vector3.ProjectOnPlane(targetDestination, PlaneNormal);
        var projectedCharacter = Vector3.ProjectOnPlane(transform.position, PlaneNormal);

        if (Vector3.Distance(projectedTarget, projectedCharacter) <= reachTargetRadius)
        {
            goingToDestination = false;
        }
    }

    private void HandleThirdPersonMovement()
{
    if (Mathf.Abs(moveInput.x) > 0.01f)
    {
        transform.Rotate(Vector3.up, moveInput.x * rotationSpeed * 30f * Time.deltaTime);
    }

    if (Mathf.Abs(moveInput.y) > 0.01f)
    {
        Vector3 moveDirection = transform.forward * moveInput.y;
        navMeshAgent.Move(moveDirection * thirdPersonSpeed * Time.deltaTime);
    }
}

    public void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    public void OnClickPosition(InputAction.CallbackContext context)
    {
        if (isThirdPerson) return;
        if (!context.performed) return;
        if (!context.ReadValueAsButton()) return;

        var ray = topDownCamera.ScreenPointToRay(screenPosition);

        if (Physics.Raycast(ray, out var hitInfo, 100.0f, groundLayers))
        {
            targetDestination = hitInfo.point;
            goingToDestination = true;
        }
    }

    public void OnScreenPosition(InputAction.CallbackContext context)
    {
        screenPosition = context.ReadValue<Vector2>();
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        if (!context.ReadValueAsButton()) return;

        if (Time.time < lastAttackTime + attackCooldown) return;
        lastAttackTime = Time.time;

        if (attackParticles != null)
        {
            attackParticles.Play();
        }

        EnemyHealth[] enemies = FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None);

        foreach (var enemy in enemies)
        {
            if (Vector3.Distance(transform.position, enemy.transform.position) <= attackRadius)
            {
                enemy.TakeHit(attackDamage);
            }
        }
    }

    public void OnChangeCamera(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        if (!context.ReadValueAsButton()) return;

        isThirdPerson = !isThirdPerson;
        goingToDestination = false;

        if (navMeshAgent != null && navMeshAgent.hasPath)
        {
            navMeshAgent.ResetPath();
        }

        UpdateCameraState();
    }

    private void UpdateCameraState()
    {
        if (topDownCamera != null)
        {
            topDownCamera.gameObject.SetActive(!isThirdPerson);
        }

        if (thirdPersonCamera != null)
        {
            thirdPersonCamera.gameObject.SetActive(isThirdPerson);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, attackRadius);
    }

    public void AddExperience(int points)
    {
        experiencePoints += points;
        Debug.Log($"Experience points: {experiencePoints}");
    }
}