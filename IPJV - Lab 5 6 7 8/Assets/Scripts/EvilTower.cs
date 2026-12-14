using UnityEngine;
using System.Collections.Generic;
using UnityEditor;
using Mono.Cecil.Cil;

[RequireComponent(typeof(Character))]
public class EvilTower : MonoBehaviour
{
    [SerializeField] private int healthDecrease = 30;
    [SerializeField] private float impulseStrength = 10.0f;
    [SerializeField] private float rotationSpeed = 90.0f;
    [SerializeField] Canon canon;

    Character character;
    private List<PlayerCharacterController> players = new();


    void OnCollisionEnter(Collision collision)
    {
        var character = collision.gameObject.GetComponent<Character>();
        if (character == null)
        {
            return;
        }

        character.Health -= healthDecrease;

        var rb = collision.gameObject.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(-collision.contacts[0].normal * impulseStrength, ForceMode.Impulse);
        }
    }

    void OnTriggerEnter(Collider collider)
    {
        var playerChracter = collider.gameObject.GetComponent<PlayerCharacterController>();
        if (playerChracter == null)
        {
            return;
        }


        if (players.Contains(playerChracter))
        {
            return;
        }

        players.Add(playerChracter);
    }

    void OnTriggerExit(Collider collider)
    {
        var playerChracter = collider.gameObject.GetComponent<PlayerCharacterController>();
        if (playerChracter == null)
        {
            return;
        }

        if (!players.Contains(playerChracter))
        {
            return;
        }

        players.Remove(playerChracter);
    }

    void Start() => character = GetComponent<Character>();

    void Update()
    {
        if (character.Dead)
        {
            if (canon)
            {
                canon.Shooting = false;
            }
            return;
        }

        var gotPlayers = players.Count >= 1;

        if (canon != null)
        {
            canon.Shooting = gotPlayers;
        }

        if (!gotPlayers) return;

        var closestPlayer = players[0]; // TODO: Search for the closest player

        var currentRotation = transform.rotation;
        var targetRotation = Quaternion.LookRotation((closestPlayer.transform.position - transform.position).normalized, Vector3.up);

        var newRotation = Quaternion.RotateTowards(currentRotation, targetRotation, rotationSpeed * Time.deltaTime);
        transform.rotation = newRotation;
    }
}
