using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

// Designed HUD (Score, distance, High Score, fuel bar) aur Game Over
// screen script banati hai. Start MENU ab Unity editor mein Canvas se
// banta hai, script sirf us ke buttons ko chalati hai.
// Setup: terrain wale "object" par lagao. Inspector mein Menu Panel,
// Menu High Score Text, Menu Coins Text aur Mode Button Images drag karo.
[DefaultExecutionOrder(-100)]
public class HillClimbUI : MonoBehaviour
{
    [Tooltip("Coin ki image jo count ke saath dikhegi.")]
    public Sprite coinIcon;
    [Header("Editor Menu (Canvas se bana hua)")]
    [Tooltip("Editor mein banaya gaya poora menu panel. Hierarchy se drag karo.")]
    public GameObject menuPanel;
    [Tooltip("Menu mein High Score dikhane wala Text.")]
    public TMP_Text menuHighScoreText;
    [Tooltip("Menu mein total Coins dikhane wala Text.")]
    public TMP_Text menuCoinsText;
    [Tooltip("EASY, MEDIUM, HARD, MIX buttons ki Images, isi order mein.")]
    public Image[] modeButtonImages;
    [Header("Pause (Canvas se bana hua)")]
    [Tooltip("Editor mein banaya gaya Pause Panel. Hierarchy se drag karo.")]
    public GameObject pausePanel;
    [Tooltip("Game ke dauran dikhne wala chhota Pause Button. Hierarchy se drag karo.")]
    public GameObject pauseButton;
    [Header("Sound")]
    [Tooltip("Menu ke Sound button ka Text. Hierarchy se drag karo.")]
    public TMP_Text soundButtonText;
    [Tooltip("Editor mein banaya gaya Settings Panel. Hierarchy se drag karo.")]
    public GameObject settingsPanel;

    private HillClimbHUD hud;
    private HillClimbCoinSpawner coins;
    private HillClimbFuel fuel;
    private Text coinText;
    private Text distanceText;
    private Text bestText;
    private Image fuelFill;
    private HillClimbGameOver gameOver;
    private GameObject gameOverPanel;
    private Text reasonText;
    private Text resultText;
    private static bool startedOnce;

    // Har nayi Play par menu dobara aaye, Restart par nahi.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStarted() { startedOnce = false; }
    private HillClimbTerrainGenerator terrain;
    private readonly System.Collections.Generic.List<GameObject> hudPanels =
        new System.Collections.Generic.List<GameObject>();

    private void Awake()
    {
        // Menu alag screen hai: START dabane se pehle game bilkul ruki rahe.
        if (!startedOnce) Time.timeScale = 0f;
        hud = FindFirstObjectByType<HillClimbHUD>();
        coins = FindFirstObjectByType<HillClimbCoinSpawner>();
        fuel = FindFirstObjectByType<HillClimbFuel>();
        gameOver = FindFirstObjectByType<HillClimbGameOver>();
        terrain = FindFirstObjectByType<HillClimbTerrainGenerator>();
        // Menu mein chuna hua mode yaad rakho, taake track usi hisaab se bane.
        if (terrain != null && PlayerPrefs.HasKey("TerrainMode"))
            terrain.mode = (TerrainMode)PlayerPrefs.GetInt("TerrainMode");
        if (coinIcon == null && coins != null) coinIcon = coins.coinSprite;
        BuildUI();
        ApplySoundSetting();
        SetupMenuState();
        RefreshMenuTexts();
        SelectMode(terrain != null ? (int)terrain.mode : 0);
    }

    // Menu alag screen hai: START se pehle game ruki rahe, HUD chhupa rahe.
    // Restart par menu dobara nahi aata.
    private void SetupMenuState()
    {
        if (startedOnce || menuPanel == null)
        {
            // Editor menu abhi nahi bana to game aam tor par chale.
            if (menuPanel == null) Time.timeScale = 1f;
            if (menuPanel != null) menuPanel.SetActive(false);
            foreach (var panel in hudPanels) panel.SetActive(true);
            if (pausePanel != null) pausePanel.SetActive(false);
            if (settingsPanel != null) settingsPanel.SetActive(false);
            if (pauseButton != null) pauseButton.SetActive(true);
            return;
        }
        Time.timeScale = 0f;
        foreach (var rb in FindObjectsByType<Rigidbody2D>(FindObjectsSortMode.None))
            rb.simulated = false;
        foreach (var panel in hudPanels) panel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        // Settings Panel sirf SETTINGS button dabane par khule,
        // menu aate hi khud khula nazar na aaye.
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (pauseButton != null) pauseButton.SetActive(false);
        menuPanel.SetActive(true);
    }

    private void RefreshMenuTexts()
    {
        if (menuHighScoreText != null)
            menuHighScoreText.text =
                "High Score: " + PlayerPrefs.GetInt("BestDistance", 0) + " m";
        if (menuCoinsText != null)
            menuCoinsText.text =
                "Coins: " + PlayerPrefs.GetInt("TotalCoins", 0);
    }

    // START button ke OnClick mein ye method lagao.
    public void StartGame()
    {
        startedOnce = true;
        Time.timeScale = 1f;
        foreach (var rb in FindObjectsByType<Rigidbody2D>(FindObjectsSortMode.None))
            rb.simulated = true;
        if (menuPanel != null) menuPanel.SetActive(false);
        foreach (var panel in hudPanels) panel.SetActive(true);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (pauseButton != null) pauseButton.SetActive(true);
    }

    // Pause Button ke OnClick mein ye method lagao.
    public void PauseGame()
    {
        if (gameOver != null && gameOver.IsGameOver) return;
        Time.timeScale = 0f;
        if (pausePanel != null) pausePanel.SetActive(true);
        if (pauseButton != null) pauseButton.SetActive(false);
    }

    // RESUME button ke OnClick mein ye method lagao.
    public void ResumeGame()
    {
        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);
        if (pauseButton != null) pauseButton.SetActive(true);
    }

    // Pause panel ke RESTART button ke OnClick mein ye method lagao.
    // Menu dobara nahi aata, game seedha shuru hoti hai.
    public void RestartGame()
    {
        startedOnce = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // HOME button ke OnClick mein ye method lagao.
    // Scene reload hoti hai aur menu dobara aa jata hai.
    public void GoHome()
    {
        startedOnce = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Sound on/off. AudioListener.volume poori game ki awaaz band karta hai.
    // Choice PlayerPrefs mein save hoti hai, agli dafa bhi yaad rehti hai.
    public void ToggleSound()
    {
        bool muted = PlayerPrefs.GetInt("SoundMuted", 0) == 1;
        muted = !muted;
        PlayerPrefs.SetInt("SoundMuted", muted ? 1 : 0);
        PlayerPrefs.Save();
        ApplySoundSetting();
    }

    public void OpenSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
    }

    private void ApplySoundSetting()
    {
        bool muted = PlayerPrefs.GetInt("SoundMuted", 0) == 1;
        AudioListener.volume = muted ? 0f : 1f;
        if (soundButtonText != null)
            soundButtonText.text = muted ? "SOUND: OFF" : "SOUND: ON";
    }

    private void Update()
    {
        // Android ka back button Unity mein Escape key ban kar aata hai.
        // Jo screen khuli ho, back usi ko band karta hai.
        // Project Input System package par hai, is liye purani Input
        // class nahi, Keyboard.current use hota hai.
        bool backPressed = false;
#if ENABLE_INPUT_SYSTEM
        var keyboard = UnityEngine.InputSystem.Keyboard.current;
        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            backPressed = true;
#else
        if (Input.GetKeyDown(KeyCode.Escape)) backPressed = true;
#endif
        if (backPressed)
        {
            if (settingsPanel != null && settingsPanel.activeSelf)
                CloseSettings();
            else if (pausePanel != null && pausePanel.activeSelf)
                ResumeGame();
            else if (gameOver != null && gameOver.IsGameOver)
                GoHome();
            else if (menuPanel != null && menuPanel.activeSelf)
                Application.Quit();
            else
                PauseGame();
        }
        if (coins != null) coinText.text = "Score: " + coins.CoinsCollected;
        if (hud != null)
        {
            distanceText.text = hud.Distance + " m";
            // High Score race se pehle wala record dikhata hai aur
            // wahi rukta hai. Record toot jaye to NEW RECORD likha
            // aata hai, naya record Game Over par dikhta hai.
            if (hud.IsNewRecord)
            {
                bestText.text = "NEW RECORD!";
                bestText.color = new Color(0.35f, 0.95f, 0.45f);
            }
            else
            {
                bestText.text = "High Score: " + hud.InitialBest + " m";
                bestText.color = new Color(1f, 0.85f, 0.3f);
            }
        }
        if (gameOver != null && gameOverPanel != null)
        {
            gameOverPanel.SetActive(gameOver.IsGameOver);
            if (gameOver.IsGameOver)
            {
                reasonText.text = gameOver.Reason;
                if (hud != null)
                    resultText.text = hud.IsNewRecord
                        ? "New Record! " + hud.Distance + " m"
                        : "Distance: " + hud.Distance + " m    High Score: " + hud.Best + " m";
            }
        }
        if (fuel != null)
        {
            RectTransform fr = fuelFill.rectTransform;
            fr.anchorMax = new Vector2(Mathf.Max(fuel.Fuel01, 0.001f), 1f);
            // Fuel 25% se kam ho to bar laal ho kar blink karegi,
            // taake player ko foran pata chale fuel khatam honay wala hai.
            if (fuel.Fuel01 > 0.25f)
            {
                fuelFill.color = new Color(0.35f, 0.85f, 0.35f);
            }
            else
            {
                float blink = 0.55f + 0.45f * Mathf.Sin(Time.unscaledTime * 10f);
                fuelFill.color = new Color(0.9f, 0.25f, 0.2f, blink);
            }
        }
    }

    private void BuildUI()
    {
        // Button click ke liye EventSystem zaroori hai.
        if (FindFirstObjectByType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
            es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
#else
            es.AddComponent<StandaloneInputModule>();
#endif
        }

        var canvasObj = new GameObject("HillClimbCanvas");
        var canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();

        // Coin panel, top-left.
        RectTransform coinPanel = Panel(canvasObj.transform,
            new Vector2(0, 1), new Vector2(30, -30), new Vector2(310, 76));
        if (coinIcon != null)
        {
            var iconObj = new GameObject("CoinIcon");
            iconObj.transform.SetParent(coinPanel, false);
            var icon = iconObj.AddComponent<Image>();
            icon.sprite = coinIcon;
            Place(icon.rectTransform, new Vector2(0, 0.5f),
                new Vector2(48, 0), new Vector2(56, 56));
        }
        if (coinIcon == null && coins != null) coinIcon = coins.coinSprite;
        coinText = Label(coinPanel, "Score: 0", 40, TextAnchor.MiddleLeft);
        Place(coinText.rectTransform, new Vector2(0, 0.5f),
            new Vector2(195, 0), new Vector2(220, 70));

        hudPanels.Add(coinPanel.gameObject);

        // Distance panel, top-center.
        RectTransform distPanel = Panel(canvasObj.transform,
            new Vector2(0.5f, 1), new Vector2(0, -30), new Vector2(420, 110));
        distanceText = Label(distPanel, "0 m", 48, TextAnchor.MiddleCenter);
        Place(distanceText.rectTransform, new Vector2(0.5f, 0.5f),
            new Vector2(0, 22), new Vector2(300, 60));
        bestText = Label(distPanel, "High Score: 0 m", 30, TextAnchor.MiddleCenter);
        bestText.color = new Color(1f, 0.85f, 0.3f);
        Place(bestText.rectTransform, new Vector2(0.5f, 0.5f),
            new Vector2(0, -28), new Vector2(300, 44));

        hudPanels.Add(distPanel.gameObject);

        // Fuel panel, top-right.
        RectTransform fuelPanel = Panel(canvasObj.transform,
            new Vector2(1, 1), new Vector2(-30, -30), new Vector2(340, 76));
        Text fuelLabel = Label(fuelPanel, "FUEL", 34, TextAnchor.MiddleLeft);
        Place(fuelLabel.rectTransform, new Vector2(0, 0.5f),
            new Vector2(70, 0), new Vector2(120, 60));
        var barBgObj = new GameObject("FuelBarBg");
        barBgObj.transform.SetParent(fuelPanel, false);
        var barBg = barBgObj.AddComponent<Image>();
        barBg.color = new Color(0f, 0f, 0f, 0.55f);
        Place(barBg.rectTransform, new Vector2(0, 0.5f),
            new Vector2(225, 0), new Vector2(190, 30));
        var fillObj = new GameObject("FuelFill");
        fillObj.transform.SetParent(barBgObj.transform, false);
        fuelFill = fillObj.AddComponent<Image>();
        RectTransform fr = fuelFill.rectTransform;
        fr.anchorMin = Vector2.zero;
        fr.anchorMax = Vector2.one;
        fr.pivot = new Vector2(0f, 0.5f);
        fr.offsetMin = new Vector2(3, 3);
        fr.offsetMax = new Vector2(-3, -3);

        hudPanels.Add(fuelPanel.gameObject);

        // Game over panel, screen ke beech mein.
        gameOverPanel = new GameObject("GameOverPanel");
        gameOverPanel.transform.SetParent(canvasObj.transform, false);
        var dim = gameOverPanel.AddComponent<Image>();
        dim.color = new Color(0f, 0f, 0f, 0.55f);
        dim.rectTransform.anchorMin = Vector2.zero;
        dim.rectTransform.anchorMax = Vector2.one;
        dim.rectTransform.offsetMin = Vector2.zero;
        dim.rectTransform.offsetMax = Vector2.zero;

        RectTransform card = Panel(gameOverPanel.transform,
            new Vector2(0.5f, 0.5f), new Vector2(0, 280), new Vector2(760, 640));
        card.GetComponent<Image>().color = new Color(0.08f, 0.08f, 0.12f, 0.92f);

        Text title = Label(card, "GAME OVER", 96, TextAnchor.MiddleCenter);
        title.color = new Color(1f, 0.25f, 0.2f);
        Place(title.rectTransform, new Vector2(0.5f, 0.5f),
            new Vector2(0, 170), new Vector2(720, 130));
        reasonText = Label(card, "", 44, TextAnchor.MiddleCenter);
        Place(reasonText.rectTransform, new Vector2(0.5f, 0.5f),
            new Vector2(0, 70), new Vector2(720, 70));
        resultText = Label(card, "", 40, TextAnchor.MiddleCenter);
        resultText.color = new Color(1f, 0.85f, 0.3f);
        Place(resultText.rectTransform, new Vector2(0.5f, 0.5f),
            new Vector2(0, 0), new Vector2(720, 70));

        var btnObj = new GameObject("RestartButton");
        btnObj.transform.SetParent(card, false);
        var btnImg = btnObj.AddComponent<Image>();
        btnImg.color = new Color(0.25f, 0.75f, 0.3f);
        Place(btnImg.rectTransform, new Vector2(0.5f, 0.5f),
            new Vector2(0, -140), new Vector2(380, 100));
        var btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = btnImg;
        if (gameOver != null) btn.onClick.AddListener(gameOver.Restart);
        Text btnText = Label(btnObj.transform, "RESTART (R)", 44, TextAnchor.MiddleCenter);
        btnText.rectTransform.anchorMin = Vector2.zero;
        btnText.rectTransform.anchorMax = Vector2.one;
        btnText.rectTransform.offsetMin = Vector2.zero;
        btnText.rectTransform.offsetMax = Vector2.zero;

        // HOME button, RESTART ke neeche. Menu par wapas le jata hai.
        var homeObj = new GameObject("HomeButton");
        homeObj.transform.SetParent(card, false);
        var homeImg = homeObj.AddComponent<Image>();
        homeImg.color = new Color(0.17f, 0.24f, 0.31f);
        Place(homeImg.rectTransform, new Vector2(0.5f, 0.5f),
            new Vector2(0, -260), new Vector2(380, 100));
        var homeBtn = homeObj.AddComponent<Button>();
        homeBtn.targetGraphic = homeImg;
        homeBtn.onClick.AddListener(GoHome);
        Text homeText = Label(homeObj.transform, "HOME", 44, TextAnchor.MiddleCenter);
        homeText.rectTransform.anchorMin = Vector2.zero;
        homeText.rectTransform.anchorMax = Vector2.one;
        homeText.rectTransform.offsetMin = Vector2.zero;
        homeText.rectTransform.offsetMax = Vector2.zero;
        gameOverPanel.SetActive(false);

    }

    // Mode buttons ke OnClick mein ye method lagao, number do: 0 EASY, 1 MEDIUM, 2 HARD, 3 MIX.
    public void SelectMode(int index)
    {
        if (terrain != null) terrain.mode = (TerrainMode)index;
        PlayerPrefs.SetInt("TerrainMode", index);
        PlayerPrefs.Save();
        if (modeButtonImages == null) return;
        for (int i = 0; i < modeButtonImages.Length; i++)
        {
            if (modeButtonImages[i] == null) continue;
            Color c = modeButtonImages[i].color;
            c.a = i == index ? 1f : 0.45f;
            modeButtonImages[i].color = c;
            modeButtonImages[i].rectTransform.localScale =
                i == index ? Vector3.one * 1.08f : Vector3.one;
        }
    }

    private RectTransform Panel(Transform parent, Vector2 anchor,
        Vector2 pos, Vector2 size)
    {
        var obj = new GameObject("Panel");
        obj.transform.SetParent(parent, false);
        var img = obj.AddComponent<Image>();
        img.color = new Color(0f, 0f, 0f, 0.45f);
        RectTransform rt = img.rectTransform;
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = new Vector2(anchor.x, 1f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        return rt;
    }

    private Text Label(Transform parent, string text, int size, TextAnchor align)
    {
        var obj = new GameObject("Label");
        obj.transform.SetParent(parent, false);
        var label = obj.AddComponent<Text>();
        label.text = text;
        label.fontSize = size;
        label.fontStyle = FontStyle.Bold;
        label.alignment = align;
        label.color = Color.white;
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        var shadow = obj.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.8f);
        shadow.effectDistance = new Vector2(2, -2);
        return label;
    }

    private void Place(RectTransform rt, Vector2 anchor, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }
}
