using UnityEngine;

public class MZGMovement : EnemyMovement
{
    [SerializeField] TriggerArea areFuga;
    [SerializeField] Transform fuga1;
    [SerializeField] Transform fuga2;

    [SerializeField] private ParticleSystem antecipacao;

    private Transform playerTransform;
    private Animator anim => gameObject.GetComponent<Animator>();

    private Vector3 posicaoFuga;
    private Vector3 posicaoInicialFuga;

    private MZGrito zombie;

    private bool decidirFuga = false;
    private bool efeitoAtivado = false;

    public bool fugaConcluida = false;

    void Start()
    {
        playerTransform = GameObject.Find("Player").transform;
        zombie = GetComponent<MZGrito>();
    }

    public void DefinirFuga()
    {
        fugaConcluida = false;

        if (!decidirFuga)
        {
            if (transform.position.x < playerTransform.position.x)
                posicaoFuga = transform.position - new Vector3(10f, 0, 0);
            else
                posicaoFuga = transform.position + new Vector3(10f, 0, 0);

            posicaoInicialFuga = transform.position;
            decidirFuga = true;
            efeitoAtivado = false;
        }

        Fuga();
    }

    public void Fuga()
    {
        if (areFuga.naArea)
        {
            zombie.isAndando = true;

            base.Andar(transform.position, posicaoFuga, velocidade * Time.deltaTime, true);
            base.Virar(posicaoFuga.x);

            anim.SetBool("isRunning", true);

            // Verifica se chegou à metade do percurso
            float distanciaTotal = Vector3.Distance(posicaoInicialFuga, posicaoFuga);
            float distanciaPercorrida = Vector3.Distance(posicaoInicialFuga, transform.position);

            if (!efeitoAtivado && distanciaPercorrida >= distanciaTotal * 0.5f)
            {
                antecipacao.Play();
                efeitoAtivado = true;
            }
        }

        if (Vector3.Distance(transform.position, posicaoFuga) < 0.05f)
        {
            antecipacao.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            fugaConcluida = true;

            zombie.isAndando = false;
            zombie.contadorAtaque = 0;
            zombie.isAtacando = false;

            decidirFuga = false;
            efeitoAtivado = false;

            base.Virar(playerTransform.position.x);
            anim.SetBool("isRunning", false);
        }
    }
}