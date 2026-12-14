using UnityEngine;
using UnityEngine.EventSystems;
using static UnityEngine.GraphicsBuffer;

public class CompanionFollow : MonoBehaviour
{
    public Transform player;
    public CompanionGapDetection gapDetection;

    [Header("Movement")]
    public float followDistance = 1.5f;
    public float moveSpeed = 3f;
    public float stopDistance = 0.05f;

    [Header("Jump")]
    public float jumpForce = 6f;
    public Transform groundCheck;
    public float groundCheckRadius = 0.15f;
    public LayerMask groundLayer;

    [Header("Obstacle Detection")]
    public float obstacleCheckDistance = 0.5f;
    public float obstacleCheckHeight = 0.3f;
    public LayerMask obstacleLayer;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;


    [Header("Animation")]
    public Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        gapDetection = GetComponent<CompanionGapDetection>();
    }

    void FixedUpdate()
    {

        float targetX = player.position.x - followDistance;
        float difference = targetX - rb.position.x;
        float moveDirection = 0f;

        if (Mathf.Abs(difference) > stopDistance)
        {
            moveDirection = Mathf.Sign(difference);

            if (!gapDetection.HasGroundAhead(moveDirection))
            {
                moveDirection = 0f;
            }
        }

        bool isGrounded = Physics2D.OverlapCircle(
            groundCheck.position,
            groundCheckRadius,
            groundLayer
        );
        //if (isGrounded)
        //    Debug.Log("compagnon grounded");

        Vector2 rayOrigin = (Vector2)transform.position
            + Vector2.up * obstacleCheckHeight;

        bool obstacleAhead = false;

        if (moveDirection != 0)
        {
            RaycastHit2D hit = Physics2D.Raycast(
                rayOrigin,
                Vector2.right * moveDirection,
                obstacleCheckDistance,
                obstacleLayer
            );
            if(hit)
                Debug.Log("obstacle avant");

            obstacleAhead = hit.collider != null;
        }

        rb.linearVelocity = new Vector2(
            moveDirection * moveSpeed,
            rb.linearVelocity.y
        );

        if (obstacleAhead && isGrounded)
        {
            Debug.Log("compagnon censé de sauter");
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );
        }

        if (moveDirection > 0)
        {
            spriteRenderer.flipX = false;
        }
        else if (moveDirection < 0)
        {
            spriteRenderer.flipX = true;
        }

        float characterVelocity = Mathf.Abs(rb.linearVelocity.x);

        if (characterVelocity < 0.1f)
        {
            characterVelocity = 0f;
        }

        animator.SetFloat("Speed", characterVelocity, 0.1f, Time.deltaTime);
    }
}
