using System.Collections.Generic;
using UnityEngine;

// Har 100 meter par track ke kinare distance wala sign board lagata hai,
// bilkul asli Hill Climb ki tarah.
// Setup: terrain wale "object" par lagao, Sign Sprite mein sign image do,
// Player mein car body drag karo. Terrain khaali ho to khud mil jayega.
public class HillClimbDistanceSigns : MonoBehaviour
{
    [Tooltip("Sign board ki image.")]
    public Sprite signSprite;
    [Tooltip("Car ka Transform (car body).")]
    public Transform player;
    [Tooltip("Terrain generator. Khaali ho to khud mil jayega.")]
    public HillClimbTerrainGenerator terrain;

    [Header("Settings")]
    [Tooltip("Kitne meter ke baad sign aaye. Zyada value = door door sign.")]
    public float signSpacing = 100f;
    [Tooltip("Sign ka size. Bara value = bara sign.")]
    public float signSize = 0.5f;

    private readonly Dictionary<int, GameObject> signs =
        new Dictionary<int, GameObject>();

    private void Awake()
    {
        if (terrain == null) terrain = FindFirstObjectByType<HillClimbTerrainGenerator>();
    }

    private void Update()
    {
        if (player == null || terrain == null || signSprite == null) return;

        int first = Mathf.FloorToInt((player.position.x - 60f) / signSpacing);
        int last = Mathf.CeilToInt((player.position.x + 80f) / signSpacing);

        for (int i = Mathf.Max(first, 1); i <= last; i++)
        {
            if (!signs.ContainsKey(i)) SpawnSign(i);
        }

        var remove = new List<int>();
        foreach (var pair in signs)
        {
            if (pair.Key < first || pair.Key > last) remove.Add(pair.Key);
        }
        foreach (int key in remove)
        {
            Destroy(signs[key]);
            signs.Remove(key);
        }
    }

    private void SpawnSign(int index)
    {
        float x = index * signSpacing;
        float y = terrain.GetHeightAt(x);

        var sign = new GameObject("Sign " + (int)x + "m");
        sign.transform.SetParent(transform, false);
        sign.transform.position = new Vector3(x, y + 0.5f, 0f);
        sign.transform.localScale = Vector3.one * signSize;

        var renderer = sign.AddComponent<SpriteRenderer>();
        renderer.sprite = signSprite;
        renderer.sortingOrder = 1;

        var textObj = new GameObject("Text");
        textObj.transform.SetParent(sign.transform, false);
        textObj.transform.localPosition = new Vector3(0f, 0.55f, 0f);
        var text = textObj.AddComponent<TextMesh>();
        text.text = (int)x + "m";
        text.fontSize = 64;
        text.characterSize = 0.09f;
        text.fontStyle = FontStyle.Bold;
        text.color = new Color(0.25f, 0.15f, 0.05f);
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;
        textObj.GetComponent<MeshRenderer>().sortingOrder = 2;

        signs[index] = sign;
    }
}
