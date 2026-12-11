using UnityEngine;

public class Damage : MonoBehaviour
{
    [SerializeField] private PlayerMovement player;
    public CHealth health;

    [Header("knockback settings")]
    public float knockbackDuration = 0.2f;
    public float knockbackForce = 15f;


    private void OnEnable()
    {
        health.OnDamaged += HandleDamage;
        health.OnDeath += HandleDeath;
    }


    private void OnDisable()
    {
        health.OnDamaged -= HandleDamage;
        health.OnDeath -= HandleDeath;
    }


    void HandleDamage(Vector2 sourcePosition)
    {
        int knockbackDir = 0;
        knockbackDir = transform.position.x > sourcePosition.x ? 1 : -1;

        player.damagedState.SetParameters(knockbackDir);
        player.ChangeState(player.damagedState);
    }


    void HandleDeath(Vector2 sourcePosition)
    {
        int knockbackDir = 0;
        knockbackDir = transform.position.x > sourcePosition.x ? 1 : -1;

        player.deathState.SetPerameters(knockbackDir);
        player.ChangeState(player.deathState);
    }

}
