using UnityEngine;
using System.Collections;

public class DestruirBalas : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(Contador());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator Contador()
    {
        yield return new WaitForSeconds(3f);
        Destroy(gameObject);
    }
}
