
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponEquip : MonoBehaviour
{
    // Reference to the player's weapon inventory.
    [SerializeField] private WeaponInventory weaponInventory;

    // The sword displayed in the player's hand.
    [SerializeField] private GameObject equippedSword;

    // Tracks whether the sword is equipped.
    private bool isEquipped = false;

    private void Start()
    {
        // Hide the sword when the game begins.
        equippedSword.SetActive(false);
    }

    private void Update()
    {
        // Check whether the player presses E.
        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            // Only allow equipping if the sword was collected.
            if (weaponInventory.HasWeapon("Sword"))
            {
                // Switch between equipped and unequipped.
                isEquipped = !isEquipped;

                // Show or hide the sword.
                equippedSword.SetActive(isEquipped);

                Debug.Log(isEquipped
                    ? "Sword equipped!"
                    : "Sword unequipped!");
            }
            else
            {
                Debug.Log("You must collect the sword first!");
            }
        }
    }
}
