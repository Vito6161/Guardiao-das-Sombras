//using UnityEditor.Callbacks;
using UnityEngine;

public class MZGProjetil : MonoBehaviour
{
    private Rigidbody2D rb => gameObject.GetComponent<Rigidbody2D>();
    public float direction;
    public float force;
    [SerializeField] private float delay;
    [SerializeField] private int dano;
    private Vida vida => GameObject.Find("Player").GetComponent<Vida>();
    private float count;


    void Start()
    {
        rb.linearVelocity = new Vector2(force * direction, 0);

        Debug.Log("projetil spawnado");
    }

    void Update()
    {
        if(count <= delay)
        {
            count += Time.deltaTime;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.tag == "Player")
        {
            other.gameObject.GetComponent<Vida>().setVida(dano);
            Destroy(gameObject);
        }
        else if(other.gameObject.layer == LayerMask.NameToLayer("inimigos"))
        {
            return;
        }
        
    }
}
