using UnityEngine;

public class WorldGenerator : MonoBehaviour
{
    [Header("World Settings")]
    public int width = 10; // Ширина мира
    public int height = 10; // Высота мира
    public float tileSize = 1.0f; // Размер тайла

    [Header("Tile Prefabs")]
    public GameObject[] tilePrefabs; // Массив префабов тайлов
    public Transform worldParent; // Родительский объект для всех тайлов

    void Start()
    {
        GenerateWorld();
    }

    void GenerateWorld()
    {
        // Проверяем наличие префабов
        if (tilePrefabs == null || tilePrefabs.Length == 0)
        {
            Debug.LogError("No tile prefabs assigned!");
            return;
        }

        // Создаем родительский объект, если не назначен
        if (worldParent == null)
        {
            worldParent = new GameObject("WorldTiles").transform;
            worldParent.parent = this.transform;
        }

        // Проходим по всем ячейкам сетки
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                // Выбираем случайный префаб
                int randomIndex = Random.Range(0, tilePrefabs.Length);
                GameObject tilePrefab = tilePrefabs[randomIndex];

                // Создаем экземпляр префаба
                Vector3 position = new Vector3(x * tileSize, y * tileSize, 0);
                GameObject tileInstance = Instantiate(tilePrefab, position, Quaternion.identity, worldParent);

                // Переименовываем для удобства
                tileInstance.name = $"Tile_{x}_{y}_{tilePrefab.name}";
            }
        }
    }

    // Метод для очистки сгенерированного мира
    public void ClearWorld()
    {
        if (worldParent != null)
        {
            DestroyImmediate(worldParent.gameObject);
        }
    }

    // Метод для перегенерации мира
    public void RegenerateWorld()
    {
        ClearWorld();
        GenerateWorld();
    }
}