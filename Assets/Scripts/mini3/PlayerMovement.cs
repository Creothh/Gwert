using JetBrains.Annotations;
using UnityEditor.Tilemaps;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed;
    public float jumpForce;
    public float secondJumpForce;
    public float obstacleCheckDistance = 0.5f;
    public float obstacleCheckHeight = 0.3f;
    public LayerMask obstacleLayer;

    public Rigidbody2D rb;
    public Animator animator;
    public SpriteRenderer spriteRenderer;

    public Transform groundCheckLeft;
    public Transform groundCheckRight;


    private float horizontal;
    private int countJump = 0;

    private Collider2D jumpFromBlock;

    [SerializeField] private LayerMask groundLayer;

    private void Update()
    {
        horizontal = Input.GetAxisRaw("Horizontal");

        if (Input.GetButtonDown("Jump") && countJump == 0)
        {
            jumpFromBlock = Physics2D.OverlapArea(groundCheckLeft.position, groundCheckRight.position, groundLayer);
            countJump++;
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }
        else if (Input.GetButtonDown("Jump") && countJump == 1)
        {
            countJump++;
            Debug.Log("countJump when 1 ==" + countJump);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, secondJumpForce);
        }
        else
            rb.linearVelocity = new Vector2(horizontal * moveSpeed, rb.linearVelocity.y);


        if (IsGrounded() && rb.linearVelocity.y < 0)
        {
            countJump = 0;
        }

        float charactorVelocity = Mathf.Abs(rb.linearVelocity.x);
        animator.SetFloat("Speed", charactorVelocity);

        Flip(rb.linearVelocity.x);
    }


    private bool IsGrounded()
    {
        return Physics2D.OverlapArea(groundCheckLeft.position, groundCheckRight.position, groundLayer);

    }


    void Flip(float _velocity)
    {
        if (_velocity > 0.1f)
            spriteRenderer.flipX = false;
        else if (_velocity < -0.1f)
            spriteRenderer.flipX = true;
    }

    public int ReturnJumpCount()
    {
        return countJump;
    }

    public Collider2D JumpFromBlock()
    {
        return jumpFromBlock;
    }
    
}