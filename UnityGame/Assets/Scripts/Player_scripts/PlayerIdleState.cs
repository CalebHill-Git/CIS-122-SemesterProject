using UnityEngine;

public class PlayerIdleState : PlayerState          //made by Caleb Hill
{

    public PlayerIdleState(PlayerMovement player) : base(player) { }
    public override void Enter()
    {
        anim.SetBool("isIdle", true);
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }

    public override void Update()                      //everything generally goes back to idle or walking so these are conditions that activate other states
    {
        base.Update();

        if (SpellcastPressed && magic.CanCast)
        {
            player.ChangeState(player.spellcastState);
        }
        else if (AttackPressed && combat.canAttack)
        {
            player.ChangeState(player.attackState);
        }
        else if (JumpPressed)
        {
            JumpPressed = false;
            player.ChangeState(player.jumpState);
        }
        else if (Mathf.Abs(MoveInput.x) > .1f)
        {
            player.ChangeState(player.moveState);
        }
        else if (MoveInput.y < -.1f)
        {
            player.ChangeState(player.crouchState);
        }
    }


    public override void Exit()
    {
        anim.SetBool("isIdle", false);
    }
}
