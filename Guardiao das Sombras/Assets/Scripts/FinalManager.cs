using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;

public class FinalManager : MonoBehaviour
{
    [Header("Elementos")]
    [SerializeField] private Image logo, button;
    [SerializeField] private TMP_Text agradecimentos, creditos;

    [Header("Duração")]
    [SerializeField] private float duracaoFadeIn = 2f;
    [SerializeField] private float duracaoFadeOut = 1.5f;
    [SerializeField] private float delay = 5f;
    void Start()
    {
        ApagarCenas();
        StartCoroutine(AnimacaoFinal());

    }

    private IEnumerator AnimacaoFinal()
    {
        yield return new WaitForSeconds(delay);
        // Fade in dos textos
        yield return StartCoroutine(FadeTexts(
            0f, 1f, duracaoFadeIn
        ));

        // Fade out dos textos
        yield return StartCoroutine(FadeTexts(
            1f, 0f, duracaoFadeOut
        ));

        yield return new WaitForSeconds(delay);

        // Fade in do background e botão
        yield return StartCoroutine(FadeImages(
            0f, 1f, duracaoFadeIn
        ));
    }

    private IEnumerator FadeTexts(float inicio, float fim, float duracao)
    {
        float tempo = 0f;

        while (tempo < duracao)
        {
            tempo += Time.deltaTime;

            float alpha = Mathf.Lerp(
                inicio, fim, tempo / duracao
            );

            AlterarAlpha(agradecimentos, alpha);
            AlterarAlpha(creditos, alpha);

            yield return null;
        }

        AlterarAlpha(agradecimentos, fim);
        AlterarAlpha(creditos, fim);
    }

    private IEnumerator FadeImages(float inicio, float fim, float duracao)
    {
        float tempo = 0f;

        while (tempo < duracao)
        {
            tempo += Time.deltaTime;

            float alpha = Mathf.Lerp(
                inicio, fim, tempo / duracao
            );

            AlterarAlpha(logo, alpha);
            AlterarAlpha(button, alpha);

            yield return null;
        }

        AlterarAlpha(logo, fim);
        AlterarAlpha(button, fim);
    }

    private void AlterarAlpha(TMP_Text texto, float alpha)
    {
        Color cor = texto.color;
        cor.a = alpha;
        texto.color = cor;
    }

    private void AlterarAlpha(Image imagem, float alpha)
    {
        Color cor = imagem.color;
        cor.a = alpha;
        imagem.color = cor;
    }

    void ApagarCenas()
    {
        
        GameManager manager = GameObject.Find("GameManager").GetComponent<GameManager>();

        foreach(GameObject x in manager.persistentData)
        {
            Destroy(x);
        }

        Destroy(manager.gameObject);

        Scene cena = SceneManager.GetSceneByName("UI");

        foreach (GameObject objeto in cena.GetRootGameObjects())
        {
            Destroy(objeto);
        }
        SceneManager.UnloadSceneAsync("UI");

        Time.timeScale = 1;
    }

    public void GoToMenu()
    {
        SceneManager.LoadScene("MenuInicial");
    }

    void Update()
    {
        
    }
}
