using System.Diagnostics;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    private Rigidbody2D rb;
    private Transform transform;
    private SpriteRenderer sr;
    private float movement;

    private int circleSize = 10;
    private int direction = 1;

    [Header("Movimentação")]
    [SerializeField] private float speed = 15;
    [SerializeField] private float jumpForce = 200;


    [Header("Groundcheck")]
    [SerializeField] float circleRadius = 0.2f;
    [SerializeField] Transform colliderCheck;
    [SerializeField] LayerMask ground;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        transform = GetComponent<Transform>();
        sr = GetComponent<SpriteRenderer>();
    }
    
    void Update()
    {
        movement = Input.GetAxisRaw("Horizontal");

    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(movement * speed, rb.linearVelocityY);

        if(Input.GetKeyDown(KeyCode.Space) && Groundcheck())
        {
            rb.AddForce(new Vector2(rb.linearVelocityX, jumpForce));
        }

        
        if(movement > 0) direction = 1;
        else if (movement < 0) direction = -1;

        transform.localScale = new Vector3(direction, 1, 1);

    }

/*
    void Flip()
    {
        if(movement > 0) direction = 1;
        else if (movement < 0) direction = -1;

        transform.localScale = new Vector3(direction, 1, 1);
    }*/

    bool Groundcheck()
    {
        return Physics2D.OverlapCircle(colliderCheck.position, circleRadius, ground);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(colliderCheck.position, circleRadius);
    }
}
