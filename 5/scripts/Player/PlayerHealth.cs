using UnityEngine;
namespace Archaeology
{
    [RequireComponent(typeof(PlayerController))]
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] private int _maxHealth = 5;
        [SerializeField] private float _invulnerabilityDuration = 1.2f;
        [SerializeField] private LevelManager _levelManager;
        private PlayerController _controller;
        private SpriteRenderer _sprite;
        private Color _baseColor;
        private float _invulnerableUntil;
        public int CurrentHealth { get; private set; }
        public int MaxHealth => _maxHealth;
        public bool IsDead => CurrentHealth <= 0;
        private void Awake()
        {
            _controller = GetComponent<PlayerController>();
            _sprite = GetComponentInChildren<SpriteRenderer>();
            _baseColor = _sprite.color;
            CurrentHealth = ExpeditionProgress.PlayerHealth < 0 ? _maxHealth : Mathf.Clamp(ExpeditionProgress.PlayerHealth, 0, _maxHealth);
            ExpeditionProgress.SetHealth(CurrentHealth);
        }
        private void Update()
        {
            _sprite.color = Time.time < _invulnerableUntil && Mathf.FloorToInt(Time.time * 12f) % 2 == 0
                ? new Color(_baseColor.r, _baseColor.g, _baseColor.b, 0.35f) : _baseColor;
        }
        public bool TakeDamage(int damage)
        {
            if (damage <= 0 || IsDead || Time.time < _invulnerableUntil) return false;
            CurrentHealth = Mathf.Max(0, CurrentHealth - damage);
            ExpeditionProgress.SetHealth(CurrentHealth);
            _invulnerableUntil = Time.time + _invulnerabilityDuration;
            if (IsDead)
            {
                if (_levelManager != null) _levelManager.OnPlayerTrapped("Здоров'я вичерпано");
                else _controller.SetControlsEnabled(false);
            }
            return true;
        }
        public void RestoreAfterDeath()
        {
            if (IsDead) CurrentHealth = _maxHealth;
            ExpeditionProgress.SetHealth(CurrentHealth);
            _invulnerableUntil = Time.time + _invulnerabilityDuration;
        }
    }
}
