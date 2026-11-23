using UnityEngine;
using UnityEngine.SceneManagement;

public class ChangeParallax : MonoBehaviour
{

    [SerializeField] private GameObject parallax, parallaxGeodo;
    private void OnEnable()
    {
        SceneManager.sceneLoaded += DetectarCena;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= DetectarCena;
    }

    void Start()
    {
        AlterarOpacidade(parallax, 1f);
        AlterarOpacidade(parallaxGeodo, 0f);
    }

    private void DetectarCena(Scene cena, LoadSceneMode mode)
    {
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            string nome = SceneManager.GetSceneAt(i).name;

            if (nome.StartsWith("C3"))
            {
                //RemoverParallax();

                AlterarOpacidade(parallax, 0f);
                AlterarOpacidade(parallaxGeodo, 1f);
            }
        }

    }

    void AlterarOpacidade(GameObject objeto, float opacidade)
    {
        SpriteRenderer[] sprites = objeto.GetComponentsInChildren<SpriteRenderer>(true);

        foreach (SpriteRenderer sprite in sprites)
        {
            Color cor = sprite.color;
            cor.a = opacidade;
            sprite.color = cor;
        }
    }

    void RemoverParallax()
    {
        parallax.SetActive(false);
        parallaxGeodo.SetActive(true);
    }
}
