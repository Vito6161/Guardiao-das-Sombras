using UnityEngine;

public class LoopBackground : MonoBehaviour
{
    public Transform cameraTransform;
    public float larguraTotal;

    void Start()
    {
        SpriteRenderer[] sprites = GetComponentsInChildren<SpriteRenderer>();

        float minX = float.MaxValue;
        float maxX = float.MinValue;

        foreach (var sprite in sprites)
        {
            float left = sprite.bounds.min.x;
            float right = sprite.bounds.max.x;

            if (left < minX) minX = left;
            if (right > maxX) maxX = right;
        }

        larguraTotal = maxX - minX;
    }

    void Update()
    {
        float distancia = cameraTransform.position.x - transform.position.x;

        if (distancia >= larguraTotal)
        {
            transform.position += new Vector3(larguraTotal * 2, 0, 0);
        }

        
        if (distancia <= -larguraTotal)
        {
            transform.position -= new Vector3(larguraTotal * 2, 0, 0);
        }
    }
}