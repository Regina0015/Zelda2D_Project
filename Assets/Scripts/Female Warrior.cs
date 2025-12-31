// Regina Elizabeth Flores Sosa
// 31 de Julio de 2025 
//Script para el movimiento y ataque de la guerrera femenina, guia principal DédaloLab
using UnityEngine;
public class FemaleWarrior : MonoBehaviour
{
    [SerializeField] private float velocidad;
    [SerializeField] private BoxCollider2D ColEspada;
    private Rigidbody2D rig;
    private Animator anim;
    private SpriteRenderer spriteWarrior;
    private bool estoyHablando;
    private int vidaPersonaje = 3;
    [SerializeField] UI_Manager uIManager;
    private float posColX = 1;
    private float posColY = 0;
    private bool estaMuerto = false;

    private void Awake()
    {
        rig = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
        spriteWarrior = GetComponentInChildren<SpriteRenderer>();
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && estoyHablando == false)
        {
            anim.SetTrigger("Ataca");
        }
        if (Input.GetKeyDown(KeyCode.H))
        {
            CausarHerida();
        }
    }
    //private void ChecarSiHablo(bool hablando)
    //{
    //  estoyHablando = hablando;
    //}
    private void FixedUpdate()
    {
        Movimiento();
    }
    private void Movimiento()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        if (estoyHablando == false)
        {
            rig.linearVelocity = new Vector2(horizontal, vertical) * velocidad;
            anim.SetFloat("Caminar", Mathf.Abs(rig.linearVelocity.magnitude));
        }
        //Conrola cuando da la vuelta 
        if (horizontal > 0)
        {
            ColEspada.offset = new Vector2(posColX, posColY);
            spriteWarrior.flipX = false;
        }
        else if (horizontal < 0)
        {
            ColEspada.offset = new Vector2(-posColX, posColY);
            spriteWarrior.flipX = true;
        }
    }
    private void CausarHerida()
    {
        if (vidaPersonaje > 0)
        {
            vidaPersonaje--;
            uIManager.RestaCorazones(vidaPersonaje);
        }
        if (vidaPersonaje == 0)
        {
            anim.SetTrigger("Muere");
            Invoke(nameof(Morir), 1f);
        }
    }
    private void Morir()
    {
        Destroy(this.gameObject);
    }
    public void RecibirDanio(int cantidad)
    {
        if (estaMuerto) return;

        if (vidaPersonaje > 0)
        {
            vidaPersonaje -= cantidad;
            uIManager.RestaCorazones(vidaPersonaje);
        }
        if (vidaPersonaje <= 0)
        {
            estaMuerto = true;
            rig.linearVelocity = Vector2.zero;
            anim.SetTrigger("Muere");
            Invoke(nameof(Morir), 1f);
        }
    }
}