using UnityEngine;

public class EventSpawner : MonoBehaviour
{
    // Prefab перешкоди та бонусу швидкості.
    public GameObject obstaclePrefab;
    public GameObject bonusPrefab;

    // Межі випадкового інтервалу між появами подій у секундах.
    public float minInterval = 5f;
    public float maxInterval = 9f;

    // Поточна подія на ігровому полі.
    private GameObject activeEvent;

    // Час до наступної появи події.
    private float timer;

    private void Start()
    {
        // Перша подія з’явиться через випадковий проміжок часу.
        timer = Random.Range(minInterval, maxInterval);
    }

    private void Update()
    {
        // Поки поточна подія існує, нову не створюємо.
        if (activeEvent != null)
            return;

        // Зменшуємо час до появи наступної події.
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            SpawnEvent();

            // Наступна подія з’явиться через новий випадковий проміжок часу.
            timer = Random.Range(minInterval, maxInterval);
        }
    }

    private void SpawnEvent()
    {
        // Випадково обираємо перешкоду або бонус.
        GameObject prefab = Random.value < 0.5f
            ? obstaclePrefab
            : bonusPrefab;

        // Обмежуємо появу центральною частиною ігрового поля,
        // щоб подія не з’являлася поверх ракеток.
        float minX = Mathf.Max(GameManager.bottom.x + 1.5f, -2f);
        float maxX = Mathf.Min(GameManager.top.x - 1.5f, 2f);
        float minY = GameManager.bottom.y + 1.5f;
        float maxY = GameManager.top.y - 1.5f;

        // Якщо поле замале, використовуємо його центр.
        if (minX > maxX)
        {
            minX = 0;
            maxX = 0;
        }

        if (minY > maxY)
        {
            minY = 0;
            maxY = 0;
        }

        // Обираємо випадкову позицію та створюємо подію.
        Vector2 position = new Vector2(
            Random.Range(minX, maxX),
            Random.Range(minY, maxY)
        );

        activeEvent = Instantiate(prefab, position, Quaternion.identity);
    }
}