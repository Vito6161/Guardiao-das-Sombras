//using System.Diagnostics;
using Unity.VisualScripting;
using UnityEngine;
using System;

public class PlayerMovement : MonoBehaviour
{

    private Rigidbody2D rb;
    private Transform transform;
    private SpriteRenderer sr;
    private float movement;

    private int circleSize = 10;
    private int direction = 1;

    [SerializeField] private float recuo;
    public float recuoCounter;
    public float recuoTempo;
    public bool isRecuando = false;

    public bool recuoDireita;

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
        if(recuoCounter <= 0)
        {
            sr.color = Color.white;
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
        if(recuoDireita) { rb.linearVelocity = new Vector2(-recuo * 2, recuo); } //vai pra direita
        else { rb.linearVelocity = new Vector2(recuo * 2, recuo); } //vai pra esquerda

        sr.color = Color.red;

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
