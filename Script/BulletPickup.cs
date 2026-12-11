using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletPickup : MonoBehaviour
{
    public int bulletAmount = 5; // how many bullets this pickup gives

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement player = other.GetComponent<PlayerMovement>();
            if (player != null)
            {
                player.CollectBullet(bulletAmount);
                Destroy(gameObject); // remove pickup after collected
            }
        }
    }
}
