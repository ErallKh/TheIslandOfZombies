using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    public float maxHealth = 100; 
    public float regenerationHealth;
    private float Timer;
    public float TimerRegen;

    public float currentHealth;
    public GameObject loseMenu;
    public Image hpFill;

    void FixedUpdate()
    {
        Timer -= Time.deltaTime;
        if(Timer<=0f && currentHealth < maxHealth)
        {
            currentHealth += regenerationHealth;
            Timer = TimerRegen;
            float hpPercent = currentHealth/maxHealth;
            hpFill.fillAmount = hpPercent;
        }
    }
    private void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
        
        float hpPercent = currentHealth/maxHealth;
        hpFill.fillAmount = hpPercent;
    }

    private void Die()
    {
        loseMenu.SetActive(true);
        Time.timeScale = 0;
    }
}
        