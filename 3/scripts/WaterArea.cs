using UnityEngine;

public class WaterArea : MonoBehaviour
{
    private IceGameManager gameManager;

    private void Start()
    {
        gameManager = FindFirstObjectByType<IceGameManager>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Завершуємо гру, коли керований об’єкт потрапляє у воду.
        if (other.GetComponent<IceRacer>() != null)
            gameManager.Lose();
    }
}