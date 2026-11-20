using UnityEngine;

public class Combat : MonoBehaviour
{
    [Header("Attack Settings")]
    public int damage;
    public float attackRadius = .5f;
    public float attackCooldown;
    public Transform attackPoint;
    public LayerMask enemyLayer;
    public Animator hitFX;

    public PlayerMovement player;

    public bool canAttack => Time.time >= nextAttackTime;
    private float nextAttackTime;

    public void AttackAnimationFInished()
    {
        player.AttackAnimationFinished();
    }

    public void Attack()
    {
        if (!canAttack)
            return;

        nextAttackTime = Time.time + attackCooldown;

        Collider2D enemy = Physics2D.OverlapCircle(attackPoint.position, attackRadius, enemyLayer);

        if (enemy != null)
        {
            hitFX.Play("HitFX");
            enemy.gameObject.GetComponent<CHealth>().ChangeHealth(-damage, attackPoint.position);
        }
    }
}
