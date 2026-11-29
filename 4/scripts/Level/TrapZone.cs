using UnityEngine;

namespace Archaeology
{
    /// <summary>
    /// Скрипт небезпечної зони (прірва, шипи тощо).
    /// Повертає гравця на старт при контакті.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class TrapZone : MonoBehaviour
    {
        [Tooltip("Текст повідомлення при потраплянні в цю пастку")]
        [SerializeField] private string _trapName = "Археолог впав у яму-пастку";
        [SerializeField] private LevelManager _levelManager;

        private void OnTriggerEnter2D(Collider2D other)
        {
            // Якщо об'єкт має компонент PlayerController — значить це гравець
            if (!other.TryGetComponent(out PlayerController _)) return;
            
            // Передаємо подію в менеджер рівня для обробки "смерті"
            _levelManager.OnPlayerTrapped(_trapName);
        }
    }
}
