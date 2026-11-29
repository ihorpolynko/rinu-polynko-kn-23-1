using UnityEngine;

/// <summary>
/// Керує поведінкою кристала після створення: додає обертання,
/// створює ефект зіткнення та видаляє об'єкт після удару або падіння за межі сцени.
/// </summary>
public class CrystalProjectile : MonoBehaviour
{
    [Header("Ефект зіткнення")]
    [Tooltip("Prefab частинок, який з'являється в місці удару кристала.")]
    [SerializeField] private GameObject impactEffectPrefab;

    [Tooltip("Висота, нижче якої кристал видаляється, якщо він ні з чим не зіткнувся.")]
    [SerializeField] private float destroyBelowY = -9f;

    // Цей прапорець не дає створити ефект або видалити кристал повторно.
    private bool impacted;

    /// <summary>
    /// Додає випадковий імпульс обертання, щоб кристал виглядав рухомим у польоті.
    /// </summary>
    private void Start()
    {
        Rigidbody body = GetComponent<Rigidbody>();

        if (body != null)
        {
            Vector3 randomTorque = Random.onUnitSphere * Random.Range(1.5f, 4f);
            body.AddTorque(randomTorque, ForceMode.Impulse);
        }
    }

    /// <summary>
    /// Дозволяє іншому компоненту призначити prefab ефекту зіткнення.
    /// </summary>
    /// <param name="effect">Prefab ефекту частинок.</param>
    public void SetImpactEffect(GameObject effect)
    {
        impactEffectPrefab = effect;
    }

    /// <summary>
    /// Прибирає кристал, який впав нижче ігрової зони, та за потреби показує ефект.
    /// </summary>
    private void Update()
    {
        if (impacted || transform.position.y >= destroyBelowY)
        {
            return;
        }

        impacted = true;
        SpawnImpactEffect(transform.position);
        Destroy(gameObject);
    }

    /// <summary>
    /// Реагує на фізичне зіткнення кристала з будь-яким об'єктом сцени.
    /// </summary>
    /// <param name="collision">Дані про зіткнення та його контактні точки.</param>
    private void OnCollisionEnter(Collision collision)
    {
        if (impacted)
        {
            return;
        }

        impacted = true;

        // Якщо фізика не повернула контактну точку, ефект з'являється в центрі кристала.
        Vector3 effectPosition = collision.contactCount > 0
            ? collision.GetContact(0).point
            : transform.position;

        SpawnImpactEffect(effectPosition);
        Destroy(gameObject);
    }

    /// <summary>
    /// Створює prefab ефекту в заданій точці, якщо його призначено в Inspector.
    /// </summary>
    /// <param name="position">Світова позиція появи ефекту.</param>
    private void SpawnImpactEffect(Vector3 position)
    {
        if (impactEffectPrefab != null)
        {
            Instantiate(impactEffectPrefab, position, Quaternion.identity);
        }
    }
}
