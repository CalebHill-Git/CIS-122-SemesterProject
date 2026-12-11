

using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour       // made by Caleb Hill
{
    public PlayerState currentState;
    public PlayerIdleState idleState;                           //references to the different states
    public PlayerJumpState jumpState;
    public PlayerMoveState moveState;
    public PlayerCrouchState crouchState;
    public PlayerDamagedState damagedState;
    public PlayerDeathState deathState;
    public PlayerSlideState slideState;
    public PlayerAttackState attackState;
    public PlayerSpellcastState spellcastState;

    [Header("core Components")]
    public Combat combat;
    public Magic magic;


    [Header("components")]
    public Rigidbody2D rb;                                           //player components
    public PlayerInput playerInput;
    public Animator anim;
    public CapsuleCollider2D playerCollider;

                                                            //Inputs
    public Vector2 moveInput;                                       
    public bool jumpPressed;
    public bool jumpReleased;
    public bool attackPressed;
    public bool spellcastPressed;


    [Header("movement variables")]
    public float speed;                                            //left empty so it can be adjusted in the unity menues
    public float jumpForce;
    public float jumpCutMultiplier = .5f;
    public int facingDirection = 1;                                  //auto facing right 
    public float normalGravity;
    public float fallGravity;
    public float jumpGravity;


    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius;     
    public LayerMask groundLayer;
    public bool isGrounded;


    [Header("Crouch Check")]
    public Transform headCheck;
    public float headCheckRadius = .15f;



    [Header("Slide Settings")]
    public float slideDuration = .6f;
    public float slideSpeed = 9;
    public float slideStopDuration = .15f;

    private bool isSliding;


    public float slideHeight;
    public Vector2 slideOffset;
    public float normalHeight;
    public Vector2 normalOffset;


    private void Awake()
    {
        idleState = new PlayerIdleState(this);
        jumpState = new PlayerJumpState(this);
        moveState = new PlayerMoveState(this);                  //initializes every state
        crouchState = new PlayerCrouchState(this);
        damagedState = new PlayerDamagedState(this);
        deathState = new PlayerDeathState(this);
        slideState = new PlayerSlideState(this);
        attackState = new PlayerAttackState(this);
        spellcastState = new PlayerSpellcastState(this);
    }
    private void Start()
    {
        rb.gravityScale = normalGravity;
        ChangeState(idleState);
    }
    void Update()                                         //constantly invokes the functions in here
    {
        currentState.Update();                          //always checking if the state needs to change and does the coresponding animation
        HandleAnimations();

        if (!isSliding)
            Flip();                                  //constantly invokes the flip function to have sprite direction work as soon as the input is pressed


    }
    void FixedUpdate()                                  
    {
        currentState.FixedUpdate();

        GroundCheck();                                      //checks for the ground to see if jumping is valid yet

    }
    public void ChangeState(PlayerState newState)
    {
        if (currentState != null)
            currentState.Exit();

        currentState = newState;
        currentState.Enter();
    }



    public void SetColliderNormal()
    {
        playerCollider.size = new Vector2(playerCollider.size.x, normalHeight);
        playerCollider.offset = normalOffset;
    }
    public void SetColliderSlide()
    {
        playerCollider.size = new Vector2(playerCollider.size.x, slideHeight);           //shorter collider so you can fit where you need to slide
        playerCollider.offset = slideOffset;
    }

    void HandleAnimations()
    {

        anim.SetBool("isGrounded", isGrounded);
        anim.SetFloat("yVelocity", rb.linearVelocity.y);

    }

    public void ApplyVariableGravity()
    {
        if (rb.linearVelocity.y < -0.1f)          //falling
        {
            rb.gravityScale = fallGravity;
        }
        else if (rb.linearVelocity.y > 0.1f)     //jumping
        {
            rb.gravityScale = jumpGravity;
        }
        else
        {
            rb.gravityScale = normalGravity;
        }
    }

    public void GroundCheck()                                    //makes a circle that is attached to the player to see if the ground is in the circle
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    public bool CheckForCeiling()
    {
        return Physics2D.OverlapCircle(headCheck.position, headCheckRadius, groundLayer);
    }



    void Flip()                                                     //function that makes the player sprite face the direction of movement
    {
        if(currentState == deathState)
        {
            return;
        }
        if (moveInput.x > 0.1f)
        {
            facingDirection = 1;
        }
        else if (moveInput.x < -0.1f)
        {
            facingDirection = -1;
        }
        transform.localScale = new Vector3(facingDirection, 1, 1);
    }

    public void AnimationFinished()
    {
        currentState.AnimationFinished();
    }


    public void OnAttack(InputValue value)
    {
        attackPressed = value.isPressed;

    }                               //input references

    public void OnSpellcast(InputValue value)
    {
        spellcastPressed = value.isPressed;

    }

    public void OnMove(InputValue value)                 //changes the value of moveinput based on the inputs in move
    {
        moveInput = value.Get<Vector2>();
    }
    public void OnJump(InputValue value)
    {
        if (value.isPressed)
        {
            jumpPressed = true;
            jumpReleased = false;
        }
        else                                              //allows for variable jump height by stopping the jump when you release space(jump button)
        {
            jumpReleased = true;
        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);

        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(headCheck.position, headCheckRadius);
    }
}




