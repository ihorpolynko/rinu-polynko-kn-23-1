using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    // Посилання на prefab ракетки і м’яча.
    // Їх потрібно призначити в Inspector.
    public Pad pad;
    public Ball ball;

    // Координати верхнього правого та нижнього лівого кутів
    // видимої області камери у світових координатах.
    // static дозволяє звертатися до них із Pad та Ball без посилання на GameManager.
    public static Vector2 top;
    public static Vector2 bottom;

    // Посилання на два екземпляри ракеток, створені під час запуску.
    private Pad padLeft;
    private Pad padRight;

    private void Start()
    {
        // ScreenToWorldPoint перетворює лівий нижній піксель екрана
        // на координати ігрового світу.
        bottom = Camera.main.ScreenToWorldPoint(Vector2.zero);

        // Виводимо координати в Console для перевірки.
        Debug.Log(bottom.x.ToString() + bottom.y.ToString());

        // Для камери, центрованої в (0, 0), верхній правий кут
        // симетричний нижньому лівому відносно початку координат.
        top = -bottom;

        // Створюємо м’яч з prefab.
        Instantiate(ball);

        // Із одного prefab створюємо два незалежні екземпляри ракетки.
        padLeft = Instantiate(pad);
        padRight = Instantiate(pad);

        // Метод Init розміщує ракетки біля відповідних меж поля.
        padRight.Init(true);
        padLeft.Init(false);
    }

    private void Update()
    {
        // Значення 0 означає відсутність руху на початку кадру.
        float leftMove = 0;
        float rightMove = 0;

        // Права ракетка: стрілка вгору -> +1 по Y.
        if (Keyboard.current.upArrowKey.isPressed)
            rightMove = 1;

        // Права ракетка: стрілка вниз -> -1 по Y.
        if (Keyboard.current.downArrowKey.isPressed)
            rightMove = -1;

        // Ліва ракетка: W -> +1 по Y.
        if (Keyboard.current.wKey.isPressed)
            leftMove = 1;

        // Ліва ракетка: S -> -1 по Y.
        if (Keyboard.current.sKey.isPressed)
            leftMove = -1;

        // Передаємо кожній ракетці напрямок руху.
        // Саме переміщення виконується всередині Pad.Update().
        padLeft.Move(leftMove);
        padRight.Move(rightMove);
    }
}