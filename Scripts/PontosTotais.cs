using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class PontosTotal : MonoBehaviour
{
    public static float PontosTotais2;
    public TextMeshProUGUI ContPont;

    void DefinirPonto()

    {
        ContPont.text = "" + PontosTotal.PontosTotais2.ToString();
    }

    void Start()
        {
        DefinirPonto();
        }

}
