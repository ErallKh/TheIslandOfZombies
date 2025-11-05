using UnityEngine;

public class ObjectGenerator : MonoBehaviour
{
    // Массив префабов объектов, которые будут генерироваться
    public GameObject[] objectsPrefab;

    // Количество объектов для генерации
    public int objectCount = 10;

    // Границы карты
    public float minX, maxX, minY, maxY;

    // Запрещенная зона (X и Y)
    private readonly float forbiddenMinX = 99f;
    private readonly float forbiddenMaxX = 101f;
    private readonly float forbiddenMinY = 99f;
    private readonly float forbiddenMaxY = 101f;

    private void Start()
    {
        GenerateObjects();
    }

    private void GenerateObjects()
    {
        // Удалите этот блок, если хотите сохранять объекты между сценами
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        for (int i = 0; i < objectCount; i++)
        {
            Vector2 spawnPosition;

            // Генерация позиции, пока не найдем валидную
            do
            {
                spawnPosition = GetRandomPosition();
            }
            while (IsPositionInForbiddenZone(spawnPosition));

            // Случайный префаб из массива
            GameObject randomObject = objectsPrefab[Random.Range(0, objectsPrefab.Length)];

            // Создание объекта
            Instantiate(randomObject, spawnPosition, Quaternion.identity, transform);
        }
    }

    // Генерация случайной позиции в пределах границ
    private Vector2 GetRandomPosition()
    {
        float randomX = Random.Range(minX, maxX);
        float randomY = Random.Range(minY, maxY);
        return new Vector2(randomX, randomY);
    }

    // Проверка, находится ли позиция в запрещенной зоне
    private bool IsPositionInForbiddenZone(Vector2 position)
    {
        bool isInForbiddenX = position.x >= forbiddenMinX && position.x <= forbiddenMaxX;
        bool isInForbiddenY = position.y >= forbiddenMinY && position.y <= forbiddenMaxY;
        return isInForbiddenX && isInForbiddenY;
    }

    // Если нужно обновить генерацию, вызовите этот метод
    public void Regenerate()
    {
        GenerateObjects();
    }
}