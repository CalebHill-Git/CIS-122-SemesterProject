using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerDeath : MonoBehaviour
{
    // Reference to the player's existing health component.
    private CHealth playerHealth;

    // Prevents the death method from running multiple times.
    private bool isDead = false;

    private void Awake()
    {
        playerHealth = GetComponent<CHealth>();
    }

    private void OnEnable()
    {
        // Listen for the death event.
        playerHealth.OnDeath += Die;
    }

    private void OnDisable()
    {
        // Stop listening when the object is disabled.
        playerHealth.OnDeath -= Die;
    }

    private void Die()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;

        Debug.Log("Player died!");

        // Restart the current level.
        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name);
    }
}
