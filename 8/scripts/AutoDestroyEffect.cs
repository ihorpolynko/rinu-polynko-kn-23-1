using UnityEngine;

/// <summary>
/// Автоматично видаляє тимчасовий візуальний ефект після заданого часу.
/// Додається до prefab частинок, щоб завершені ефекти не залишалися в сцені.
/// </summary>
public class AutoDestroyEffect : MonoBehaviour
{
    [Tooltip("Час у секундах, протягом якого ефект залишається активним.")]
    [SerializeField] private float lifetime = 2f;

    /// <summary>
    /// Заплановує видалення ефекту після завершення його показу.
    /// </summary>
    private void Start()
    {
        Destroy(gameObject, lifetime);
    }
}
