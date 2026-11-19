
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class WeaponInventoryUI : MonoBehaviour
{
    // The inventory menu panel
    [SerializeField] private GameObject inventoryPanel;

    // Text that displays collected weapons
    [SerializeField] private TextMeshProUGUI weaponListText;

    // Reference to the player's inventory
    [SerializeField] private WeaponInventory weaponInventory;

    // Hide the menu when the game starts
    private void Start()
    {
        inventoryPanel.SetActive(false);
    }

    // Check for the I key every frame
    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.iKey.wasPressedThisFrame)
        {
            // Open or close the inventory menu
            bool isOpen = !inventoryPanel.activeSelf;
            inventoryPanel.SetActive(isOpen);

            // Refresh the displayed weapons
            if (isOpen)
            {
                UpdateInventoryDisplay();
            }
        }
    }

    // Update the inventory text
    public void UpdateInventoryDisplay()
    {
        weaponListText.text = weaponInventory.GetWeaponList();
    }
}


