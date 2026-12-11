using UnityEngine;

public class HealthPotion : MonoBehaviour
{
    // Amount of health restored by the potion.
    [SerializeField] private int healAmount = 25;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the player touched the potion.
        if (other.CompareTag("Player"))
        {
            // Find the player's existing health component.
            CHealth playerHealth = other.GetComponent<CHealth>();

            // Make sure the player has a health component.
            if (playerHealth != null)
            {
                // Only heal if the player is injured and alive.
                if (playerHealth.health > 0 &&
                    playerHealth.health < playerHealth.maxHealth)
                {
                    // Restore the player's health.
                    playerHealth.ChangeHealth(
                        healAmount, transform.position);

                    // Display the updated health in the Console.
                    Debug.Log("Health potion collected!");
                    Debug.Log("Current health: " + playerHealth.health);

                    // Remove the potion from the scene.
                    Destroy(gameObject);
                }
            }
        }
    }
}
