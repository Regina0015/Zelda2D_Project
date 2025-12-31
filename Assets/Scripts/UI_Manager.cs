using UnityEngine;
using TMPro;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine.UI;

public class UI_Manager : MonoBehaviour
{
    private int totalMonedas;
    [SerializeField] private TMP_Text textMonedas;
    [SerializeField] private List<GameObject> listaCorazones;
    [SerializeField] private Sprite corazonDesactivado;
    [SerializeField] private GameObject cajaTexto;
    [SerializeField] private TMP_Text textoDialogo;

    private void Start()
    {
        Coins_Moneda.sumaMoneda += SumarMonedas;
    }
    private void SumarMonedas(int moneda)
    {
        totalMonedas += moneda;
        textMonedas.text = totalMonedas.ToString();
    }
    public void RestaCorazones (int indice)
    {
        Image imagenCorazon = listaCorazones[indice].GetComponent<Image>();
        imagenCorazon.sprite = corazonDesactivado;
    }
    public void ActivaDesactivaCajaTextos(bool activado)
    {
        cajaTexto.SetActive(activado);
    }
    public void MostrarTextos(string texto)
    {
        textoDialogo.text = texto.ToString();
    }
}

