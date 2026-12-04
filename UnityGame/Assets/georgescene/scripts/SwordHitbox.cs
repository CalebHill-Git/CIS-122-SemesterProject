using UnityEngine;

public class SwordHitbox : MonoBehaviour
{
    public int damage = 1;                          //damage per hit

    void OnTriggerEnter2D(Collider2D other)         //runs when the sword touches something
    {
        Debug.Log("Sword touched: " + other.gameObject.name);   //TEMP DEBUG: shows what the sword hits

        EnemyHealth enemy = other.GetComponentInParent<EnemyHealth>();   //is it an enemy?
        if (enemy != null)
        {
            enemy.TakeDamage(damage);
        }
        else
        {
            Debug.Log("...but it has no EnemyHealth on it");
        }
    }
}