using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class SpellInventory : MonoBehaviour
{
    public int maxSlots = 3;                                   //the player only has 3 spell slots
    public List<string> spellSlots = new List<string>();       //the List data structure, shows up in the Inspector

    void Update()
    {
        if (Keyboard.current == null) return;                  //safety check in case no keyboard is found

        if (Keyboard.current.digit1Key.wasPressedThisFrame) AddSpell("Heal");
        if (Keyboard.current.digit2Key.wasPressedThisFrame) AddSpell("Double Jump");
        if (Keyboard.current.digit3Key.wasPressedThisFrame) AddSpell("Fireball");
        if (Keyboard.current.rKey.wasPressedThisFrame) RemoveLastSpell();
        if (Keyboard.current.iKey.wasPressedThisFrame) PrintSlots();
    }

    public bool HasSpell(string spellName)                     //other scripts ask the List if a spell is equipped
    {
        return spellSlots.Contains(spellName);
    }

    public bool IsFull()                                       //the chest asks this before handing out an item
    {
        return spellSlots.Count >= maxSlots;
    }

    public bool AddSpell(string spellName)                     //adds a spell if there is room and it isn't already equipped
    {
        if (IsFull())
        {
            Debug.Log("Slots full!");
            return false;
        }
        if (spellSlots.Contains(spellName))
        {
            Debug.Log(spellName + " is already equipped");
            return false;
        }
        spellSlots.Add(spellName);
        Debug.Log("Equipped " + spellName);
        return true;
    }

    public void RemoveLastSpell()                              //removes the most recently added spell
    {
        if (spellSlots.Count == 0)
        {
            Debug.Log("No spells to remove");
            return;
        }
        string removed = spellSlots[spellSlots.Count - 1];
        spellSlots.RemoveAt(spellSlots.Count - 1);
        Debug.Log("Removed " + removed);
    }

    public void PrintSlots()                                   //loops through the list and prints every spell
    {
        Debug.Log("Spells equipped: " + spellSlots.Count + "/" + maxSlots);
        for (int i = 0; i < spellSlots.Count; i++)
        {
            Debug.Log("Slot " + (i + 1) + ": " + spellSlots[i]);
        }
    }
}