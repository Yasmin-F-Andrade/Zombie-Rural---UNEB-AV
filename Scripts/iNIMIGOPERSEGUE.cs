using Unity.VisualScripting;
using UnityEngine;
using System.Collections;

public class iNIMIGOPERSEGUE : MonoBehaviour
{
    public float velocidade = 5.0f;
    private Transform player;
    public float vidainimigo = 10;
    private SpriteRenderer spriteRenderer;
    private Color CorOriginal;
    public float pontos = 5;
    public Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        spriteRenderer = GetComponent<SpriteRenderer>();
        CorOriginal = spriteRenderer.color;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 posicaoAnterior = transform.position;
        transform.position = Vector2.MoveTowards(transform.position, player.position, velocidade *  Time.deltaTime);
        Vector2 direcao = ((Vector2)transform.position - posicaoAnterior).normalized;

        animator.SetFloat("Horizontal", direcao.x);
        animator.SetFloat("Vertical", direcao.y);
    }
    public void TomarDano1(int Dano)
    {
        vidainimigo -= Dano;

        StopAllCoroutines();
        StartCoroutine(MudarCor());

        Player Pontos1 = GameObject.FindGameObjectWithTag("Player").GetComponent<Player>();

        if (vidainimigo <= 0)
        {
            if (Pontos1 != null)
            {
                Pontos1.PontosTotais(pontos);
            }
            Destroy(gameObject);
        }
        
    }

    IEnumerator MudarCor()
    {
        spriteRenderer.color = Color.red;

        yield return new WaitForSeconds(0.5f);

        spriteRenderer.color = CorOriginal;
    }
}