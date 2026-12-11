using UnityEngine;

public class PistolPickup : MonoBehaviour
{
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && Input.GetKeyDown(KeyCode.F))
        {
            PlayerMovement player = other.GetComponent<PlayerMovement>();
            if (player != null)
            {
                player.EquipPistol();   // now matches your PlayerMovement script
                Destroy(gameObject);    // remove pistol from box
            }
        }
    }
}
