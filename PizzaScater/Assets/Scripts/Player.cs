using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Scene refs")]

    [SerializeField] private LayerMask groundLayerMask;
    private new Rigidbody2D rigidbody2D;
    private BoxCollider2D boxCollider2D;
    [SerializeField] private Transform groundCheck;
    private Animator animator;

    [Header("Jumping:")]
    public bool isGrounded;
    public bool isJumping;
    private float jumpVelocity;
    private float maxJumpHeight = 10f;
    private bool onGroundReset = false;



    public bool hasStartedGame = false;

    private void Awake()
    {
        rigidbody2D = transform.GetComponent<Rigidbody2D>();
        boxCollider2D = transform.GetComponent<BoxCollider2D>();
        animator = GetComponent<Animator>();
        isGrounded = false;

    }
    private void FixedUpdate()
    {
        if (!hasStartedGame) return;
        CheckGrounded();
        if (isJumping)
        {
            animator.SetBool("isJumping", true);
            rigidbody2D.velocity = Vector2.up * jumpVelocity;
            jumpVelocity -= 10 * Time.deltaTime;
            if (jumpVelocity <= 0)
            {
                isJumping = false;
            }
        }
        else
        {
            animator.SetBool("isJumping", false);
        }
        HandleMovement();
    }
    private void CheckGrounded()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(groundCheck.position, 0.2f, groundLayerMask);
        isGrounded = colliders.Length > 0;
    }

    private void HandleMovement()
    {
        float moveSpeed = 6f;
        rigidbody2D.velocity = new Vector2(+moveSpeed, rigidbody2D.velocity.y);
    }
    public void Jump()
    {
        if (isGrounded)
        {
            jumpVelocity = maxJumpHeight;
            animator.SetFloat("jumpType", Random.Range(0, 4));
            isJumping = true;

        }
    }
    public void Land()
    {
        isJumping = false;
        onGroundReset = true;

    }
    public Vector3 GetPosition()
    {
        return transform.position;
    }
}
