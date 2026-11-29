using UnityEngine;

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

        if (isFinished)
        {
            GUI.Box(
                new Rect(Screen.width / 2 - 180, Screen.height / 2 - 45, 360, 90),
                resultMessage + "\nЗупини Play та запусти його знову для нової гри."
            );
        }
    }
}