using UnityEngine;

public class Tamanho : MonoBehaviour
{
    Sprite sprite;
    float largura;
    void Start()
    {
        sprite = GetComponent<SpriteRenderer>().sprite;
        largura = sprite.bounds.size.x;
        Debug.Log(largura + " " + gameObject.name);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
