using System;
using Unity.Mathematics;
using Unity.VisualScripting;
//using UnityEditor.Rendering;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
   
    private Vida vida;
    private InimigoDano dano;
    [SerializeField] float velocidade;
    [SerializeField] private Transform patrulha1;
    [SerializeField] private Transform patrulha2;
    [SerializeField] private bool voa;
    [SerializeField] private GameObject area;

    [SerializeField] private float recuo;
    public float recuoCounter;
    public float recuoTempo;
    public bool isRecuando = false;

    public bool recuoDireita;
    private TriggerArea colliderArea;


    private bool isPerseguindo = false;
    private GameObject player;

    private Rigidbody2D rb;

    private SpriteRenderer sr;


    bool ponto1 = false;


    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        colliderArea = area.GetComponent<TriggerArea>();
        vida = GetComponent<Vida>();
        dano = GetComponent<InimigoDano>();
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();


    }
    
    void Update()
    {
        if(colliderArea.naArea)
        {
            isPerseguindo = true;
        }
        else if(!colliderArea.naArea)
        {
            isPerseguindo = false;
        }

        if(isPerseguindo)
        {
            Perseguir();  
        }
        else
        {
            Patrulha();
        }
    }

    void Patrulha()
    {

        if(!ponto1)
        {
            Andar(transform.position, patrulha1.position, velocidade * Time.deltaTime);            

            Virar(patrulha1.position.x);

            
            if(transform.position == patrulha1.position)
            {
                ponto1 = true;
                return;
            }
        }

        if(ponto1)
        {
            Andar(transform.position, patrulha2.position, velocidade * Time.deltaTime);

            Virar(patrulha2.position.x);

            if(transform.position == patrulha2.position)
            {
                ponto1 = false;
                return;
            }
        }
    }


    void Perseguir()
    {
        if(voa)
        {
            Andar(transform.position, player.transform.position, velocidade * Time.deltaTime);
            

        }
        else if (!voa)
        {
            Vector2 alvo = new Vector2(player.transform.position.x, transform.position.y);

            Andar(transform.position, alvo, velocidade * Time.deltaTime);
            
        }


        Virar(player.transform.position.x);

    }

    void Andar(Vector2 position, Vector2 direção, float vel)
    {
        if(!dano.isAtacando)
        {
            transform.position = Vector2.MoveTowards(position, direção, vel);
        }
        else
        {
            dano.paradinha -= Time.deltaTime;

            if(dano.paradinha <= 0)
            {
                dano.isAtacando = false;
            }
        }
    }

    void Recuo()
    {
        if(recuoDireita) { rb.linearVelocity = new Vector2(-recuo * 2, recuo); } //vai pra direita
        else { rb.linearVelocity = new Vector2(recuo * 2, recuo); } //vai pra esquerda

        sr.color = Color.red;

        recuoCounter -= Time.deltaTime;
    }

    void Virar(float direção)
    {
        if(transform.position.x < direção && transform.localScale.x < 0)
        {
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }

        else if(transform.position.x > direção && transform.localScale.x > 0)
        {
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }
    }

    
}

