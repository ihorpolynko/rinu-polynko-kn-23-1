using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public bool IsGameOver { get; private set; }
    private string resultMessage = "Дійдіть до фінішу, не впавши з повітряного маршруту.";
    private bool won;

    public void WinGame()
    {
        if (IsGameOver) return;
        IsGameOver = true;
        won = true;
        resultMessage = "Перемога! Ви дісталися фінішу.";
    }

    public void LoseGame(string message)
    {
        if (IsGameOver) return;
        IsGameOver = true;
        won = false;
        resultMessage = message;
    }

    private void OnGUI()
    {
        GUIStyle panelStyle = new GUIStyle(GUI.skin.box)
        {
            alignment = TextAnchor.UpperLeft,
            fontSize = 16,
            richText = true,
            padding = new RectOffset(16, 16, 12, 12)
        };
        GUIStyle titleStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = 22,
            fontStyle = FontStyle.Bold,
            normal = { textColor = new Color(0.35f, 0.9f, 1f) }
        };

        GUILayout.BeginArea(new Rect(16, 16, 355, IsGameOver ? 195 : 155), GUI.skin.box);
        GUILayout.Label("ПОВІТРЯНИЙ МАРШРУТ", titleStyle);
        GUILayout.Label("WASD / стрілки — рух\nShift — біг    Space — стрибок\nC — змінити камеру    R — перезапуск", panelStyle);
        if (IsGameOver)
        {
            GUIStyle resultStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18,
                fontStyle = FontStyle.Bold,
                normal = { textColor = won ? new Color(0.3f, 1f, 0.55f) : new Color(1f, 0.4f, 0.35f) }
            };
            GUILayout.Label(resultMessage, resultStyle);
            if (GUILayout.Button("Грати ще раз", GUILayout.Height(34)))
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        GUILayout.EndArea();
    }
}
