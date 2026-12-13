using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;

public class BossManager : MonoBehaviour
{
    [SerializeField] private GameObject gridEntrada, gridSaida;
    [SerializeField] private Image mortePanel;
    [SerializeField] private float duracaoFlash = 1.5f;
    [SerializeField] private BossAttack boss;
    [SerializeField] private Slider bossBar;
    private int vida;

    private MusicManager musicManager;

    void OnEnable()
    {
        BossOM.bossDied += AbrirSaida;
    }

    void OnDisable()
    {
        BossOM.bossDied -= AbrirSaida;
    }

    void Start()
    {
        try
        {
            musicManager = GameObject.Find("AudioManager").GetComponent<MusicManager>();
        }
        catch(Exception ex)
        {
            Debug.Log("AudioManager não encontrado");
        }
    }

    void Update()
    {
        try
        {
            vida = boss.gameObject.GetComponent<Vida>().vida;
        }
        catch (Exception ex)
        {
            return;
        }
        
        bossBar.value = vida;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
            gridEntrada.SetActive(true);
            BossBar(true);
            BossManagerOM.PlayerInArena();
            boss.StartBoss();

            if(musicManager != null)
            {
                musicManager.StartBossMusic();
            }
        }
    }

    void BossBar(bool state)
    {
        bossBar.gameObject.SetActive(state);
    }

    void AbrirSaida()
    {
        BossBar(false);
        gridSaida.SetActive(false);
        Destroy(GameObject.Find("Odran"));
        StartCoroutine(FlashEffect());

        if(musicManager != null)
        {
            musicManager.StopBossMusic();
        }
    }

    private IEnumerator FlashEffect()
    {
        // Opacidade máxima instantaneamente
        mortePanel.color = new Color(
            mortePanel.color.r,
            mortePanel.color.g,
            mortePanel.color.b,
            1f
        );

        float tempo = 0f;

        while (tempo < duracaoFlash)
        {
            tempo += Time.deltaTime;

            Color cor = mortePanel.color;
            cor.a = Mathf.Lerp(1f, 0f, tempo / duracaoFlash);

            mortePanel.color = cor;

            yield return null;
        }

        // Garante opacidade zero
        Color corFinal = mortePanel.color;
        corFinal.a = 0f;
        mortePanel.color = corFinal;
    }
}

public class BossManagerOM
{
    public static event Action onArena;

    public static void PlayerInArena()
    {
        onArena?.Invoke();
    }
}
