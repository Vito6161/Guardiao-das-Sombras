using UnityEngine;

public class MZGrito : MonoBehaviour
{
    [SerializeField] private TriggerArea area;
    [SerializeField] private GameObject gritoPrefab;
    private GameObject grito;
    [SerializeField] private Transform posicaoGrito;
    [SerializeField] private float tempoAtaque;
    [SerializeField] private float tempoDelay;
    private MZGMovement movement;
    public float contadorAtaque;
    private float contadorDelay;

    public bool isAtacando = false;

    public bool isAndando;

    void Start()
    {
        movement = GetComponent<MZGMovement>();
    }


    void FixedUpdate()
    {
        if(area.naArea && contadorAtaque <=0 && !isAndando && contadorDelay >= tempoDelay)
        {
            grito = Instantiate(gritoPrefab, posicaoGrito.position, Quaternion.identity, transform);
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
            movement.DefinirFuga();
        }

    }
}