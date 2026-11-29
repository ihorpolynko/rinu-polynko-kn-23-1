using System.Collections;
using UnityEngine;

namespace Archaeology
{
    /// <summary>
    /// Менеджер рівня: відповідає за стан поточної сцени.
    /// Керує збиранням артефактів, відродженням гравця після пасток та оновленням HUD.
    /// </summary>
    public class LevelManager : MonoBehaviour
    {
        [Header("Налаштування рівня")]
        [Tooltip("Назва рівня, що відображається в інтерфейсі")]
        [SerializeField] private string _levelTitle = "Розкопки";
        [Tooltip("Список усіх артефактів на цій сцені для обліку")]
        [SerializeField] private Artifact[] _artifacts;

        [Header("Посилання")]
        [SerializeField] private PlayerController _player;
        [Tooltip("Точка, куди повертається гравець після падіння в пастку")]
        [SerializeField] private Transform _spawnPoint;
        [SerializeField] private ExpeditionHUD _hud;

        [Header("Параметри відродження")]
        [Tooltip("Затримка перед телепортацією після падіння")]
        [SerializeField] private float _respawnDelay = 0.6f;

        private int _collectedInLevel; // Кількість артефактів, зібраних саме в цій сцені
        private bool _isRespawning;    // Прапорець, щоб уникнути подвійного відродження одночасно

        public int CollectedInLevel => _collectedInLevel;
        public int TotalInLevel => _artifacts != null ? _artifacts.Length : 0;
        public PlayerController Player => _player;

        private void Start()
        {
            // Перевіряємо, чи були ці артефакти зібрані раніше (якщо ми повернулися в цю сцену)
            if (_artifacts != null)
            {
                foreach (Artifact artifact in _artifacts)
                {
                    // Якщо ID артефакту вже є в глобальному списку зібраних — вимикаємо його
                    if (artifact != null && ExpeditionProgress.IsCollected(artifact.Id))
                    {
                        _collectedInLevel++;
                        artifact.gameObject.SetActive(false);
                    }
                }
            }

            // Ініціалізуємо HUD назвою рівня
            if (_hud != null)
            {
                _hud.SetLevelTitle(_levelTitle);
                _hud.ShowMessage(_levelTitle);
            }
            RefreshHud();
        }

        /// <summary>Викликається артефактом при збиранні.</summary>
        public void CollectArtifact(Artifact artifact)
        {
            if (ExpeditionProgress.IsCollected(artifact.Id)) return;

            // Зберігаємо факт збору в глобальному прогресі
            ExpeditionProgress.MarkCollected(artifact.Id);
            _collectedInLevel++;
            RefreshHud();

            if (_hud != null)
            {
                // Показуємо повідомлення про знахідку
                string message = _collectedInLevel >= TotalInLevel
                    ? $"Знайдено: {artifact.DisplayName}! Усі артефакти рівня зібрано!"
                    : $"Знайдено: {artifact.DisplayName}!";
                _hud.ShowMessage(message);
            }
        }

        /// <summary>Викликається пасткою при потраплянні гравця.</summary>
        public void OnPlayerTrapped(string trapName)
        {
            if (_isRespawning) return;
            
            // Збільшуємо лічильник помилок
            ExpeditionProgress.RegisterTrapFall();
            RefreshHud();
            
            if (_hud != null) _hud.ShowMessage($"{trapName}! Повернення до табору.");
            
            // Запускаємо корутину для затримки перед телепортацією
            StartCoroutine(RespawnRoutine());
        }

        public void ShowMessage(string message)
        {
            if (_hud != null) _hud.ShowMessage(message);
        }

        private IEnumerator RespawnRoutine()
        {
            _isRespawning = true;
            // Вимикаємо керування, щоб гравець не міг рухатись під час "смерті"
            _player.SetControlsEnabled(false);
            
            yield return new WaitForSeconds(_respawnDelay);
            
            // Повертаємо гравця в безпечну точку
            _player.Teleport(_spawnPoint.position);
            if (_player.TryGetComponent(out PlayerHealth health)) health.RestoreAfterDeath();
            
            // Повертаємо керування
            _player.SetControlsEnabled(true);
            _isRespawning = false;
        }

        private void RefreshHud()
        {
            if (_hud == null) return;
            // Передаємо всі дані в інтерфейс
            _hud.SetArtifacts(_collectedInLevel, TotalInLevel, ExpeditionProgress.TotalArtifacts);
            _hud.SetTrapFalls(ExpeditionProgress.TrapFalls);
        }
    }
}

