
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
    
    private bool isFugindo = false;
    private bool iniciouCiclo = false;

    private Animator anim => GetComponent<Animator>();

    void Start()
    {
        movement = GetComponent<MZGMovement>();
    }

    void FixedUpdate()
    {
        if (!area.naArea)
            return;

        contadorDelay += Time.deltaTime;

        // Inicia a primeira fuga assim que o jogador entra na área
        if (!iniciouCiclo)
        {
            movement.DefinirFuga();
            isFugindo = true;
            iniciouCiclo = true;
        }

        // Enquanto estiver fugindo, não pode atacar
        if (isFugindo)
        {
            movement.Fuga();

            if (movement.fugaConcluida)
                isFugindo = false;

            return;
        }

        // Controle do ataque
        if (isAtacando)
        {
            contadorAtaque += Time.deltaTime;

            if (contadorAtaque >= tempoAtaque)
            {
                Destroy(grito);
                Destroy(grito1);

                anim.SetBool("isAttack", false);

                isAtacando = false;
                contadorAtaque = 0;

                // Após atacar, inicia outra fuga
                movement.DefinirFuga();
                isFugindo = true;
            }

            return;
        }

        // Só ataca depois de terminar a fuga e o delay
        if (contadorDelay >= tempoDelay)
        {
            Atacar();
        }
    }

    void Atacar()
    {
        anim.SetBool("isAttack", true);

        grito = Instantiate(gritoPrefab, posicaoGrito.position, Quaternion.identity);
        grito.GetComponent<MZGProjetil>().direction = transform.localScale.x;

        grito1 = Instantiate(gritoPrefab, posicaoGrito.position, Quaternion.identity);
        grito1.GetComponent<MZGProjetil>().direction = transform.localScale.x * -1;

        isAtacando = true;
        contadorDelay = 0;
    }
}