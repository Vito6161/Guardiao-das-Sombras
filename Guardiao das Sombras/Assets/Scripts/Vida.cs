using Unity.VisualScripting;
using UnityEngine;

public class Vida : MonoBehaviour
{

    [Header("Vida")]
    [SerializeField] public int vida;
    [SerializeField] public int vidaMaxima;
    private Rigidbody2D rb;

    void Start()
    {
        vida = vidaMaxima;
        rb = gameObject.GetComponent<Rigidbody2D>();
    }

    public void setVida(int quantidade)
    {
        vida -= quantidade;

        if(vida > vidaMaxima)
        {
            vida = vidaMaxima;
        }

        else if(vida <= 0)
        {
            Morte();
        }
        

        //Debug.Log($"{gameObject} recebeu {quantidade} de dano");
    }


    public void Morte()
    {
        Destroy(gameObject);
    }
}
