using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using NUnit.Framework;
using UnityEditor;

public class Dano : MonoBehaviour
{

    [Header("Animação")]
    [SerializeField] private Animator anim;


    [SerializeField] private int dano;

    [Header("Ataques do Player")]
    [SerializeField] private Transform meleeCheck;
    [SerializeField] private float tamanhoDetector; 
    [SerializeField] private LayerMask layerInimigos;

    public bool isAtacando = false;
    public float paradinha = 0.5f;
    private float temp;

    private float proximoAtaque;
    private float cooldown = 0.5f;

    private float count;

    PlayerMovement move;
    void Start()
    {
        GameObject player = GameObject.Find("Player");
        move = player.GetComponent<PlayerMovement>();
    }


    void Update()
    {


        if((Input.GetKeyDown(KeyCode.X) || Input.GetMouseButtonDown(0)) && Time.time >= proximoAtaque)
        {
            proximoAtaque = Time.time + cooldown;
            anim.SetBool("Atacando", true);
            Melee();
            //StartCoroutine(FimAnim());
        }

        if(anim.GetBool("Atacando"))
        {
            count += Time.deltaTime;
        }

        if(count >= 0.36f)
        {
            count = 0;
            anim.SetBool("Atacando", false);
        }

    }
    
    void Melee() //ataque melee do player
    {
        //Debug.Log("ataque melee");

        Collider2D[] inimigos = Physics2D.OverlapCircleAll(meleeCheck.position, tamanhoDetector, layerInimigos);
    
        foreach (Collider2D i in inimigos)
        {
            try
            {
                Vida x = i.GetComponent<Vida>();
                x.setVida(dano);
            }
            catch(NullReferenceException e)
            {
                Debug.Log($"objeto {i.gameObject.name} não tem o script Vida");
            }

            try
            {
                Debug.Log("Tem o script");
                Cristal y = i.GetComponent<Cristal>();
                y.GotHit();
            }
            catch(NullReferenceException e)
            {
                Debug.Log($"objeto {i.gameObject.name} não tem o script Cristal");
            }

            
            paradinha = temp;
            isAtacando = true;
        }    

        
    }


    void OnDrawGizmosSelected()
    {
        
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(meleeCheck.position, tamanhoDetector);
    }

    
    IEnumerator FimAnim()
    {
        Melee();
        yield return new WaitForSeconds(0.36f);
        anim.SetBool("Atacando", false);

    }

}
