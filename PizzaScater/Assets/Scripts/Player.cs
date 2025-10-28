using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private LayerMask groundLayerMask;
    private new Rigidbody2D rigidbody2D;
    private BoxCollider2D boxCollider2D;
    [SerializeField] private Transform groundCheck;
    private Animator animator;
    private bool isGrounded;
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

}
