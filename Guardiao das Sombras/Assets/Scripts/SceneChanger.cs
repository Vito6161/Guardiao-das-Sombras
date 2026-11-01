using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Collections;
using System.Collections.Generic;

public class SceneChanger : MonoBehaviour
{
    [SerializeField] private string proximaCena;
    [SerializeField] private Animator escurAnim;
    [SerializeField] private float atraso = .7f;
    [SerializeField] private Vector2 newPlayerPosition;
    private Transform player;

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "Player")
        {
            player = other.transform;
            escurAnim.Play("Escurecendo");
            StartCoroutine(Delay());
        }
    }
    
    IEnumerator Delay()
    {
        if(SceneManager.GetActiveScene().name.StartsWith("C2") && proximaCena.StartsWith("C3"))
        {
            MusicManager manager = GameObject.Find("AudioManager").GetComponent<MusicManager>();
            manager.TrocarParaFase2();
        }

        yield return new WaitForSeconds(atraso);
        player.position = newPlayerPosition;
        SceneManager.LoadScene(proximaCena);
        SceneManager.LoadScene("UI", LoadSceneMode.Additive);


        SceneChangerOM.Teleport();

    }

    
}

public class SceneChangerOM
{
    public static event Action teleported;

    public static void Teleport()
    {
        teleported?.Invoke();
    }
}
