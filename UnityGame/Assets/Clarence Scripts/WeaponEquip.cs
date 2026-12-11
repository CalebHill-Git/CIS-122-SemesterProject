
using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponEquip : MonoBehaviour
{
    // Reference to the player's weapon inventory.
    [SerializeField] private WeaponInventory weaponInventory;

    // Reference to the original equipped weapon sprite.
    [SerializeField] private GameObject equippedSword;

    // Tracks whether the Demon Wand is equipped.
    private bool isEquipped = false;

    // Allows the Combat script to check if the wand is equipped.
    public bool IsEquipped => isEquipped;

    private void Start()
    {
        // Keep the weapon sprite hidden.
        if (equippedSword != null)
        {
            equippedSword.SetActive(false);
        }
    }

    private void Update()
    {
        // Check whether the player presses E.
        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            // Only allow equipping if the Demon Wand was collected.
            if (weaponInventory.HasWeapon("Demon Wand"))
            {
                // Switch between equipped and unequipped.
                isEquipped = !isEquipped;

                // Display the current equipped status.
                Debug.Log(isEquipped
                    ? "Demon Wand equipped!"
                    : "Demon Wand unequipped!");
            }
            else
            {
                Debug.Log("You must collect the Demon Wand first!");
            }
        }
    }
}