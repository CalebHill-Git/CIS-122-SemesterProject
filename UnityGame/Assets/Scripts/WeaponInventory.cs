
using System.Collections.Generic;
using UnityEngine;

public class WeaponInventory : MonoBehaviour
{
    // Stores the weapons collected by the player
    private List<string> weapons = new List<string>();

    // Adds a weapon to the inventory
    public void AddWeapon(string weaponName)
    {
        // Check if the player already owns this weapon
        if (!weapons.Contains(weaponName))
        {
            // Add the weapon to the list
            weapons.Add(weaponName);

            // Display a confirmation message
            Debug.Log("Added to inventory: " + weaponName);
        }
        else
        {
            Debug.Log("Already owned: " + weaponName);
        }
    }

    // Checks if a weapon is in the inventory
    public bool HasWeapon(string weaponName)
    {
        return weapons.Contains(weaponName);
    }
    // Returns a formatted list of collected weapons
    public string GetWeaponList()
    {
        // Check whether the inventory is empty
        if (weapons.Count == 0)
        {
            return "No weapons collected.";
        }

        // Create a string to hold the weapon names
        string weaponList = "";

        // Go through every collected weapon
        foreach (string weapon in weapons)
        {
            // Put each weapon on a separate line
            weaponList += "- " + weapon + "\n";
        }

        // Return the completed list
        return weaponList;
    }
}


