using UnityEngine;

public class Parallax : MonoBehaviour
{
    private float lenght, startposx, startposy;

    public GameObject cam;
    public float parallaxEffect;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startposx = transform.localPosition.x;
        startposy = transform.localPosition.y;
        lenght = GetComponent<SpriteRenderer>().bounds.size.x;
        cam = GameObject.FindGameObjectWithTag("Main Camera");
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float temp = (cam.transform.position.x * (1 - parallaxEffect));
        float distx = (cam.transform.position.x * parallaxEffect);
        float disty = (cam.transform.position.y * parallaxEffect);
        
        transform.localPosition = new Vector3(startposx + distx, startposy + disty, transform.localPosition.z);
        
        if (temp > startposx + lenght) {startposx += lenght; Debug.Log("Teleportou1");}
        else if (temp < startposx - lenght) {startposx -= lenght; Debug.Log("Teleportou2");}
    }
}