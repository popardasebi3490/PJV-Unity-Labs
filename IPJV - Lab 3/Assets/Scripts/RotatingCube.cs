using UnityEngine;

public class RotatingCube : MonoBehaviour
{
    [SerializeField, Range(1f, 360f)] // viteza in grade pe secunda 
    private float rotationSpeed = 90f;

    void Start()
    {
        transform.localRotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
    }

    void Update() => transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
}
