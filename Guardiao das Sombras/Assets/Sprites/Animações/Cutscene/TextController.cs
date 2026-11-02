using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class TextFadeSequence : MonoBehaviour
{
    [Header("Textos")]
    public TextMeshProUGUI[] texts;
    public TextMeshProUGUI textChangeScene;

    [Header("Configurações")]
    public float fadeDuration = 1f;
    public float visibleDuration = 8f;

    private void Start()
    {
        StartCoroutine(ChangeSceneText());
        StartCoroutine(PlayTextSequence());

        Debug.Log("EXECUTANDO TEXTS");
    }

    IEnumerator ChangeSceneText()
    {
        yield return new WaitForSeconds(fadeDuration + visibleDuration);
        SetAlpha(textChangeScene, 1f);

    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.E))
        {
            ChangeScene();
        }
    }

    private IEnumerator PlayTextSequence()
    {
        // Começa com todos os textos invisíveis
        foreach (TextMeshProUGUI text in texts)
        {
            SetAlpha(text, 0f);
        }

        // Percorre todos os textos da array
        foreach (TextMeshProUGUI text in texts)
        {
            //Debug.Log("Texto");
            // Fade In
            yield return StartCoroutine(Fade(text, 0f, 1f));

            // Aguarda 8 segundos
            yield return new WaitForSeconds(visibleDuration);

            // Fade Out
            yield return StartCoroutine(Fade(text, 1f, 0f));
        }

        ChangeScene();
    }

    private IEnumerator Fade(TextMeshProUGUI text, float startAlpha, float endAlpha)
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            float alpha = Mathf.Lerp(
                startAlpha,
                endAlpha,
                elapsed / fadeDuration
            );

            SetAlpha(text, alpha);

            yield return null;
        }

        SetAlpha(text, endAlpha);
    }

    private void SetAlpha(TextMeshProUGUI text, float alpha)
    {
        Color color = text.color;
        color.a = alpha;
        text.color = color;
    }

    private void ChangeScene()
    {
        SceneManager.LoadScene("C11");
    }
}