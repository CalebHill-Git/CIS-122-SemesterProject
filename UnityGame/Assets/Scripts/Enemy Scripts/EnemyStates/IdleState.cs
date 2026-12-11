//written by Chase Pangburn
using UnityEngine;

public class IdleState : State
{
    private Transform target;
    protected override string AnimBoolName => "isIdling";
    public IdleState(Enemy enemy) : base(enemy)
    {
    }


    public override void Enter()
    {
        base.Enter();
        rb.linearVelocity = Vector2.zero;
    }

    public override void FixedUpdate()
    {
        //1. Check for a target
        target = senses.GetChaseTarget();
        enemy.CurrentTarget = target;

        if (!target)
        {
            stateMachine.ChangeState(new PatrolState(enemy));
            return;
        }
        //Facing the target
        enemy.FaceTarget(target);

        
        //2. Check if we are in melee range
        if (senses.IsInMeleeRange(target) && combat.CanMeleeAttack())
        {
            stateMachine.ChangeState(new MeleeAttackState(enemy));
            return;
        }

        //3. Check if we are in ranged attack range
        if (senses.IsInShootingRange(target) && combat.CanRangedAttack())
        {
            stateMachine.ChangeState(new RangedAttackState(enemy));
            return;
        }

        //4. Check if we have reached our target
        float distance = Mathf.Abs(target.position.x - enemy.transform.position.x);
        if (distance <= config.turnThreshold)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        //5. Check for obstacles
        if (senses.IsHittingWall() || senses.IsAtCliff())
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        //6. We have a target, we have not reached it, there are no obstacles, so we can chase it
        stateMachine.ChangeState(new ChaseState(enemy));

    }
}
