using UnityEngine;

public class Projectile : MonoBehaviour
{
    public int damage = 10; // Урон снаряда
    public float lifetime = 2f; // Время жизни снаряда

    private void Start()
    {
        // Уничтожаем снаряд через указанное время
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Проверяем, столкнулся ли снаряд с врагом
        if (collision.CompareTag("Enemy"))
        {
            // Наносим урон врагу
            EnemyHealth enemyHealth = collision.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(damage);
            }

            // Уничтожаем снаряд
            Destroy(gameObject);
        }
    }
}
