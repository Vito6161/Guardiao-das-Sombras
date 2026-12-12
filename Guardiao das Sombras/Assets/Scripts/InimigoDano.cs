using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using System;

public class InimigoDano : MonoBehaviour
{

    [SerializeField] int dano;
    [SerializeField] bool isTrigger;

    GameObject player;
    PlayerMovement move;

    private Vida vida;

    public bool isAtacando = false;
    public float paradinha = 0.5f;
    private float temp;

    private Animator anim => gameObject.GetComponent<Animator>();

    private float delay = 1f;
    private float contador;

    private bool isMorrendo;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        vida = player.GetComponent<Vida>();
        move = player.GetComponent<PlayerMovement>();

        temp = paradinha;

    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if(GetComponent<Vida>())
        {
            isMorrendo = GetComponent<Vida>().isMorrendo;
        }
        else
        {
            isMorrendo = false;
        }

        if(other.gameObject.tag == "Player" && !isMorrendo)
        {
            try 
            { 
                anim.Play("Attack");
            }
            catch(Exception ex) { Debug.Log("Animação de ataque não encontrada"); }

            CausarDano();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(GetComponent<Vida>())
        {
            isMorrendo = GetComponent<Vida>().isMorrendo;
        }
        else
        {
            isMorrendo = false;
        }

        if(other.gameObject.tag == "Player" && isTrigger && !isMorrendo)
        {
            try 
            {
                anim.Play("Attack");
            }
            catch(Exception ex) { Debug.Log("Animação de ataque não encontrada"); }

            CausarDano();
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if(GetComponent<Vida>())
        {
            isMorrendo = GetComponent<Vida>().isMorrendo;
        }
        else
        {
            isMorrendo = false;
        }

        if(other.gameObject.tag == "Player" && isTrigger && contador == 0 && !isMorrendo)
        {
            try 
            {
                anim.Play("Attack");
            }
            catch(Exception ex) { Debug.Log("Animação de ataque não encontrada"); }
            
            CausarDano();
        }

        contador += Time.deltaTime;

        if (contador >= delay)
        {
            contador = 0;
        }


    }

    void CausarDano() //função dos inimios
    {
        if(isMorrendo)
            return;

        vida.setVida(dano);
        
        move.recuoCounter = move.recuoTempo;
        

        if(transform.position.x >= player.transform.position.x)
        {
            move.recuoDireita = true;
        }
        else if(transform.position.x < player.transform.position.x)
        {
            move.recuoDireita = false;
        }
        
        paradinha = temp;
        isAtacando = true;
    }


}
