using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    // Reference to the player's health component.
    public CHealth playerHealth;

    // Reference to the health bar slider.
    public Slider healthSlider;

    void Start()
    {
        // Set the minimum and maximum health.
        healthSlider.minValue = 0;
        healthSlider.maxValue = playerHealth.maxHealth;

        // Display the player's current health.
        healthSlider.value = playerHealth.health;
    }

    void Update()
    {
        // Keep the health bar updated as health changes.
        healthSlider.value = playerHealth.health;
    }
}
