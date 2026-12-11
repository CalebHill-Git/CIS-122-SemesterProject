
using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
    // Stores a reference to the TextMeshPro text displayed on the screen.
    public TMP_Text coinCounterText;

    // Keeps track of how many coins the player has collected.
    private int coinCount = 0;

    // Allows other scripts to read the coin count.
    public int CoinCount => coinCount;

    // Displays the initial coin total.
    void Start()
    {
        UpdateCounter();
    }

    // Increases the coin total by one and updates the UI.
    public void AddCoin()
    {
        coinCount++;
        UpdateCounter();
    }

    // Displays the player's current coin total.
    void UpdateCounter()
    {
        coinCounterText.text = "Coins: " + coinCount;
    }
}

