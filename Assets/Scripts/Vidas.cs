using UnityEngine;
using UnityEngine.UI;

public class HealthSystem : MonoBehaviour
{
    [Header("Configuración de Vida")]
    public int maxHealth = 3; // Vida máxima
    public int currentHealth; // Vida actual

    [Header("Referencias UI")]
    public GameObject[] hearts; // Array de corazones en el UI

    [Header("Configuración de Curación")]
    public KeyCode healKey = KeyCode.K; // Tecla para curarse k

    private Animator anim;

    void Start()
    {
        currentHealth = maxHealth;

        anim = GetComponentInChildren<Animator>();

        UpdateHealthUI();
    }

    void Update()
    {
        // Curación con tecla K
        if (Input.GetKeyDown(healKey))
        {
            Heal(1);
        }
    }

    // Método para recibir daño
    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0) return; // Ya está muerto

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        Debug.Log("Jugador recibe " + damage + " de daño. Vida actual: " + currentHealth);

        UpdateHealthUI();

        // Animación de daño (opcional)
        if (anim != null)
        {
            anim.SetTrigger("Hurt"); // Asegúrate de tener este trigger en tu Animator
        }

        // Verificar si murió
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // Método para curarse
    public void Heal(int amount)
    {
        if (currentHealth >= maxHealth)
        {
            Debug.Log("Ya tienes vida máxima");
            return;
        }

        currentHealth += amount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        Debug.Log("Jugador se cura " + amount + ". Vida actual: " + currentHealth);

        // Actualizar UI
        UpdateHealthUI();

        // Animación de curación (puedes agregar esto después)
        if (anim != null)
        {
            // anim.SetTrigger("Heal");
        }
    }

    // Actualizar la UI de corazones
    void UpdateHealthUI()
    {
        for (int i = 0; i < hearts.Length; i++)
        {
            if (i < currentHealth)
            {
                hearts[i].SetActive(true); // Mostrar corazón
            }
            else
            {
                hearts[i].SetActive(false); // Ocultar corazón
            }
        }
    }

    // Método cuando el jugador muere
    void Die()
    {
        Debug.Log("Jugador ha muerto");

        // Animación de muerte (opcional)
        if (anim != null)
        {
            anim.SetTrigger("Death");
        }

        // Aquí puedes agregar lógica de game over
        // Por ejemplo: cargar escena de game over, desactivar controles, etc.
    }

    // Método opcional: curación completa
    public void FullHeal()
    {
        currentHealth = maxHealth;
        UpdateHealthUI();
        Debug.Log("Curación completa!");
    }
}