using UnityEngine;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Game over: car ulti ho jaye ya fuel khatam ho kar car ruk jaye to
// GAME OVER screen aati hai aur Restart button se game dobara shuru hoti hai.
// Setup: terrain wale "object" par lagao, Player mein car body drag karo.
public class HillClimbGameOver : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Car ka Transform (car body).")]
    public Transform player;
    [Tooltip("Fuel script. Khaali ho to khud mil jayega.")]
    public HillClimbFuel fuel;

    [Header("Settings")]
    [Tooltip("Car kitni dair ulti rahe to game over ho (seconds).")]
    public float flipTimeLimit = 1.2f;
    [Tooltip("Fuel khatam honay ke baad car ki speed is se kam ho to game over.")]
    public float stopSpeed = 0.4f;
    [Tooltip("Fuel khatam honay ke kitne seconds baad game over screen aaye. Zyada value = zyada dair.")]
    public float fuelGameOverDelay = 2.5f;

    private Rigidbody2D body;
    private float flipTimer;
    private float fuelEmptyTimer;
    private bool gameOver;
    private string reason = "";
    private HillClimbHUD hud;
    private HillClimbTerrainGenerator terrain;
    public bool IsGameOver => gameOver;
    public string Reason => reason;

    private void Awake()
    {
        if (fuel == null) fuel = FindFirstObjectByType<HillClimbFuel>();
        hud = FindFirstObjectByType<HillClimbHUD>();
        terrain = FindFirstObjectByType<HillClimbTerrainGenerator>();
        if (player != null) body = player.GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        if (gameOver)
        {
            #if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame) Restart();
#else
            if (Input.GetKeyDown(KeyCode.R)) Restart();
#endif
            return;
        }
        if (player == null) return;

        // Safety: agar car kisi wajah se track se neeche gir jaye to
        // hamesha girti na rahe, game over ho jaye.
        if (terrain != null &&
            player.position.y < terrain.GetHeightAt(player.position.x) - 8f)
        {
            EndGame("Car fell off!");
            return;
        }

        // Car ka "upar" wala hissa neeche ki taraf ho to car ulti hai.
        bool flipped = player.up.y < -0.3f;
        if (flipped)
        {
            flipTimer += Time.deltaTime;
            if (flipTimer >= flipTimeLimit) EndGame("Car flipped!");
        }
        else
        {
            flipTimer = 0f;
        }

        if (fuel != null && fuel.IsEmpty)
        {
            fuelEmptyTimer += Time.deltaTime;
            if (fuelEmptyTimer >= fuelGameOverDelay)
                EndGame("Out of fuel!");
        }
        else
        {
            fuelEmptyTimer = 0f;
        }
    }

    private void EndGame(string why)
    {
        gameOver = true;
        reason = why;
        Time.timeScale = 0f;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnGUI()
    {
        return; // Purani game over screen band, ab HillClimbUI design dikhata hai.
        if (!gameOver) return;

        GUIStyle title = new GUIStyle(GUI.skin.label);
        title.fontSize = 64;
        title.fontStyle = FontStyle.Bold;
        title.normal.textColor = Color.red;
        title.alignment = TextAnchor.MiddleCenter;
        GUI.Label(new Rect(Screen.width / 2f - 300, Screen.height / 2f - 140, 600, 90),
            "GAME OVER", title);

        GUIStyle sub = new GUIStyle(GUI.skin.label);
        sub.fontSize = 30;
        sub.fontStyle = FontStyle.Bold;
        sub.normal.textColor = Color.white;
        sub.alignment = TextAnchor.MiddleCenter;
        GUI.Label(new Rect(Screen.width / 2f - 300, Screen.height / 2f - 45, 600, 50),
            reason, sub);
        if (hud != null)
        {
            string line = hud.IsNewRecord
                ? "New Record! " + hud.Distance + " m"
                : "Distance: " + hud.Distance + " m   Best: " + hud.Best + " m";
            GUI.Label(new Rect(Screen.width / 2f - 300, Screen.height / 2f - 5, 600, 50),
                line, sub);
        }

        GUIStyle button = new GUIStyle(GUI.skin.button);
        button.fontSize = 32;
        button.fontStyle = FontStyle.Bold;
        if (GUI.Button(new Rect(Screen.width / 2f - 130, Screen.height / 2f + 75, 260, 64),
            "Restart (R)", button))
        {
            Restart();
        }
    }
}
