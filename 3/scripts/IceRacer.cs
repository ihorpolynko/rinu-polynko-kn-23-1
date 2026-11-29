using UnityEngine;
using UnityEngine.InputSystem;

public class IceRacer : MonoBehaviour
{
    // Сила, з якою гравець розганяє об’єкт на льоду.
    public float acceleration = 12f;

    // Максимальна швидкість руху об’єкта.
    public float maxSpeed = 7f;

    // Посилання на Rigidbody2D керованого об’єкта.
    private Rigidbody2D rb;

    private void Awake()
    {
        // Отримуємо Rigidbody2D з цього GameObject.
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        Vector2 move = Vector2.zero;

        // Рух ліворуч: A або стрілка вліво.
        if (Keyboard.current.aKey.isPressed ||
            Keyboard.current.leftArrowKey.isPressed)
        {
            move.x -= 1;
        }

        // Рух праворуч: D або стрілка вправо.
        if (Keyboard.current.dKey.isPressed ||
            Keyboard.current.rightArrowKey.isPressed)
        {
            move.x += 1;
        }

        // Рух униз: S або стрілка вниз.
        if (Keyboard.current.sKey.isPressed ||
            Keyboard.current.downArrowKey.isPressed)
        {
            move.y -= 1;
        }

        // Рух угору: W або стрілка вгору.
        if (Keyboard.current.wKey.isPressed ||
            Keyboard.current.upArrowKey.isPressed)
        {
            move.y += 1;
        }

        // Нормалізуємо напрямок, щоб рух по діагоналі
        // не був швидшим за рух по горизонталі або вертикалі.
        if (move != Vector2.zero)
        {
            rb.AddForce(move.normalized * acceleration);
        }

        // Обмежуємо максимальну швидкість ковзання.
        if (rb.linearVelocity.magnitude > maxSpeed)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Зіткнення з перешкодою відкидає гравця вниз.
        IceObstacle obstacle = collision.gameObject.GetComponent<IceObstacle>();

        if (obstacle != null)
        {
            rb.AddForce(
                Vector2.down * obstacle.downwardKnockback,
                ForceMode2D.Impulse
            );

            return;
        }

        // Інші фізичні зіткнення змінюють напрямок руху.
        ContactPoint2D contact = collision.GetContact(0);
        rb.linearVelocity = Vector2.Reflect(rb.linearVelocity, contact.normal);
    }
}