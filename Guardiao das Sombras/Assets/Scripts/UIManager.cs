using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenu, painel1, painel2;
    [SerializeField] private Sprite botaoLigado, botaoDesligado;
    public bool isPaused, isAudioOn;

    void Start()
    {
        pauseMenu.SetActive(false);
        painel1.SetActive(false);
        painel2.SetActive(false);
        isPaused = false;
        isAudioOn = true;
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Tab) && !isPaused)
        {
            AtivarMenuPause();
        }
        else if(Input.GetKeyDown(KeyCode.Tab) && isPaused)
        {
            DesativarMenuPause();
        }
    }

    public void AtivarMenuPause()
    {
        pauseMenu.SetActive(true);
        painel1.SetActive(true);
        painel2.SetActive(false);
        isPaused = true;
        Time.timeScale = 0;

        //Debug.Log("AtivarMenuPause");
    }

    public void DesativarMenuPause()
    {
        pauseMenu.SetActive(false);
        painel1.SetActive(false);
        painel2.SetActive(false);
        isPaused = false;
        Time.timeScale = 1;

        //Debug.Log("DesativarMenuPause");
    }

    public void AtivarConfig()
    {
        painel1.SetActive(false);
        painel2.SetActive(true);

        //Debug.Log("AtivarConfig");
    }

    public void DesativarConfig()
    {
        painel1.SetActive(true);
        painel2.SetActive(false);

        //Debug.Log("DesativarConfig");
    }

    public void SetAudio()
    {
        if(isAudioOn)
        {
            isAudioOn = false;
           // Debug.Log("Audio desligado");
            gameObject.GetComponent<Image>().sprite = botaoLigado;
        }
        else
        {
            isAudioOn = true;
            //Debug.Log("Audio ligado");
            gameObject.GetComponent<Image>().sprite = botaoDesligado;

        }
    }

    public void GoToMenu()
    {
        GameManager manager = GameObject.Find("GameManager").GetComponent<GameManager>();

        foreach(GameObject x in manager.persistentData)
        {
            Destroy(x);
        }
        Destroy(manager.gameObject);

        Time.timeScale = 1;

        SceneManager.LoadScene("MenuInicial");
    }
}
