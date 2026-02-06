using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMove_0 : MonoBehaviour
{
    public float speed = 5;
    public float jumpForce = 7;
    Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        float x = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(x * speed, rb.velocity.y);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }
    }
}