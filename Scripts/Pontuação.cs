using UnityEngine;
using UnityEngine.SceneManagement;

public class PontuaçaoMenu : MonoBehaviour
{

    public string MenuControle;

    public void VoltarMenu()
    {
        SceneManager.LoadScene("MenuPrincipal");
        Debug.Log("Função voltar ao menu chamada!");
    }
}