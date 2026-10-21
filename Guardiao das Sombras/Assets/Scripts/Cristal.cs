using UnityEngine;

public class Cristal : MonoBehaviour
{
    [SerializeField] GameObject fantasma;
    [SerializeField] Transform spawnFantasma;

    public void GotHit()
    {
        Debug.Log("Cristal got hit");
        Instantiate(fantasma, spawnFantasma.position , Quaternion.identity);
        Destroy(gameObject);
    }
}
