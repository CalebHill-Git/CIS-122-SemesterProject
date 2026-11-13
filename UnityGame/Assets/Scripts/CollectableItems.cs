
using UnityEngine;

public class CollectableItems : MonoBehaviour
{
    // Reference to the CoinManager script.
    public CoinManager coinManager;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the player touched the coin.
        if (other.CompareTag("Player"))
        {
            // Add one coin to the player's total.
            coinManager.AddCoin();

            // Display a confirmation message in the Console.
            Debug.Log("Coin collected!");

            // Remove the coin from the scene.
            Destroy(gameObject);
        }
    }
}
