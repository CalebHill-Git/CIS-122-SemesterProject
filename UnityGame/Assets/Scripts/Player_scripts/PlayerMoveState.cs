using UnityEngine;

public class PlayerMoveState : PlayerState             //made by Caleb Hill
{
    public PlayerMoveState(PlayerMovement player) : base(player) { }


    public override void Enter()
    {
        base.Enter();
        anim.SetBool("isWalking", true);
    }

    public override void Update()
    {
        base.Update();
        if (SpellcastPressed && magic.CanCast)                //everything generally goes back to idle or walking so these are conditions that activate other states
        {
            player.ChangeState(player.spellcastState);
        }
        else if (AttackPressed && combat.canAttack)
        {
            player.ChangeState(player.attackState);
        }
        else if (JumpPressed)
        {
            player.ChangeState(player.jumpState);
        }
        else if ((Mathf.Abs(MoveInput.x) < .1f))
        {
            player.ChangeState(player.idleState);
        }

        else if (player.isGrounded && Mathf.Abs(MoveInput.x) > .1f && MoveInput.y < -.1f)
        {
            player.ChangeState(player.slideState);
        }

    }

    public override void FixedUpdate()                      // makes the player move in a direction
    {
        base.FixedUpdate();

        float speed = player.speed;
        rb.linearVelocity = new Vector2(speed * player.facingDirection, rb.linearVelocity.y);
    }

    public override void Exit()
    {
        base.Exit();
        anim.SetBool("isWalking", false);
    }

}

