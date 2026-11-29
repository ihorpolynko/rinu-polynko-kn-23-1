using UnityEngine;

/// <summary>
/// Активує навколо гравця візуальний щит і тимчасово збільшує його швидкість.
/// Тривалість ефекту рахується окремо, після завершення швидкість повертається до початкової.
/// </summary>
public class ForestShield : MonoBehaviour
{
    [Header("Відображення щита")]
    [Tooltip("Renderer об'єкта щита. Він вмикається лише на час активного бусту.")]
    [SerializeField] private Renderer shieldRenderer;

    [Header("Параметри гравця")]
    [Tooltip("Контролер Starter Assets, швидкість якого тимчасово змінюється.")]
    [SerializeField] private StarterAssets.ThirdPersonController controller;

    [Header("Параметри бусту")]
    [Tooltip("Тривалість дії прискорення у секундах.")]
    [SerializeField] private float duration = 5f;

    [Tooltip("Швидкість ходьби та бігу, поки щит активний.")]
    [SerializeField] private float boostedSpeed = 7f;

    // Зберігаємо базову швидкість до активації ефекту, щоб коректно її відновити.
    private float normalSpeed;

    // Час, що залишився до автоматичного вимкнення щита.
    private float timeLeft;

    /// <summary>
    /// Знаходить контролер гравця, якщо посилання не задане в Inspector,
    /// та запам'ятовує початкову швидкість.
    /// </summary>
    private void Awake()
    {
        if (controller == null) controller = GetComponentInParent<StarterAssets.ThirdPersonController>();
        if (controller != null) normalSpeed = controller.MoveSpeed;
    }

    /// <summary>Гарантує, що на початку сцени щит вимкнений.</summary>
    private void Start() => ResetShield();

    /// <summary>
    /// Відновлює швидкість і вимикає графіку, якщо компонент щита вимкнули.
    /// </summary>
    private void OnDisable() => ResetShield();

    /// <summary>Показує, чи залишився час дії бусту.</summary>
    public bool IsActive => timeLeft > 0f;

    /// <summary>
    /// Скидає таймер, ховає модель щита та відновлює звичайні швидкості руху.
    /// Викликається на старті, після завершення бусту та при перезапуску раунду.
    /// </summary>
    public void ResetShield()
    {
        timeLeft = 0f;
        if (shieldRenderer != null) shieldRenderer.enabled = false;
        if (controller != null)
        {
            controller.MoveSpeed = normalSpeed;
            controller.SprintSpeed = normalSpeed;
        }
    }

    /// <summary>
    /// Вмикає модель щита, перезапускає таймер і задає швидкість бусту.
    /// Якщо кристал зібрати повторно, відлік починається заново.
    /// </summary>
    public void ActivateShield()
    {
        timeLeft = duration;
        if (shieldRenderer != null)
        {
            shieldRenderer.enabled = true;
        }
        if (controller != null)
        {
            controller.MoveSpeed = boostedSpeed;
            controller.SprintSpeed = boostedSpeed;
        }
        Debug.Log($"Кристал зібрано: щит дає прискорення на {duration:0.#} секунд.");
    }

    /// <summary>Відраховує час бусту та скидає його, коли таймер доходить до нуля.</summary>
    private void Update()
    {
        if (timeLeft <= 0f) return;
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f) ResetShield();
    }
}
