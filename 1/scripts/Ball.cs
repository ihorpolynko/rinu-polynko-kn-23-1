using UnityEngine;

public class Ball : MonoBehaviour
{
    // Швидкість руху м’яча. Значення задається в Inspector для prefab Ball.
    public float speed;

    // Радіус м’яча у світових одиницях.
    // Обчислюється зі Scale, щоб перевіряти межі не за центром, а за краєм спрайта.
    public float radius;

    // Початкова позиція м’яча.
    private Vector2 pos;

    // Вектор напрямку руху.
    // Наприклад, (1, 1) означає рух праворуч і вгору.
    private Vector2 direction;

    private void Start()
    {
        // Для кожної нової гри м’яч стартує з центра світових координат.
        pos = Vector2.zero;
        transform.position = pos;

        // У цьому навчальному прикладі спрайт вважається круглим,
        // а Scale X задає його діаметр. Тому радіус = половина Scale X.
        radius = transform.localScale.x / 2;

        // Початковий напрямок: праворуч і вгору.
        // За потреби можна експериментувати, наприклад new Vector2(1, 2).
        direction = Vector2.one;
    }

    private void Update()
    {
        // Перевіряємо зіткнення з верхньою або нижньою межею поля.
        // Враховуємо radius, щоб межі торкався край м’яча, а не його центр.
        if ((transform.position.y > GameManager.top.y - radius) ||
            (transform.position.y < GameManager.bottom.y + radius))
        {
            // Зміна знака Y-компоненти віддзеркалює вертикальний напрямок:
            // рух вгору стає рухом вниз і навпаки.
            direction.y *= -1;
        }

        // Якщо край м’яча вийшов за праву або ліву межу,
        // вважаємо, що один із гравців пропустив м’яч.
        if ((transform.position.x > GameManager.top.x - radius) ||
            (transform.position.x < GameManager.bottom.x + radius))
        {
            Debug.Log("Game over");

            // Видаляємо сам м’яч зі сцени.
            Destroy(gameObject);

            // Знаходимо всі активні компоненти Pad і видаляємо їхні GameObject.
            // Таким чином візуально фіксуємо завершення гри.
            var pads = FindObjectsByType<Pad>();

            foreach (var it in pads)
                Destroy(it.gameObject);

            // У зібраному Windows-застосунку завершує виконання гри.
            // У Unity Editor Application.Quit() не зупиняє Play Mode,
            // тому під час налагодження потрібно натиснути Stop вручну.
            Application.Quit();
        }

        // Рухаємо м’яч у поточному напрямку.
        // Time.deltaTime забезпечує приблизно однакову швидкість
        // незалежно від кількості кадрів за секунду.
        transform.Translate(direction * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Якщо м’яч торкнувся ракетки, змінюємо горизонтальний напрямок.
        if (collision.GetComponent<Pad>() != null)
        {
            direction.x *= -1;
            return;
        }

        // Перевіряємо, чи є об’єкт ігровою подією.
        PongEvent pongEvent = collision.GetComponent<PongEvent>();

        if (pongEvent == null)
            return;

        if (pongEvent.isSpeedBonus)
        {
            // Бонус збільшує швидкість м’яча.
            speed *= pongEvent.speedMultiplier;
        }
        else
        {
            // Перешкода змінює горизонтальний напрямок руху м’яча.
            direction.x *= -1;
        }

        // Після активації подія зникає з ігрового поля.
        Destroy(pongEvent.gameObject);
    }
}