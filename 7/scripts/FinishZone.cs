using UnityEngine;

public class FinishZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        GameManager manager = FindFirstObjectByType<GameManager>();
        if (manager != null)
            manager.WinGame();
    }
}
