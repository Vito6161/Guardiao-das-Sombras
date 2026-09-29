using UnityEditor.Callbacks;
using UnityEngine;

public class MZGProjetil : MonoBehaviour
{
    private GameObject projetil;
    private Rigidbody2D rb => projetil.GetComponent<Rigidbody2D>();
    private Transform transform => projetil.GetComponent<Transform>();
    public int direction; 
    

    void FixedUpdate()
    {
        rb.AddForce(new Vector2(direction));
    }
}
