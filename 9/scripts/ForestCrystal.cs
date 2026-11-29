using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Робить готовий префаб кристала предметом, який можна зібрати.
/// Геометрія вже зберігається в LightCrystalMesh.asset: цей скрипт не створює Mesh.
/// Взаємодію реалізовано через Collider з Is Trigger та кінематичний Rigidbody.
/// </summary>
public class ForestCrystal : MonoBehaviour
{
    // Подія налаштовується в Inspector. На сцені має два слухачі:
    // ForestShield.ActivateShield дає буст, а ForestGameManager.CrystalCollected додає рахунок.
    // Кристал не залежить від конкретних реалізацій цих двох компонентів.
    [SerializeField] private UnityEvent onCollected = new UnityEvent();
    [SerializeField] private float rotationSpeed = 45f;

    // collected захищає від повторного зарахування одного предмета.
    // canCollect дозволяє менеджеру заборонити підбір у меню, на паузі та після завершення гри.
    private bool collected;
    private bool canCollect = true;

    /// <summary>
    /// Відновлює кристал для нової спроби: скидає прапорці збору та показує GameObject.
    /// Сам об'єкт не створюється наново, тому його позиція та посилання зберігаються.
    /// </summary>
    public void ResetCrystal()
    {
        collected = false;
        canCollect = true;
        gameObject.SetActive(true);
    }

    /// <summary>
    /// Дозволяє або забороняє збір предмета, наприклад на час меню чи паузи.
    /// </summary>
    /// <param name="value">True дозволяє гравцеві зібрати кристал.</param>
    public void SetCollectable(bool value) => canCollect = value;

    /// <summary>Показує, чи був цей кристал уже зібраний у поточному раунді.</summary>
    public bool IsCollected => collected;

    // Посилання на подію потрібне для її налаштування редактором або іншими компонентами.
    public UnityEvent CollectedEvent => onCollected;

    /// <summary>
    /// Повільно обертає кристал навколо вертикальної осі, щоб його було легше помітити.
    /// Time.deltaTime забезпечує однакову швидкість обертання за різної частоти кадрів.
    /// </summary>
    private void Update()
    {
        transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
    }

    /// <summary>
    /// Перевіряє, чи увійшов у тригер персонаж із CharacterController,
    /// запускає налаштовані події та ховає зібраний кристал.
    /// </summary>
    /// <param name="other">Collider об'єкта, що зайшов у тригер кристала.</param>
    private void OnTriggerEnter(Collider other)
    {
        // Приймаємо тільки персонажа з CharacterController.
        // Декорації або сторонні колайдери не повинні збирати предмети замість гравця.
        if (!canCollect || collected || other.GetComponent<CharacterController>() == null) return;

        // Спочатку ставимо прапорець, щоб ще один виклик тригера не подвоїв рахунок.
        collected = true;

        // Викликаємо всі призначені дії: буст другого префаба та збільшення лічильника.
        // Це зв'язок між двома власними компонентами за подією для варіанта 15.
        onCollected.Invoke();

        // Ховаємо предмет, а не знищуємо його: ResetCrystal зможе повернути його при повторі гри.
        gameObject.SetActive(false);
    }
}
