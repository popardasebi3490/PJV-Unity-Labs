using UnityEngine;

public abstract class Collectible : MonoBehaviour
{
    [SerializeField, Range(1f, 720f)] private float rotationSpeed = 180.0f;

    protected abstract void Collect(Character character);

    void OnTriggerEnter(Collider other)
    {
        var character = other.GetComponent<Character>();
        if (character == null)
        {
            return;
        }

        Collect(character);
        Destroy(gameObject);
    }

    void Update()
    {
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    }
}
