using UnityEngine;

namespace Archaeology
{
    /// <summary>
    /// Скрипт для рухомих платформ.
    /// Використовує кінематичне Rigidbody2D для плавного переміщення між точками.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class MovingPlatform : MonoBehaviour
    {
        [Header("Маршрут")]
        [Tooltip("Список порожніх об'єктів (точoк), через які їде платформа")]
        [SerializeField] private Transform[] _waypoints;
        [Tooltip("Швидкість руху")]
        [SerializeField] private float _speed = 2f;
        [Tooltip("Затримка в кожній точці")]
        [SerializeField] private float _waitTime = 0.5f;
        [Tooltip("Якщо true — їде туди-назад, якщо false — по колу")]
        [SerializeField] private bool _pingPong = true;

        private Rigidbody2D _rb;
        private Vector2[] _points; // Масив координат (кешуємо їх, щоб не залежати від ієрархії)
        private int _targetIndex;   // Індекс поточної цілі
        private int _direction = 1; // 1 (вперед) або -1 (назад) для режиму PingPong
        private float _waitTimer;

        // Поточна швидкість платформи (використовується гравцем для синхронізації руху)
        public Vector2 Velocity { get; private set; }

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            // Платформа має бути кінематичною, щоб не падати від гравітації
            _rb.bodyType = RigidbodyType2D.Kinematic;
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            // Зберігаємо позиції точок у світових координатах
            _points = new Vector2[_waypoints != null ? _waypoints.Length : 0];
            for (int i = 0; i < _points.Length; i++) _points[i] = _waypoints[i].position;

            if (_points.Length > 0) _rb.position = _points[0];
            _targetIndex = _points.Length > 1 ? 1 : 0;
        }

        private void FixedUpdate()
        {
            // Якщо точок менше двох — рухатись нікуди
            if (_points.Length < 2)
            {
                Velocity = Vector2.zero;
                return;
            }

            // Очікування в точці
            if (_waitTimer > 0f)
            {
                _waitTimer -= Time.fixedDeltaTime;
                Velocity = Vector2.zero;
                return;
            }

            Vector2 current = _rb.position;
            Vector2 target = _points[_targetIndex];
            
            // Розраховуємо наступну позицію за допомогою MoveTowards
            Vector2 next = Vector2.MoveTowards(current, target, _speed * Time.fixedDeltaTime);
            
            // Розраховуємо вектор швидкості для передачі гравцю
            Velocity = (next - current) / Time.fixedDeltaTime;
            
            // Рухаємо платформу через фізичний движок для коректної взаємодії з колайдерами
            _rb.MovePosition(next);

            // Якщо ми досягли цілі
            if ((next - target).sqrMagnitude < 0.0001f)
            {
                _waitTimer = _waitTime;
                AdvanceTarget();
            }
        }

        private void AdvanceTarget()
        {
            if (_pingPong)
            {
                // Режим "туди-назад"
                if (_targetIndex + _direction >= _points.Length || _targetIndex + _direction < 0) 
                    _direction = -_direction;
                _targetIndex += _direction;
            }
            else
            {
                // Режим "по колу"
                _targetIndex = (_targetIndex + 1) % _points.Length;
            }
        }

        private void OnDrawGizmos()
        {
            // Візуалізація маршруту в редакторі
            if (_waypoints == null || _waypoints.Length < 2) return;
            Gizmos.color = Color.cyan;
            for (int i = 0; i < _waypoints.Length - 1; i++)
                if (_waypoints[i] != null && _waypoints[i + 1] != null)
                    Gizmos.DrawLine(_waypoints[i].position, _waypoints[i + 1].position);
        }
    }
}
