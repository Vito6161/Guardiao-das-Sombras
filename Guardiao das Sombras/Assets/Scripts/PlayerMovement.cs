//using System.Diagnostics;
using Unity.VisualScripting;
using UnityEngine;
using System;

public class PlayerMovement : MonoBehaviour
{

    private Rigidbody2D rb;
    private Transform transform;
    private float movement;

    private int circleSize = 10;
    private int direction = 1;

    [SerializeField] private float recuo;
    public float recuoCounter;
    public float recuoTempo;
    public bool isRecuando = false;

    public bool recuoDireita;

    [Header("Movimentação")]
    [SerializeField] private float speed;
    [SerializeField] private float jumpForce;


    [Header("Groundcheck")]
    [SerializeField] float circleRadius;
    [SerializeField] Transform colliderCheck;
    [SerializeField] LayerMask ground;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        transform = GetComponent<Transform>();
    }
    
    
    void Update()
    {
        movement = Input.GetAxisRaw("Horizontal");

    }

    void FixedUpdate()
    {
        if(recuoCounter <= 0)
        {
            rb.linearVelocity = new Vector2(movement * speed, rb.linearVelocityY);
        }
        else
        {
            Recuo();
        }

        if(Input.GetKeyDown(KeyCode.Space) && Groundcheck())
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }

        
        if(movement > 0) direction = 1;
        else if (movement < 0) direction = -1;

        transform.localScale = new Vector3(direction, 1, 1);

    }

    void Recuo()
    {
        if(recuoDireita) { rb.linearVelocity = new Vector2(-recuo * 2, recuo - 0.5f); } //vai pra direita
        else { rb.linearVelocity = new Vector2(recuo * 2, recuo - 0.5f); } //vai pra esquerda

        recuoCounter -= Time.deltaTime;
    }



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
