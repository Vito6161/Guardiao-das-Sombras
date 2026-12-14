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
    public bool paradinha = false, isMorrendo = false;
    public float delayParadinha;
    private bool isInvencivel = false;
    public float tempoInvencivel;
    public Animator animRespawn;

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
        if(isInvencivel)
            return;

        StartCoroutine(Invencibilidade());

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
        StartCoroutine(Paradinha()); 

        //Debug.Log($"{gameObject} recebeu {quantidade} de dano");
    }

    IEnumerator Invencibilidade()
    {
        if(gameObject.CompareTag("Player"))
        {
            isInvencivel = true;
        }

        yield return new WaitForSeconds(tempoInvencivel);

        isInvencivel = false;
    }

    IEnumerator Paradinha()
    {
        paradinha = true;
        yield return new WaitForSeconds(delayParadinha);
        paradinha = false;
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
        isMorrendo = true;
        anim.SetBool("isDead", true);
        if(!CompareTag("Player")) 
        {
            GetComponent<Collider2D>().isTrigger = true;
            GetComponent<Rigidbody2D>().simulated = false;
        }
    }

    public void DestroyObject()
    {
        if(gameObject.CompareTag("Player"))
        {
            animRespawn.Play("Escurecendo");
            StartCoroutine(Respawn());
        }
        else 
        {
            Destroy(gameObject);
            isMorrendo = false;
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
        catch(Exception e)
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
        isMorrendo = false;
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
