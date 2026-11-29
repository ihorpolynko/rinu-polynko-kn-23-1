using UnityEngine;

public class IceObstacle : MonoBehaviour
{
    // Початкова швидкість перешкоди.
    public float baseSpeed = 2.5f;

    // Приріст швидкості за кожну секунду гри.
    public float accelerationPerSecond = 0.09f;

    // Максимальна швидкість перешкоди.
    public float maxSpeed = 8f;

    // Сила поштовху гравця вниз після зіткнення.
    public float downwardKnockback = 4f;

    // За цією координатою перешкода повертається нагору.
    public float recycleY = -8f;

    // Координата появи перешкоди над ігровим полем.
    public float spawnY = 7.5f;

    private Rigidbody2D rb;
    private IceGameManager gameManager;
    private IceRacer player;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        gameManager = FindFirstObjectByType<IceGameManager>();
        player = FindFirstObjectByType<IceRacer>();
    }

    private void FixedUpdate()
    {
        if (gameManager == null || gameManager.IsFinished)
            return;

        // Поступово збільшуємо швидкість протягом раунду.
        float speed = Mathf.Min(
            baseSpeed + gameManager.ElapsedTime * accelerationPerSecond,
            maxSpeed
        );

        Vector2 nextPosition =
            rb.position + Vector2.down * speed * Time.fixedDeltaTime;

        if (nextPosition.y <= recycleY)
            nextPosition = GetRandomSpawnPosition();

        // Рухаємо перешкоду засобами 2D-фізики.
        rb.MovePosition(nextPosition);
    }

    private Vector2 GetRandomSpawnPosition()
    {
        Vector2 spawnPosition = Vector2.zero;

        // Обираємо випадкову смугу й не з’являємося прямо біля гравця.
        for (int i = 0; i < 10; i++)
        {
            spawnPosition = new Vector2(
                Random.Range(-2.7f, 2.7f),
                spawnY + Random.Range(0f, 2f)
            );

            if (player == null ||
                Vector2.Distance(spawnPosition, player.transform.position) > 2f)
            {
                break;
            }
        }

        return spawnPosition;
    }
}