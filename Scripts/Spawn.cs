using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawn : MonoBehaviour
{
    public GameObject spawnAndarilho;
    public GameObject spawnFazendeiro;

    public float intervalo = 3f;
    public float distSpawn = 3f;

    private Transform player;

    public bool spawnligado = false;

    public float limiteX = 6f;
    public float limiteY = 8f;

    public int limiteAndarilho = 0;
    public int limiteFazendeiro = 0;

    public int limiteMaximo = 3;

    private bool andarilhoFinal = false;
    private bool fazendeiroFinal = false;

    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
            player = playerObj.transform;

        InvokeRepeating("GerarInimigo", 5f, intervalo);
    }

    void Update()
    {
        if (player == null)
            return;

        spawnligado = Vector2.Distance(
            transform.position,
            player.position
        ) < distSpawn;
    }

    void GerarInimigo()
    {
        if (!spawnligado)
            return;

        float x = transform.position.x + Random.Range(-limiteX, limiteX);
        float y = transform.position.y + Random.Range(-limiteY, limiteY);

        Vector2 posicaoAleatoria = new Vector2(x, y);

        if (!andarilhoFinal)
        {
            Instantiate(spawnAndarilho, posicaoAleatoria, Quaternion.identity);

            limiteAndarilho++;

            if (limiteAndarilho >= limiteMaximo)
                andarilhoFinal = true;
        }

        if (!fazendeiroFinal)
        {
            Instantiate(spawnFazendeiro, posicaoAleatoria, Quaternion.identity);

            limiteFazendeiro++;

            if (limiteFazendeiro >= limiteMaximo)
                fazendeiroFinal = true;
        }

        if (andarilhoFinal && fazendeiroFinal)
        {
            CancelInvoke("GerarInimigo");
        }
    }
}

