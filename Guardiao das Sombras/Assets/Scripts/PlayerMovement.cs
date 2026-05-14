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

    [Header("Animação")]
    [SerializeField] private Animator anim;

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
        if(recuoCounter <= 0) Andar(); // verifica se pode andar
        else Recuo();


        if(Input.GetKeyDown(KeyCode.Space) && Groundcheck()) Pulo(); // verifica o pulo

        if(Groundcheck()) anim.SetBool("Pulando", false);
        
        
        if(movement > 0) direction = 1; //essa e a proxima linha verificam a direção
        else if (movement < 0) direction = -1;

        transform.localScale = new Vector3(direction, 1, 1); //gira o player de acordo com a direção

    }

    void Andar()
    {
        rb.linearVelocity = new Vector2(movement * speed, rb.linearVelocityY);

        if(movement == 0) //define os parametros para as animações
        {
            anim.SetBool("Andando", false); 
            anim.SetBool("Idle", true);
        }
        else 
        {
            anim.SetBool("Andando", true); 
            anim.SetBool("Idle", false);
        }
    }

    void Pulo()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        anim.SetBool("Pulando", true);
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
