using UnityEngine;

public class Combat : MonoBehaviour    //made by Caleb Hill and Clarence Peah
{
    [Header("Attack Settings")]
    public int damage;
    public float attackRadius = .5f;
    public float attackCooldown;
    public Transform attackPoint;
    public LayerMask enemyLayer;
    public Animator hitFX;

    public PlayerMovement player;

    [Header("Demon Wand Settings")]
    public WeaponEquip weaponEquip;
    public GameObject fireballPrefab;
    public int fireballDamage = 15;
    public float fireballSpeed = 10f;
    public float fireballLifetime = 5f;

    public bool canAttack => Time.time >= nextAttackTime;
    private float nextAttackTime;

    public void AnimationFinished()
    {
        player.AnimationFinished();
    }

    public void Attack()
    {
        if (!canAttack)
            return;

        nextAttackTime = Time.time + attackCooldown;

        // Use the fireball if the Demon Wand is equipped.
        if (weaponEquip != null && weaponEquip.IsEquipped)
        {
            ShootFireball();
            return;
        }

        // Original melee attack.
        Collider2D enemy = Physics2D.OverlapCircle(
            attackPoint.position,
            attackRadius,
            enemyLayer
        );

        if (enemy != null)
        {
            hitFX.Play("HitFX");

            enemy.gameObject.GetComponent<CHealth>()
                .ChangeHealth(-damage, attackPoint.position);
        }
    }

    private void ShootFireball()
    {
        // Make sure the projectile prefab is assigned.
        if (fireballPrefab == null)
        {
            Debug.LogWarning("Fireball prefab is not assigned!");
            return;
        }

        // Create the fireball at the player's attack point.
        GameObject fireball = Instantiate(
            fireballPrefab,
            attackPoint.position,
            Quaternion.identity
        );

        // Determine which direction the player is facing.
        float direction = player.facingDirection;

        // Make the fireball face that direction.
        Vector3 scale = fireball.transform.localScale;
        scale.x = Mathf.Abs(scale.x) * -direction;
        fireball.transform.localScale = scale;

        // Set the projectile's damage and lifetime.
        Projectile projectile = fireball.GetComponent<Projectile>();

        projectile.Damage = fireballDamage;
        projectile.Lifetime = fireballLifetime;

        // Launch the fireball horizontally.
        Rigidbody2D rb = fireball.GetComponent<Rigidbody2D>();

        rb.linearVelocity = new Vector2(
            direction * fireballSpeed,
            0f
        );

        Debug.Log("Demon Wand fireball launched!");
    }
}