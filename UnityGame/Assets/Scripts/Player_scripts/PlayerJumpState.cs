using UnityEngine;

public class PlayerJumpState : PlayerState             //made by Caleb Hill
{
    public PlayerJumpState(PlayerMovement player) : base(player) { }

    public override void Enter()
    {
        base.Enter();

        anim.SetBool("isJumping", true);
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, player.jumpForce);
        JumpPressed = false;
        JumpReleased = false;
    }


    public override void Update()            
    {
        base.Update();
        if (player.isGrounded && rb.linearVelocity.y <= 0)
            player.ChangeState(player.idleState);
    }

    public override void FixedUpdate()         //calls for the jump and applies the player specific gravity
    {
        base.FixedUpdate();

        player.ApplyVariableGravity();
        if(JumpReleased && rb.linearVelocity.y > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * player.jumpCutMultiplier);
            JumpReleased = false;
        }
        float speed = player.speed;          //applies player momentem to the jump
        float targetSpeed = speed * MoveInput.x;
        rb.linearVelocity = new Vector2(targetSpeed, rb.linearVelocity.y);
    }

    public override void Exit()
    {
        base.Exit();

        anim.SetBool("isJumping", false);
    }
}
