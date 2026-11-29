using UnityEngine;

/// <summary>
/// Керує польотом сови, запуском анімації заклинання та приземленням.
/// Під час заклинання сова створює prefab світлового кристала.
/// </summary>
public class OwlController : MonoBehaviour
{
    [Header("Параметри польоту сови")]
    [Tooltip("Prefab кристала, який сова створює під час заклинання.")]
    [SerializeField] private GameObject crystalPrefab;

    [Tooltip("Швидкість горизонтального руху сови. Знак задає напрямок.")]
    [SerializeField] private float speed = 8f;

    [Tooltip("Пауза між заклинаннями після завершення поточного циклу.")]
    [SerializeField] private float timeBetweenCrystalCasts = 2.8f;

    [Tooltip("Крайня відстань польоту ліворуч і праворуч від центра.")]
    [SerializeField] private float leftRightDistance = 30f;

    [Tooltip("Імовірність змінити напрямок за один крок фізики.")]
    [SerializeField] private float chanceDirections = 0.01f;

    [Header("Приземлення сови")]
    [Tooltip("Точка, до якої сова летить після завершення гри.")]
    [SerializeField] private Transform landingPoint;

    [Tooltip("Швидкість руху сови до точки приземлення.")]
    [SerializeField] private float landingSpeed = 10f;

    [Tooltip("Відстань до точки, на якій сова вважається приземленою.")]
    [SerializeField] private float landingDistance = 0.2f;

    private Animator animator;
    private bool isLanding;
    private bool hasLanded;
    private bool castInProgress;

    /// <summary>
    /// Знаходить Animator на моделі сови та запускає перше заклинання із затримкою.
    /// </summary>
    private void Start()
    {
        animator = GetComponentInChildren<Animator>();
        Invoke(nameof(BeginCasting), 1.5f);
    }

    /// <summary>
    /// Рухає сову між межами польоту або спрямовує її до точки приземлення.
    /// </summary>
    private void Update()
    {
        if (hasLanded)
        {
            return;
        }

        if (isLanding)
        {
            MoveToLandingPoint();
            return;
        }

        Vector3 position = transform.position;
        position.x += speed * Time.deltaTime;

        if (position.x < -leftRightDistance)
        {
            speed = Mathf.Abs(speed);
        }
        else if (position.x > leftRightDistance)
        {
            speed = -Mathf.Abs(speed);
        }

        transform.position = position;

        if (animator != null)
        {
            animator.SetBool("Moving", Mathf.Abs(speed) > 0.01f);

            // Модель повертається в напрямку руху, коли змінюється знак швидкості.
            transform.rotation = speed < 0f
                ? Quaternion.identity
                : Quaternion.Euler(0f, 180f, 0f);
        }
    }

    /// <summary>
    /// Іноді змінює напрямок польоту, щоб рух сови не був повністю передбачуваним.
    /// </summary>
    private void FixedUpdate()
    {
        if (!isLanding && !hasLanded && Random.value < chanceDirections)
        {
            speed *= -1f;
        }
    }

    /// <summary>
    /// Запускає анімацію заклинання і ставить резервний виклик створення кристала.
    /// Animation Event зазвичай викликає ReleaseCrystal у точний кадр кидка.
    /// </summary>
    private void BeginCasting()
    {
        if (isLanding || hasLanded)
        {
            return;
        }

        if (animator != null)
        {
            animator.SetTrigger("Cast");
        }

        castInProgress = true;

        // Резерв потрібен на випадок, якщо в кліпі не налаштовано Animation Event.
        Invoke(nameof(ReleaseCrystal), 0.65f);
        Invoke(nameof(EndCast), 1.25f);
    }

    /// <summary>
    /// Створює кристал біля сови. Метод викликається Animation Event або резервним таймером.
    /// </summary>
    public void ReleaseCrystal()
    {
        if (!castInProgress || isLanding || hasLanded)
        {
            return;
        }

        // Скидаємо прапорець одразу, щоб подія анімації й таймер не створили два кристали.
        castInProgress = false;
        CancelInvoke(nameof(ReleaseCrystal));

        if (crystalPrefab == null)
        {
            Debug.LogWarning("Для сови не призначено prefab світлового кристала.", this);
            return;
        }

        Vector3 spawnPosition = transform.position + transform.forward * 1.5f + Vector3.down * 1.5f;
        Instantiate(crystalPrefab, spawnPosition, Quaternion.identity);
    }

    /// <summary>
    /// Завершує цикл заклинання і планує наступний після заданої паузи.
    /// </summary>
    private void EndCast()
    {
        castInProgress = false;
        Invoke(nameof(BeginCasting), Mathf.Max(0.8f, timeBetweenCrystalCasts));
    }

    /// <summary>
    /// Починає фінальний політ сови до посадкового майданчика після завершення гри.
    /// </summary>
    public void StartLanding()
    {
        if (isLanding || hasLanded)
        {
            return;
        }

        if (landingPoint == null)
        {
            Debug.LogWarning("Для сови не призначено точку приземлення.", this);
            return;
        }

        isLanding = true;
        castInProgress = false;
        CancelInvoke();

        if (animator != null)
        {
            animator.SetTrigger("Land");
        }
    }

    /// <summary>
    /// Плавно наближає сову до цільової точки та фіксує її позицію після прибуття.
    /// </summary>
    private void MoveToLandingPoint()
    {
        transform.position = Vector3.MoveTowards(
            transform.position,
            landingPoint.position,
            landingSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, landingPoint.position) <= landingDistance)
        {
            transform.position = landingPoint.position;
            isLanding = false;
            hasLanded = true;
        }
    }

    /// <summary>
    /// Дає змогу призначити точку приземлення з іншого компонента, якщо це потрібно.
    /// </summary>
    /// <param name="target">Transform точки, до якої має прилетіти сова.</param>
    public void SetLandingPoint(Transform target)
    {
        landingPoint = target;
    }
}
