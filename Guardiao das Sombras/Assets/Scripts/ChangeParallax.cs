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

    private void DetectarCena(Scene cena, LoadSceneMode mode)
    {
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            string nome = SceneManager.GetSceneAt(i).name;

            if (nome.StartsWith("C3"))
            {
                RemoverParallax();
            }
        }

    }

    void RemoverParallax()
    {
        parallax.SetActive(false);
        parallaxGeodo.SetActive(true);
    }
}
