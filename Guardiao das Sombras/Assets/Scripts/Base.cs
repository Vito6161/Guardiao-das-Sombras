using UnityEngine;

public class Base : MonoBehaviour
{

    #region Atributos
    private InimigoDano dano;
    [SerializeField] float velocidade;
    [SerializeField] private Transform patrulha1;
    [SerializeField] private Transform patrulha2;
    [SerializeField] private bool voa;
    [SerializeField] public TriggerArea colliderArea;


    private bool isPerseguindo = false;
    private GameObject player1;


    bool ponto1 = false;


    

    #endregion


    #region Start e Update
    
    void Start()
    {
        player1 = GameObject.FindGameObjectWithTag("Player");
        dano = GetComponent<InimigoDano>();

    }
    
    void Update()
    {
        if(colliderArea.naArea)
        {
            isPerseguindo = true;
        }
        else if(!colliderArea.naArea)
        {
            isPerseguindo = false;
        }

        if(isPerseguindo)
        {
            Perseguir();  
        }
        else
        {
            Patrulha();
        }
    }

    #endregion


    #region Movimentação

    void Patrulha()
    {

        if(!ponto1)
        {
            Andar(transform.position, patrulha1.position, velocidade * Time.deltaTime);            

            Virar(patrulha1.position.x);

            
            if(transform.position == patrulha1.position)
            {
                ponto1 = true;
                return;
            }
        }

        if(ponto1)
        {
            Andar(transform.position, patrulha2.position, velocidade * Time.deltaTime);

            Virar(patrulha2.position.x);

            if(transform.position == patrulha2.position)
            {
                ponto1 = false;
                return;
            }
        }
    }


    void Perseguir()
    {
        if(voa)
        {
            Andar(transform.position, player1.transform.position, velocidade * Time.deltaTime);
            

        }
        else if (!voa)
        {
            Vector2 alvo = new Vector2(player1.transform.position.x, transform.position.y);

            Andar(transform.position, alvo, velocidade * Time.deltaTime);
            
        }


        Virar(player1.transform.position.x);

    }

    void Andar(Vector2 position, Vector2 direção, float vel)
    {
        if(!dano.isAtacando)
        {
            transform.position = Vector2.MoveTowards(position, direção, vel);
        }
        else
        {
            dano.paradinha -= Time.deltaTime;

            if(dano.paradinha <= 0)
            {
                dano.isAtacando = false;
            }
        }
    }

    void Virar(float direção)
    {
        if(transform.position.x < direção && transform.localScale.x < 0)
        {
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }

        else if(transform.position.x > direção && transform.localScale.x > 0)
        {
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }
    }

    #endregion

}
