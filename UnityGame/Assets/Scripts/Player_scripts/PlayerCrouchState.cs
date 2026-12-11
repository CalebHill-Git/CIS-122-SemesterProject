using UnityEngine;

public class PlayerCrouchState : PlayerState        // made by Caleb Hill
{
    public PlayerCrouchState(PlayerMovement player) : base(player) { }


    public override void Enter()
    {
        base.Enter();

        anim.SetBool("isCrouching", true);
        player.SetColliderSlide();
    }

    public override void Update()
    {                                           
        base.Update();

        if (JumpPressed)                    //allows for the changing of states
        {
            player.ChangeState(player.jumpState);
        }
        else if(MoveInput.y > -.1f && !player.CheckForCeiling())    // auto goes to idle if stop crouching and there is space
        {
            player.ChangeState(player.idleState);
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();                // allows for crouchwalking even though we dont have an animation for it
        if(Mathf.Abs(MoveInput.x) > .1f)
        {
            rb.linearVelocity = new Vector2(player.facingDirection * player.speed, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }

    public override void Exit()
    {
        base.Exit();

        anim.SetBool("isCrouching", false);
        player.SetColliderNormal();
    }
}
