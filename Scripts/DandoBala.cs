using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UIElements;
using TMPro;

public class DandoBala : MonoBehaviour
{

    private Camera cam;
    private Vector3 Mouse;
    public GameObject Bala;
    public Transform BalaTransform;
    public bool podeAtirar;
    public float coldownentrebalas;
    public float temporizadosdasbalas;
    public float munição = 20;
    public TextMeshProUGUI ContMuni;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
    }

    // Update is called once per frame
    void Update()
    {
       
        Mouse = cam.ScreenToWorldPoint(Input.mousePosition);

        Vector3 rotation = Mouse - transform.position;

        float rotZ = Mathf.Atan2(rotation.y, rotation.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0,0,rotZ);

        if(!podeAtirar)
        {
            temporizadosdasbalas += Time.deltaTime;
            if (temporizadosdasbalas > coldownentrebalas)
            {
                podeAtirar = true;
                temporizadosdasbalas = 0;
                munição--;
                if (munição <= 0)
                {
                    podeAtirar = false;
                    munição = Mathf.Max(0);
                }

                else
                {
                    podeAtirar = true;
                }
            }
        }

        if (Input.GetMouseButton(0) && podeAtirar)
        {
            podeAtirar = false;
            Instantiate(Bala, BalaTransform.position, Quaternion.identity);
        }
        DefinirCount();
    }

    void DefinirCount()

    {
        ContMuni.text = "X" + munição.ToString();
    }

    public void AumentarMunição(int Recarga)
    {
          munição = munição + Recarga;
    }
}
