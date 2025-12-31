using UnityEngine;

public class ControldeTextos : MonoBehaviour
{
    [SerializeField, TextArea(3, 10)] private string[] arrayTextos;
    [SerializeField] private UI_Manager uIManager;
    [SerializeField] private FemaleWarrior personaje;

    private int indice;

    private void Awake()
    {
        personaje = GameObject.FindGameObjectWithTag("Player").GetComponent<FemaleWarrior>();
    }

    void Update()
    {
        KeyDown();
    }
    private void KeyDown()
    {
        float distancia = Vector2.Distance(this.gameObject.transform.position, personaje.transform.position);
        if (distancia <= 2 && (Input.GetKeyDown(KeyCode.Space)))
        {
            uIManager.ActivaDesactivaCajaTextos(true);
            //FemaleWarrior.ChecarSiHablo(true);
            ActivaCartel();
        }
    }
    void ActivaCartel()
    {
        if (indice < arrayTextos.Length)
        {
            uIManager.MostrarTextos(arrayTextos[indice]);
            indice++;
        }
        else
        {
            uIManager.ActivaDesactivaCajaTextos(false);
            //FemaleWarrior.ChecarSiHablo(false);
        }
    }
}
