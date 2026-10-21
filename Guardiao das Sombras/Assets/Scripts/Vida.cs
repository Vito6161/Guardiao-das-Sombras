using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class Vida : MonoBehaviour
{
    Transform respawn;
    Animator anim => gameObject.GetComponent<Animator>();

    [Header("Vida")]
    [SerializeField] public int vida;
    [SerializeField] public int vidaMaxima;
    private Rigidbody2D rb;
    private SpriteRenderer sr;

    void Start()
    {
        vida = vidaMaxima;
        rb = gameObject.GetComponent<Rigidbody2D>();
        sr = gameObject.GetComponent<SpriteRenderer>();
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += SetRespawn;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= SetRespawn;
    }

    public void setVida(int quantidade)
    {
        vida -= quantidade;

        sr.color = Color.red;

        if(vida > vidaMaxima)
        {
            vida = vidaMaxima;
        }

        else if(vida <= 0)
        {
            Morte();
        }  

        StartCoroutine(MudarCor());

        //Debug.Log($"{gameObject} recebeu {quantidade} de dano");
    }

    IEnumerator MudarCor()
    {
        yield return new WaitForSeconds(0.35f);
        sr.color = Color.white; 
    }


    public void Morte()
    {
        anim.SetBool("isDead", true);
    }

    public void DestroyObject()
    {
        if(gameObject.CompareTag("Player"))
        {
            //StartCoroutine(Respawn());
            gameObject.transform.position = respawn.position;
            vida = vidaMaxima;
            anim.SetBool("isDead", false);
        }
        else 
        {
            Destroy(gameObject);
        }
    }

    

    void SetRespawn(Scene scene, LoadSceneMode mode)
    {
        try
        {
            respawn = GameObject.Find("Respawn").GetComponent<Transform>();
        }
        catch(NullReferenceException e)
        {
            Debug.Log("Respawn não foi encontrado");
        }
        
    }

    IEnumerator Respawn()
    {
        yield return new WaitForSeconds(.25f);
        gameObject.transform.position = respawn.position;
        vida = vidaMaxima;
        anim.SetBool("isDead", false);
        //anim.Play("Clareando");
    }
}
