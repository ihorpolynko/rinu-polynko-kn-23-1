using System.Collections;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    // Посилання на поля введення параметрів.
    public TMP_InputField speedInput;
    public TMP_InputField accelerationInput;
    public TMP_InputField knockbackInput;

    // Текст для відліку та повідомлень про помилки.
    public TMP_Text countdownText;

    // Кнопка запуску гри.
    public Button startButton;

    private bool isCountingDown;

    private void Start()
    {
        // Встановлюємо початкові значення в полях меню.
        speedInput.text = GameSettings.obstacleSpeed.ToString(
            "0.##", CultureInfo.InvariantCulture);

        accelerationInput.text = GameSettings.obstacleAcceleration.ToString(
            "0.##", CultureInfo.InvariantCulture);

        knockbackInput.text = GameSettings.playerKnockback.ToString(
            "0.##", CultureInfo.InvariantCulture);

        countdownText.text = "";
    }

    public void StartGame()
    {
        if (isCountingDown)
            return;

        if (!TryReadNumber(speedInput, out float speed) ||
            !TryReadNumber(accelerationInput, out float acceleration) ||
            !TryReadNumber(knockbackInput, out float knockback))
        {
            countdownText.text = "Введи числові значення в усі поля.";
            return;
        }

        // Перевіряємо допустимі межі параметрів.
        if (speed < 0.5f || speed > 8f ||
            acceleration < 0f || acceleration > 0.2f ||
            knockback < 0.5f || knockback > 12f)
        {
            countdownText.text =
                "Швидкість: 0.5–8, Прискорення: 0–0.2, Поштовх: 0.5–12.";
            return;
        }

        // Зберігаємо параметри перед переходом до ігрової сцени.
        GameSettings.obstacleSpeed = speed;
        GameSettings.obstacleAcceleration = acceleration;
        GameSettings.playerKnockback = knockback;

        isCountingDown = true;
        startButton.interactable = false;

        speedInput.interactable = false;
        accelerationInput.interactable = false;
        knockbackInput.interactable = false;

        StartCoroutine(CountdownAndLoadGame());
    }

    private bool TryReadNumber(TMP_InputField input, out float value)
    {
        // Дозволяємо вводити десяткову частину через крапку або кому.
        string text = input.text.Trim().Replace(',', '.');

        return float.TryParse(
            text,
            NumberStyles.Float,
            CultureInfo.InvariantCulture,
            out value
        );
    }

    private IEnumerator CountdownAndLoadGame()
    {
        // Короткий відлік перед початком гри.
        for (int i = 3; i > 0; i--)
        {
            countdownText.text = "Початок гри через: " + i;
            yield return new WaitForSecondsRealtime(1f);
        }

        countdownText.text = "Вперед!";
        yield return new WaitForSecondsRealtime(0.5f);

        // Завантажуємо основну сцену.
        SceneManager.LoadScene("IceRaceScene");
    }
}