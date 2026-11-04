using UnityEngine;

public class Fragmento : MonoBehaviour
{
    [SerializeField] private GameObject image;
    [SerializeField] private GameObject[] message;
    private int count = 0;

    private bool isMessageOn = false;
    private bool playerNaArea = false;
   
    void Start()
    {
        image.SetActive(false);
    }


    void Update()
    {
        if(Input.GetKeyDown(KeyCode.E) && playerNaArea)
        {
            ShowMessage();
        }
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            image.SetActive(true);
            playerNaArea = true;
        }

    }

    void OnTriggerExit2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            image.SetActive(false);
            playerNaArea = false;
        }
    }

    void ShowMessage()
    {
        if(message.Length <= 1)
        {
            Debug.Log("Mensagem");
            isMessageOn = !isMessageOn;

            Time.timeScale = isMessageOn ? 0 : 1;

            message[0].SetActive(isMessageOn);
        }
        else
        {
            isMessageOn = true;
            Time.timeScale = 0;

            if(count < message.Length)
            {
                message[count].SetActive(true);
                if(count > 0) message[count - 1].SetActive(false);
                count++;
            }
            else
            {
                isMessageOn = false;
                Time.timeScale = 1;
                message[count - 1].SetActive(false);
                count = 0;
            }
        }

    }
}
