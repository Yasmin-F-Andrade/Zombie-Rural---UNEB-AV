using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.UIElements;
public class Player : MonoBehaviour
{
    public float velocidade = 1.0f;
    private Rigidbody2D rb;
    private Vector2 Direção;
    private SpriteRenderer spriteRenderer;
    private Color CorOriginal;
    public float Vida = 10;
    public float PontosFinais;
    public Animator animator;
    public TextMeshProUGUI ContVid;
    private Transform mira;
    public Animator aniBalas;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        CorOriginal = spriteRenderer.color;
    }

    // Update is called once per frame
    void Update()
    {
      
        Movimentação();
        DefinirCount();
    }

    private void FixedUpdate()
    {
        if(Direção != Vector2.zero)
        {
            rb.MovePosition(rb.position + Direção * velocidade * Time.fixedDeltaTime);
        }
    }
    void Movimentação()
    {
        float horizontal = 0f;
        float vertical = 0f;

        if (Input.GetKey(KeyCode.UpArrow))
        {
            vertical = 1f;
        }

        if (Input.GetKey(KeyCode.DownArrow))
        {
            vertical = -1f;
        }

        if (Input.GetKey(KeyCode.RightArrow))
        {
            horizontal = 1f;
        }


        if (Input.GetKey(KeyCode.LeftArrow))
        {
            horizontal = -1f;
        }

        animator.SetFloat("Horizontal", horizontal);
        animator.SetFloat("Vertical 1", vertical);
        Direção = new Vector2(horizontal, vertical).normalized;

        if (Input.GetMouseButton(0))
        {

            aniBalas.SetBool("mirar", true);
            aniBalas.SetFloat("Horizontal", horizontal);
            aniBalas.SetFloat("vertical", vertical);
        }
        else
            aniBalas.SetBool("mirar", false);

    }
    public void TomarDano(int Dano)
    {
        Vida -= Dano;

        StopAllCoroutines();
        StartCoroutine(MudarCor());

        if (Vida <= 0)
        {
            SceneManager.LoadScene("GameOver");
        }
    }

    public void Curar(int Cura)
    {
        Vida = Vida + Cura;
        Vida = Mathf.Max(20);
    }

    public void PontosTotais(float Pontos)
    {
        PontosTotal.PontosTotais2 += Pontos;
        PontosTotal.PontosTotais2 += PontosFinais;
    }

    void DefinirCount()

    {
        ContVid.text = "" + Vida.ToString();
    }

    IEnumerator MudarCor()
    {
        spriteRenderer.color = Color.red;

        yield return new WaitForSeconds(0.5f);

        spriteRenderer.color = CorOriginal;
    }
}

