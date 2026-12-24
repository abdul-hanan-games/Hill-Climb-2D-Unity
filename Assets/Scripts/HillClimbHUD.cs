using UnityEngine;

// Screen par coin count aur distance dikhata hai.
// Setup: ye script terrain wale "object" par lagao, Player mein car body do.
public class HillClimbHUD : MonoBehaviour
{
    [Tooltip("Car ka Transform, distance naapne ke liye.")]
    public Transform player;
    [Tooltip("Coin spawner. Khaali ho to khud mil jayega.")]
    public HillClimbCoinSpawner coinSpawner;
    [Tooltip("Text ka size. Bara value = bara text.")]
    public int fontSize = 36;

    private float bestDistance;
    public int Distance => Mathf.FloorToInt(bestDistance);
    public int Best { get; private set; }
    private int initialBest;
    public bool IsNewRecord => Distance > initialBest;
    // Race se pehle wala record, HUD mein yahi dikhta hai taake
    // High Score race ke dauran distance ke saath na barhta rahe.
    public int InitialBest => initialBest;

    // Testing ke liye: Inspector mein is script ke naam par right click
    // karke "Reset High Score" chuno, record zero ho jayega.
    [ContextMenu("Reset High Score")]
    private void ResetHighScore()
    {
        PlayerPrefs.SetInt("BestDistance", 0);
        PlayerPrefs.Save();
        Best = 0;
        initialBest = 0;
    }

    private void Awake()
    {
        if (coinSpawner == null) coinSpawner = FindFirstObjectByType<HillClimbCoinSpawner>();
        Best = PlayerPrefs.GetInt("BestDistance", 0);
        initialBest = Best;
    }

    private void Update()
    {
        if (player != null)
        {
            // Distance sirf aage barhta hai, peeche jaane par kam nahi hota.
            bestDistance = Mathf.Max(bestDistance, player.position.x);
            if (Distance > Best)
            {
                Best = Distance;
                PlayerPrefs.SetInt("BestDistance", Best);
                PlayerPrefs.Save();
            }
        }
    }

    private void OnGUI()
    {
        return; // Purana text HUD band, ab HillClimbUI design dikhata hai.
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = fontSize;
        style.fontStyle = FontStyle.Bold;
        style.normal.textColor = Color.white;

        int coins = coinSpawner != null ? coinSpawner.CoinsCollected : 0;

        // Upar left: coins
        GUI.Label(new Rect(20, 15, 400, 60), "Coins: " + coins, style);

        // Upar center: distance meters mein
        style.alignment = TextAnchor.UpperCenter;
        GUI.Label(new Rect(Screen.width / 2f - 200, 15, 400, 60),
            Distance + " m", style);
        style.fontSize = 24;
        GUI.Label(new Rect(Screen.width / 2f - 200, 58, 400, 40),
            "Best: " + Best + " m", style);
    }
}
