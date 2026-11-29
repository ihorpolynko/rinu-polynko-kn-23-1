using UnityEngine;

namespace Archaeology
{
    /// <summary>
    /// Скрипт колекційного предмета (артефакту).
    /// Обробляє підбирання та візуальні ефекти (погойдування).
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class Artifact : MonoBehaviour
    {
        [Header("Артефакт")]
        [Tooltip("Назва предмета для HUD")]
        [SerializeField] private string _displayName = "Золотий амулет";
        [SerializeField] private LevelManager _levelManager;

        public string DisplayName => _displayName;
        
        // Унікальний ID для збереження прогресу (назва сцени + назва об'єкта)
        public string Id => gameObject.scene.name + "/" + gameObject.name;

        private void Update()
        {
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            // Перевіряємо, чи саме гравець торкнувся предмета
            if (!other.TryGetComponent(out PlayerController _)) return;
            
            // Повідомляємо менеджер про збір
            _levelManager.CollectArtifact(this);
            
            // Вимикаємо об'єкт (він більше не потрібен у сцені)
            gameObject.SetActive(false);
        }
    }
}
