using UnityEngine;

// Only shows information. It never changes the game.
public class GameUI : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private GameManager gameManager;

    private void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 22;

        GUI.Label(new Rect(15, 10, 500, 35), "Energy: " + player.Energy, style);
        GUI.Label(new Rect(15, 40, 500, 35), "Score: " + player.Board.Score + " / " + player.Board.TargetScore, style);
        GUI.Label(new Rect(15, 70, 500, 35), "Speed: " + player.Speed, style);
        GUI.Label(new Rect(15, 100, 500, 35), "Last fruit: " + player.Board.LastItem, style);

        if (gameManager.State == GameState.Won)
        {
            ShowMessage("YOU WIN!  Press R to restart");
        }
        else if (gameManager.State == GameState.Lost)
        {
            ShowMessage("GAME OVER  Press R to restart");
        }
    }

    private void ShowMessage(string message)
    {
        GUIStyle style = new GUIStyle(GUI.skin.box);
        style.fontSize = 30;
        style.alignment = TextAnchor.MiddleCenter;

        GUI.Box(new Rect(Screen.width / 2 - 260, Screen.height / 2 - 40, 520, 80), message, style);
    }
}
