using System.Runtime.Serialization;
using UnityEngine;
using System.Collections;
using System;

public class ParallaxTeleport : MonoBehaviour
{

    [SerializeField] private Transform playerPosition;
    void OnEnable()
    {
        SceneChangerOM.teleported += Teleport;
    }

    void OnDisable()
    {
        SceneChangerOM.teleported -= Teleport;
    }

    void Teleport()
    {
        Debug.Log("Teleportando parallax");
        transform.position = new Vector3(playerPosition.position.x, playerPosition.position.y, transform.position.z);
    }


}
