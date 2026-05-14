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

    PlayerMovement move;
    void Start()
    {
        GameObject player = GameObject.Find("Player");
        move = player.GetComponent<PlayerMovement>();
    }


    void Update()
    {


        if(Input.GetKeyDown(KeyCode.X) && Time.time >= proximoAtaque)
        {
            Debug.Log("aaaaaa");
            proximoAtaque = Time.time + cooldown;
            anim.SetBool("Atacando", true);
            StartCoroutine(FimAnim());
        }

    }
    
    void Melee() //ataque melee do player
    {
        Debug.Log("ataque melee");

        Collider2D[] inimigos = Physics2D.OverlapCircleAll(meleeCheck.position, tamanhoDetector, layerInimigos);
    
        foreach (Collider2D i in inimigos)
        {
            Vida x = i.GetComponent<Vida>();
            x.setVida(dano);
            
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
        yield return new WaitForSeconds(0.5f);
        anim.SetBool("Atacando", false);
        Melee();

    }

}
