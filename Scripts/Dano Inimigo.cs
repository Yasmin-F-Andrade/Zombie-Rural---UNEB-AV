using UnityEngine;

public class Dardano : MonoBehaviour
{
    public int Dano1 = 1;

    private void OnCollisionEnter2D(Collision2D other)
    {
        Player jogador = other.gameObject.GetComponentInParent<Player>();

        if (jogador != null)
        {
            jogador.TomarDano(Dano1);
        }
    }
}