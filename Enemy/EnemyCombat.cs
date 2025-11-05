using UnityEngine;

public class EnemyCombat : MonoBehaviour
{
    [SerializeField] private float attackRange = 1f;
    [SerializeField] private int attackDamage = 10; 
    [SerializeField] private float attackCooldown = 1f;
    
    private Transform player;
    private float lastAttackTime;
    private PlayerHealth playerHealth;
    private EnemyMovement enemyMovement;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        playerHealth = player.GetComponent<PlayerHealth>();
        enemyMovement = GetComponent<EnemyMovement>();
    }

    private void Update()
    {
        if (player == null || playerHealth == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        
        if (distanceToPlayer <= attackRange)
        {
            enemyMovement?.SetMovement(false);
            TryAttack();
        }
        else
        {
            enemyMovement?.SetMovement(true);
        }
    }

    private void TryAttack()
    {
        if (Time.time - lastAttackTime >= attackCooldown)
        {
            Attack();
            lastAttackTime = Time.time;
        }
    }

    private void Attack()
    {
        playerHealth.TakeDamage(attackDamage);
        // Здесь можно добавить анимацию атаки или звук
    }

    public void SetAttackDamage(int damage)
    {
        attackDamage = damage;
    }

    public void SetAttackCooldown(float cooldown)
    {
        attackCooldown = cooldown;
    }

    public float GetAttackRange()
    {
        return attackRange;
    }
}