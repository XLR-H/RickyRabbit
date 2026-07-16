using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float runSpeed = 8f;
    public float jumpForce = 8f;
    public LayerMask oneWayPlatformLayer;
    public float climbSpeed = 4f;
    public float jumpCutMultiplier = 0.5f;
    public AudioClip jumpSound;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Collider2D playerCollider;
    private Collider2D currentOneWayPlatform;
    private AudioSource audioSource;
    private float moveInput;
    private float verticalInput;
    private bool isGrounded = true;
    private int groundContacts = 0;
    private bool isRunning;
    private bool isOnLadder = false;
    private bool isNearLadder = false;
    private float originalGravityScale;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerCollider = GetComponent<Collider2D>();
        audioSource = GetComponent<AudioSource>();
        originalGravityScale = rb.gravityScale;
    }

    void Update()
    {
        if (Time.timeScale == 0f)
        {
            return;
        }
        
        moveInput = Input.GetAxisRaw("Horizontal");
        if (moveInput > 0)
        {
            spriteRenderer.flipX = false;
        }
        else if (moveInput < 0)
        {
            spriteRenderer.flipX = true;
        }
        verticalInput = Input.GetAxisRaw("Vertical");
        if (isNearLadder && verticalInput > 0)
        {
            isOnLadder = true;
            rb.gravityScale = 0f;
            rb.linearVelocity = Vector2.zero;
        }

        isRunning = Input.GetKey(KeyCode.LeftShift);

        if (Input.GetButtonDown("Jump") && verticalInput < 0 && currentOneWayPlatform != null)
        {
            StartCoroutine(DisableCollisionWithOneWayPlatform());
            return;
        }

        if (Input.GetButtonDown("Jump") && (isGrounded || isOnLadder))
        {
            if (isOnLadder)
            {
                isOnLadder = false;
                rb.gravityScale = originalGravityScale;
            }

            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            isGrounded = false;
            audioSource.PlayOneShot(jumpSound);
        }

        if (Input.GetButtonUp("Jump") && rb.linearVelocity.y > 0)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                rb.linearVelocity.y * jumpCutMultiplier
            );
        }

        animator.SetFloat("Speed", Mathf.Abs(moveInput));
        animator.SetFloat("VerticalSpeed", rb.linearVelocity.y);
        animator.SetBool("IsGrounded", isGrounded);
        animator.SetBool("IsOnLadder", isOnLadder);

        if (isOnLadder && Mathf.Abs(verticalInput) < 0.1f)
        {
            animator.speed = 0f;
        }
        else
        {
            animator.speed = 1f;
        }
    }

    void FixedUpdate()
    {
        if (isOnLadder)
        {
            rb.linearVelocity = new Vector2(
                0f,
                verticalInput * climbSpeed
            );
        }
        else
        {
            float currentSpeed = isRunning ? runSpeed : moveSpeed;

            rb.linearVelocity = new Vector2( moveInput * currentSpeed, rb.linearVelocity.y );
        }
    }

    private bool IsGroundCollision(Collision2D collision)
    {
        bool isGround = collision.gameObject.CompareTag("Ground");

        bool isOneWayPlatform = 
            ((1 << collision.gameObject.layer) & oneWayPlatformLayer) != 0;

        return isGround || isOneWayPlatform;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (IsGroundCollision(collision))
        {
            groundContacts++;
            isGrounded = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ladder"))
        {
            isNearLadder = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Ladder"))
        {
            isNearLadder = false;
            isOnLadder = false;
            rb.gravityScale = originalGravityScale;
        }
    }
    
    private void OnCollisionStay2D(Collision2D collision)
    {
        if (((1 << collision.gameObject.layer) & oneWayPlatformLayer) != 0)
        {
            currentOneWayPlatform = collision.collider;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider == currentOneWayPlatform)
        {
            currentOneWayPlatform = null;
        }
        
        if (IsGroundCollision(collision))
        {
            groundContacts--;

            if (groundContacts < 0)
            {
                groundContacts = 0;
            }

            isGrounded = (groundContacts > 0);
        }
    }

    private IEnumerator DisableCollisionWithOneWayPlatform()
    {
        Collider2D platformCollider = currentOneWayPlatform;

        Physics2D.IgnoreCollision(playerCollider, platformCollider, true);

        yield return new WaitForSeconds(0.6f);

        Physics2D.IgnoreCollision(playerCollider, platformCollider, false);
    }

}