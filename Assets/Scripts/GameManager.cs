using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager I;

    public int lives = 3;
    public int score = 0;
    [HideInInspector] public int gemsLeft = 0;

    bool playing = true, won, paused;
    string hint = "";
    float hintTimer;
    float elapsed;

    void Awake()
    {
        I = this;
        Time.timeScale = 1f;
    }

    void Update()
    {
        var k = Keyboard.current;
        if (playing)
        {
            elapsed += Time.deltaTime;
            if (k != null && (k.pKey.wasPressedThisFrame || k.escapeKey.wasPressedThisFrame))
                SetPause(!paused);
        }
        if (hintTimer > 0f) hintTimer -= Time.unscaledDeltaTime; else hint = "";
    }

    void SetPause(bool p)
    {
        paused = p;
        Time.timeScale = p ? 0f : 1f;
    }

    public void Hit(Collectible.Kind kind)
    {
        if (!playing) return;
        switch (kind)
        {
            case Collectible.Kind.Gem:
                score += 10;
                gemsLeft--;
                if (gemsLeft <= 0) { hint = "All gems collected! Reach the green goal!"; hintTimer = 3f; }
                break;
            case Collectible.Kind.Trap:
                lives--;
                hint = "Ouch! Trap hit!"; hintTimer = 1.5f;
                if (lives <= 0) { playing = false; Time.timeScale = 0f; }
                break;
            case Collectible.Kind.Goal:
                if (gemsLeft <= 0) { won = true; playing = false; Time.timeScale = 0f; }
                else { hint = "Collect all gems first!  (" + gemsLeft + " left)"; hintTimer = 2f; }
                break;
        }
    }

    void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void OnGUI()
    {
        var big = new GUIStyle(GUI.skin.label) { fontSize = 28, fontStyle = FontStyle.Bold };
        big.normal.textColor = Color.white;
        var right = new GUIStyle(big) { alignment = TextAnchor.UpperRight };
        var center = new GUIStyle(big) { alignment = TextAnchor.MiddleCenter };
        GUI.skin.button.fontSize = 24;

        GUI.Label(new Rect(20, 12, 400, 40), "Score: " + score, big);
        GUI.Label(new Rect(20, 50, 400, 40), "Gems left: " + gemsLeft, big);

        var rich = new GUIStyle(right);
        GUI.Label(new Rect(Screen.width - 420, 12, 400, 40), "Lives: " + lives, rich);

        GUI.Label(new Rect(0, Screen.height - 80, Screen.width, 50), hint, center);

        if (playing && GUI.Button(new Rect(Screen.width - 150, 60, 130, 44), paused ? "Resume" : "Pause"))
            SetPause(!paused);

        if (paused || !playing) DrawPanel(center);
    }

    void DrawPanel(GUIStyle center)
    {
        float w = 380, h = 280;
        float x = (Screen.width - w) / 2, y = (Screen.height - h) / 2;
        var boxStyle = new GUIStyle(GUI.skin.box) { fontSize = 34, fontStyle = FontStyle.Bold, alignment = TextAnchor.UpperCenter };
        string title = paused ? "PAUSED" : (won ? "VICTORY!" : "GAME OVER");
        GUI.Box(new Rect(x, y, w, h), title, boxStyle);

        if (paused)
        {
            if (GUI.Button(new Rect(x + 40, y + 80, w - 80, 56), "Resume")) SetPause(false);
        }
        else
        {
            GUI.Label(new Rect(x, y + 70, w, 40), "Score: " + score, center);
            GUI.Label(new Rect(x, y + 105, w, 40), "Time: " + elapsed.ToString("0.0") + "s", center);
        }
        if (GUI.Button(new Rect(x + 40, y + 180, w - 80, 56), won ? "Play Again" : "Restart")) Restart();
    }
}
