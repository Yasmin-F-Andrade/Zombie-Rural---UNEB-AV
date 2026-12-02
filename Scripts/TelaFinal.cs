using UnityEngine;
using UnityEngine.SceneManagement;

public class FinalManager : MonoBehaviour
{

    public string TelaFinalControle;

    public void JogarNovamente()
    {
        SceneManager.LoadScene("Seleção");
        Debug.Log("Função Jogar Novamente chamado!");
    }

    public void VoltarMenu()
    {
        SceneManager.LoadScene("MenuPrincipal");
        Debug.Log("Função voltar ao menu chamada!");

    }
}