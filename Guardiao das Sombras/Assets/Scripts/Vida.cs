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
    private Animator vidaAnim => GameObject.FindWithTag("BarraDeVida").GetComponent<Animator>();

    void Start()
    {
        vida = vidaMaxima;
        rb = gameObject.GetComponent<Rigidbody2D>();
        sr = gameObject.GetComponent<SpriteRenderer>();
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += SetRespawn;
        SceneManager.sceneLoaded += AtualizarBarra;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= SetRespawn;
        SceneManager.sceneLoaded -= AtualizarBarra;
    }

    public void setVida(int quantidade)
    {
        vida -= quantidade;

        sr.color = Color.red;

        AtualizarBarra();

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


    public void AtualizarBarra(Scene scene, LoadSceneMode mode)
    {
        if(gameObject.CompareTag("Player")) vidaAnim.SetFloat("Vida", vida);
        //StartCoroutine(DelayBarra());
    }


    IEnumerator DelayBarra()
    {
        yield return new WaitForSeconds(0.3f);
        if(gameObject.CompareTag("Player")) vidaAnim.SetFloat("Vida", vida);
    }

    public void AtualizarBarra()
    {
        if(gameObject.CompareTag("Player")) vidaAnim.SetFloat("Vida", vida);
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
            StartCoroutine(Respawn());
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
        yield return new WaitForSeconds(.5f);
        vida = vidaMaxima;
        anim.SetBool("isDead", false);
        vidaAnim.SetFloat("Vida", vida);
        try
        {
            gameObject.transform.position = respawn.position;
        }
        catch(NullReferenceException e)
        {
            if (SceneManager.GetSceneByName("Boss").isLoaded)
            {
                SceneManager.LoadScene("PreBoss");
                SceneManager.LoadScene("UI", LoadSceneMode.Additive);
                GetComponent<Transform>().position = new Vector3(0,0,0);
                SceneChangerOM.Teleport();

                VidaOM.OnRespawned();
            }
        }
        Debug.Log("coroutine respawn ativada");

    
        //anim.Play("Clareando");
    }
}

public class VidaOM
{
    public static event Action respawned;

    public static void OnRespawned()
    {
        respawned?.Invoke();
    }
}
