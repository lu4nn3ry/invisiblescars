using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Procedural terrain generator - Genshin Impact style
/// Smooth rolling hills with soft colors and vegetation
/// </summary>
public class ProceduralTerrainGenerator : MonoBehaviour
{
    [Header("World Settings")]
    public int worldSeed = 0;
    public int chunkSize = 32;
    public float terrainScale = 1f;
    
    [Header("Terrain Shape - Large Scale Biomes")]
    [Range(0.001f, 0.05f)]
    public float noiseScale = 0.01f;  // 0.01 = mudanças a cada ~100m
    public float maxHeight = 30f;
    public int octaves = 5;
    [Range(0, 1)]
    public float persistence = 0.4f;
    public float lacunarity = 2.2f;
    
    [Header("Biome Levels")]
    public float waterLevel = 5f;
    public float beachLevel = 7f;
    public float grassLevel = 20f;
    public float rockLevel = 28f;
    
    [Header("Colors - Genshin Palette")]
    public Color deepWaterColor = new Color(0.15f, 0.35f, 0.65f, 0.9f);
    public Color shallowWaterColor = new Color(0.3f, 0.6f, 0.85f, 0.8f);
    public Color sandColor = new Color(0.95f, 0.9f, 0.75f);
    public Color grassColor1 = new Color(0.4f, 0.75f, 0.35f);
    public Color grassColor2 = new Color(0.35f, 0.65f, 0.3f);
    public Color grassColor3 = new Color(0.5f, 0.8f, 0.4f);
    public Color rockColor = new Color(0.55f, 0.52f, 0.5f);
    public Color snowColor = new Color(0.95f, 0.97f, 1f);
    
    [Header("Decoration Density - Per 100m²")]
    [Range(0, 0.1f)]
    public float treeDensity = 0.02f;    // Árvores a cada ~50m
    [Range(0, 0.1f)]
    public float rockDensity = 0.015f;   // Rochas a cada ~70m
    [Range(0, 0.15f)]
    public float flowerDensity = 0.06f;  // Flores a cada ~15m
    [Range(0, 0.1f)]
    public float grassDensity = 0.08f;   // Grama a cada ~12m
    
    [Header("View Distance")]
    public int viewDistanceInChunks = 4;
    public Transform player;
    
    // Runtime
    private Dictionary<Vector2Int, TerrainChunk> chunks = new Dictionary<Vector2Int, TerrainChunk>();
    private Vector2Int currentPlayerChunk;
    private Material waterMaterial;
    private Queue<Vector3Int> chunkGenerationQueue = new Queue<Vector3Int>();
    private bool isGenerating = false;
    private Queue<GameObject> chunkPool = new Queue<GameObject>();
    
    void Start()
    {
        if (worldSeed == 0)
            worldSeed = Random.Range(1, 999999);
        Random.InitState(worldSeed);
        
        CreateWaterMaterial();
        
        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
        
        UpdateChunks();
    }
    
    void Update()
    {
        if (player != null)
        {
            Vector2Int pChunk = GetChunkCoord(player.position);
            if (pChunk != currentPlayerChunk)
            {
                currentPlayerChunk = pChunk;
                UpdateChunks();
            }
        }
    }
    
    void CreateWaterMaterial()
    {
        waterMaterial = new Material(Shader.Find("Standard"));
        waterMaterial.SetFloat("_Mode", 3);
        waterMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        waterMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        waterMaterial.SetInt("_ZWrite", 0);
        waterMaterial.EnableKeyword("_ALPHABLEND_ON");
        waterMaterial.renderQueue = 3000;
        waterMaterial.color = shallowWaterColor;
        waterMaterial.SetFloat("_Glossiness", 0.9f);
        waterMaterial.SetFloat("_Metallic", 0.1f);
    }
    
    Vector2Int GetChunkCoord(Vector3 pos)
    {
        return new Vector2Int(
            Mathf.FloorToInt(pos.x / (chunkSize * terrainScale)),
            Mathf.FloorToInt(pos.z / (chunkSize * terrainScale))
        );
    }
    
    void UpdateChunks()
    {
        List<Vector2Int> toLoad = new List<Vector2Int>();
        List<Vector2Int> toUnload = new List<Vector2Int>();
        
        for (int x = -viewDistanceInChunks; x <= viewDistanceInChunks; x++)
        {
            for (int z = -viewDistanceInChunks; z <= viewDistanceInChunks; z++)
            {
                Vector2Int coord = new Vector2Int(currentPlayerChunk.x + x, currentPlayerChunk.y + z);
                if (!chunks.ContainsKey(coord))
                    toLoad.Add(coord);
            }
        }
        
        foreach (var kvp in chunks)
        {
            int dx = Mathf.Abs(kvp.Key.x - currentPlayerChunk.x);
            int dz = Mathf.Abs(kvp.Key.y - currentPlayerChunk.y);
            if (dx > viewDistanceInChunks + 1 || dz > viewDistanceInChunks + 1)
                toUnload.Add(kvp.Key);
        }
        
        foreach (var c in toUnload)
        {
            if (chunks.TryGetValue(c, out TerrainChunk chunk))
            {
                chunk.gameObject.SetActive(false);
                chunkPool.Enqueue(chunk.gameObject);
                chunks.Remove(c);
            }
        }
        
        foreach (var c in toLoad)
        {
            int dx = Mathf.Abs(c.x - currentPlayerChunk.x);
            int dz = Mathf.Abs(c.y - currentPlayerChunk.y);
            int distance = Mathf.Max(dx, dz);
            int lodLevel = distance > 1 ? 1 : 0; // Simple LOD: full for adjacent, half for farther
            chunkGenerationQueue.Enqueue(new Vector3Int(c.x, c.y, lodLevel));
        }
        
        if (!isGenerating && chunkGenerationQueue.Count > 0)
        {
            StartCoroutine(GenerateChunksCoroutine());
        }
    }
    
    void GenerateChunk(Vector2Int coord, int lodLevel = 0)
    {
        GameObject obj;
        if (chunkPool.Count > 0)
        {
            obj = chunkPool.Dequeue();
            obj.SetActive(true);
            obj.name = $"Chunk_{coord.x}_{coord.y}";
        }
        else
        {
            obj = new GameObject($"Chunk_{coord.x}_{coord.y}");
        }
        obj.transform.SetParent(transform);
        obj.transform.position = new Vector3(coord.x * chunkSize * terrainScale, 0, coord.y * chunkSize * terrainScale);
        
        TerrainChunk chunk = obj.GetComponent<TerrainChunk>();
        if (chunk == null)
        {
            chunk = obj.AddComponent<TerrainChunk>();
        }
        chunk.Initialize(this, coord, chunkSize, terrainScale, lodLevel);
        
        chunks[coord] = chunk;
        
        // Spawn procedural content in this chunk
        ProceduralWorldSpawner spawner = GetComponent<ProceduralWorldSpawner>();
        if (spawner != null)
        {
            spawner.SpawnInChunk(coord, obj);
        }
    }
    
    public float GetHeight(float worldX, float worldZ)
    {
        float height = 0;
        float amplitude = 1;
        float frequency = noiseScale;
        float maxValue = 0;
        
        for (int i = 0; i < octaves; i++)
        {
            float sampleX = (worldX + worldSeed) * frequency;
            float sampleZ = (worldZ + worldSeed * 0.7f) * frequency;
            
            float perlin = Mathf.PerlinNoise(sampleX, sampleZ) * 2 - 1;
            height += perlin * amplitude;
            maxValue += amplitude;
            
            amplitude *= persistence;
            frequency *= lacunarity;
        }
        
        height = (height / maxValue + 1) / 2;
        
        // Smooth curve for Genshin-style rolling hills
        height = Mathf.Pow(height, 1.2f);
        height *= maxHeight;
        
        return height;
    }
    
    /// <summary>
    /// Alias for compatibility with spawner system
    /// </summary>
    public float GetHeightAtPosition(float worldX, float worldZ)
    {
        return GetHeight(worldX, worldZ);
    }
    
    public Color GetTerrainColor(float height, float x, float z)
    {
        // Add noise variation
        float variation = Mathf.PerlinNoise(x * 0.1f, z * 0.1f);
        
        if (height < waterLevel)
            return Color.Lerp(deepWaterColor, shallowWaterColor, height / waterLevel);
        
        if (height < beachLevel)
            return sandColor;
        
        if (height < grassLevel)
        {
            // Blend between grass colors based on noise
            float t = (height - beachLevel) / (grassLevel - beachLevel);
            Color baseGrass = variation < 0.33f ? grassColor1 : (variation < 0.66f ? grassColor2 : grassColor3);
            
            // Add subtle variation
            baseGrass.r += (variation - 0.5f) * 0.1f;
            baseGrass.g += (variation - 0.5f) * 0.05f;
            
            return baseGrass;
        }
        
        if (height < rockLevel)
            return Color.Lerp(grassColor2, rockColor, (height - grassLevel) / (rockLevel - grassLevel));
        
        return Color.Lerp(rockColor, snowColor, (height - rockLevel) / 10f);
    }
    
    public Material GetWaterMaterial() => waterMaterial;
    public float GetWaterLevel() => waterLevel;
    public float GetBeachLevel() => beachLevel;
    public float GetGrassLevel() => grassLevel;
    public float GetTreeDensity() => treeDensity;
    public float GetRockDensity() => rockDensity;
    public float GetFlowerDensity() => flowerDensity;
    public float GetGrassDensity() => grassDensity;
    
    private System.Collections.IEnumerator GenerateChunksCoroutine()
    {
        isGenerating = true;
        while (chunkGenerationQueue.Count > 0)
        {
            Vector3Int data = chunkGenerationQueue.Dequeue();
            Vector2Int coord = new Vector2Int(data.x, data.y);
            int lodLevel = data.z;
            GenerateChunk(coord, lodLevel);
            yield return null; // Wait one frame per chunk
        }
        isGenerating = false;
    }
}
