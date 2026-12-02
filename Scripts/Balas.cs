using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class Balas : MonoBehaviour
{
    private Camera cam;
    private Vector3 Mouse;
    private Rigidbody2D rb;
    public float força;
    public int Dano1;
    private BoxCollider2D playerCollider, BalaCollider;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
        rb = GetComponent<Rigidbody2D>();
        Mouse = cam.ScreenToWorldPoint(Input.mousePosition);
        Vector3 direction = Mouse - transform.position;
        Vector3 rotation = transform.position - Mouse;
        rb.linearVelocity = new Vector2(direction.x, direction.y).normalized * força;
        float rot = Mathf.Atan2(rotation.y, rotation.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, rot + 90);
        BalaCollider = GetComponent<BoxCollider2D>();
        playerCollider = GameObject.Find("Idle_0").GetComponent<BoxCollider2D>();

        Physics2D.IgnoreCollision(playerCollider, BalaCollider, true);

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnCollisionEnter2D(Collision2D other)
    {

        iNIMIGOPERSEGUE inimigo = other.gameObject.GetComponentInParent<iNIMIGOPERSEGUE>();

        if (inimigo != null)
        {
            inimigo.TomarDano1(Dano1);
            Destroy(gameObject);
            return;
        }
    }

}
