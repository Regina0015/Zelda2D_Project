//Regina E Flores Sosa
// 31 de Julio de 2025
// Script para manejar la suma de monedas en el juego, guia de Dédalo Lab

using UnityEngine;

public class Coins_Moneda : MonoBehaviour
{
    public delegate void SumaMoneda(int moneda);
    public static event SumaMoneda sumaMoneda;

    [SerializeField] private int cantidadMonedas;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (sumaMoneda != null)
            {
                SumarMoneda();
                Destroy(this.gameObject);
            }
        }
    }

    private void SumarMoneda()
    {
        sumaMoneda(cantidadMonedas); 
    }
}
