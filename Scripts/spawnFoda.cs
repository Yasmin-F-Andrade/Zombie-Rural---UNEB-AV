
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class spawnFoda : MonoBehaviour
{
    private Transform Player;

    public float contador = 0;
    public float distSpawn2 = 5f;

    public float tempoParaTrocarCena = 4f;

    private bool semI;
    private bool semP;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            Player = playerObj.transform;
        }
    }

    void Update()
    {
        if (Player == null)
            return;

       
        semP = Vector2.Distance(transform.position, Player.position) <= distSpawn2;

       
        GameObject[] inimigos = GameObject.FindGameObjectsWithTag("Inimigo");

        semI = true;

        foreach (GameObject inimigo in inimigos)
        {
            float distancia = Vector2.Distance(transform.position, inimigo.transform.position);

            if (distancia <= distSpawn2)
            {
                semI = false;
                break;
            }
        }

       
        if (semP && semI)
        {
            contador += Time.deltaTime;
        }
        else
        {
            contador = 0;
        }

      
        if (contador >= tempoParaTrocarCena)
        {
            SceneManager.LoadScene("TelaFinal");
        }
    }
}