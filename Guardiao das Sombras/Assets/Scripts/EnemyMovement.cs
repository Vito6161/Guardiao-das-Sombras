using System;
using System.Collections;
using Unity.Mathematics;
using Unity.VisualScripting;
//using UnityEditor.Rendering;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
   #region Atributos
    private Vida vida;
    private InimigoDano dano;
    [SerializeField] public float velocidade;
    [SerializeField] private Transform patrulha1;
    [SerializeField] private Transform patrulha2;
    [SerializeField] private bool voa;
    [SerializeField] private TriggerArea colliderArea;
    private bool parada => GetComponent<Vida>().paradinha;
    private bool isMorrendo => GetComponent<Vida>().isMorrendo;


    private bool isPerseguindo = false;
    private GameObject player;


    bool ponto1 = false;

#endregion

    public void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        vida = GetComponent<Vida>();
        dano = GetComponent<InimigoDano>();

    }
    
    void Update()
    {
       Decidir();
    }

    public void Decidir()
    {

        if(patrulha1 != null && patrulha2 != null)
        {
            if(colliderArea.naArea)
            {
                Perseguir();
            }
            else if(!colliderArea.naArea)
            {
                Patrulha();
            }
        }
        else return;



    }

    public void Patrulha()
    {

        if(!ponto1)
        {
            Andar(transform.position, patrulha1.position, velocidade * Time.deltaTime);            

            Virar(patrulha1.position.x);

            
            if(transform.position.x == patrulha1.position.x)
            {
                ponto1 = true;
                return;
            }
        }

        if(ponto1)
        {
            Andar(transform.position, patrulha2.position, velocidade * Time.deltaTime);

            Virar(patrulha2.position.x);

            if(transform.position.x == patrulha2.position.x)
            {
                ponto1 = false;
                return;
            }
        }
    }


    public void Perseguir()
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

    public void Andar(Vector2 position, Vector2 direção, float vel)
    {
        if(!dano.isAtacando && !parada && !isMorrendo)
        {
            transform.position = Vector2.MoveTowards(position, direção, vel);
        }
        else if (dano.isAtacando)
        {
            dano.paradinha -= Time.deltaTime;

            if(dano.paradinha <= 0)
            {
                dano.isAtacando = false;
            }
        }
        else
        {
            return;
        }
    }

    public void Andar(Vector2 position, Vector2 direção, float vel, bool noParadinha)
    {
        transform.position = Vector2.MoveTowards(position, direção, vel);

    }


    public void Virar(float direção)
    {
        if(isMorrendo)
            return;
            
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

