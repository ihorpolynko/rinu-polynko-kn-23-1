using UnityEngine;

public class IceRacerZone : MonoBehaviour
{
    // Опір руху на безпечній ділянці.
    public float normalDamping = 1f;

    // Опір руху всередині слизької зони.
    public float zoneDamping = 0.05f;

    // Час дії слизького ефекту після виходу із зони.
    public float zoneDuration = 2f;

    private Rigidbody2D rb;
    private float zoneTimer;
    private bool isInsideZone;
    private int iceZoneLayer;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        iceZoneLayer = LayerMask.NameToLayer("IceZone");
    }

    private void Start()
    {
        // Встановлюємо звичайний опір руху.
        rb.linearDamping = normalDamping;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Слизький ефект працює лише всередині IceZone.
        if (other.gameObject.layer != iceZoneLayer)
            return;

        isInsideZone = true;
        zoneTimer = 0;
        rb.linearDamping = zoneDamping;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        // Після виходу з IceZone запускаємо таймер ефекту.
        if (other.gameObject.layer != iceZoneLayer)
            return;

        isInsideZone = false;
        zoneTimer = zoneDuration;
    }

    private void Update()
    {
        // Після завершення таймера повертаємо звичайний опір руху.
        if (!isInsideZone && zoneTimer > 0)
        {
            zoneTimer -= Time.deltaTime;

            if (zoneTimer <= 0)
                rb.linearDamping = normalDamping;
        }
    }
}