//Regina Elizabeth Flores Sosa
//Script para el movimiento y ataque del monstruo esqueleto, guia principal DédaloLab

using UnityEngine;

public class Monster : MonoBehaviour
{
    [Header("Referencias")]
    public Transform player; // Referencia al jugador
    public Animator anim; // Animator del monstruo
    
    [Header("Configuración de Detección")]
    public float detectionRange = 3f; // Rango para detectar al jugador
    public float attackRange = 1.5f; // Rango para atacar
    
    [Header("Configuración de Ataque")]
    public float attackCooldown = 2f; // Tiempo entre ataques
    public int attackDamage = 10; // Daño del ataque
    
    [Header("Configuración de Movimiento")]
    public float moveSpeed = 2f; // Velocidad de movimiento
    
    private float lastAttackTime = -999f; // Tiempo del último ataque
    private bool isAttacking = false;
    private SpriteRenderer spriteRenderer;
    
    void Start()
    {
        // Obtener componentes (buscar en este objeto o en sus hijos)
        if (anim == null)
            anim = GetComponentInChildren<Animator>();
            
        // Buscar SpriteRenderer en este objeto o en sus hijos
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        
        // Buscar al jugador automáticamente si no está asignado
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
                player = playerObj.transform;
        }
    }
    
    void Update()
    {
        if (player == null) return;
        
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        
        // Si el jugador está en rango de detección
        if (distanceToPlayer <= detectionRange)
        {
            // Voltear hacia el jugador
            FlipTowardsPlayer();
            
            // Si está en rango de ataque y no está atacando
            if (distanceToPlayer <= attackRange)
            {
                // Intentar atacar si ha pasado el cooldown
                if (Time.time >= lastAttackTime + attackCooldown && !isAttacking)
                {
                    Attack();
                }
                else
                {
                    // Animación idle
                    anim.SetBool("AnimationSkeleton", false);
                }
            }
            else
            {
                // Perseguir al jugador si no está atacando
                if (!isAttacking)
                {
                    ChasePlayer();
                }
            }
        }
        else
        {
            // Animación idle cuando está lejos
            anim.SetBool("AnimationSkeleton", false);
        }
    }
    
    void ChasePlayer()
    {
        // Moverse hacia el jugador
        Vector2 direction = (player.position - transform.position).normalized;
        transform.position = Vector2.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);
        
        // Activar animación de caminar
        anim.SetBool("AnimationSkeleton", true);
    }
    
    void FlipTowardsPlayer()
    {
        // Voltear el sprite según la dirección del jugador
        if (spriteRenderer != null)
        {
            if (player.position.x < transform.position.x)
            {
                spriteRenderer.flipX = true; // Mirar a la izquierda
            }
            else
            {
                spriteRenderer.flipX = false; // Mirar a la derecha
            }
        }
    }
    
    void Attack()
    {
        isAttacking = true;
        lastAttackTime = Time.time;
        
        // Activar animación de ataque
        anim.SetTrigger("AttackSkeleton");
        
        // Aplicar daño al jugador (puedes llamar esto desde un Animation Event)
        DealDamageToPlayer();
        
        // Terminar ataque después de la duración de la animación
        Invoke("EndAttack", 0.5f); // Ajusta el tiempo según tu animación
    }
    
    void DealDamageToPlayer()
    {
        // Verificar si el jugador tiene el script FemaleWarrior
        FemaleWarrior warrior = player.GetComponent<FemaleWarrior>();
        if (warrior != null)
        {
            warrior.RecibirDanio(1); // Quitar 1 corazón
            Debug.Log("Monster ataca al jugador");
        }
    }
    
    void EndAttack()
    {
        isAttacking = false;
    }
    
    // Método opcional: recibir daño
    public void TakeDamage(int damage)
    {
        Debug.Log("Monster recibe " + damage + " de daño");
        // Aquí puedes agregar lógica de salud y muerte
        
        // Ejemplo: animación de daño
        // anim.SetTrigger("Hit");
    }
    
    // Visualizar rangos en el editor
    void OnDrawGizmosSelected()
    {
        // Rango de detección (amarillo)
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        
        // Rango de ataque (rojo)
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}