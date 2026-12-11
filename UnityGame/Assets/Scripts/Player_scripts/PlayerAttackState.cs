using UnityEngine;

public class PlayerAttackState : PlayerState            // made by Caleb Hill
{
    public PlayerAttackState(PlayerMovement player) : base(player) { }




    public override void Enter()
    {
        base.Enter();

        anim.SetBool("isAttacking", true);
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);  //when the state is called it plays the animation once
    }

    public override void AnimationFinished()      //goes to idle or walk and gets called by an event at the end of the attack animation
    {

        if (Mathf.Abs(MoveInput.x) > .1f)
            player.ChangeState(player.moveState);
        else
            player.ChangeState(player.idleState);
    }

    public override void Exit()
    {
        base.Exit();

        anim.SetBool("isAttacking", false);
    }
}
