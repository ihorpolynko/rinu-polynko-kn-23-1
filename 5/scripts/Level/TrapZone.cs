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
        [SerializeField] private int _damage = 1;
        [SerializeField] private bool _returnToSpawn = true;

        private void OnTriggerEnter2D(Collider2D other) => Contact(other);
        private void OnTriggerStay2D(Collider2D other)
        {
            if (!_returnToSpawn) Contact(other);
        }
        private void Contact(Collider2D other)
        {
            if (!other.TryGetComponent(out PlayerController player) || !player.ControlsEnabled) return;
            if (other.TryGetComponent(out PlayerHealth health))
            {
                bool damaged = health.TakeDamage(_damage);
                if (_returnToSpawn && !health.IsDead && _levelManager != null)
                    _levelManager.OnPlayerTrapped(_trapName);
                else if (damaged && !health.IsDead && _levelManager != null)
                    _levelManager.ShowMessage(_trapName);
            }
            else if (_levelManager != null) _levelManager.OnPlayerTrapped(_trapName);
        }
    }
}
