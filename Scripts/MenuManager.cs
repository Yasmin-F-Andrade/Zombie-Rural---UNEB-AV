using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuPrincipalManager : MonoBehaviour
{

    public string MenuPrincipal;

    public void IniciarJogo()
    {
        SceneManager.LoadScene("Seleção");
        Debug.Log("Função IniciarJogo chamado!");
    }

    public void AbrirObjetivos()
    {
        SceneManager.LoadScene("Objetivos");
        Debug.Log("Função AbrirObjetivos chamada!");
    }

    public void AbrirControles()
    {
        SceneManager.LoadScene("Controles");
        Debug.Log("Abrindo Controles");
    }

    public void AbrirPontuação()
    {
        SceneManager.LoadScene("Pontuação");
        Debug.Log("Abrindo Pontuação");

    }
}
