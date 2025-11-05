using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] enemys;
    [SerializeField] private float spawnInterval = 3f; 
    [SerializeField] private int chanceStrong = 150; // Сделать SerializeField для настройки в инспекторе
    [SerializeField] private Vector2 spawnAreaSize = new Vector2(5f, 5f);
    [SerializeField] private float sempaiCooldown = 100f; // Вынести в настройки
    
    private float timer;
    private float lastSempaiSpawnTime = -100f; // Инициализировать так, чтобы можно было спавнить сразу

    private void Start()
    {
        timer = spawnInterval; 
    }

    private void Update()
    {
        timer -= Time.deltaTime;
        if (timer <= 0)
        {
            SpawnEnemy();
            timer = spawnInterval;
        }
    }

    private void SpawnEnemy()
    {
        int randomSpawn = Random.Range(1, chanceStrong);
        Vector2 spawnPosition = GetRandomSpawnPosition();
        
        switch (randomSpawn)
        {
            case 1:
                Instantiate(enemys[1], spawnPosition, Quaternion.identity);
                break;
            case 2:
                TrySpawnSempai(spawnPosition);
                break;
            default:
                Instantiate(enemys[0], spawnPosition, Quaternion.identity);
                break;
        }
        
        if (chanceStrong > 6)
            chanceStrong--;
    }

    private void TrySpawnSempai(Vector2 spawnPosition)
    {
        if (Time.time - lastSempaiSpawnTime >= sempaiCooldown)
        {
            Instantiate(enemys[2], spawnPosition, Quaternion.identity);
            lastSempaiSpawnTime = Time.time;

        }
        else
        {
            Instantiate(enemys[0], spawnPosition, Quaternion.identity);
        }
    }

    private Vector2 GetRandomSpawnPosition()
    {
        return new Vector2(
            transform.position.x + Random.Range(-spawnAreaSize.x / 2, spawnAreaSize.x / 2), 
            transform.position.y + Random.Range(-spawnAreaSize.y / 2, spawnAreaSize.y / 2)
        );
    }
}
