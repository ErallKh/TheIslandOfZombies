using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    private float maxHealth = 30; 
    private float currentHealth;
    private GameManager gameManager;
    [SerializeField]private Sprite newSprite; 
    private Collider2D collider2d;
    //public delegate void EnemyDied();
    //public event EnemyDied OnEnemyDied;

    private void Start()
    {
        currentHealth = maxHealth;
        collider2d = GetComponent<Collider2D>();
        gameManager = FindObjectOfType<GameManager>();
    }
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
            Die();
    }
    private void Die()
    {
        DisableScriptsEnemy();
        KillReward();
        Destroy(gameObject, 2f);
    }
    private void DisableScriptsEnemy()
    {
        EnemyMovement EnemyComp = GetComponent<EnemyMovement>();
        EnemyCombat enemyCombat = GetComponent<EnemyCombat>();
        Animator anim = GetComponent<Animator>();
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        enemyCombat.enabled = false;
        collider2d.enabled = false;
        EnemyComp.enabled = false;
        anim.enabled = false;
        if (spriteRenderer != null && newSprite != null)
            spriteRenderer.sprite = newSprite;
    }
    private void KillReward()
    {
        gameManager?.AddKill();
    }
}
