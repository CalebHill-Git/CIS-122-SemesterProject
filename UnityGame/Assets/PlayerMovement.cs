
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("components")]
    public Rigidbody2D rb;                                                //defines the rigidbody
    public PlayerInput playerInput;
    public Animator anim;

    //Inputs
    public Vector2 moveInput;
    private bool jumpPressed;
    private bool jumpReleased;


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
    private bool isGrounded;


    private void Start()
    {
        rb.gravityScale = normalGravity;
    }
    void Update()                                         //constantly invokes the functions in here
    {
        HandleAnimations();
        Flip();                                             //constantly invokes the flip function to have sprite direction work

    }
    void FixedUpdate()                                    //aacuaully handles the movement
    {
        ApplyVariableGravity();
        GroundCheck();                                      //checks for the ground to see if jumping is valid yet
        HandleMovement();
        HandleJumping();

    }

    private void HandleMovement()
    {
        float targetSpeed = moveInput.x * speed;
        rb.linearVelocity = new Vector2(targetSpeed, rb.linearVelocity.y);
    }
    private void HandleJumping()
    {
        if (jumpPressed && isGrounded)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpPressed = false;
            jumpReleased = false;
        }
        if (jumpReleased)
        {
            if (rb.linearVelocity.y > 0)   //if still going up 
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * jumpCutMultiplier);
            }
            jumpReleased = false;
        }
    }

    void HandleAnimations()
    {
        anim.SetBool("isIdle", Mathf.Abs(moveInput.x) < .1f && isGrounded);
        anim.SetBool("isWalking", Mathf.Abs(moveInput.x) > .1f && isGrounded);
        anim.SetBool("isJumping", rb.linearVelocity.y > .1f);
        anim.SetBool("isGrounded", isGrounded);
        anim.SetFloat("yVelocity", rb.linearVelocity.y);

    }


    void ApplyVariableGravity()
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

    void GroundCheck()                                    //makes a circle that is attached to the player to see if the ground is in the circle
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    void Flip()                                                     //function that makes the player sprite face the direction of movement
    {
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



    public void OnMove(InputValue value)                 //changes the value of moveinput based on the inputs in move
    {
        moveInput = value.Get<Vector2>();
    }
    public void OnJump(InputValue value)                //doesnt do anything to x axis and applies jumpforce to y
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
    }
}



