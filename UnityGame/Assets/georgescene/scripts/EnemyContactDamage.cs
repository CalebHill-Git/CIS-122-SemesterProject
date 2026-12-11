using UnityEngine;

public class EnemyContactDamage : MonoBehaviour
{
    public int damage = 1;                          //damage when the enemy touches the player

    void OnCollisionStay2D(Collision2D col)         //runs while the enemy is touching something
    {
        PlayerHealth player = col.gameObject.GetComponentInParent<PlayerHealth>();
        if (player != null)
        {
            player.TakeDamage(damage);
        }
    }
}