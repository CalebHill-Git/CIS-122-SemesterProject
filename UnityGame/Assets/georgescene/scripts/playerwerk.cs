using UnityEngine;
using UnityEngine.InputSystem;

public class playerwerk : MonoBehaviour
{
    [Header("components")]
    public Rigidbody2D rb;                  //defines the rigidbody
    public PlayerInput playerInput;
    public Animator anim;
    private SpellInventory inventory;       //reads the spell List to see what the player can do

    //Inputs
    public Vector2 moveInput;
    private bool jumpPressed;
    private bool jumpReleased;

    [Header("movement variables")]
    public float speed;                     //left empty so it can be adjusted in the unity menus
    public float jumpForce;
    public float jumpCutMultiplier = .5f;
    public int facingDirection = 1;         //auto facing right
    public float normalGravity;
    public float fallGravity;
    public float jumpGravity;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius;
    public LayerMask groundLayer;
    private bool isGrounded;
    private bool usedDoubleJump;            //true once the air jump has been spent

    private void Start()
    {
        rb.gravityScale = normalGravity;
        inventory = GetComponent<SpellInventory>();   //finds the SpellInventory on the same object
    }

    void Update()                           //constantly invokes the functions in here
    {
        HandleAnimations();
        Flip();                             //keeps sprite direction working
    }

    void FixedUpdate()                      //actually handles the movement
    {
        ApplyVariableGravity();
        GroundCheck();                      //checks for the ground to see if jumping is valid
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
        if (isGrounded && rb.linearVelocity.y <= 0.1f)
        {
            usedDoubleJump = false;         //landing gives the air jump back
        }

        if (jumpPressed)
        {
            if (isGrounded)                 //normal jump from the ground
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            }
            else if (inventory != null && inventory.HasSpell("Double Jump") && !usedDoubleJump)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);   //air jump, only if the spell is in the List
                usedDoubleJump = true;
            }
            jumpPressed = false;
            jumpReleased = false;
        }

        if (jumpReleased)
        {
            if (rb.linearVelocity.y > 0)    //if still going up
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
        if (rb.linearVelocity.y < -0.1f)         //falling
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

    void GroundCheck()                      //circle attached to the player to see if ground is inside it
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    void Flip()                             //makes the sprite face the direction of movement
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

    public void OnMove(InputValue value)    //changes moveInput based on the Move input
    {
        moveInput = value.Get<Vector2>();
    }

    public void OnJump(InputValue value)    //sets jump flags, release cuts the jump short
    {
        if (value.isPressed)
        {
            jumpPressed = true;
            jumpReleased = false;
        }
        else
        {
            jumpReleased = true;
        }
    }

    public void OnAttack(InputValue value)  //left click swings the sword
    {
        if (value.isPressed)
        {
            Debug.Log("Sword swing!");
            anim.SetTrigger("attack");
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}