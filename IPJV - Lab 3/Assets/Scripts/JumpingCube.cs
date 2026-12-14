using UnityEngine;

public class JumpingCube : MonoBehaviour
{
    [SerializeField]
    private float jumpForce = 10f;

    private const float gravity = 9.81f;
    private const float collisionBias = 0.01f;
    float initialHeight;
    private Vector3 upDirection = Vector3.up;
    private Vector3 velocity;

    void Start() { 
        Jump(Random.value); // Random.value da valori intre 0 si 1
        initialHeight = Vector3.Dot(transform.localPosition, upDirection); // merge pe toate axele, nu doar pe y
    }

    void Update()
    {
        velocity -= gravity * Time.deltaTime * upDirection;
        transform.Translate(velocity * Time.deltaTime, Space.Self);

        float currentHeight = Vector3.Dot(transform.localPosition, upDirection);
        if (currentHeight < initialHeight)
        {
            Jump();
            transform.localPosition += upDirection * ((initialHeight - currentHeight) + collisionBias); // 0.01f sa fim deasupra inaltimii initiale sa nu se intre iar pe if
        }
    }

    void Jump(float intensity = 1.0f) => velocity = jumpForce * intensity * upDirection;
}
