using System.Collections.Generic;
using UnityEngine;

// Fuel system: fuel ahista ahista kam hota hai, track par fuel canister
// collect karne se dobara bhar jata hai. Screen par fuel bar bhi dikhta hai.
// Setup: terrain wale "object" par lagao, Fuel Sprite aur Player assign karo.
public class HillClimbFuel : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Fuel canister ki sprite (laal wali image).")]
    public Sprite fuelSprite;
    [Tooltip("Car ka Transform.")]
    public Transform player;
    [Tooltip("Terrain generator. Khaali ho to khud mil jayega.")]
    public HillClimbTerrainGenerator terrain;

    [Header("Fuel Settings")]
    [Tooltip("Poora fuel kitne seconds chale. Zyada value = fuel dair se khatam.")]
    public float fuelDuration = 45f;
    [Tooltip("Do fuel canisters ke darmiyan fasla.")]
    public float canisterSpacing = 90f;
    [Tooltip("Pehla canister kis X par aaye.")]
    public float firstCanisterX = 60f;
    [Tooltip("Canister ka size.")]
    public float canisterSize = 0.45f;
    [Tooltip("Canister track se kitna oopar ho.")]
    public float heightAboveTrack = 0.7f;
    [Tooltip("Car canister ke kitne paas aaye to fuel bhar jaye.")]
    public float collectDistance = 1.1f;

    public float Fuel01 { get; private set; } = 1f;
    public bool IsEmpty => Fuel01 <= 0f;

    private readonly Dictionary<int, GameObject> activeCanisters =
        new Dictionary<int, GameObject>();
    private readonly HashSet<int> collected = new HashSet<int>();

    private void Awake()
    {
        if (terrain == null) terrain = FindFirstObjectByType<HillClimbTerrainGenerator>();
        Fuel01 = 1f;
    }

    private void Update()
    {
        if (player == null || terrain == null || fuelSprite == null) return;

        // Fuel waqt ke saath kam hota hai.
        Fuel01 = Mathf.Clamp01(Fuel01 - Time.deltaTime / fuelDuration);

        float playerX = player.position.x;
        int first = Mathf.FloorToInt((playerX - 80f - firstCanisterX) / canisterSpacing);
        int last = Mathf.CeilToInt((playerX + 80f - firstCanisterX) / canisterSpacing);

        for (int i = first; i <= last; i++)
        {
            if (i < 0 || collected.Contains(i) || activeCanisters.ContainsKey(i)) continue;
            SpawnCanister(i);
        }

        List<int> toRemove = new List<int>();
        foreach (KeyValuePair<int, GameObject> pair in activeCanisters)
        {
            if (pair.Key < first || pair.Key > last) toRemove.Add(pair.Key);
        }
        foreach (int i in toRemove)
        {
            if (activeCanisters[i] != null) Destroy(activeCanisters[i]);
            activeCanisters.Remove(i);
        }

        foreach (KeyValuePair<int, GameObject> pair in activeCanisters)
        {
            GameObject canister = pair.Value;
            if (canister == null || !canister.activeSelf) continue;
            float dx = canister.transform.position.x - player.position.x;
            float dy = canister.transform.position.y - player.position.y;
            if (dx * dx + dy * dy < collectDistance * collectDistance)
            {
                canister.SetActive(false);
                collected.Add(pair.Key);
                Fuel01 = 1f;
            }
        }
    }

    private void SpawnCanister(int index)
    {
        float x = firstCanisterX + index * canisterSpacing;
        float y = terrain.GetHeightAt(x) + heightAboveTrack;

        GameObject canister = new GameObject("Fuel Canister");
        canister.transform.SetParent(transform, false);
        canister.transform.position = new Vector3(x, y, 0f);
        canister.transform.localScale = new Vector3(canisterSize, canisterSize, 1f);

        SpriteRenderer renderer = canister.AddComponent<SpriteRenderer>();
        renderer.sprite = fuelSprite;
        renderer.sortingOrder = 2;

        activeCanisters[index] = canister;
    }

    private void OnGUI()
    {
        return; // Purana text HUD band, ab HillClimbUI design dikhata hai.
        // Upar right par fuel bar.
        float barWidth = 260f;
        float barHeight = 26f;
        float x = Screen.width - barWidth - 20f;
        float y = 18f;

        GUI.Box(new Rect(x, y, barWidth, barHeight), "");
        Color old = GUI.color;
        GUI.color = Fuel01 > 0.25f ? Color.green : Color.red;
        GUI.Box(new Rect(x + 3, y + 3, (barWidth - 6) * Fuel01, barHeight - 6), "");
        GUI.color = old;

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 24;
        style.fontStyle = FontStyle.Bold;
        style.normal.textColor = Color.white;
        style.alignment = TextAnchor.MiddleCenter;
        GUI.Label(new Rect(x, y - 2, barWidth, barHeight), "FUEL", style);

    }
}
