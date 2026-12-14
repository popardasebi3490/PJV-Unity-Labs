using UnityEngine;

public class TestDetectPlayer : MonoBehaviour
{
    [SerializeField, Min(0.01f)] private float radius = 10.0f;
    [SerializeField] private Transform player;

    private bool enteredOnce = false;

    void OnDrawGizmos()
    {
        if (!enabled) return;
        
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radius);
    }

    void Update()
    {
        if (Vector3.Distance(transform.position, player.position) < radius && !enteredOnce)
        {
            Debug.Log("You are close!");
            enteredOnce = true;
        }
    }
}
