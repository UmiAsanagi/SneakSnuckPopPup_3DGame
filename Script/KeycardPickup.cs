using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyCardPickup : MonoBehaviour
{
    public GameEnding gameEnding; // assign GameEnding object in Inspector

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Increase player’s keycard count
            PlayerMovement pc = other.GetComponent<PlayerMovement>();
            pc.keyCards++;

            // Enable the escape zone collider
            gameEnding.exitZoneCollider.enabled = true;

            // Destroy the keycard object
            Destroy(gameObject);
        }
    }
}
