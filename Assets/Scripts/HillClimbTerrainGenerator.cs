using System.Collections.Generic;
using UnityEngine;

// Hill Climb style endless 2D terrain generator.
// Setup:
// 1. Scene mein ek empty GameObject banao, naam "TerrainGenerator" rakho.
// 2. Ye script us object par lagao.
// 3. Inspector mein Player field mein car (ya camera ka follow target) drag karo.
// 4. Ground Material mein mitti/dirt texture wala material do.
//    Top Material mein grass texture wala material do.
//    Script khud texture ka Wrap Mode Repeat aur material tiling one/one set kar degi,
//    taake texture stretch na ho.
// 5. Background Sprite mein sky/background wali sprite do. RepeatAhead mode mein
//    script usi sprite ko track ke saath aage aage repeat karti jayegi.
//    FollowCamera mode mein background screen par fixed rahegi.
// 6. Mode mein Easy, Medium, Hard ya Mix select karke Play dabao.
//    Mix mein Easy, Medium aur Hard teeno hisse bari bari aayenge.
//
// Note: Mesh direct Sprite nahi leta, is liye sprite/texture ko pehle Material mein lagana hota hai.
// Agar materials khaali chhor do ge to test ke liye brown zameen aur green top strip khud ban jayegi.

public enum TerrainMode
{
    Easy,
    Medium,
    Hard,
    Mix
}

public enum BackgroundMode
{
    RepeatAhead,
    FollowCamera
}

public class HillClimbTerrainGenerator : MonoBehaviour
{
    [Header("Mode")]
    public TerrainMode mode = TerrainMode.Easy;

    [Header("References")]
    [Tooltip("Car ka Transform. Agar khaali ho to Main Camera use hoga.")]
    public Transform player;
    [Tooltip("Neeche wali zameen/mitti ka material.")]
    public Material groundMaterial;
    [Tooltip("Upar wali grass strip ka material. Khaali ho to green strip banegi.")]
    public Material topMaterial;
    [Tooltip("Optional: tyre grip ke liye Physics Material 2D.")]
    public PhysicsMaterial2D groundPhysicsMaterial;

    [Header("Background")]
    [Tooltip("Background ki sprite. Script isay camera ke peeche full screen rakhegi.")]
    public Sprite backgroundSprite;
    [Tooltip("RepeatAhead: sprite track ke saath aage repeat hogi. FollowCamera: screen par fixed rahegi.")]
    public BackgroundMode backgroundMode = BackgroundMode.RepeatAhead;
    [Tooltip("RepeatAhead mein background ki speed: zero screen par fixed, one track jitni tez, point five aadhi speed.")]
    [Range(0f, 1f)]
    public float backgroundParallaxFactor = 0.5f;
    [Tooltip("Background kis camera ko follow kare. Khaali ho to Main Camera use hoga.")]
    public Camera backgroundCamera;
    [Tooltip("Background ka sorting order. Track se peeche rakhne ke liye negative rakho.")]
    public int backgroundSortingOrder = -10;
    [Tooltip("Background screen se thoda bara rakho taake kinaron par khaali jagah na aaye.")]
    public float backgroundPadding = 1.05f;

    [Header("Generation")]
    [Tooltip("Track kahan se shuru ho.")]
    public float startX = -15f;
    [Tooltip("Player se kitna aage track pehle se bana ho.")]
    public float generateAheadDistance = 60f;
    [Tooltip("Player se kitna peeche jaane par purana chunk delete ho.")]
    public float deleteBehindDistance = 40f;
    [Tooltip("Ek chunk ki lambai.")]
    public float chunkLength = 30f;
    [Tooltip("Do points ke darmiyan fasla. Chhota value = zyada smooth hill.")]
    public float segmentLength = 0.5f;
    [Tooltip("Zameen ki gehrai, taake neeche khaali jagah nazar na aaye.")]
    public float groundDepth = 14f;
    [Tooltip("Grass strip ki motai.")]
    public float topThickness = 0.35f;

    [Header("Start Area")]
    [Tooltip("Shuru mein itni door tak track flat rahega, taake car safely spawn ho.")]
    public float flatStartLength = 20f;
    [Tooltip("Flat hisse ke baad hills kitni door mein ahista ahista shuru hon.")]
    public float hillBlendLength = 15f;

    [Header("Texture")]
    [Tooltip("On ho to script khud texture Wrap Mode Repeat, tiling one/one aur safed rang set kar degi.")]
    public bool autoFixTextureSettings = true;
    [Tooltip("Texture kitni world units mein ek dafa repeat ho.")]
    public float textureWorldSize = 4f;
    public string sortingLayerName = "Default";
    public int groundSortingOrder = 0;
    public int topSortingOrder = 1;

    [Header("Seed")]
    [Tooltip("On ho to har Play par naya track banega. Off ho to neeche wala seed use hoga.")]
    public bool randomSeedEachRun = true;
    public float seed = 123.45f;

    private class Chunk
    {
        public GameObject gameObject;
        public float startX;
        public float endX;
    }

    // Chunk apni start position se pehchana jata hai, taake car peeche
    // jaye to peeche wale chunks dobara ban saken aur aage wale delete hon.
    private readonly Dictionary<float, Chunk> chunks = new Dictionary<float, Chunk>();
    private float seedOffset;
    private Material runtimeGroundMaterial;
    private Material runtimeTopMaterial;
    private SpriteRenderer backgroundRenderer;
    private readonly List<SpriteRenderer> backgroundTiles = new List<SpriteRenderer>();

    private void Awake()
    {
        ConfigureMaterial(groundMaterial);
        ConfigureMaterial(topMaterial);

        seedOffset = randomSeedEachRun ? Random.Range(0f, 10000f) : seed;

        CreateBackground();
        UpdateChunks();
        UpdateBackground();
    }

    private void Update()
    {
        UpdateChunks();
    }

    private void LateUpdate()
    {
        UpdateBackground();
    }

    private Transform Target
    {
        get
        {
            if (player != null) return player;
            if (Camera.main != null) return Camera.main.transform;
            return transform;
        }
    }

    // Car ke dono taraf track rakho: aage generateAheadDistance tak,
    // peeche deleteBehindDistance tak. Is window se bahar ke chunks
    // delete ho jate hain, chahe car aage jaye ya peeche.
    private void UpdateChunks()
    {
        float targetX = Target.position.x;
        float firstChunkX = Mathf.Floor((targetX - deleteBehindDistance) / chunkLength) * chunkLength;
        float lastChunkX = targetX + generateAheadDistance;

        for (float chunkX = firstChunkX; chunkX < lastChunkX; chunkX += chunkLength)
        {
            if (!chunks.ContainsKey(chunkX))
            {
                CreateChunk(chunkX);
            }
        }

        List<float> toDelete = new List<float>();
        foreach (KeyValuePair<float, Chunk> pair in chunks)
        {
            if (pair.Value.endX <= firstChunkX || pair.Value.startX >= lastChunkX)
            {
                toDelete.Add(pair.Key);
            }
        }

        foreach (float chunkX in toDelete)
        {
            Destroy(chunks[chunkX].gameObject);
            chunks.Remove(chunkX);
        }
    }

    private void CreateChunk(float chunkStartX)
    {
        int steps = Mathf.Max(1, Mathf.RoundToInt(chunkLength / segmentLength));
        float actualSegmentLength = chunkLength / steps;

        Vector2[] topPoints = new Vector2[steps + 1];

        for (int i = 0; i <= steps; i++)
        {
            float worldX = chunkStartX + i * actualSegmentLength;
            float worldY = GetHeight(worldX);

            // Points ko generator ke local space mein rakha hai,
            // taake chunk is object ke child ke tor par sahi jagah par bane.
            topPoints[i] = new Vector2(
                worldX - transform.position.x,
                worldY - transform.position.y
            );
        }

        GameObject chunkObject = new GameObject("Terrain Chunk " + chunkStartX.ToString("0"));
        chunkObject.transform.SetParent(transform, false);

        // Neeche wali poori zameen.
        GameObject ground = BuildStrip(
            "Ground",
            topPoints,
            groundDepth,
            GetGroundMaterial(),
            groundSortingOrder,
            chunkStartX
        );
        ground.transform.SetParent(chunkObject.transform, false);

        // Upar wali patli grass strip, Hill Climb wali look ke liye.
        if (topThickness > 0f)
        {
            GameObject top = BuildStrip(
                "Top Strip",
                topPoints,
                topThickness,
                GetTopMaterial(),
                topSortingOrder,
                chunkStartX
            );
            top.transform.SetParent(chunkObject.transform, false);
        }

        // Car isi line par chalegi. Collider bilkul wahi points use karta hai
        // jin se mesh bana hai, is liye car hawa mein ya zameen ke andar nahi jayegi.
        EdgeCollider2D edgeCollider = chunkObject.AddComponent<EdgeCollider2D>();
        // Collider ko dono taraf ek segment aage badha do, taake do chunks
        // ke jor par chhota sa gap na rahe jis se tyre neeche phisal jaye.
        Vector2[] colliderPoints = new Vector2[topPoints.Length + 2];
        float beforeX = chunkStartX - actualSegmentLength;
        float afterX = chunkStartX + chunkLength + actualSegmentLength;
        colliderPoints[0] = new Vector2(
            beforeX - transform.position.x,
            GetHeight(beforeX) - transform.position.y);
        for (int i = 0; i < topPoints.Length; i++)
            colliderPoints[i + 1] = topPoints[i];
        colliderPoints[colliderPoints.Length - 1] = new Vector2(
            afterX - transform.position.x,
            GetHeight(afterX) - transform.position.y);
        edgeCollider.points = colliderPoints;

        if (groundPhysicsMaterial != null)
        {
            edgeCollider.sharedMaterial = groundPhysicsMaterial;
        }

        chunks[chunkStartX] = new Chunk
        {
            gameObject = chunkObject,
            startX = chunkStartX,
            endX = chunkStartX + chunkLength
        };
    }

    private GameObject BuildStrip(
        string objectName,
        Vector2[] topPoints,
        float depth,
        Material material,
        int sortingOrder,
        float startArcLength)
    {
        int pointCount = topPoints.Length;
        Vector3[] vertices = new Vector3[pointCount * 2];
        Vector2[] uvs = new Vector2[pointCount * 2];
        int[] triangles = new int[(pointCount - 1) * 6];

        float arcLength = startArcLength;

        for (int i = 0; i < pointCount; i++)
        {
            Vector2 top = topPoints[i];
            Vector2 bottom = new Vector2(top.x, top.y - depth);

            if (i > 0)
            {
                arcLength += Vector2.Distance(topPoints[i], topPoints[i - 1]);
            }

            vertices[i * 2] = new Vector3(top.x, top.y, 0f);
            vertices[i * 2 + 1] = new Vector3(bottom.x, bottom.y, 0f);

            // U track ki satah ke saath chalta hai, is liye hill steep ho ya flat,
            // texture ka size asal rehta hai aur woh khinchti nahi.
            float u = arcLength / textureWorldSize;
            uvs[i * 2] = new Vector2(u, 1f);
            uvs[i * 2 + 1] = new Vector2(u, 1f - depth / textureWorldSize);
        }

        int triangleIndex = 0;
        for (int i = 0; i < pointCount - 1; i++)
        {
            int topLeft = i * 2;
            int bottomLeft = i * 2 + 1;
            int topRight = i * 2 + 2;
            int bottomRight = i * 2 + 3;

            triangles[triangleIndex++] = topLeft;
            triangles[triangleIndex++] = topRight;
            triangles[triangleIndex++] = bottomLeft;

            triangles[triangleIndex++] = bottomLeft;
            triangles[triangleIndex++] = topRight;
            triangles[triangleIndex++] = bottomRight;
        }

        Mesh mesh = new Mesh();
        mesh.name = objectName + " Mesh";
        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();

        GameObject stripObject = new GameObject(objectName);
        MeshFilter meshFilter = stripObject.AddComponent<MeshFilter>();
        meshFilter.sharedMesh = mesh;

        MeshRenderer meshRenderer = stripObject.AddComponent<MeshRenderer>();
        meshRenderer.sharedMaterial = material;
        meshRenderer.sortingLayerName = sortingLayerName;
        meshRenderer.sortingOrder = sortingOrder;

        return stripObject;
    }

    private void GetModePreset(
        TerrainMode presetMode,
        out float amplitude,
        out float frequency,
        out float detailAmplitude)
    {
        switch (presetMode)
        {
            case TerrainMode.Medium:
                // Oonchi aur zyada frequent hills.
                amplitude = 2.8f;
                frequency = 0.055f;
                detailAmplitude = 0.3f;
                break;

            case TerrainMode.Hard:
                // Medium se thoda zyada ooncha aur zyada ubad-khabad,
                // lekin itna zyada nahi ke car chal hi na sake.
                amplitude = 3.6f;
                frequency = 0.07f;
                detailAmplitude = 0.55f;
                break;

            default: // Easy
                // Nechi aur lambi, smooth hills.
                amplitude = 1.4f;
                frequency = 0.035f;
                detailAmplitude = 0.15f;
                break;
        }
    }

    private float GetHeight(float x)
    {
        float amplitude;
        float frequency;
        float detailAmplitude;

        if (mode == TerrainMode.Mix)
        {
            // Mix mein teeno modes aayenge: pehle Easy se Medium, phir Medium se Hard.
            float difficulty = Mathf.PerlinNoise(x * 0.008f + seedOffset, seedOffset * 0.37f);

            float easyAmplitude, easyFrequency, easyDetail;
            float mediumAmplitude, mediumFrequency, mediumDetail;
            float hardAmplitude, hardFrequency, hardDetail;

            GetModePreset(TerrainMode.Easy, out easyAmplitude, out easyFrequency, out easyDetail);
            GetModePreset(TerrainMode.Medium, out mediumAmplitude, out mediumFrequency, out mediumDetail);
            GetModePreset(TerrainMode.Hard, out hardAmplitude, out hardFrequency, out hardDetail);

            if (difficulty < 0.5f)
            {
                float t = difficulty * 2f;
                amplitude = Mathf.Lerp(easyAmplitude, mediumAmplitude, t);
                frequency = Mathf.Lerp(easyFrequency, mediumFrequency, t);
                detailAmplitude = Mathf.Lerp(easyDetail, mediumDetail, t);
            }
            else
            {
                float t = (difficulty - 0.5f) * 2f;
                amplitude = Mathf.Lerp(mediumAmplitude, hardAmplitude, t);
                frequency = Mathf.Lerp(mediumFrequency, hardFrequency, t);
                detailAmplitude = Mathf.Lerp(mediumDetail, hardDetail, t);
            }

            // Hill Climb ki tarah distance barhne par hills ahista ahista
            // zyada challenging hoti jayengi, lekin ek limit tak.
            amplitude *= Mathf.Lerp(1f, 1.35f, Mathf.Clamp01(x / 800f));
        }
        else
        {
            GetModePreset(mode, out amplitude, out frequency, out detailAmplitude);
        }

        // Perlin Noise smooth randomness deti hai: paas wale points ki height
        // bhi paas hoti hai, is liye achanak spike nahi banta.
        float mainHill = (Mathf.PerlinNoise(x * frequency + seedOffset, seedOffset) - 0.5f) * 2f * amplitude;

        // Dusri chhoti layer track ko thoda natural aur khaabardar banati hai.
        float detail = (Mathf.PerlinNoise(
            x * frequency * 3.1f + seedOffset + 100f,
            seedOffset + 50f) - 0.5f) * 2f * detailAmplitude;

        float height = mainHill + detail;

        // Shuru wala hissa flat rakho, phir hills ahista ahista shuru karo.
        float distanceFromStart = x - startX;
        float blend = Mathf.Clamp01((distanceFromStart - flatStartLength) / hillBlendLength);
        blend = blend * blend * (3f - 2f * blend); // SmoothStep

        return height * blend;
    }

    // Coins, fuel canister ya distance board ko track ki surface par
    // rakhne ke liye kisi bhi X position ki height yahan se mil jayegi.
    // Misal: float y = terrainGenerator.GetHeightAt(coinX);
    public float GetHeightAt(float worldX)
    {
        return GetHeight(worldX);
    }

    private void ConfigureMaterial(Material material)
    {
        if (!autoFixTextureSettings || material == null) return;

        string[] textureProperties = { "_BaseMap", "_MainTex" };

        foreach (string property in textureProperties)
        {
            if (!material.HasProperty(property)) continue;

            Texture texture = material.GetTexture(property);
            if (texture != null)
            {
                // Yehi setting texture ko kinare se khinchne se rokti hai.
                texture.wrapMode = TextureWrapMode.Repeat;
            }

            material.SetTextureScale(property, Vector2.one);
            material.SetTextureOffset(property, Vector2.zero);
        }

        if (material.mainTexture != null)
        {
            material.mainTexture.wrapMode = TextureWrapMode.Repeat;
            material.mainTextureScale = Vector2.one;
            material.mainTextureOffset = Vector2.zero;
        }

        if (material.HasProperty("_BaseColor"))
        {
            material.SetColor("_BaseColor", Color.white);
        }

        if (material.HasProperty("_Color"))
        {
            material.SetColor("_Color", Color.white);
        }
    }

    private void CreateBackground()
    {
        if (backgroundSprite == null) return;

        if (backgroundMode == BackgroundMode.RepeatAhead)
        {
            // Repeat wale tiles UpdateBackground mein camera ke hisaab se bante hain.
            return;
        }

        if (backgroundRenderer != null) return;

        GameObject backgroundObject = new GameObject("Background (Auto)");
        backgroundRenderer = backgroundObject.AddComponent<SpriteRenderer>();
        backgroundRenderer.sprite = backgroundSprite;
        backgroundRenderer.sortingLayerName = sortingLayerName;
        backgroundRenderer.sortingOrder = backgroundSortingOrder;
    }

    private void UpdateBackground()
    {
        if (backgroundSprite == null) return;

        Camera cam = backgroundCamera != null ? backgroundCamera : Camera.main;
        if (cam == null) return;

        if (backgroundMode == BackgroundMode.RepeatAhead)
        {
            UpdateRepeatingBackground(cam);
            return;
        }

        if (backgroundRenderer == null)
        {
            CreateBackground();
        }

        if (backgroundRenderer == null) return;

        backgroundRenderer.sprite = backgroundSprite;
        backgroundRenderer.sortingLayerName = sortingLayerName;
        backgroundRenderer.sortingOrder = backgroundSortingOrder;

        float viewHeight;
        float viewWidth;
        float backgroundZ;

        if (cam.orthographic)
        {
            viewHeight = cam.orthographicSize * 2f;
            viewWidth = viewHeight * cam.aspect;
            backgroundZ = 10f;
        }
        else
        {
            float distance = 20f;
            viewHeight = 2f * distance * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
            viewWidth = viewHeight * cam.aspect;
            backgroundZ = cam.transform.position.z + distance;
        }

        Vector2 spriteSize = backgroundSprite.bounds.size;
        if (spriteSize.x <= 0f || spriteSize.y <= 0f) return;

        float scale = Mathf.Max(viewWidth / spriteSize.x, viewHeight / spriteSize.y) * backgroundPadding;
        Vector3 centerOffset = backgroundSprite.bounds.center * scale;

        backgroundRenderer.transform.position = new Vector3(
            cam.transform.position.x - centerOffset.x,
            cam.transform.position.y - centerOffset.y,
            backgroundZ
        );
        backgroundRenderer.transform.localScale = Vector3.one * scale;
    }

    private void UpdateRepeatingBackground(Camera cam)
    {
        float viewHeight;
        float viewWidth;
        float backgroundZ;

        if (cam.orthographic)
        {
            viewHeight = cam.orthographicSize * 2f;
            viewWidth = viewHeight * cam.aspect;
            backgroundZ = 10f;
        }
        else
        {
            float distance = 20f;
            viewHeight = 2f * distance * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
            viewWidth = viewHeight * cam.aspect;
            backgroundZ = cam.transform.position.z + distance;
        }

        Vector2 spriteSize = backgroundSprite.bounds.size;
        if (spriteSize.x <= 0f || spriteSize.y <= 0f) return;

        // Height screen jitni rakho, width usi hisaab se khud ban jayegi.
        float scale = (viewHeight / spriteSize.y) * backgroundPadding;
        float tileWidth = spriteSize.x * scale;
        int neededTiles = Mathf.CeilToInt(viewWidth / tileWidth) + 3;

        while (backgroundTiles.Count < neededTiles)
        {
            GameObject tileObject = new GameObject("Background Tile (Auto)");
            SpriteRenderer tileRenderer = tileObject.AddComponent<SpriteRenderer>();
            backgroundTiles.Add(tileRenderer);
        }

        while (backgroundTiles.Count > neededTiles)
        {
            int lastIndex = backgroundTiles.Count - 1;
            Destroy(backgroundTiles[lastIndex].gameObject);
            backgroundTiles.RemoveAt(lastIndex);
        }

        float parallax = Mathf.Clamp01(backgroundParallaxFactor);
        float scrollX = cam.transform.position.x * parallax;
        float firstTileIndex = Mathf.Floor((scrollX - viewWidth * 0.5f) / tileWidth) - 1f;
        float worldOffsetX = cam.transform.position.x * (1f - parallax);

        for (int i = 0; i < backgroundTiles.Count; i++)
        {
            SpriteRenderer tileRenderer = backgroundTiles[i];
            tileRenderer.sprite = backgroundSprite;
            tileRenderer.sortingLayerName = sortingLayerName;
            tileRenderer.sortingOrder = backgroundSortingOrder;

            float tileLeft = (firstTileIndex + i) * tileWidth + worldOffsetX;

            tileRenderer.transform.position = new Vector3(
                tileLeft - backgroundSprite.bounds.min.x * scale,
                cam.transform.position.y - backgroundSprite.bounds.center.y * scale,
                backgroundZ
            );
            tileRenderer.transform.localScale = Vector3.one * scale;
        }
    }

    private Material GetGroundMaterial()
    {
        if (groundMaterial != null) return groundMaterial;

        if (runtimeGroundMaterial == null)
        {
            runtimeGroundMaterial = CreateDefaultMaterial(new Color(0.45f, 0.29f, 0.16f));
        }

        return runtimeGroundMaterial;
    }

    private Material GetTopMaterial()
    {
        if (topMaterial != null) return topMaterial;

        if (runtimeTopMaterial == null)
        {
            runtimeTopMaterial = CreateDefaultMaterial(new Color(0.25f, 0.65f, 0.25f));
        }

        return runtimeTopMaterial;
    }

    private Material CreateDefaultMaterial(Color color)
    {
        Shader shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
        if (shader == null) shader = Shader.Find("Sprites/Default");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Unlit");

        Material material = new Material(shader);

        if (material.HasProperty("_BaseColor"))
        {
            material.SetColor("_BaseColor", color);
        }

        if (material.HasProperty("_Color"))
        {
            material.SetColor("_Color", color);
        }

        material.color = color;
        return material;
    }

    // Inspector mein mode badalne ke baad Play mode mein isay call karke
    // poora track dobara banaya ja sakta hai.
    public void Regenerate()
    {
        foreach (KeyValuePair<float, Chunk> pair in chunks)
        {
            Destroy(pair.Value.gameObject);
        }
        chunks.Clear();

        ConfigureMaterial(groundMaterial);
        ConfigureMaterial(topMaterial);

        seedOffset = randomSeedEachRun ? Random.Range(0f, 10000f) : seed;
        UpdateChunks();
        UpdateBackground();
    }

    private void OnValidate()
    {
        chunkLength = Mathf.Max(1f, chunkLength);
        segmentLength = Mathf.Clamp(segmentLength, 0.1f, chunkLength);
        generateAheadDistance = Mathf.Max(chunkLength, generateAheadDistance);
        deleteBehindDistance = Mathf.Max(0f, deleteBehindDistance);
        groundDepth = Mathf.Max(0.1f, groundDepth);
        topThickness = Mathf.Max(0f, topThickness);
        textureWorldSize = Mathf.Max(0.1f, textureWorldSize);
        hillBlendLength = Mathf.Max(0.1f, hillBlendLength);
        backgroundPadding = Mathf.Max(1f, backgroundPadding);
        backgroundParallaxFactor = Mathf.Clamp01(backgroundParallaxFactor);
    }
}
