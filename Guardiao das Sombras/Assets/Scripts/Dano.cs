using UnityEngine;
using System;
using UnityEngine.InputSystem;
using NUnit.Framework;
using UnityEditor;

public class Dano : MonoBehaviour
{

    [Header("Animação")]
    [SerializeField] private Animator animator;


    [SerializeField] private int dano;

    [Header("Ataques do Player")]
    [SerializeField] private Transform meleeCheck;
    [SerializeField] private float tamanhoDetector;
    [SerializeField] private LayerMask layerInimigos;
    [SerializeField] private Transform firePoint;
    private GameObject projetil;
    [SerializeField] private GameObject prefab;

        public bool isAtacando = false;
        public float paradinha = 0.5f;
        private float temp;

    private float proximoAtaque;
    private float cooldown = 0.5f;
    private bool isMelee = true;

    PlayerMovement move;
    void Start()
    {
        GameObject player = GameObject.Find("Player");
        move = player.GetComponent<PlayerMovement>();
    }


    void Update()
    {
        /*
        if(Input.GetKeyDown(KeyCode.Alpha1))
        {
            isMelee = true;
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            //isMelee = false;
        }
*/

        if(Input.GetKeyDown(KeyCode.X) && Time.time >= proximoAtaque && isMelee /*&& !move.isPaused*/)
        {
            proximoAtaque = Time.time + cooldown;
            Melee();
           // AnimAttack(0);
        }
     /*   else if (Input.GetKeyDown(KeyCode.X) && Time.time >= proximoAtaque && !isMelee && !move.isPaused)
        {
            proximoAtaque = Time.time + cooldown;
            Atirar();
        } */
    }
    
    void Melee() //ataque melee do player
    {
        Debug.Log("ataque melee");

        Collider2D[] inimigos = Physics2D.OverlapCircleAll(meleeCheck.position, tamanhoDetector, layerInimigos);
    
        foreach (Collider2D i in inimigos)
        {
            Vida x = i.GetComponent<Vida>();
            x.setVida(dano);

            EnemyMovement Emove = i.GetComponent<EnemyMovement>();

            
            Emove.recuoCounter = Emove.recuoTempo;

            if(i.transform.position.x >= transform.position.x)
            {
                Emove.recuoDireita = true;
            }
            else if(i.transform.position.x < transform.position.x)
            {
                Emove.recuoDireita = false;
            }
            
            paradinha = temp;
            isAtacando = true;
            }    

        //AnimAttack(0);
    }
/*
    void Atirar()
    {
        Debug.Log("atirando");
        projetil = Instantiate(prefab, firePoint.position, firePoint.rotation);   
        Rigidbody2D rbProjetil = projetil.GetComponent<Rigidbody2D>();

        
        rbProjetil.AddForce(new Vector2(500f * move.direção, 0));
    }
    */

    void OnDrawGizmosSelected()
    {
        
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(meleeCheck.position, tamanhoDetector);
    }

    /*
    void AnimAttack(int fimAtaque)
    {
        bool isAttack;

        if(fimAtaque == 1)
        {
            isAttack = false;
            fimAtaque = 0;
            Melee();
        }
        else
        {
            isAttack = true;
        }

        animator.SetBool("isAtacando", isAttack);
    }
*/
}
