
using UnityEngine;

public class WeaponsPickup : MonoBehaviour
{
    // Name of the weapon being collected
    [SerializeField] private string weaponName = "Sword";

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the player touched the weapon
        if (other.CompareTag("Player"))
        {
            // Find the inventory on the player
            WeaponInventory inventory =
                other.GetComponent<WeaponInventory>();

            // Make sure the player has an inventory
            if (inventory != null)
            {
                // Add the weapon to the inventory
                inventory.AddWeapon(weaponName);

                // Confirm collection
                Debug.Log("Collected weapon: " + weaponName);

                // Remove the weapon pickup
                Destroy(gameObject);
            }
            else
            {
                Debug.LogWarning(
                    "Player does not have a WeaponInventory component!"
                );
            }
        }
    }
}
