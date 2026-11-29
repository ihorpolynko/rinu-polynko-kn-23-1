using UnityEngine;

public class Pad : MonoBehaviour
{
    // Швидкість переміщення ракетки у світових одиницях за секунду.
    // Поле public відображається в Inspector і може бути змінене без редагування коду.
    public float speed;

    // Фактичні ширина та висота ракетки у світових одиницях.
    // Вони потрібні, щоб не дозволити центру ракетки вийти за межі екрана.
    private float Width;
    private float Height;

    // Поточний напрямок руху:
    // 1 - вгору;
    // -1 - вниз;
    // 0 - ракетка не рухається.
    private float move;

    // Метод викликає GameManager одразу після створення ракетки.
    // Параметр isRight визначає, праворуч чи ліворуч потрібно її розташувати.
    public void Init(bool isRight)
    {
        // Розміри беремо зі Scale створеного екземпляра prefab.
        Width = transform.localScale.x;
        Height = transform.localScale.y;

        if (isRight)
        {
            // Праву ракетку ставимо біля правої межі поля.
            // Від координати правої межі віднімаємо половину ширини,
            // щоб за межу не вийшов край ракетки.
            transform.position = new Vector2(
                GameManager.top.x - Width / 2,
                0
            );
        }
        else
        {
            // Ліву ракетку ставимо біля лівої межі поля.
            // До координати лівої межі додаємо половину ширини.
            transform.position = new Vector2(
                GameManager.bottom.x + Width / 2,
                0
            );
        }

        // Після створення ракетка повинна залишатися нерухомою,
        // доки GameManager не передасть інший напрямок.
        move = 0;
    }

    // GameManager викликає цей метод кожен кадр і передає напрямок,
    // визначений за станом відповідних клавіш.
    public void Move(float direction)
    {
        move = direction;
    }

    private void Update()
    {
        // Якщо верхній край ракетки вже досяг верхньої межі,
        // подальший рух вгору блокуємо.
        if (transform.position.y > GameManager.top.y - Height / 2 && move > 0)
            move = 0;

        // Якщо нижній край ракетки вже досяг нижньої межі,
        // подальший рух вниз блокуємо.
        if (transform.position.y < GameManager.bottom.y + Height / 2 && move < 0)
            move = 0;

        // Переміщуємо GameObject уздовж осі Y.
        // Time.deltaTime робить швидкість незалежною від частоти кадрів.
        transform.Translate(Vector2.up * move * speed * Time.deltaTime);
    }
}