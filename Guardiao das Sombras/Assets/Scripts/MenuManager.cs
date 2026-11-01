using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private bool isStart;

    public void OnButtonClicked()
    {
        if(isStart) SceneManager.LoadScene("Cutscene");
        else Application.Quit();
    }
}
