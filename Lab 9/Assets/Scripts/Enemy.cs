using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class Enemy : MonoBehaviour
{
    [SerializeField] Transform[] waypoints;
    [SerializeField] float reachWaypointRadius = 0.5f;

    NavMeshAgent navMeshAgent;
    int targetWaypoint = 0;
    Vector3 PlaneNormal => Vector3.up;
    bool isPlayerInRange = false;
    Transform playerTransform;

        void Start()
    {
        navMeshAgent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (isPlayerInRange && playerTransform != null)
        {
            navMeshAgent.SetDestination(playerTransform.position);
        }
        else
        {
            MoveToWaypoint();
        }
    }

    private void MoveToWaypoint()
    {
        if (waypoints.Length <= 0)
            return;

        var targetPosition = waypoints[targetWaypoint].position;
        navMeshAgent.SetDestination(targetPosition);

        var targetProjected = Vector3.ProjectOnPlane(targetPosition, PlaneNormal);
        var characterProjected = Vector3.ProjectOnPlane(transform.position, PlaneNormal);

        if (Vector3.Distance(targetProjected, characterProjected) < reachWaypointRadius)
        {
            targetWaypoint++;
            if (targetWaypoint >= waypoints.Length)
                targetWaypoint = 0;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            playerTransform = other.transform;
            isPlayerInRange = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            playerTransform = null;
            isPlayerInRange = false;
        }
    }
}
