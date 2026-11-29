using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Archaeology
{
    /// <summary>
    /// Скрипт переходу між сценами (вхід до храму).
    /// Завантажує наступну сцену при контакті, якщо виконані умови.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class SceneTransitionTrigger : MonoBehaviour
    {
        [Header("Перехід")]
        [Tooltip("Точна назва сцени для завантаження")]
        [SerializeField] private string _targetScene = "Level2_Temple";
        [Tooltip("Повідомлення при вході")]
        [SerializeField] private string _enterMessage = "Вхід до стародавнього храму...";
        [Tooltip("Затримка перед завантаженням")]
        [SerializeField] private float _loadDelay = 0.8f;

        [Header("Вимоги")]
        [Tooltip("Необхідна кількість артефактів для проходу")]
        [SerializeField] private int _requiredArtifacts;
        [SerializeField] private LevelManager _levelManager;

        private bool _isLoading;

        private void OnTriggerEnter2D(Collider2D other)
        {
            // Перевіряємо, чи не завантажується сцена вже і чи це гравець
            if (_isLoading || !other.TryGetComponent(out PlayerController player)) return;

            // Перевірка умови кількості артефактів
            if (_levelManager != null && _levelManager.CollectedInLevel < _requiredArtifacts)
            {
                int left = _requiredArtifacts - _levelManager.CollectedInLevel;
                _levelManager.ShowMessage($"Двері храму зачинені. Знайдіть ще артефактів: {left}");
                return;
            }

            // Починаємо процес завантаження
            StartCoroutine(LoadRoutine(player));
        }

        private IEnumerator LoadRoutine(PlayerController player)
        {
            _isLoading = true;
            // Вимикаємо керування гравцем під час переходу
            player.SetControlsEnabled(false);
            
            if (_levelManager != null) _levelManager.ShowMessage(_enterMessage);
            
            yield return new WaitForSeconds(_loadDelay);
            
            // Використовуємо SceneManager для завантаження нової сцени
            SceneManager.LoadScene(_targetScene);
        }
    }
}
