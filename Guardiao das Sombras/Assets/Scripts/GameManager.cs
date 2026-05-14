using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [SerializeField] private GameObject[] persistentData;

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
