using UnityEngine;

public class Bomb : MonoBehaviour
{
    [SerializeField] int damage = 20;

    void OnCollisionEnter(Collision collision)
    {
        var player = collision.transform.GetComponent<PlayerCharacterController>();
        if(player == null) return;

        var character = collision.transform.GetComponent<Character>();
        if (character == null) return;

        character.Health -= damage;       
        Destroy(gameObject);
    }
}
