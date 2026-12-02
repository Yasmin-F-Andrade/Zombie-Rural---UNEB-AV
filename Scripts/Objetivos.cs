using UnityEngine;
using UnityEngine.SceneManagement;

public class ObjetivosMenu : MonoBehaviour
{

    public string MenuObjetivo;

    public void VoltarMenu()
    {
        SceneManager.LoadScene("MenuPrincipal");
        Debug.Log("Função voltar ao menu chamada!");
    }
}