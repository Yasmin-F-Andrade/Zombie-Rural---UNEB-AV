using UnityEngine;
using UnityEngine.SceneManagement;

public class SeleçãoMenu : MonoBehaviour
{

    public string MenuSeleção;

    public void CapitãoSilva()
    {
        SceneManager.LoadScene("GameCapitão");
        Debug.Log("Função Selecionar Capitão chamada!");
    }
    public void CapitãSilva()
    {
        SceneManager.LoadScene("GameCapitã");
        Debug.Log("Função Selecionar Capitã chamada!");
    }
    public void VoltarMenu()
    {
        SceneManager.LoadScene("MenuPrincipal");
        Debug.Log("Função voltar ao menu chamada!");
    }
}
