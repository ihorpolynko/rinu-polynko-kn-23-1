using UnityEngine;
namespace Archaeology
{
    [RequireComponent(typeof(PlayerController), typeof(PlayerHealth))]
    public class PlayerAttack : MonoBehaviour
    {
        [SerializeField] private Vector2 _attackSize = new Vector2(1.35f, 1.5f);
        [SerializeField] private Vector2 _attackOffset = new Vector2(0.9f, 0.85f);
        [SerializeField] private float _cooldown = 0.4f;
        [SerializeField] private int _damage = 1;
        [SerializeField] private Transform _strikeVisual;
        private PlayerController _controller;
        private PlayerHealth _health;
        private SpriteRenderer _sprite;
        private UnityEngine.InputSystem.InputAction _attack;
        private readonly Collider2D[] _hits = new Collider2D[16];
        private readonly System.Collections.Generic.HashSet<EnemyHealth> _damaged = new System.Collections.Generic.HashSet<EnemyHealth>();
        private float _nextAttackTime;
        private float _visualUntil;
        private void Awake()
        {
            _controller = GetComponent<PlayerController>(); _health = GetComponent<PlayerHealth>();
            _sprite = GetComponentInChildren<SpriteRenderer>();
            _attack = new UnityEngine.InputSystem.InputAction("Melee", UnityEngine.InputSystem.InputActionType.Button);
            UnityEngine.InputSystem.InputActionSetupExtensions.AddBinding(_attack, "<Keyboard>/f");
            UnityEngine.InputSystem.InputActionSetupExtensions.AddBinding(_attack, "<Mouse>/leftButton");
            _attack.performed += OnAttack;
            if (_strikeVisual != null) _strikeVisual.gameObject.SetActive(false);
        }
        private void OnEnable() => _attack.Enable();
        private void OnDisable() { _attack.Disable(); if (_strikeVisual != null) _strikeVisual.gameObject.SetActive(false); }
        private void OnDestroy() { _attack.performed -= OnAttack; _attack.Dispose(); }
        private void OnAttack(UnityEngine.InputSystem.InputAction.CallbackContext context) => TryAttack();
        private void Update() { if (_strikeVisual != null && Time.time >= _visualUntil) _strikeVisual.gameObject.SetActive(false); }
        public bool TryAttack()
        {
            if (!_controller.ControlsEnabled || _health.IsDead || Time.time < _nextAttackTime) return false;
            _nextAttackTime = Time.time + _cooldown;
            float facing = _sprite.flipX ? -1f : 1f;
            Vector2 center = (Vector2)transform.position + new Vector2(_attackOffset.x * facing, _attackOffset.y);
            var filter = new ContactFilter2D { useTriggers = true };
            int count = Physics2D.OverlapBox(center, _attackSize, 0f, filter, _hits);
            _damaged.Clear();
            for (int i = 0; i < count; i++)
            {
                EnemyHealth enemy = _hits[i].GetComponentInParent<EnemyHealth>();
                if (enemy != null && _damaged.Add(enemy)) enemy.TakeDamage(_damage);
            }
            if (_strikeVisual != null)
            {
                _strikeVisual.localPosition = new Vector3(_attackOffset.x * facing, _attackOffset.y, 0f);
                _strikeVisual.localScale = new Vector3(facing, 1f, 1f);
                _strikeVisual.gameObject.SetActive(true); _visualUntil = Time.time + 0.15f;
            }
            return true;
        }
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            float facing = _sprite != null && _sprite.flipX ? -1f : 1f;
            Gizmos.DrawWireCube(transform.position + new Vector3(_attackOffset.x * facing, _attackOffset.y, 0), _attackSize);
        }
    }
}
