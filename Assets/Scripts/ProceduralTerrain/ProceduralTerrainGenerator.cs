using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Procedural terrain generator inspired by Minecraft voxel style 
/// with Genshin Impact lowpoly aesthetics
/// Creates infinite-like terrain with biomes, trees, and rocks
/// </summary>
public class ProceduralTerrainGenerator : MonoBehaviour
{
    [Header("World Settings")]
    [Tooltip("Seed for world generation (0 = random)")]
    public int worldSeed = 0;
    [Tooltip("Size of each chunk in blocks")]
    public int chunkSize = 16;
    [Tooltip("Maximum height of terrain")]
    public float maxHeight = 20f;
    [Tooltip("Size of each block/voxel")]
    public float blockSize = 1f;
    
    [Header("Terrain Generation")]
    [Tooltip("Scale of the noise (higher = more varied terrain)")]
    public float noiseScale = 0.05f;
    [Tooltip("Number of noise octaves for detail")]
    public int octaves = 4;
    [Tooltip("How much each octave contributes")]
    public float persistence = 0.5f;
    [Tooltip("How frequency changes with each octave")]
    public float lacunarity = 2f;
    
    [Header("Biome Settings")]
    public float waterLevel = 3f;
    public float sandLevel = 5f;
    public float grassLevel = 15f;
    public float stoneLevel = 25f;
    
    [Header("Biome Colors (Genshin Style)")]
    public Color waterColor = new Color(0.2f, 0.6f, 0.9f, 0.8f);
    public Color sandColor = new Color(0.96f, 0.87f, 0.70f);
    public Color grassColor = new Color(0.3f, 0.8f, 0.4f);
    public Color grassColor2 = new Color(0.2f, 0.7f, 0.3f); // Variation
    public Color dirtColor = new Color(0.6f, 0.4f, 0.2f);
    public Color stoneColor = new Color(0.5f, 0.5f, 0.55f);
    public Color snowColor = new Color(0.95f, 0.97f, 1f);
    
    [Header("Decoration")]
    public float treeChance = 0.02f;
    public float rockChance = 0.01f;
    public float flowerChance = 0.05f;
    
    [Header("View Distance")]
    public int viewDistanceInChunks = 4;
    public Transform player;
    
    // Runtime data
    private Dictionary<Vector2Int, TerrainChunk> loadedChunks = new Dictionary<Vector2Int, TerrainChunk>();
    private Vector2Int currentPlayerChunk;
    private Material terrainMaterial;
    private Material waterMaterial;
    
    // Decoration prefabs (generated at runtime)
    private GameObject treePrefab;
    private GameObject rockPrefab;
    private GameObject flowerPrefab;
    
    void Start()
    {
        // Generate random seed if not set
        if (worldSeed == 0)
        {
            worldSeed = Random.Range(1, 999999);
        }
        Random.InitState(worldSeed);
        
        // Create materials
        CreateMaterials();
        
        // Create decoration prefabs
        CreateDecorationPrefabs();
        
        // Find player if not assigned
        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) player = playerObj.transform;
        }
        
        // Generate initial chunks around origin
        UpdateChunks();
    }
    
    void Update()
    {
        if (player != null)
        {
            Vector2Int playerChunk = GetChunkCoord(player.position);
            if (playerChunk != currentPlayerChunk)
            {
                currentPlayerChunk = playerChunk;
                UpdateChunks();
            }
        }
    }
    
    void CreateMaterials()
    {
        // Create lowpoly terrain material
        terrainMaterial = new Material(Shader.Find("Standard"));
        terrainMaterial.SetFloat("_Glossiness", 0f);
        terrainMaterial.SetFloat("_Metallic", 0f);
        terrainMaterial.enableInstancing = true;
        
        // Create water material (transparent)
        waterMaterial = new Material(Shader.Find("Standard"));
        waterMaterial.SetFloat("_Mode", 3); // Transparent
        waterMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        waterMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        waterMaterial.SetInt("_ZWrite", 0);
        waterMaterial.DisableKeyword("_ALPHATEST_ON");
        waterMaterial.EnableKeyword("_ALPHABLEND_ON");
        waterMaterial.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        waterMaterial.renderQueue = 3000;
        waterMaterial.color = waterColor;
        waterMaterial.SetFloat("_Glossiness", 0.8f);
    }
    
    void CreateDecorationPrefabs()
    {
        // Create tree prefab (lowpoly style)
        treePrefab = CreateTreePrefab();
        
        // Create rock prefab
        rockPrefab = CreateRockPrefab();
        
        // Create flower prefab
        flowerPrefab = CreateFlowerPrefab();
    }
    
    GameObject CreateTreePrefab()
    {
        GameObject tree = new GameObject("TreePrefab");
        tree.SetActive(false);
        
        // Trunk
        GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.name = "Trunk";
        trunk.transform.SetParent(tree.transform);
        trunk.transform.localPosition = new Vector3(0, 1.5f, 0);
        trunk.transform.localScale = new Vector3(0.4f, 1.5f, 0.4f);
        
        Material trunkMat = new Material(Shader.Find("Standard"));
        trunkMat.color = new Color(0.45f, 0.3f, 0.15f);
        trunkMat.SetFloat("_Glossiness", 0f);
        trunk.GetComponent<Renderer>().material = trunkMat;
        Destroy(trunk.GetComponent<Collider>());
        
        // Leaves (multiple spheres for lowpoly look)
        Material leafMat = new Material(Shader.Find("Standard"));
        leafMat.color = new Color(0.2f, 0.7f, 0.3f);
        leafMat.SetFloat("_Glossiness", 0f);
        
        Vector3[] leafPositions = {
            new Vector3(0, 4f, 0),
            new Vector3(0.5f, 3.5f, 0.5f),
            new Vector3(-0.5f, 3.5f, -0.5f),
            new Vector3(0.5f, 3.5f, -0.5f),
            new Vector3(-0.5f, 3.5f, 0.5f)
        };
        
        float[] leafScales = { 2f, 1.5f, 1.5f, 1.5f, 1.5f };
        
        for (int i = 0; i < leafPositions.Length; i++)
        {
            // Use cubes for more lowpoly style
            GameObject leaf = GameObject.CreatePrimitive(PrimitiveType.Cube);
            leaf.name = "Leaf_" + i;
            leaf.transform.SetParent(tree.transform);
            leaf.transform.localPosition = leafPositions[i];
            leaf.transform.localScale = Vector3.one * leafScales[i];
            leaf.transform.rotation = Quaternion.Euler(Random.Range(0, 45), Random.Range(0, 360), Random.Range(0, 45));
            leaf.GetComponent<Renderer>().material = leafMat;
            Destroy(leaf.GetComponent<Collider>());
        }
        
        // Add collider for tree trunk
        BoxCollider col = tree.AddComponent<BoxCollider>();
        col.center = new Vector3(0, 2, 0);
        col.size = new Vector3(0.6f, 4f, 0.6f);
        
        return tree;
    }
    
    GameObject CreateRockPrefab()
    {
        GameObject rock = new GameObject("RockPrefab");
        rock.SetActive(false);
        
        // Create irregular rock shape using multiple cubes
        Material rockMat = new Material(Shader.Find("Standard"));
        rockMat.color = new Color(0.45f, 0.45f, 0.5f);
        rockMat.SetFloat("_Glossiness", 0.1f);
        
        for (int i = 0; i < 3; i++)
        {
            GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
            part.name = "RockPart_" + i;
            part.transform.SetParent(rock.transform);
            part.transform.localPosition = new Vector3(
                Random.Range(-0.3f, 0.3f),
                Random.Range(0, 0.3f),
                Random.Range(-0.3f, 0.3f)
            );
            float scale = Random.Range(0.5f, 1f);
            part.transform.localScale = new Vector3(scale, scale * 0.7f, scale);
            part.transform.rotation = Quaternion.Euler(Random.Range(0, 30), Random.Range(0, 360), Random.Range(0, 30));
            part.GetComponent<Renderer>().material = rockMat;
            
            if (i > 0) Destroy(part.GetComponent<Collider>());
        }
        
        return rock;
    }
    
    GameObject CreateFlowerPrefab()
    {
        GameObject flower = new GameObject("FlowerPrefab");
        flower.SetActive(false);
        
        // Stem
        GameObject stem = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        stem.name = "Stem";
        stem.transform.SetParent(flower.transform);
        stem.transform.localPosition = new Vector3(0, 0.2f, 0);
        stem.transform.localScale = new Vector3(0.05f, 0.2f, 0.05f);
        
        Material stemMat = new Material(Shader.Find("Standard"));
        stemMat.color = new Color(0.2f, 0.6f, 0.2f);
        stemMat.SetFloat("_Glossiness", 0f);
        stem.GetComponent<Renderer>().material = stemMat;
        Destroy(stem.GetComponent<Collider>());
        
        // Petals (small cubes in a circle)
        Color[] flowerColors = {
            new Color(1f, 0.4f, 0.4f),    // Red
            new Color(1f, 0.9f, 0.3f),    // Yellow
            new Color(0.7f, 0.3f, 0.9f),  // Purple
            new Color(1f, 0.5f, 0.8f),    // Pink
            new Color(0.4f, 0.7f, 1f)     // Blue
        };
        
        Material petalMat = new Material(Shader.Find("Standard"));
        petalMat.color = flowerColors[Random.Range(0, flowerColors.Length)];
        petalMat.SetFloat("_Glossiness", 0f);
        
        for (int i = 0; i < 5; i++)
        {
            GameObject petal = GameObject.CreatePrimitive(PrimitiveType.Cube);
            petal.name = "Petal_" + i;
            petal.transform.SetParent(flower.transform);
            
            float angle = i * 72f * Mathf.Deg2Rad;
            petal.transform.localPosition = new Vector3(
                Mathf.Cos(angle) * 0.1f,
                0.45f,
                Mathf.Sin(angle) * 0.1f
            );
            petal.transform.localScale = new Vector3(0.12f, 0.08f, 0.12f);
            petal.GetComponent<Renderer>().material = petalMat;
            Destroy(petal.GetComponent<Collider>());
        }
        
        // Center
        GameObject center = GameObject.CreatePrimitive(PrimitiveType.Cube);
        center.name = "Center";
        center.transform.SetParent(flower.transform);
        center.transform.localPosition = new Vector3(0, 0.45f, 0);
        center.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
        
        Material centerMat = new Material(Shader.Find("Standard"));
        centerMat.color = new Color(1f, 0.9f, 0.2f);
        center.GetComponent<Renderer>().material = centerMat;
        Destroy(center.GetComponent<Collider>());
        
        return flower;
    }
    
    Vector2Int GetChunkCoord(Vector3 position)
    {
        int x = Mathf.FloorToInt(position.x / (chunkSize * blockSize));
        int z = Mathf.FloorToInt(position.z / (chunkSize * blockSize));
        return new Vector2Int(x, z);
    }
    
    void UpdateChunks()
    {
        List<Vector2Int> chunksToLoad = new List<Vector2Int>();
        List<Vector2Int> chunksToUnload = new List<Vector2Int>();
        
        // Determine which chunks should be loaded
        for (int x = -viewDistanceInChunks; x <= viewDistanceInChunks; x++)
        {
            for (int z = -viewDistanceInChunks; z <= viewDistanceInChunks; z++)
            {
                Vector2Int chunkCoord = new Vector2Int(
                    currentPlayerChunk.x + x,
                    currentPlayerChunk.y + z
                );
                
                if (!loadedChunks.ContainsKey(chunkCoord))
                {
                    chunksToLoad.Add(chunkCoord);
                }
            }
        }
        
        // Find chunks to unload
        foreach (var kvp in loadedChunks)
        {
            Vector2Int coord = kvp.Key;
            int distX = Mathf.Abs(coord.x - currentPlayerChunk.x);
            int distZ = Mathf.Abs(coord.y - currentPlayerChunk.y);
            
            if (distX > viewDistanceInChunks + 1 || distZ > viewDistanceInChunks + 1)
            {
                chunksToUnload.Add(coord);
            }
        }
        
        // Unload far chunks
        foreach (Vector2Int coord in chunksToUnload)
        {
            if (loadedChunks.TryGetValue(coord, out TerrainChunk chunk))
            {
                Destroy(chunk.gameObject);
                loadedChunks.Remove(coord);
            }
        }
        
        // Load new chunks
        foreach (Vector2Int coord in chunksToLoad)
        {
            GenerateChunk(coord);
        }
    }
    
    void GenerateChunk(Vector2Int chunkCoord)
    {
        GameObject chunkObj = new GameObject($"Chunk_{chunkCoord.x}_{chunkCoord.y}");
        chunkObj.transform.SetParent(transform);
        
        Vector3 chunkPosition = new Vector3(
            chunkCoord.x * chunkSize * blockSize,
            0,
            chunkCoord.y * chunkSize * blockSize
        );
        chunkObj.transform.position = chunkPosition;
        
        TerrainChunk chunk = chunkObj.AddComponent<TerrainChunk>();
        chunk.Initialize(this, chunkCoord, chunkSize, blockSize);
        
        loadedChunks[chunkCoord] = chunk;
    }
    
    public float GetHeightAtPosition(float worldX, float worldZ)
    {
        float height = 0;
        float amplitude = 1;
        float frequency = noiseScale;
        
        for (int i = 0; i < octaves; i++)
        {
            float sampleX = (worldX + worldSeed) * frequency;
            float sampleZ = (worldZ + worldSeed) * frequency;
            
            float perlinValue = Mathf.PerlinNoise(sampleX, sampleZ) * 2 - 1;
            height += perlinValue * amplitude;
            
            amplitude *= persistence;
            frequency *= lacunarity;
        }
        
        // Normalize and scale
        height = (height + 1) / 2; // 0 to 1
        height *= maxHeight;
        
        // Add some stepping for lowpoly/voxel effect
        height = Mathf.Round(height / blockSize) * blockSize;
        
        return height;
    }
    
    public Color GetColorForHeight(float height)
    {
        if (height < waterLevel) return waterColor;
        if (height < sandLevel) return sandColor;
        if (height < grassLevel)
        {
            // Mix grass colors for variation
            float t = (height - sandLevel) / (grassLevel - sandLevel);
            return Color.Lerp(grassColor, grassColor2, Mathf.PerlinNoise(height * 10, 0));
        }
        if (height < stoneLevel) return Color.Lerp(dirtColor, stoneColor, (height - grassLevel) / (stoneLevel - grassLevel));
        return snowColor;
    }
    
    public Material GetTerrainMaterial()
    {
        return terrainMaterial;
    }
    
    public Material GetWaterMaterial()
    {
        return waterMaterial;
    }
    
    public GameObject GetTreePrefab() => treePrefab;
    public GameObject GetRockPrefab() => rockPrefab;
    public GameObject GetFlowerPrefab() => flowerPrefab;
    
    public float GetTreeChance() => treeChance;
    public float GetRockChance() => rockChance;
    public float GetFlowerChance() => flowerChance;
    public float GetWaterLevel() => waterLevel;
    public float GetGrassLevel() => grassLevel;
    
    void OnDrawGizmosSelected()
    {
        // Draw chunk boundaries
        Gizmos.color = Color.yellow;
        float chunkWorldSize = chunkSize * blockSize;
        
        for (int x = -viewDistanceInChunks; x <= viewDistanceInChunks; x++)
        {
            for (int z = -viewDistanceInChunks; z <= viewDistanceInChunks; z++)
            {
                Vector3 center = new Vector3(
                    (currentPlayerChunk.x + x) * chunkWorldSize + chunkWorldSize / 2,
                    maxHeight / 2,
                    (currentPlayerChunk.y + z) * chunkWorldSize + chunkWorldSize / 2
                );
                Gizmos.DrawWireCube(center, new Vector3(chunkWorldSize, maxHeight, chunkWorldSize));
            }
        }
    }
}
