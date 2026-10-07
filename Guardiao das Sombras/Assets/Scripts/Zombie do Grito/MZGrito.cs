using UnityEngine;

public class MZGrito : MonoBehaviour
{
    [SerializeField] private TriggerArea area;
    [SerializeField] private GameObject gritoPrefab;
    private GameObject grito, grito1;
    [SerializeField] private Transform posicaoGrito;
    [SerializeField] private float tempoAtaque;
    [SerializeField] private float tempoDelay;
    private MZGMovement movement;
    public float contadorAtaque;
    private float contadorDelay;

    public bool isAtacando = false;

    public bool isAndando;

    private Animator anim => gameObject.GetComponent<Animator>();

    void Start()
    {
        movement = GetComponent<MZGMovement>();
    }


    void FixedUpdate()
    {
        if(area.naArea && contadorAtaque <=0 && !isAndando && contadorDelay >= tempoDelay)
        {
            anim.SetBool("isAttack", true);

            grito = Instantiate(gritoPrefab, posicaoGrito.position, Quaternion.identity, transform);
            grito.GetComponent<MZGProjetil>().direction = gameObject.transform.localScale.x;

            grito1 = Instantiate(gritoPrefab, posicaoGrito.position, Quaternion.identity, transform);
            grito1.GetComponent<MZGProjetil>().direction = gameObject.transform.localScale.x * -1;

            isAtacando = true;
            contadorDelay = 0;
        }

        if(area.naArea)
        {
            contadorDelay += Time.deltaTime;
        }



        if(contadorAtaque < tempoAtaque && isAtacando)
        {
            contadorAtaque += Time.deltaTime;
        }
        else if(contadorAtaque >= tempoAtaque && isAtacando)
        {
            Destroy(grito);
            anim.SetBool("isAttack", false);
            movement.DefinirFuga();
        }

    }
}