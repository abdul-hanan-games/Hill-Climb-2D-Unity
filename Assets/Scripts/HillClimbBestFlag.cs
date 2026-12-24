using UnityEngine;

// Purane High Score wali jagah par track par laal jhanda lagata hai,
// taake player ko pata chale record todne ke liye kahan tak jana hai.
// Setup: terrain wale "object" par lagao, Flag Sprite mein jhande ki
// image do. Terrain khaali ho to khud mil jayega.
public class HillClimbBestFlag : MonoBehaviour
{
    [Tooltip("Jhande ki image.")]
    public Sprite flagSprite;
    [Tooltip("Terrain generator. Khaali ho to khud mil jayega.")]
    public HillClimbTerrainGenerator terrain;

    [Header("Settings")]
    [Tooltip("Jhande ka size. Bara value = bara jhanda.")]
    public float flagSize = 0.35f;

    private GameObject flag;

    private void Start()
    {
        if (terrain == null) terrain = FindFirstObjectByType<HillClimbTerrainGenerator>();
        if (terrain == null || flagSprite == null) return;

        // Race shuru honay se pehle wala record. Isi jagah jhanda lagega,
        // race ke dauran record barhne par jhanda aage nahi bhagega.
        int best = PlayerPrefs.GetInt("BestDistance", 0);
        if (best < 10) return; // Record hi nahi to jhanda bhi nahi.

        float x = best;
        float y = terrain.GetHeightAt(x);

        flag = new GameObject("BestFlag");
        flag.transform.SetParent(transform, false);
        // Jhande ka neeche wala sira track ki satah par rakho,
        // taake danda zameen ke andar ghusa nazar na aaye.
        flag.transform.position = new Vector3(x, y + flagSize * 1.85f, 0f);
        flag.transform.localScale = Vector3.one * flagSize;

        var renderer = flag.AddComponent<SpriteRenderer>();
        renderer.sprite = flagSprite;
        // Track se peeche, taake dande ka neeche wala hissa
        // zameen ke peeche chhup jaye aur sirf upar wala dikhe.
        renderer.sortingOrder = -1;

    }
}
