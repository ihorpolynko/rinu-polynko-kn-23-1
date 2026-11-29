using UnityEngine;
using UnityEngine.InputSystem; // Використовуємо нову систему введення Unity

namespace Archaeology
{
    /// <summary>
    /// Головний скрипт керування археологом.
    /// Відповідає за фізику руху, стрибки та анімації.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D), typeof(Animator))]
    public class PlayerController : MonoBehaviour
    {
        // Хешуємо імена параметрів аніматора для швидшої роботи (замість використання рядків щокадру)
        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
        private static readonly int VerticalVelocityHash = Animator.StringToHash("VerticalVelocity");

        [Header("Налаштування руху")]
        [SerializeField] private float _moveSpeed = 5f;     // Швидкість бігу
        [SerializeField] private float _acceleration = 60f;  // Як швидко персонаж розганяється

        [Header("Налаштування стрибка")]
        [SerializeField] private float _jumpImpulse = 11f;   // Сила миттєвого поштовху вгору
        [SerializeField] private float _coyoteTime = 0.1f;   // Час (сек), коли можна стрибнути вже після злітання з платформи

        [Header("Перевірка землі")]
        [SerializeField] private float _minGroundNormalAngle = 50f;
        [SerializeField] private float _maxGroundNormalAngle = 130f;

        [Header("Візуал")]
        [SerializeField] private SpriteRenderer _spriteRenderer; // Посилання на спрайт для розвороту (Flip)

        private Rigidbody2D _rb;
        private Animator _animator;
        private ContactFilter2D _groundFilter;
        private readonly ContactPoint2D[] _contacts = new ContactPoint2D[8];

        private float _horizontalInput; // -1 для ліворуч, 1 для праворуч, 0 якщо нічого не натиснуто
        private bool _jumpRequested;    // Чи був натиснутий пробіл у цьому кадрі
        private bool _isGrounded;       // Чи стоїмо ми на землі
        private float _lastGroundedTime = float.NegativeInfinity;
        private MovingPlatform _currentPlatform; // Платформа, на якій ми зараз стоїмо
        private bool _controlsEnabled = true;
        public bool ControlsEnabled => _controlsEnabled;

        private void Awake()
        {
            // Отримуємо посилання на компоненти об'єкта при старті
            _rb = GetComponent<Rigidbody2D>();
            _animator = GetComponent<Animator>();
            if (_spriteRenderer == null) _spriteRenderer = GetComponentInChildren<SpriteRenderer>();

            // Налаштовуємо фільтр контактів, щоб Rigidbody2D розумів, що саме ми вважаємо "підлогою" (за кутом нахилу)
            _groundFilter = new ContactFilter2D
            {
                useTriggers = false,
                useNormalAngle = true,
                minNormalAngle = _minGroundNormalAngle,
                maxNormalAngle = _maxGroundNormalAngle
            };
        }

        private void Update()
        {
            // Update виконується щокадру — ідеально для зчитування кнопок
            ReadInput();
            UpdateFacing();
            UpdateAnimator();
        }

        private void FixedUpdate()
        {
            // FixedUpdate для фізичних розрахунків (працює стабільно незалежно від FPS)
            CheckGround();

            // Якщо ми на рухомій платформі, враховуємо її швидкість, щоб не ковзати
            Vector2 platformVelocity = _currentPlatform != null ? _currentPlatform.Velocity : Vector2.zero;
            Vector2 velocity = _rb.linearVelocity;

            // Розраховуємо цільову горизонтальну швидкість
            float targetX = _horizontalInput * _moveSpeed + platformVelocity.x;
            // Плавно наближаємо поточну швидкість до цільової (інерція)
            velocity.x = Mathf.MoveTowards(velocity.x, targetX, _acceleration * Time.fixedDeltaTime);

            // Якщо платформа їде вниз, примусово притискаємо гравця, щоб він не "підлітав"
            if (_currentPlatform != null && platformVelocity.y < 0f && velocity.y <= 0.01f)
                velocity.y = platformVelocity.y;

            _rb.linearVelocity = velocity;

            // Перевірка можливості стрибка (враховуючи Coyote Time)
            bool canJump = _isGrounded || Time.time - _lastGroundedTime <= _coyoteTime;
            if (_jumpRequested && canJump)
            {
                // Стрибок реалізовано через прикладання імпульсу (ForceMode2D.Impulse)
                _rb.linearVelocity = new Vector2(_rb.linearVelocity.x, Mathf.Max(0f, platformVelocity.y));
                _rb.AddForce(Vector2.up * _jumpImpulse, ForceMode2D.Impulse);
                _isGrounded = false;
                _lastGroundedTime = float.NegativeInfinity;
                _currentPlatform = null;
            }
            _jumpRequested = false;
        }

        private void ReadInput()
        {
            // Використовуємо нову Input System для прямого опитування клавіатури
            Keyboard keyboard = Keyboard.current;
            if (!_controlsEnabled || keyboard == null) { _horizontalInput = 0f; return; }

            float input = 0f;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) input -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) input += 1f;
            _horizontalInput = input;

            // Стрибок через wasPressedThisFrame (спрацьовує один раз при натисканні)
            if (keyboard.spaceKey.wasPressedThisFrame || keyboard.wKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame)
                _jumpRequested = true;
        }

        private void CheckGround()
        {
            // Перевіряємо контакти колайдера з оточенням
            int count = _rb.GetContacts(_groundFilter, _contacts);
            _isGrounded = false;
            _currentPlatform = null;

            for (int i = 0; i < count; i++)
            {
                _isGrounded = true;
                // Перевіряємо, чи є об'єкт під ногами рухомою платформою
                Rigidbody2D other = _contacts[i].rigidbody;
                if (other != null && other.TryGetComponent(out MovingPlatform platform))
                {
                    _currentPlatform = platform;
                    break;
                }
            }

            if (_isGrounded) _lastGroundedTime = Time.time;
        }

        private void UpdateFacing()
        {
            // Розгортаємо спрайт залежно від напрямку руху через flipX
            if (_horizontalInput > 0.01f) _spriteRenderer.flipX = false;
            else if (_horizontalInput < -0.01f) _spriteRenderer.flipX = true;
        }

        private void UpdateAnimator()
        {
            // Передаємо дані в Animator для перемикання станів (Idle, Run, Jump, Fall)
            _animator.SetFloat(SpeedHash, Mathf.Abs(_horizontalInput));
            _animator.SetBool(IsGroundedHash, _isGrounded);
            // Вертикальна швидкість допомагає аніматору зрозуміти: ми летимо вгору (Jump) чи вниз (Fall)
            float relativeY = _rb.linearVelocity.y - (_currentPlatform != null ? _currentPlatform.Velocity.y : 0f);
            _animator.SetFloat(VerticalVelocityHash, relativeY);
        }

        public void Teleport(Vector3 position)
        {
            // Миттєве перенесення персонажа (використовується при відродженні після пастки)
            _rb.linearVelocity = Vector2.zero;
            _rb.position = position;
            transform.position = position;
            _currentPlatform = null;
        }

        public void SetControlsEnabled(bool enabled)
        {
            _controlsEnabled = enabled;
            if (!enabled) _horizontalInput = 0f;
        }
    }
}

