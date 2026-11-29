using UnityEngine;
namespace Archaeology
{
    public class CombatHUD : MonoBehaviour
    {
        [SerializeField] private PlayerHealth _playerHealth;
        [SerializeField] private TMPro.TMP_Text _scoreText;
        [SerializeField] private TMPro.TMP_Text _healthText;
        [SerializeField] private UnityEngine.UI.Slider _healthSlider;
        private int _lastScore = -1;
        private int _lastHealth = -1;
        private void Start() { Refresh(); }
        private void Update() { Refresh(); }
        private void Refresh()
        {
            if (_lastScore != ExpeditionProgress.Score)
            {
                _lastScore = ExpeditionProgress.Score;
                if (_scoreText != null) _scoreText.SetText("Очки: {0}", _lastScore);
            }
            if (_playerHealth == null || _lastHealth == _playerHealth.CurrentHealth) return;
            _lastHealth = _playerHealth.CurrentHealth;
            if (_healthText != null) _healthText.SetText("Здоров'я: {0}/{1}", (float)_lastHealth, (float)_playerHealth.MaxHealth);
            if (_healthSlider != null)
            {
                _healthSlider.maxValue = _playerHealth.MaxHealth;
                _healthSlider.value = _lastHealth;
            }
        }
    }
}
