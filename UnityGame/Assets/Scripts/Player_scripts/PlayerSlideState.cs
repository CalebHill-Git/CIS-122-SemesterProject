using UnityEngine;

public class PlayerSlideState : PlayerState    //made by Caleb Hill
{
    private float slideTimer;
    private float slideStopTimer;

    public PlayerSlideState(PlayerMovement player) : base(player) { }


    public override void Enter()
    {
        base.Enter();

        slideTimer = player.slideDuration;
        slideStopTimer = 0;

        player.SetColliderSlide();
        anim.SetBool("isSliding", true);             //slide plays once 
    }

    public override void Update()
    {
        base.Update();

        if(slideTimer > 0)
        {
            slideTimer -= Time.deltaTime;        //sets timer for slide duration
        }
        else if(slideStopTimer <= 0)
        {
            slideStopTimer = player.slideStopDuration;
        }
        else
        {
            slideStopTimer -= Time.deltaTime;

            if(slideStopTimer <= 0)        //keeps player crouching if head is blocked
            {
                if(player.CheckForCeiling() || MoveInput.y <= -.1f)
                {
                    player.ChangeState(player.crouchState);
                }
                else
                {
                    player.ChangeState(player.idleState);
                }
            }
        }
    }

    public override void FixedUpdate()
    {
        base.FixedUpdate();

        if(slideTimer > 0)           //calls for the movement
        {
            rb.linearVelocity = new Vector2(player.slideSpeed * player.facingDirection, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }



    public override void Exit()
    {
        base.Exit();

        player.SetColliderNormal();
        anim.SetBool("isSliding", false);
    }

}
