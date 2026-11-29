using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Рухає захисну сферу за курсором і реєструє перехоплення світлових кристалів.
/// </summary>
public class EnergyShield : MonoBehaviour
{
    private Camera gameCamera;
    private CrystalGameManager gameManager;

    /// <summary>
    /// Отримує менеджер гри безпосередньо під час створення сфери.
    /// Це надійніше за повторний пошук компонента на камері.
    /// </summary>
    /// <param name="manager">Менеджер, який створив цю захисну сферу.</param>
    public void SetGameManager(CrystalGameManager manager)
    {
        gameManager = manager;
    }

    /// <summary>
    /// Зберігає посилання на камеру та менеджер гри, щоб не шукати їх при кожному кадрі.
    /// </summary>
    private void Start()
    {
        gameCamera = Camera.main;

        if (gameCamera != null && gameManager == null)
        {
            gameManager = gameCamera.GetComponent<CrystalGameManager>();
        }
        else if (gameCamera == null)
        {
            Debug.LogError("На сцені не знайдено камеру з тегом MainCamera.", this);
        }
    }

    /// <summary>
    /// Переміщує сферу по горизонталі до позиції курсора миші.
    /// </summary>
    private void Update()
    {
        if (Mouse.current == null || gameCamera == null)
        {
            return;
        }

        Vector2 mousePosition = Mouse.current.position.ReadValue();

        // Відстань до площини об'єктів перед камерою потрібна ScreenToWorldPoint.
        float distanceFromCamera = -gameCamera.transform.position.z;
        Vector3 screenPosition = new Vector3(mousePosition.x, mousePosition.y, distanceFromCamera);
        Vector3 worldPosition = gameCamera.ScreenToWorldPoint(screenPosition);

        Vector3 shieldPosition = transform.position;
        shieldPosition.x = worldPosition.x;
        transform.position = shieldPosition;
    }

    /// <summary>
    /// Знищує кристал після зіткнення та повідомляє менеджеру про упійманий предмет.
    /// </summary>
    /// <param name="collision">Дані про об'єкт, з яким зіткнулася сфера.</param>
    private void OnCollisionEnter(Collision collision)
    {
        GameObject collidedObject = collision.gameObject;

        // Перевіряємо і тег, і компонент: другий варіант лишається надійним,
        // навіть якщо тег prefab випадково змінили в Inspector.
        bool isCrystal = collidedObject.CompareTag("LightCrystal") ||
                         collidedObject.GetComponent<CrystalProjectile>() != null;

        if (!isCrystal)
        {
            return;
        }

        Destroy(collidedObject);

        if (gameManager != null)
        {
            gameManager.CrystalCaught();
        }
    }
}
