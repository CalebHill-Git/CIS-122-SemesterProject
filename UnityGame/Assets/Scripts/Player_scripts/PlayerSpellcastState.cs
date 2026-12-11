using UnityEngine;

public class PlayerSpellcastState : PlayerState          //made by Caleb Hill
{
    public PlayerSpellcastState(PlayerMovement player) : base(player) { }


    public override void Enter()
    {
        base.Enter();
        anim.SetBool("isCasting", true);
    }

    public override void AnimationFinished()        //plays the spellcasting animation once and the animation activates the specific spell effects
    {
        base.AnimationFinished();

        if (Mathf.Abs(MoveInput.x) > .1f)
        {
            player.ChangeState(player.moveState);
        }
        else
        {
            player.ChangeState(player.idleState);
        }
    }





    public override void Exit()
    {
        base.Exit();
        anim.SetBool("isCasting", false);
    }

}
