using UnityEngine;

public class CrystalPickup : MonoBehaviour
{
    public string crystalType = "Blue";             //set in the Inspector: Blue, Red, etc.

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;    //only the player can pick it up

        CrystalWallet wallet = other.GetComponentInParent<CrystalWallet>();
        if (wallet != null)
        {
            wallet.AddCrystal(crystalType);         //add it to the Dictionary
            Destroy(gameObject);                    //the crystal disappears
        }
    }
}