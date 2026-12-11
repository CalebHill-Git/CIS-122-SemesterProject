using UnityEngine;
using TMPro;

public class CrystalManager : MonoBehaviour
{
    // Reference to the crystal counter displayed on screen.
    public TMP_Text crystalCounterText;

    // Keeps track of the number of collected crystals.
    private int crystalCount = 0;

    // Allows other scripts to read the crystal count.
    public int CrystalCount => crystalCount;

    // Displays the initial crystal count.
    void Start()
    {
        UpdateCounter();
    }

    // Increases the crystal count by one.
    public void AddCrystal()
    {
        crystalCount++;
        UpdateCounter();
    }

    // Updates the TextMeshPro counter.
    void UpdateCounter()
    {
        crystalCounterText.text = "Crystals: " + crystalCount;
    }
}