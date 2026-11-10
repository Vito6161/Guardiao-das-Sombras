using UnityEngine;
using System;
using System.Collections;
public class EstalactiteBoss : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(Delay());
    }

    private IEnumerator Delay()
    {
        yield return new WaitForSeconds(8f);
        Destroy(gameObject);
    }


}
