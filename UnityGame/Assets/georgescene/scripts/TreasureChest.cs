using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class TreasureChest : MonoBehaviour
{
    public List<string> lootTable = new List<string> { "Heal", "Double Jump", "Fireball" };   //spells the chest can give (a List)

    private SpellInventory playerInventory;     //filled in when the player walks into the chest
    private bool playerInRange = false;         //true while the player is standing in the chest trigger
    private bool opened = false;                //so the chest can only be opened once
    private SpriteRenderer sr;                  //used to change the chest color when opened

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void OnTriggerEnter2D(Collider2D other)     //runs when something enters the chest's trigger box
    {
        if (!other.CompareTag("Player")) return;    //ignore anything that is not the player

        playerInRange = true;
        playerInventory = other.GetComponentInParent<SpellInventory>();   //find the SpellInventory on the player
        Debug.Log("Player is near the chest. Press E. SpellInventory found: " + (playerInventory != null));
    }

    void OnTriggerExit2D(Collider2D other)      //runs when the player walks away
    {
        if (!other.CompareTag("Player")) return;
        playerInRange = false;
        Debug.Log("Player left the chest.");
    }

    void Update()
    {
        if (!playerInRange || opened) return;   //only react if the player is close and the chest is still closed

        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            OpenChest();
        }
    }

    void OpenChest()
    {
        if (playerInventory == null)
        {
            Debug.LogWarning("Chest cannot give a spell: the Player has no SpellInventory script on it!");
            return;
        }

        string spell = lootTable[Random.Range(0, lootTable.Count)];   //pick a random spell from the list
        playerInventory.AddSpell(spell);                              //give it to the player
        Debug.Log("Chest opened! You got: " + spell);
        playerInventory.PrintSlots();                                 //show the player's slots in the Console

        opened = true;
        if (sr != null) sr.color = Color.gray;   //turn gray so you can see it was opened
    }
}