using UnityEngine;

public class DemonWandUnlock : MonoBehaviour
{
    // References to the existing collectible managers.
    [SerializeField] private CoinManager coinManager;
    [SerializeField] private CrystalManager crystalManager;

    // Reference to the Demon Wand pickup.
    [SerializeField] private GameObject demonWand;

    // Number of collectibles required to unlock the wand.
    [SerializeField] private int requiredCoins = 10;
    [SerializeField] private int requiredCrystals = 3;

    // Prevents the wand from unlocking more than once.
    private bool isUnlocked = false;

    private void Start()
    {
        // Hide the Demon Wand when the game begins.
        demonWand.SetActive(false);
    }

    private void Update()
    {
        // Stop checking once the wand has been unlocked.
        if (isUnlocked)
        {
            return;
        }

        // Check whether both requirements have been met.
        if (coinManager.CoinCount >= requiredCoins &&
            crystalManager.CrystalCount >= requiredCrystals)
        {
            UnlockWand();
        }
    }

    private void UnlockWand()
    {
        // Mark the wand as unlocked.
        isUnlocked = true;

        // Make the Demon Wand appear in the level.
        demonWand.SetActive(true);

        // Confirm that the wand has been unlocked.
        Debug.Log("Demon Wand unlocked!");
    }
}
