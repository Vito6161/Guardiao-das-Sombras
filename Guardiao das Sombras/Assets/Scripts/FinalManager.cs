using UnityEngine;
using UnityEngine.SceneManagement;

public class FinalManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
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

        Time.timeScale = 1;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
