using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelComplete : MonoBehaviour
{
    // Reference to Kobolt's health component.
    public CHealth koboltHealth;

    // Reference to the level completion panel.
    public GameObject levelCompletePanel;

    // Name of the next scene.
    public string nextSceneName;

    // Prevents the level from completing twice.
    private bool levelCompleted = false;

    private void Start()
    {
        // Hide the panel when the level starts.
        levelCompletePanel.SetActive(false);

        // Listen for Kobolt's death.
        koboltHealth.OnDeath += CompleteLevel;
    }

    private void CompleteLevel()
    {
        if (levelCompleted)
        {
            return;
        }

        levelCompleted = true;

        // Display the level completion screen.
        levelCompletePanel.SetActive(true);

        // Pause gameplay.
        Time.timeScale = 0f;

        Debug.Log("Level Complete!");
    }

    public void ContinueToNextLevel()
    {
        // Resume gameplay before loading the next scene.
        Time.timeScale = 1f;

        SceneManager.LoadScene(nextSceneName);
    }

    private void OnDestroy()
    {
        // Remove the death event subscription.
        if (koboltHealth != null)
        {
            koboltHealth.OnDeath -= CompleteLevel;
        }
    }
}
