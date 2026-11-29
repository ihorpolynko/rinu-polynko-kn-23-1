using UnityEngine;
using UnityEngine.UI;

namespace Archaeology
{
    /// <summary>
    /// Скрипт керування інтерфейсом (HUD).
    /// Оновлює тексти на екрані.
    /// </summary>
    public class ExpeditionHUD : MonoBehaviour
    {
        [Header("Елементи тексту")]
        [SerializeField] private Text _levelTitleText;
        [SerializeField] private Text _artifactsText;
        [SerializeField] private Text _trapsText;
        [SerializeField] private Text _messageText;

        [Header("Параметри повідомлень")]
        [SerializeField] private float _messageDuration = 2.5f;
        [SerializeField] private float _fadeDuration = 0.5f;

        private float _messageTimer;

        private void Awake()
        {
            // Ховаємо повідомлення при старті
            if (_messageText != null) SetMessageAlpha(0f);
        }

        private void Update()
        {
            // Таймер для плавного зникнення повідомлень
            if (_messageText == null || _messageTimer <= 0f) return;
            _messageTimer -= Time.deltaTime;
            SetMessageAlpha(Mathf.Clamp01(_messageTimer / _fadeDuration));
        }

        public void SetLevelTitle(string title) => _levelTitleText.text = title;

        public void SetArtifacts(int collectedInLevel, int totalInLevel, int totalOverall)
        {
            if (_artifactsText != null)
                _artifactsText.text = $"Артефакти: {collectedInLevel}/{totalInLevel}   (усього: {totalOverall})";
        }

        public void SetTrapFalls(int count)
        {
            if (_trapsText != null) _trapsText.text = $"Падінь у пастки: {count}";
        }

        public void ShowMessage(string message)
        {
            if (_messageText == null) return;
            _messageText.text = message;
            _messageTimer = _messageDuration;
            SetMessageAlpha(1f);
        }

        private void SetMessageAlpha(float alpha)
        {
            if (_messageText == null) return;
            Color c = _messageText.color;
            c.a = alpha;
            _messageText.color = c;
        }
    }
}
