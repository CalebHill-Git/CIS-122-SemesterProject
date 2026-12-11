//written by Chase Pangburn
using UnityEngine;

public class MeleeAttackState : State
{
    protected override string AnimBoolName => "isAttacking";
    public MeleeAttackState(Enemy enemy) : base(enemy)
    {
    }

public override void Enter()
    {
        base.Enter();
        rb.linearVelocity = Vector2.zero;
    }
    
    public override void OnAnimationFinised()
    {
        stateMachine.ChangeState(new IdleState(enemy));
    }
}

    
