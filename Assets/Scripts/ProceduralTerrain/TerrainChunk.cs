using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Manages a single chunk of procedural terrain
/// Generates mesh with vertex colors for lowpoly style
/// </summary>
public class TerrainChunk : MonoBehaviour
{
    private ProceduralTerrainGenerator generator;
    private Vector2Int chunkCoord;
    private int chunkSize;
    private float blockSize;
    
    private MeshFilter meshFilter;
    private MeshRenderer meshRenderer;
    private MeshCollider meshCollider;
    
    private List<GameObject> decorations = new List<GameObject>();
    
    public void Initialize(ProceduralTerrainGenerator gen, Vector2Int coord, int size, float block)
    {
        generator = gen;
        chunkCoord = coord;
        chunkSize = size;
        blockSize = block;
        
        // Add mesh components
        meshFilter = gameObject.AddComponent<MeshFilter>();
        meshRenderer = gameObject.AddComponent<MeshRenderer>();
        meshCollider = gameObject.AddComponent<MeshCollider>();
        
        // Generate the terrain mesh
        GenerateMesh();
        
        // Add decorations
        GenerateDecorations();
    }
    
    void GenerateMesh()
    {
        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();
        List<Color> colors = new List<Color>();
        
        // Generate heightmap for this chunk
        float[,] heightMap = new float[chunkSize + 1, chunkSize + 1];
        
        for (int z = 0; z <= chunkSize; z++)
        {
            for (int x = 0; x <= chunkSize; x++)
            {
                float worldX = transform.position.x + x * blockSize;
                float worldZ = transform.position.z + z * blockSize;
                heightMap[x, z] = generator.GetHeightAtPosition(worldX, worldZ);
            }
        }
        
        // Generate mesh - lowpoly style with flat shading
        for (int z = 0; z < chunkSize; z++)
        {
            for (int x = 0; x < chunkSize; x++)
            {
                // Get heights for this quad
                float h00 = heightMap[x, z];
                float h10 = heightMap[x + 1, z];
                float h01 = heightMap[x, z + 1];
                float h11 = heightMap[x + 1, z + 1];
                
                // Average height for color
                float avgHeight = (h00 + h10 + h01 + h11) / 4f;
                Color quadColor = generator.GetColorForHeight(avgHeight);
                
                // Add slight color variation for visual interest
                float variation = 0.05f;
                quadColor.r += Random.Range(-variation, variation);
                quadColor.g += Random.Range(-variation, variation);
                quadColor.b += Random.Range(-variation, variation);
                
                // Create two triangles for each quad (flat shading - separate vertices)
                Vector3 v00 = new Vector3(x * blockSize, h00, z * blockSize);
                Vector3 v10 = new Vector3((x + 1) * blockSize, h10, z * blockSize);
                Vector3 v01 = new Vector3(x * blockSize, h01, (z + 1) * blockSize);
                Vector3 v11 = new Vector3((x + 1) * blockSize, h11, (z + 1) * blockSize);
                
                int vertIndex = vertices.Count;
                
                // Triangle 1
                vertices.Add(v00);
                vertices.Add(v01);
                vertices.Add(v10);
                colors.Add(quadColor);
                colors.Add(quadColor);
                colors.Add(quadColor);
                triangles.Add(vertIndex);
                triangles.Add(vertIndex + 1);
                triangles.Add(vertIndex + 2);
                
                // Triangle 2
                vertIndex = vertices.Count;
                vertices.Add(v10);
                vertices.Add(v01);
                vertices.Add(v11);
                colors.Add(quadColor);
                colors.Add(quadColor);
                colors.Add(quadColor);
                triangles.Add(vertIndex);
                triangles.Add(vertIndex + 1);
                triangles.Add(vertIndex + 2);
            }
        }
        
        // Create mesh
        Mesh mesh = new Mesh();
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32; // Support larger meshes
        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.colors = colors.ToArray();
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        
        meshFilter.mesh = mesh;
        meshCollider.sharedMesh = mesh;
        
        // Use vertex color material
        Material mat = new Material(Shader.Find("Standard"));
        mat.SetFloat("_Glossiness", 0f);
        mat.SetFloat("_Metallic", 0f);
        // Enable vertex colors
        meshRenderer.material = CreateVertexColorMaterial();
        
        // Generate water plane if needed
        GenerateWaterPlane();
    }
    
    Material CreateVertexColorMaterial()
    {
        // Create a material that uses vertex colors
        Material mat = new Material(Shader.Find("Standard"));
        mat.SetFloat("_Glossiness", 0.1f);
        mat.SetFloat("_Metallic", 0f);
        mat.EnableKeyword("_VERTEXCOLOR");
        
        // For vertex colors to work properly, we need a shader that supports it
        // We'll use a custom approach - create a shader at runtime or use the vertex lit shader
        
        // Alternative: Use the particles shader which supports vertex colors well
        Shader vertexColorShader = Shader.Find("Particles/Standard Unlit");
        if (vertexColorShader != null)
        {
            mat = new Material(vertexColorShader);
            mat.SetFloat("_Mode", 0); // Opaque
        }
        else
        {
            // Fallback - set color to white so lighting works
            mat.color = Color.white;
        }
        
        return mat;
    }
    
    void GenerateWaterPlane()
    {
        float waterLevel = generator.GetWaterLevel();
        
        // Create water plane
        GameObject waterPlane = GameObject.CreatePrimitive(PrimitiveType.Plane);
        waterPlane.name = "WaterPlane";
        waterPlane.transform.SetParent(transform);
        waterPlane.transform.localPosition = new Vector3(
            chunkSize * blockSize / 2f,
            waterLevel,
            chunkSize * blockSize / 2f
        );
        waterPlane.transform.localScale = new Vector3(
            chunkSize * blockSize / 10f,
            1,
            chunkSize * blockSize / 10f
        );
        
        // Remove collider from water
        Destroy(waterPlane.GetComponent<Collider>());
        
        // Apply water material
        waterPlane.GetComponent<Renderer>().material = generator.GetWaterMaterial();
        
        // Add simple water animation
        WaterAnimation waterAnim = waterPlane.AddComponent<WaterAnimation>();
        waterAnim.waveHeight = 0.1f;
        waterAnim.waveSpeed = 1f;
    }
    
    void GenerateDecorations()
    {
        float waterLevel = generator.GetWaterLevel();
        float grassLevel = generator.GetGrassLevel();
        
        System.Random rng = new System.Random(chunkCoord.x * 1000 + chunkCoord.y);
        
        for (int z = 0; z < chunkSize; z += 2) // Skip some positions for performance
        {
            for (int x = 0; x < chunkSize; x += 2)
            {
                float worldX = transform.position.x + x * blockSize;
                float worldZ = transform.position.z + z * blockSize;
                float height = generator.GetHeightAtPosition(worldX, worldZ);
                
                // Only place decorations above water and below high altitude
                if (height <= waterLevel || height > grassLevel) continue;
                
                float randValue = (float)rng.NextDouble();
                
                // Trees
                if (randValue < generator.GetTreeChance())
                {
                    SpawnDecoration(generator.GetTreePrefab(), worldX, height, worldZ);
                }
                // Rocks
                else if (randValue < generator.GetTreeChance() + generator.GetRockChance())
                {
                    SpawnDecoration(generator.GetRockPrefab(), worldX, height, worldZ);
                }
                // Flowers
                else if (randValue < generator.GetTreeChance() + generator.GetRockChance() + generator.GetFlowerChance())
                {
                    SpawnDecoration(generator.GetFlowerPrefab(), worldX, height, worldZ);
                }
            }
        }
    }
    
    void SpawnDecoration(GameObject prefab, float x, float y, float z)
    {
        if (prefab == null) return;
        
        GameObject decoration = Instantiate(prefab);
        decoration.SetActive(true);
        decoration.transform.SetParent(transform);
        decoration.transform.position = new Vector3(x, y, z);
        decoration.transform.rotation = Quaternion.Euler(0, Random.Range(0, 360), 0);
        
        // Random scale variation
        float scaleVariation = Random.Range(0.8f, 1.2f);
        decoration.transform.localScale = Vector3.one * scaleVariation;
        
        decorations.Add(decoration);
    }
    
    void OnDestroy()
    {
        // Clean up decorations
        foreach (var dec in decorations)
        {
            if (dec != null)
                Destroy(dec);
        }
        decorations.Clear();
    }
}

/// <summary>
/// Simple water animation component
/// </summary>
public class WaterAnimation : MonoBehaviour
{
    public float waveHeight = 0.1f;
    public float waveSpeed = 1f;
    
    private Vector3 startPos;
    
    void Start()
    {
        startPos = transform.localPosition;
    }
    
    void Update()
    {
        float y = startPos.y + Mathf.Sin(Time.time * waveSpeed) * waveHeight;
        transform.localPosition = new Vector3(startPos.x, y, startPos.z);
    }
}
