//written by Chase Pangburn
using System.Numerics;
using UnityEngine;

public class Enemy_Senses : MonoBehaviour
{
    [SerializeField] private Enemy enemy;
    [SerializeField] private EnemyConfig config;

    [SerializeField] private Transform groundCheck;

    [SerializeField] private Transform[] wallCheck;
    [SerializeField] private Transform attackPoint;



    public bool IsAtCliff()
    {
        return !Physics2D.Raycast(groundCheck.position, UnityEngine.Vector2.down, config.groundCheckDistance, config.groundLayer);
    }
    public bool IsHittingWall()
    {
        Enemy enemyComponent = enemy != null ? enemy : GetComponent<Enemy>();
        if (enemyComponent == null || config == null || wallCheck == null)
        {
            return false;
        }

        UnityEngine.Vector2 dir = UnityEngine.Vector2.right * enemyComponent.FacingDirection;
        foreach (Transform check in wallCheck)
        {
            if (check == null)
            {
                continue;
            }

            bool isHittingWall = Physics2D.Raycast(check.position, dir, config.wallCheckDistance, config.wallLayer);
            if (isHittingWall)
            {
                return true;
            }
        }
        return false;
    }

    public Transform GetChaseTarget()
    {
        Collider2D hit = Physics2D.OverlapCircle(attackPoint.position, config.chaseRange, config.targetLayer);
        if (!hit)
        {
            return null;
        }

        PlayerMovement player = hit.GetComponent<PlayerMovement>();
        if(player.currentState == player.deathState)
        {
            return null;
        }

        return hit.transform;
    }

    public bool IsInMeleeRange(Transform target)
    {
        if(!target)
        {
            return false;
        }
        float distance = UnityEngine.Vector2.Distance(attackPoint.position, target.position);
        return distance <= config.meleeRange;
    }

    public bool IsInShootingRange(Transform target)
    {
        if (!target)
        {
            return false;
        }
        float distance = UnityEngine.Vector2.Distance(attackPoint.position, target.position);
        return distance <= config.rangedRange;
    }

    private void OnDrawGizmosSelected()
    {
        Enemy enemyComponent = enemy != null ? enemy : GetComponent<Enemy>();
        if (config == null)
        {
            return;
        }

        //GroundCheck
        if (groundCheck != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(groundCheck.position, groundCheck.position + UnityEngine.Vector3.down * config.groundCheckDistance);
        }

        //WallCheck
        if (wallCheck != null)
        {
            Gizmos.color = Color.blue;
            int facingDirection = enemyComponent != null ? enemyComponent.FacingDirection : 1;
            UnityEngine.Vector3 dir = UnityEngine.Vector3.right * facingDirection;
            foreach (Transform check in wallCheck)
            {
                if (check != null)
                {
                    Gizmos.DrawLine(check.position, check.position + dir * config.wallCheckDistance);
                }
            }
        }

        //ChaseCheck
        if (attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, config.chaseRange);

            //MeleeCheck
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(attackPoint.position, config.meleeRange);

            //RangedCheck
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(attackPoint.position, config.rangedRange);
        }
    }
}
