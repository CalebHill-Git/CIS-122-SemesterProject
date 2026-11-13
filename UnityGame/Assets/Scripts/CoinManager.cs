
using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
    // Stores a reference to the TextMeshPro text displayed on the screen.
    public TMP_Text coinCounterText;

    // Keeps track of how many coins the player has collected.
    // It starts at zero.
    private int coinCount = 0;

    // Start() runs automatically when the game begins.
    // We call UpdateCounter() to display the initial coin total.
    void Start()
    {
        UpdateCounter();
    }

    // AddCoin() is called whenever the player collects a coin.
    // It increases the coin total by one and updates the UI.
    public void AddCoin()
    {
        coinCount++;
        UpdateCounter();
    }

    // UpdateCounter() changes the TextMeshPro text
    // to show the player's current coin total.
    void UpdateCounter()
    {
        coinCounterText.text = "Coins: " + coinCount;
    }
}

