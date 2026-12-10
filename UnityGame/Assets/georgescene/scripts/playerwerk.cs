using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerWerk : MonoBehaviour
{
    [Header("components")]
    public Rigidbody2D rb;
    public PlayerInput playerInput;
    public Animator anim;

    //Inputs
    public Vector2 moveInput;
    private bool jumpPressed;
    private bool jumpReleased;

    [Header("movement variables")]
    public float speed;
    public float jumpForce;
    public float jumpCutMultiplier = .5f;
    public int facingDirection = 1;                                       //1 = facing right
    public float normalGravity;
    public float fallGravity;
    public float jumpGravity;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius;
    public LayerMask groundLayer;
    private bool isGrounded;

    [Header("Attack")]
    public GameObject sword;                                              //the Sword child object (drag it in)
    public float attackDuration = 0.2f;                                   //how long the sword stays out
    public float attackCooldown = 0.4f;                                   //time before you can swing again
    private bool isAttacking;

    private SpellInventory inventory;                                     //the player's spell list
    private bool canDoubleJump;

    private void Start()
    {
        if (facingDirection == 0) facingDirection = 1;                    //safety so the player never squashes to nothing
        rb.gravityScale = normalGravity;
        inventory = GetComponent<SpellInventory>();
        if (sword != null) sword.SetActive(false);                        //sword is hidden until you swing
    }

    void Update()
    {
        HandleAnimations();
        Flip();
    }

    void FixedUpdate()
    {
        ApplyVariableGravity();
        GroundCheck();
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
        if (jumpPressed)
        {
            if (isGrounded)                                               //normal jump
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
                jumpReleased = false;
            }
            else if (canDoubleJump && inventory != null && inventory.HasSpell("Double Jump"))
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);   //double jump in the air
                canDoubleJump = false;
                jumpReleased = false;
                Debug.Log("Double jump!");
            }
            jumpPressed = false;
        }

        if (jumpReleased)
        {
            if (rb.linearVelocity.y > 0)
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
        if (rb.linearVelocity.y < -0.1f)
        {
            rb.gravityScale = fallGravity;
        }
        else if (rb.linearVelocity.y > 0.1f)
        {
            rb.gravityScale = jumpGravity;
        }
        else
        {
            rb.gravityScale = normalGravity;
        }
    }

    void GroundCheck()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        if (isGrounded) canDoubleJump = true;
    }

    void Flip()
    {
        if (moveInput.x > 0.1f)
        {
            facingDirection = 1;
        }
        else if (moveInput.x < -0.1f)
        {
            facingDirection = -1;
        }
        transform.localScale = new Vector3(facingDirection, 1, 1);        //the sword is a child, so it flips with us
    }

    public void OnMove(InputValue value)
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
        else
        {
            jumpReleased = true;
        }
    }

    public void OnAttack(InputValue value)                                //input system message: left click / Enter
    {
        if (value.isPressed && !isAttacking && sword != null)
        {
            StartCoroutine(Swing());
        }
    }

    IEnumerator Swing()
    {
        isAttacking = true;
        sword.SetActive(true);                                            //show the sword + turn on its hitbox
        yield return new WaitForSeconds(attackDuration);
        sword.SetActive(false);                                           //hide it again
        yield return new WaitForSeconds(attackCooldown);
        isAttacking = false;
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}