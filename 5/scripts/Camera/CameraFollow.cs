using UnityEngine;

namespace Archaeology
{
    /// <summary>
    /// Скрипт плавного слідування камери за гравцем.
    /// Утримує персонажа в центрі з невеликим зміщенням.
    /// </summary>
    public class CameraFollow : MonoBehaviour
    {
        [Header("Ціль")]
        [SerializeField] private Transform _target;
        [Tooltip("Зміщення камери відносно гравця")]
        [SerializeField] private Vector2 _offset = new Vector2(1.5f, 1.5f);
        [Tooltip("Наскільки плавно рухається камера")]
        [SerializeField] private float _smoothTime = 0.2f;

        [Header("Межі рівня")]
        [SerializeField] private bool _useBounds = true;
        [SerializeField] private Vector2 _minPosition = new Vector2(-5f, -1f);
        [SerializeField] private Vector2 _maxPosition = new Vector2(60f, 10f);

        private Vector3 _velocity;

        private void Start()
        {
            // При старті миттєво ставимо камеру на ціль
            if (_target != null) transform.position = GetDesiredPosition();
        }

        private void LateUpdate()
        {
            // LateUpdate виконується після того, як гравець уже перемістився
            if (_target == null) return;
            
            // Використовуємо SmoothDamp для плавного руху
            transform.position = Vector3.SmoothDamp(transform.position, GetDesiredPosition(), ref _velocity, _smoothTime);
        }

        private Vector3 GetDesiredPosition()
        {
            // Розраховуємо цільову точку
            Vector3 desired = new Vector3(_target.position.x + _offset.x, _target.position.y + _offset.y, transform.position.z);
            
            // Обмежуємо координати камери межами рівня (щоб не показувати порожнечу)
            if (_useBounds)
            {
                desired.x = Mathf.Clamp(desired.x, _minPosition.x, _maxPosition.x);
                desired.y = Mathf.Clamp(desired.y, _minPosition.y, _maxPosition.y);
            }
            return desired;
        }
    }
}
