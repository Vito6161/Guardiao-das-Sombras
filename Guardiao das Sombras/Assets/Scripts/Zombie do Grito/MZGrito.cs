using UnityEngine;

public class MZGrito : MonoBehaviour
{
    [SerializeField] private TriggerArea area;
    [SerializeField] private GameObject gritoPrefab;
    private GameObject grito;
    [SerializeField] private Transform posicaoGrito;
    [SerializeField] private float tempoAtaque;
    private float contadorAtaque;

    public bool isAtacando = false;

    public bool isAndando;


    void FixedUpdate()
    {
        if(area.naArea && contadorAtaque <=0 && !isAndando)
        {
            grito = Instantiate(gritoPrefab, posicaoGrito.position, Quaternion.identity, transform);
            isAtacando = true;
        }

        contadorAtaque += Time.deltaTime;

        if(contadorAtaque >= tempoAtaque)
        {
            contadorAtaque = 0;
            Destroy(grito);
            isAtacando = false;
        }
    }
}