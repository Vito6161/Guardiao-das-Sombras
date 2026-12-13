
using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class BossAttack : MonoBehaviour
{

    private Vida bossVida => GetComponent<Vida>();
    public enum BossState
    {
        Aguardando,
        Estalactites,
        Projeteis,
        AtaqueArea
    }

    [Header("Estado")]
    [SerializeField] private BossState estadoAtual;
    private BossState ultimoAtaque;
    private bool primeiroAtaque = true;

    [Header("Intervalos")]
    [SerializeField] private float intervaloAtaques = 2f;

    [Header("Ataque de Estalactites")]
    [SerializeField] private GameObject prefabEstalactite;
    [SerializeField] private BoxCollider2D areaArena;
    [SerializeField] private int quantidadeEstalactites = 5;
    [SerializeField] private float intervaloEstalactites = 0.5f;
    [SerializeField] private float alturaSpawn = 0.2f;

    [Header("Ataque de Projeteis")]
    [SerializeField] private GameObject prefabProjetil;
    [SerializeField] private Transform pontoSpawn;
    [SerializeField] private ParticleSystem antecipacao;
    [SerializeField] private float antecipacaoTime;

    [Header("Ataque em Area")]
    [SerializeField] private float raioAtaque = 3f;
    [SerializeField] private int danoArea = 20;

    [Header("Efeito Visual - Ataque em Area")]
    [SerializeField] private GameObject indicadorArea;
    [SerializeField] private float tempoAviso = 2f;
    [SerializeField] private int quantidadePiscadas = 4;
    [SerializeField] private float intervaloPiscada = 0.2f;
    [SerializeField] private float tempoAreaVisivel = 0.5f;

    private SpriteRenderer indicadorSprite;

    private Coroutine cicloAtaques;

    void Start()
    {
        //cicloAtaques = StartCoroutine(CicloAtaques());

        if (indicadorArea != null)
        {
            indicadorSprite = indicadorArea.GetComponent<SpriteRenderer>();
            indicadorArea.SetActive(false);
        }
    }

    public void StartBoss()
    {
        cicloAtaques = StartCoroutine(CicloAtaques());
    }

    void Update()
    {
        if(bossVida.vida <= 0) BossOM.OnBossDied();
    }

    IEnumerator CicloAtaques()
    {
        while (true)
        {
            estadoAtual = EscolherAtaque();

            switch (estadoAtual)
            {
                case BossState.Estalactites:
                    yield return StartCoroutine(AtaqueEstalactites());
                    break;

                case BossState.Projeteis:
                    yield return StartCoroutine(Projeteis());
                    break;

                case BossState.AtaqueArea:
                    yield return StartCoroutine(AtaqueEmArea());
                    break;
            }

            estadoAtual = BossState.Aguardando;

            yield return new WaitForSeconds(intervaloAtaques);
        }
    }

    BossState EscolherAtaque()
    {
        BossState proximoAtaque;

        do
        {
            proximoAtaque = (BossState)UnityEngine.Random.Range(1, 4);
        }
        while (!primeiroAtaque && proximoAtaque == ultimoAtaque);

        primeiroAtaque = false;
        ultimoAtaque = proximoAtaque;

        return proximoAtaque;
    }


    // ATAQUE 1: ESTALACTITES

    IEnumerator AtaqueEstalactites()
    {
        if (prefabEstalactite == null || areaArena == null)
        {
            Debug.LogError("Prefab da estalactite ou área da arena não configurados!");
            yield break;
        }

        Bounds limites = areaArena.bounds;

        for (int i = 0; i < quantidadeEstalactites; i++)
        {
            float x = UnityEngine.Random.Range(
                limites.min.x,
                limites.max.x
            );

            float y = limites.max.y + alturaSpawn;

            Vector2 posicao = new Vector2(x, y);

            Instantiate(
                prefabEstalactite,
                posicao,
                Quaternion.identity
            );

            if (i < quantidadeEstalactites - 1)
                yield return new WaitForSeconds(intervaloEstalactites);
        }
    }


    // ATAQUE 2: PROJETEIS

    void AtaqueProjeteis()
    {
        if (prefabProjetil == null)
        {
            Debug.LogError("Prefab do projetil não configurado!");
            return;
        }

        Vector3 posicaoSpawn = pontoSpawn != null
            ? pontoSpawn.position
            : transform.position;

        // Projetil para a esquerda
        CriarProjetil(posicaoSpawn, -1);

        // Projetil para a direita
        CriarProjetil(posicaoSpawn, 1);
    }

    IEnumerator Projeteis()
    {
        antecipacao.Play();

        yield return new WaitForSeconds(antecipacaoTime);

        antecipacao.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        AtaqueProjeteis();
    }

    void CriarProjetil(Vector3 posicao, float direcao)
    {
        GameObject projetil = Instantiate(
            prefabProjetil,
            posicao,
            Quaternion.identity
        );

        MZGProjetil script = projetil.GetComponent<MZGProjetil>();

        if (script != null)
        {
            script.direction = direcao;
        }
        else
        {
            Debug.LogError("MZGProjetil não encontrado no prefab!");
        }
    }


    // ATAQUE 3: ATAQUE EM AREA

    IEnumerator AtaqueEmArea()
    {
        if (indicadorArea == null || indicadorSprite == null)
        {
            Debug.LogError("Indicador da área não configurado!");
            yield break;
        }

        Debug.Log("Boss iniciou ataque em área");

        indicadorArea.transform.position = transform.position;

        float diametro = raioAtaque * 2f;
        float tamanhoSprite = indicadorSprite.sprite.bounds.size.x;

        float escala = diametro / tamanhoSprite;

        indicadorArea.transform.localScale = Vector3.one * escala;

        indicadorArea.SetActive(true);

        // Piscadas
        float intervalo = tempoAviso / (quantidadePiscadas * 2f);

        for (int i = 0; i < quantidadePiscadas; i++)
        {
            AlterarOpacidade(1f);
            yield return new WaitForSeconds(intervalo);

            AlterarOpacidade(0f);
            yield return new WaitForSeconds(intervalo);
        }

        // Área fica visível
        AlterarOpacidade(1f);

        Debug.Log("Boss executou ataque em área");

        // Detecta jogadores
        Collider2D[] alvos = Physics2D.OverlapCircleAll(
            transform.position,
            raioAtaque
        );

        HashSet<Vida> atingidos = new HashSet<Vida>();

        foreach (Collider2D alvo in alvos)
        {
            Vida vida = alvo.GetComponentInParent<Vida>();

            if (vida == null || !vida.CompareTag("Player"))
                continue;

            if (!atingidos.Add(vida))
                continue;

            vida.setVida(1);

            PlayerMovement movimento = vida.GetComponent<PlayerMovement>();

            if (movimento != null)
            {
                movimento.recuoCounter = movimento.recuoTempo;

                movimento.recuoDireita =
                    transform.position.x >= vida.transform.position.x;
            }
        }

        yield return new WaitForSeconds(tempoAreaVisivel);

        // Desativa o indicador
        indicadorArea.SetActive(false);

        Debug.Log("Ataque em área finalizado");
    }

    void AlterarOpacidade(float alpha)
    {
        Color cor = indicadorSprite.color;
        cor.a = alpha;

        indicadorSprite.color = cor;
    }


    // VISUALIZAÇÃO DO RAIO NO EDITOR

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            raioAtaque
        );
    }
}


public class BossOM
{
    public static event Action bossDied;

    public static void OnBossDied()
    {
        bossDied?.Invoke();
    }
}
