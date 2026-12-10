using UnityEngine;

public class ClarenceCrystalPickup : MonoBehaviour
{
    public CrystalManager crystalManager;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Identify what touched the crystal.
        Debug.Log(gameObject.name + " touched by "
            + other.gameObject.name + " | Tag: "
            + other.tag);

        if (other.CompareTag("Player"))
        {
            crystalManager.AddCrystal();

            Debug.Log(gameObject.name + " collected!");

            Destroy(gameObject);
        }
    }
}