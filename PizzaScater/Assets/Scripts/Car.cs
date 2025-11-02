using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Car : MonoBehaviour
{
    private Player player;
    private Rigidbody2D rigidbody2D;
    void Awake()
    {
        player = FindObjectOfType<Player>();
        rigidbody2D = GetComponent<Rigidbody2D>();

    }

    private void OnCollisionEnter2D (Collision2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            player.Die();
        }
    }
    private void FixedUpdate()
    {
        if (rigidbody2D != null)
        {
            float moveSpeed = 2f;
            rigidbody2D.velocity = new Vector2(-moveSpeed, rigidbody2D.velocity.y);
        }
    }
}
