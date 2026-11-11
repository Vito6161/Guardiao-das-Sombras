using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [SerializeField] public GameObject[] persistentData;

    void Start()
    {
        SceneManager.LoadScene("UI", LoadSceneMode.Additive);
        Debug.Log("EXECUTANDO GAMEMANAGER");
    }

    void Awake()
    {
        if(instance != null)
        {
            DestruirObjetos();
            return;
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            MarkPersistentData();
        }
    }

    private void MarkPersistentData() // seleciona os objetos para o DontDestroyOnLoad
    {
        foreach (GameObject item in persistentData)
        {
            if(item != null) DontDestroyOnLoad(item);

        }
    }

    private void DestruirObjetos() // se o game manager encontrar outro game manager com outros objetos, ele destroi ele proprio e os objetos do dont destroy pra evitar duplicatas
    {
        foreach(GameObject obj in persistentData)
        {
            Destroy(obj);
        }

        Destroy(gameObject);
    }


}
