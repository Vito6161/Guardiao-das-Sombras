using UnityEngine;

public class ZEAtaque : MonoBehaviour
{
    [SerializeField] private TriggerArea area;
    [SerializeField] private GameObject acidoPrefab;
    private GameObject acido;
    [SerializeField] private Transform posicaoAcido;
    [SerializeField] private float tempoAtaque;
    private float contadorAtaque;


    void FixedUpdate()
    {
        if(area.naArea && contadorAtaque <=0)
        {
            acido = Instantiate(acidoPrefab, posicaoAcido.position, Quaternion.identity, transform);
        }

        contadorAtaque += Time.deltaTime;

        if(contadorAtaque >= tempoAtaque)
        {
            contadorAtaque = 0;
            Destroy(acido);
        }
    }
}

