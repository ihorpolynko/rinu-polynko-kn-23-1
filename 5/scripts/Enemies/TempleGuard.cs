using UnityEngine;
namespace Archaeology
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(EnemyHealth))]
    public class TempleGuard : MonoBehaviour
    {
        [SerializeField] private Transform _pointA;
        [SerializeField] private Transform _pointB;
        [SerializeField] private float _speed = 1.5f;
        [SerializeField] private int _contactDamage = 1;
        private Rigidbody2D _body;
        private SpriteRenderer _sprite;
        private bool _towardB = true;
        private void Awake() { _body = GetComponent<Rigidbody2D>(); _sprite = GetComponentInChildren<SpriteRenderer>(); }
        private void FixedUpdate()
        {
            if (_pointA == null || _pointB == null) return;
            Vector2 target = _towardB ? _pointB.position : _pointA.position;
            Vector2 next = Vector2.MoveTowards(_body.position, target, _speed * Time.fixedDeltaTime);
            if (_sprite != null && Mathf.Abs(target.x - _body.position.x) > 0.001f) _sprite.flipX = target.x < _body.position.x;
            _body.MovePosition(next);
            if (Vector2.Distance(next, target) < 0.01f) _towardB = !_towardB;
        }
        private void OnTriggerEnter2D(Collider2D other) => DamagePlayer(other);
        private void OnTriggerStay2D(Collider2D other) => DamagePlayer(other);
        private void DamagePlayer(Collider2D other)
        {
            if (other.TryGetComponent(out PlayerHealth health)) health.TakeDamage(_contactDamage);
        }
    }
}
