using UnityEngine;

public abstract class PlayerState          //made by Caleb Hill
{
    protected PlayerMovement player;                        //references to components shared between states
    protected Animator anim;
    protected Rigidbody2D rb;
    protected Combat combat;
    protected Magic magic;

    //access to the player inputs
    protected bool JumpPressed { get => player.jumpPressed; set => player.jumpPressed = value; }
    protected bool JumpReleased { get => player.jumpReleased; set => player.jumpReleased = value; }
    protected Vector2 MoveInput => player.moveInput; //for player movement
    protected bool AttackPressed => player.attackPressed;
    protected bool SpellcastPressed => player.spellcastPressed;

    public PlayerState(PlayerMovement player)  //constructor that takes from playerMovement
    {
        this.player = player;
        this.anim = player.anim;
        this.rb = player.rb;
        combat = player.combat;
        magic = player.magic;
    }

    public virtual void Enter() { }
    public virtual void Exit() { }
    public virtual void Update() { }
    public virtual void FixedUpdate() { }
    public virtual void AnimationFinished() { }
}
