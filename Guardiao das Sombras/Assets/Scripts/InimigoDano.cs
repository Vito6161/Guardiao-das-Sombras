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



    private float delay = 1f;
    private float contador;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        vida = player.GetComponent<Vida>();
        move = player.GetComponent<PlayerMovement>();

        temp = paradinha;
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if(other.gameObject.tag == "Player")
        {
            CausarDano();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "Player" && isTrigger)
        {
            CausarDano();
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if(other.gameObject.tag == "Player" && isTrigger && contador == 0)
        {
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
