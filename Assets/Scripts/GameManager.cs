using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

// Handles the start screen, HUD, win/lose screen and restart.
// It builds its own UI in code, so just add this to ONE empty GameObject.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] string gameTitle = "My Game";
    [SerializeField] float winTime = 180f;   // survive this many seconds to win (0 = endless)

    enum State { Start, Playing, Over }
    State state;
    float survived;
    PlayerHealth playerHealth;
    GameObject startPanel, endPanel;
    Text hudText, endTitle, endStats;
    float bestTime;
    const string BestKey = "BestTime";
    Text startBest;

    // Remembers "we just restarted" across the scene reload so we skip the start screen
    static bool skipStartScreen;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 0f;
        bestTime =  PlayerPrefs.GetFloat(BestKey, 0f);
        BuildUI();
    }

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) playerHealth = p.GetComponent<PlayerHealth>();

        if (skipStartScreen)
        {
            skipStartScreen = false;
            BeginGame();
        }
        else
        {
            startPanel.SetActive(true);
            endPanel.SetActive(false);
            hudText.gameObject.SetActive(false);
            if (bestTime > 0f) startBest.text = $"Best time: {FormatTime(bestTime)}";
        }
    }

    void Update()
    {
        switch (state)
        {
            case State.Start:
                if (ConfirmPressed()) BeginGame();
                break;

            case State.Playing:
                survived += Time.deltaTime;

                if (playerHealth == null)
                {
                    GameObject p = GameObject.FindGameObjectWithTag("Player");
                    if (p != null) playerHealth = p.GetComponent<PlayerHealth>();
                }

                string hpText = playerHealth != null
                    ? $"HP {playerHealth.CurrentHealth}/{playerHealth.MaxHealth}"
                    : "HP ?";
                hudText.text = $"{hpText}    Time {FormatTime(survived)}";

                if (winTime > 0f && survived >= winTime) EndGame(true);
                break;

            case State.Over:
                if (ConfirmPressed()) Restart();
                break;
        }
    }

    public void GameOver() => EndGame(false);

    void BeginGame()
    {
        state = State.Playing;
        survived = 0f;
        Time.timeScale = 1f;
        startPanel.SetActive(false);
        endPanel.SetActive(false);
        hudText.gameObject.SetActive(true);
    }

    void EndGame(bool won)
    {
        if (state == State.Over) return;
        state = State.Over;
        Time.timeScale = 0f;
        hudText.gameObject.SetActive(false);
        endPanel.SetActive(true);
        endTitle.text = won ? "YOU WIN!" : "GAME OVER";
        endTitle.color = won ? new Color(1f, 0.9f, 0.3f) : new Color(1f, 0.35f, 0.35f);
         bool newBest = survived > bestTime;
        if (newBest)
        {
            bestTime = survived;
            PlayerPrefs.SetFloat(BestKey, bestTime);
            PlayerPrefs.Save();
        }

        endStats.text = $"You survived {FormatTime(survived)}\n" +
                        (newBest ? "NEW BEST!" : $"Best: {FormatTime(bestTime)}") +
                        "\n\nPress SPACE to play again";
    }

    void Restart()
    {
        skipStartScreen = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    static bool ConfirmPressed()
    {
        return (Keyboard.current != null && (Keyboard.current.spaceKey.wasPressedThisFrame || Keyboard.current.enterKey.wasPressedThisFrame))
            || (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            || (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame);
    }

    static string FormatTime(float t) => $"{(int)(t / 60)}:{(int)(t % 60):00}";

    // ---------- UI built in code ----------
    void BuildUI()
    {
        GameObject canvasObj = new GameObject("GameCanvas");
        canvasObj.transform.SetParent(transform);
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        startPanel = MakePanel(canvasObj.transform, "StartPanel");
        MakeText(startPanel.transform, gameTitle, 120, new Vector2(0, 120), Color.white);
        MakeText(startPanel.transform, "Move: WASD / Arrows\nSpells fire automatically\nSurvive the waves!", 44, new Vector2(0, -20), new Color(0.85f, 0.85f, 0.85f));
        MakeText(startPanel.transform, "Press SPACE to start", 56, new Vector2(0, -190), new Color(1f, 0.9f, 0.3f));
        startBest = MakeText(startPanel.transform, "", 40, new Vector2(0, -300), new Color(0.7f, 0.9f, 1f));

        endPanel = MakePanel(canvasObj.transform, "EndPanel");
        endTitle = MakeText(endPanel.transform, "GAME OVER", 130, new Vector2(0, 110), Color.white);
        endStats = MakeText(endPanel.transform, "", 56, new Vector2(0, -100), Color.white);

        hudText = MakeText(canvasObj.transform, "", 40, Vector2.zero, Color.white);
        RectTransform r = hudText.rectTransform;
        r.anchorMin = r.anchorMax = r.pivot = new Vector2(0, 1);
        r.anchoredPosition = new Vector2(30, -30);
        hudText.alignment = TextAnchor.UpperLeft;
    }

    GameObject MakePanel(Transform parent, string name)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        Image img = go.AddComponent<Image>();
        img.color = new Color(0f, 0f, 0f, 0.8f);
        RectTransform rt = img.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        return go;
    }

    Text MakeText(Transform parent, string content, int size, Vector2 pos, Color color)
    {
        GameObject go = new GameObject("Text");
        go.transform.SetParent(parent, false);
        Text t = go.AddComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.text = content;
        t.fontSize = size;
        t.color = color;
        t.alignment = TextAnchor.MiddleCenter;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        t.rectTransform.sizeDelta = new Vector2(1600, 200);
        t.rectTransform.anchoredPosition = pos;
        return t;
    }
}