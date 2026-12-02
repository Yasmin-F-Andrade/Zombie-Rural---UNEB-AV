using UnityEngine;
using System.Collections;

public class Caixas : MonoBehaviour
{
    public int valorarm;
    public int valorcura;
    public DandoBala Reload;
    public Player Cura;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "Player")
        {
            Reload.AumentarMunição(valorarm);
            Destroy(gameObject);
        }

        if (other.gameObject.tag == "Player")
        {
            Cura.Curar(valorcura);
            Destroy(gameObject);
        }
    }

}
