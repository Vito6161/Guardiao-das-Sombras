using UnityEngine;
using System.Collections;

public class MusicManager : MonoBehaviour
{
    public AudioSource musicaFase1;
    public AudioSource musicaFase2;

    public float duracaoFade = 2f;

    private bool trocandoMusica = false;

    public void TrocarParaFase2()
    {
        if (!trocandoMusica)
        {
            StartCoroutine(FadeMusica());
        }
    }

    IEnumerator FadeMusica()
    {
        trocandoMusica = true;

        float tempo = 0f;
        float volumeInicial = musicaFase1.volume;

        // Fade Out da música da fase 1
        while (tempo < duracaoFade)
        {
            tempo += Time.deltaTime;

            musicaFase1.volume = Mathf.Lerp(
                volumeInicial, 0f, tempo / duracaoFade
            );

            yield return null;
        }

        musicaFase1.volume = 0f;
        musicaFase1.Stop();

        // Inicia a música da fase 2
        musicaFase2.volume = 0f;
        musicaFase2.Play();

        tempo = 0f;

        // Fade In da música da fase 2
        while (tempo < duracaoFade)
        {
            tempo += Time.deltaTime;

            musicaFase2.volume = Mathf.Lerp(
                0f, 1f, tempo / duracaoFade
            );

            yield return null;
        }

        musicaFase2.volume = 1f;

        trocandoMusica = false;
    }
}