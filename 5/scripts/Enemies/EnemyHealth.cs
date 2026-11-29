using UnityEngine;
namespace Archaeology
{
    public class EnemyHealth : MonoBehaviour
    {
        [SerializeField] private int _maxHealth = 3;
        [SerializeField] private int _scoreReward = 100;
        [SerializeField] private string _enemyId;
        private SpriteRenderer _sprite;
        private Color _baseColor;
        private float _flashUntil;
        public int CurrentHealth { get; private set; }
        public bool IsDefeated { get; private set; }
        private void Awake()
        {
            _sprite = GetComponentInChildren<SpriteRenderer>();
            if (_sprite != null) _baseColor = _sprite.color;
            CurrentHealth = _maxHealth;
            if (string.IsNullOrEmpty(_enemyId)) _enemyId = gameObject.scene.name + ":" + name;
            if (ExpeditionProgress.IsDefeated(_enemyId)) { IsDefeated = true; gameObject.SetActive(false); }
        }
        private void Update()
        {
            if (_sprite != null) _sprite.color = Time.time < _flashUntil ? Color.red : _baseColor;
        }
        public void TakeDamage(int damage)
        {
            if (IsDefeated || damage <= 0) return;
            CurrentHealth = Mathf.Max(0, CurrentHealth - damage);
            _flashUntil = Time.time + 0.15f;
            if (CurrentHealth > 0) return;
            IsDefeated = true;
            ExpeditionProgress.AwardDefeat(_enemyId, _scoreReward);
            gameObject.SetActive(false);
        }
    }
}
