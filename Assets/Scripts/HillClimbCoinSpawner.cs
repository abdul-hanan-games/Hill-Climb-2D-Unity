using System.Collections.Generic;
using UnityEngine;

// Hill Climb style coins: track ke oopar groups mein coins spawn hote hain.
// Setup: ye script usi "object" par lagao jis par HillClimbTerrainGenerator hai.
// Inspector mein Coin Sprite, Player (car body) assign karo. Terrain khaali
// chhoro ge to script khud dhoond legi.
public class HillClimbCoinSpawner : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Coin ki sprite (gold coin wali image).")]
    public Sprite coinSprite;
    [Tooltip("Car ka Transform, coin collect check karne ke liye.")]
    public Transform player;
    [Tooltip("Terrain generator. Khaali ho to khud mil jayega.")]
    public HillClimbTerrainGenerator terrain;

    [Header("Coin Settings")]
    [Tooltip("Coin ka size. Bara value = bara coin.")]
    public float coinSize = 0.22f;
    [Tooltip("Coin track ki surface se kitna oopar ho.")]
    public float heightAboveTrack = 0.8f;
    [Tooltip("Ek group mein kitne coins hon.")]
    public int coinsPerGroup = 5;
    [Tooltip("Group ke andar coins ka fasla.")]
    public float coinSpacing = 0.9f;
    [Tooltip("Do groups ke darmiyan fasla. Chhota value = zyada coins.")]
    public float groupSpacing = 18f;
    [Tooltip("Pehla coin group kis X se shuru ho.")]
    public float firstGroupX = 12f;
    [Tooltip("Player se kitna aage/peeche coins pehle se bane hon.")]
    public float spawnDistance = 70f;
    [Tooltip("Car coin ke kitne paas aaye to coin collect ho jaye.")]
    public float collectDistance = 1.5f;

    public int CoinsCollected { get; private set; }

    [Header("Saved Coins")]
    [Tooltip("Ab tak ke kul saved coins. Ye game band karne ke baad bhi rehte hain.")]
    public int totalCoinsSaved;

    private readonly Dictionary<int, List<GameObject>> activeGroups =
        new Dictionary<int, List<GameObject>>();
    private readonly HashSet<int> collectedGroups = new HashSet<int>();

    private void Awake()
    {
        if (terrain == null) terrain = FindFirstObjectByType<HillClimbTerrainGenerator>();
        totalCoinsSaved = PlayerPrefs.GetInt("TotalCoins", 0);
    }

    private void Update()
    {
        if (coinSprite == null || player == null || terrain == null) return;

        float playerX = player.position.x;
        int firstGroup = Mathf.FloorToInt((playerX - spawnDistance - firstGroupX) / groupSpacing);
        int lastGroup = Mathf.CeilToInt((playerX + spawnDistance - firstGroupX) / groupSpacing);

        for (int g = firstGroup; g <= lastGroup; g++)
        {
            if (g < 0 || collectedGroups.Contains(g) || activeGroups.ContainsKey(g)) continue;
            SpawnGroup(g);
        }

        List<int> toRemove = new List<int>();
        foreach (KeyValuePair<int, List<GameObject>> pair in activeGroups)
        {
            if (pair.Key < firstGroup || pair.Key > lastGroup) toRemove.Add(pair.Key);
        }
        foreach (int g in toRemove)
        {
            foreach (GameObject coin in activeGroups[g])
            {
                if (coin != null) Destroy(coin);
            }
            activeGroups.Remove(g);
        }

        // Collect check: car coin ke paas aaye to coin gayab, count barh jaye.
        foreach (KeyValuePair<int, List<GameObject>> pair in activeGroups)
        {
            foreach (GameObject coin in pair.Value)
            {
                if (coin == null || !coin.activeSelf) continue;
                float dx = coin.transform.position.x - player.position.x;
                float dy = coin.transform.position.y - player.position.y;
                if (Mathf.Abs(dx) < collectDistance && Mathf.Abs(dy) < 1.1f)
                {
                    coin.SetActive(false);
                    CoinsCollected++;
                    totalCoinsSaved++;
                    PlayerPrefs.SetInt("TotalCoins", totalCoinsSaved);
                    PlayerPrefs.Save();
                }
            }
        }

        // Coin spin: X scale ko sin se badlo, coin ghoomta hua lagega.
        float spin = Mathf.Abs(Mathf.Sin(Time.time * 4f)) * 0.8f + 0.2f;
        foreach (KeyValuePair<int, List<GameObject>> pair in activeGroups)
        {
            foreach (GameObject coin in pair.Value)
            {
                if (coin != null)
                    coin.transform.localScale = new Vector3(coinSize * spin, coinSize, 1f);
            }
        }
    }

    private void SpawnGroup(int groupIndex)
    {
        float groupX = firstGroupX + groupIndex * groupSpacing;
        List<GameObject> coins = new List<GameObject>();

        for (int i = 0; i < coinsPerGroup; i++)
        {
            float x = groupX + i * coinSpacing;
            float y = terrain.GetHeightAt(x) + heightAboveTrack;

            GameObject coin = new GameObject("Coin");
            coin.transform.SetParent(transform, false);
            coin.transform.position = new Vector3(x, y, 0f);
            coin.transform.localScale = new Vector3(coinSize, coinSize, 1f);

            SpriteRenderer renderer = coin.AddComponent<SpriteRenderer>();
            renderer.sprite = coinSprite;
            renderer.sortingOrder = 2;

            coins.Add(coin);
        }

        activeGroups[groupIndex] = coins;
    }
}
