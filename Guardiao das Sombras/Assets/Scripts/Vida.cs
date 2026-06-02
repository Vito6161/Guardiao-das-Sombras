using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Vida : MonoBehaviour
{
    [SerializeField] Transform respawn;
    [SerializeField] Animator anim;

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
        if(gameObject.CompareTag("Player"))
        {
            anim.Play("Escurecendo");
            StartCoroutine(Respawn());
        }
        else Destroy(gameObject);

    }

    IEnumerator Respawn()
    {
        yield return new WaitForSeconds(.25f);
        
        vida = vidaMaxima;
        gameObject.transform.position = respawn.position;
        //anim.Play("Clareando");
    }
}
