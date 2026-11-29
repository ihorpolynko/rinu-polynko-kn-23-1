using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// Керує рахунком, запасом захисних сфер і завершенням гри зі світловими кристалами.
/// Компонент розміщується на головній камері, щоб сфери могли рухатися за курсором.
/// </summary>
public class CrystalGameManager : MonoBehaviour
{
    [Header("Захист гравця")]
    [Tooltip("Prefab однієї захисної сфери, яку можна пересувати мишею.")]
    [SerializeField] private GameObject energyShieldPrefab;

    [Tooltip("Кількість сфер, які створюються на початку гри.")]
    [SerializeField] private int initialShieldCount = 3;

    [Tooltip("Висота, на якій розташований ряд захисних сфер.")]
    [SerializeField] private float shieldSpawnY = -6f;

    [Header("Інтерфейс рахунку")]
    [Tooltip("Текстове поле, у якому відображається кількість упійманих кристалів.")]
    [SerializeField] private TextMeshProUGUI scoreLabel;

    [Header("Посилання на сову")]
    [Tooltip("Сова, яка приземлиться, коли гравець втратить усі захисні сфери.")]
    [SerializeField] private OwlController owl;

    [Tooltip("Список створених захисних сфер. Він заповнюється під час запуску гри.")]
    [SerializeField] private List<GameObject> shields = new List<GameObject>();

    private int score;
    private bool gameOver;

    /// <summary>
    /// Дозволяє призначити сову з іншого компонента під час виконання гри.
    /// </summary>
    /// <param name="targetOwl">Компонент керування совою.</param>
    public void SetOwl(OwlController targetOwl)
    {
        owl = targetOwl;
    }

    /// <summary>
    /// Скидає рахунок та створює захисні сфери різного розміру.
    /// </summary>
    private void Start()
    {
        shields = new List<GameObject>();
        score = 0;
        gameOver = false;

        UpdateScoreLabel();

        if (energyShieldPrefab == null)
        {
            Debug.LogError("Не призначено prefab захисної сфери.", this);
            return;
        }

        for (int i = 1; i <= initialShieldCount; i++)
        {
            GameObject shield = Instantiate(energyShieldPrefab);
            shield.transform.position = new Vector3(0f, shieldSpawnY, 0f);

            // Кожна наступна сфера більша, щоб утворити вкладений захисний бар'єр.
            float diameter = 1.5f * i;
            shield.transform.localScale = new Vector3(diameter, diameter, diameter);

            // Передаємо менеджер напряму, щоб сфера не залежала від пошуку Camera.main.
            EnergyShield shieldController = shield.GetComponent<EnergyShield>();
            if (shieldController != null)
            {
                shieldController.SetGameManager(this);
            }

            shields.Add(shield);
        }
    }

    /// <summary>
    /// Реєструє кристал, який зловила захисна сфера, і за потреби зменшує захист.
    /// </summary>
    public void CrystalCaught()
    {
        if (gameOver)
        {
            return;
        }

        score++;
        UpdateScoreLabel();

        // За умовами гри кожні два впіймані кристали забирають одну сферу.
        if (score % 2 == 0)
        {
            RemoveShield();
        }
    }

    /// <summary>
    /// Видаляє найменшу активну сферу. Якщо сфер більше немає, завершує гру.
    /// </summary>
    private void RemoveShield()
    {
        if (gameOver || shields == null || shields.Count == 0)
        {
            return;
        }

        // Сфери додаються від найменшої до найбільшої, тому перша в списку зникає першою.
        GameObject shield = shields[0];
        shields.RemoveAt(0);

        if (shield != null)
        {
            Destroy(shield);
        }

        Debug.Log($"Захисних сфер залишилося: {shields.Count}");

        if (shields.Count == 0)
        {
            gameOver = true;
            Debug.Log("Гру завершено: усі захисні сфери втрачено.");

            if (owl != null)
            {
                owl.StartLanding();
            }
        }
    }

    /// <summary>
    /// Оновлює підпис рахунку, якщо текстове поле призначено в Inspector.
    /// </summary>
    private void UpdateScoreLabel()
    {
        if (scoreLabel != null)
        {
            scoreLabel.text = $"Кристали: {score}";
        }
    }
}
