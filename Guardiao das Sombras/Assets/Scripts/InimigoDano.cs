using UnityEngine;

public class InimigoDano : MonoBehaviour
{

    [SerializeField] int dano;

    GameObject player;
    PlayerMovement move;

    private Vida vida;

    public bool isAtacando = false;
    public float paradinha = 0.5f;
    private float temp;

    void Start()
    {
        player = GameObject.Find("Player");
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
