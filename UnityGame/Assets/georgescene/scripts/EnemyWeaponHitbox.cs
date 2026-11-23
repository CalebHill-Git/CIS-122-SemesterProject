using UnityEngine;

public class EnemyWeaponHitbox : MonoBehaviour
{
    public int damage = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHealth player = other.GetComponentInParent<PlayerHealth>();   //did we hit the player?
        if (player != null)
        {
            player.TakeDamage(damage);
        }
    }
}