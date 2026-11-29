using UnityEngine;
using UnityEngine.SceneManagement;

public class IceGameManager : MonoBehaviour
{
    // Тривалість раунду в секундах.
    public float roundDuration = 30f;

    private float timeLeft;
    private bool isFinished;
    private string resultMessage;

    public bool IsFinished => isFinished;

    // Час від початку раунду для поступового прискорення перешкод.
    public float ElapsedTime => roundDuration - timeLeft;

    private void Start()
    {
        timeLeft = roundDuration;

        // Застосовуємо параметри, отримані з початкової сцени.
        IceObstacle[] obstacles =
            FindObjectsByType<IceObstacle>(FindObjectsSortMode.None);

        foreach (IceObstacle obstacle in obstacles)
        {
            obstacle.baseSpeed = GameSettings.obstacleSpeed;
            obstacle.accelerationPerSecond = GameSettings.obstacleAcceleration;
            obstacle.downwardKnockback = GameSettings.playerKnockback;
        }
    }

    private void Update()
    {
        if (isFinished)
            return;

        timeLeft -= Time.deltaTime;

        if (timeLeft <= 0)
        {
            timeLeft = 0;
            Finish("Перемога! Ти протримався 30 секунд.");
        }
    }

    public void Lose()
    {
        if (isFinished)
            return;

        Finish("Гру завершено. Ти потрапив у воду.");
    }

    private void Finish(string message)
    {
        isFinished = true;
        resultMessage = message;
    }

    private void OnGUI()
    {
        GUI.Label(
            new Rect(20, 20, 400, 30),
            "Час до перемоги: " + Mathf.CeilToInt(timeLeft) + " с"
        );

        if (!isFinished)
            return;

        GUI.Box(
            new Rect(Screen.width / 2 - 180, Screen.height / 2 - 55, 360, 110),
            resultMessage
        );

        if (GUI.Button(
            new Rect(Screen.width / 2 - 80, Screen.height / 2 + 5, 160, 35),
            "До меню"
        ))
        {
            SceneManager.LoadScene("InitScene");
        }
    }
}