using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Terrain Chunk - Genshin Impact style
/// Smooth mesh with soft vertex colors and organic decorations
/// </summary>
public class TerrainChunk : MonoBehaviour
{
    private ProceduralTerrainGenerator gen;
    private Vector2Int coord;
    private int size;
    private float scale;
    private int lodLevel;
    
    private MeshFilter meshFilter;
    private MeshRenderer meshRenderer;
    private MeshCollider meshCollider;
    
    private List<GameObject> decorations = new List<GameObject>();
    
    public void Initialize(ProceduralTerrainGenerator generator, Vector2Int chunkCoord, int chunkSize, float terrainScale, int lodLevel = 0)
    {
        gen = generator;
        coord = chunkCoord;
        size = chunkSize;
        scale = terrainScale;
        this.lodLevel = lodLevel;
        
        meshFilter = gameObject.AddComponent<MeshFilter>();
        meshRenderer = gameObject.AddComponent<MeshRenderer>();
        meshCollider = gameObject.AddComponent<MeshCollider>();
        
        GenerateMesh();
        GenerateWater();
        GenerateDecorations();
    }
    
    void GenerateMesh()
    {
        int effectiveSize = size >> lodLevel;
        int resolution = effectiveSize + 1;
        Vector3[] vertices = new Vector3[resolution * resolution];
        Color[] colors = new Color[resolution * resolution];
        int[] triangles = new int[effectiveSize * effectiveSize * 6];
        Vector2[] uvs = new Vector2[resolution * resolution];
        
        // Generate vertices with smooth height
        for (int z = 0; z < resolution; z++)
        {
            for (int x = 0; x < resolution; x++)
            {
                int i = z * resolution + x;
                
                float worldX = transform.position.x + x * scale * (1 << lodLevel);
                float worldZ = transform.position.z + z * scale * (1 << lodLevel);
                float height = gen.GetHeight(worldX, worldZ);
                
                vertices[i] = new Vector3(x * scale * (1 << lodLevel), height, z * scale * (1 << lodLevel));
                colors[i] = gen.GetTerrainColor(height, worldX, worldZ);
                uvs[i] = new Vector2((float)x / effectiveSize, (float)z / effectiveSize);
            }
        }
        
        // Generate triangles
        int tri = 0;
        for (int z = 0; z < effectiveSize; z++)
        {
            for (int x = 0; x < effectiveSize; x++)
            {
                int i = z * resolution + x;
                
                triangles[tri] = i;
                triangles[tri + 1] = i + resolution;
                triangles[tri + 2] = i + 1;
                
                triangles[tri + 3] = i + 1;
                triangles[tri + 4] = i + resolution;
                triangles[tri + 5] = i + resolution + 1;
                
                tri += 6;
            }
        }
        
        Mesh mesh = new Mesh();
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.colors = colors;
        mesh.uv = uvs;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        
        meshFilter.mesh = mesh;
        meshCollider.sharedMesh = mesh;
        
        // Create material that shows vertex colors
        Material mat = CreateVertexColorMaterial();
        meshRenderer.material = mat;
    }
    
    Material CreateVertexColorMaterial()
    {
        // Try to find a shader that supports vertex colors
        Shader shader = Shader.Find("Particles/Standard Unlit");
        if (shader == null)
            shader = Shader.Find("Standard");
        
        Material mat = new Material(shader);
        mat.SetFloat("_Glossiness", 0.15f);
        mat.SetFloat("_Metallic", 0f);
        
        return mat;
    }
    
    void GenerateWater()
    {
        float waterLevel = gen.GetWaterLevel();
        
        GameObject water = GameObject.CreatePrimitive(PrimitiveType.Plane);
        water.name = "Water";
        water.transform.SetParent(transform);
        water.transform.localPosition = new Vector3(size * scale / 2f, waterLevel, size * scale / 2f);
        water.transform.localScale = new Vector3(size * scale / 10f, 1, size * scale / 10f);
        
        Destroy(water.GetComponent<Collider>());
        water.GetComponent<Renderer>().material = gen.GetWaterMaterial();
        
        // Add wave animation
        water.AddComponent<WaterWave>();
    }
    
    void GenerateDecorations()
    {
        System.Random rng = new System.Random(coord.x * 10000 + coord.y);
        
        float waterLevel = gen.GetWaterLevel();
        float beachLevel = gen.GetBeachLevel();
        float grassLevel = gen.GetGrassLevel();
        
        int step = 3; // Sample every 3 units
        
        for (int z = 0; z < size; z += step)
        {
            for (int x = 0; x < size; x += step)
            {
                float worldX = transform.position.x + x * scale;
                float worldZ = transform.position.z + z * scale;
                float height = gen.GetHeight(worldX, worldZ);
                
                // Only decorate grass areas
                if (height <= beachLevel || height > grassLevel) continue;
                
                float rand = (float)rng.NextDouble();
                
                // Trees
                if (rand < gen.GetTreeDensity())
                {
                    SpawnTree(worldX, height, worldZ);
                }
                // Rocks
                else if (rand < gen.GetTreeDensity() + gen.GetRockDensity())
                {
                    SpawnRock(worldX, height, worldZ);
                }
                // Flowers
                else if (rand < gen.GetTreeDensity() + gen.GetRockDensity() + gen.GetFlowerDensity())
                {
                    SpawnFlower(worldX, height, worldZ);
                }
                // Grass tufts
                else if (rand < gen.GetTreeDensity() + gen.GetRockDensity() + gen.GetFlowerDensity() + gen.GetGrassDensity())
                {
                    SpawnGrassTuft(worldX, height, worldZ);
                }
            }
        }
    }
    
    void SpawnTree(float x, float y, float z)
    {
        GameObject tree = new GameObject("Tree");
        tree.transform.SetParent(transform);
        tree.transform.position = new Vector3(x, y, z);
        tree.transform.rotation = Quaternion.Euler(0, Random.Range(0, 360), 0);
        
        float treeScale = Random.Range(0.8f, 1.3f);
        
        // Trunk - cylinder
        GameObject trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        trunk.name = "Trunk";
        trunk.transform.SetParent(tree.transform);
        trunk.transform.localPosition = new Vector3(0, 2f * treeScale, 0);
        trunk.transform.localScale = new Vector3(0.4f * treeScale, 2f * treeScale, 0.4f * treeScale);
        
        Material trunkMat = new Material(Shader.Find("Standard"));
        trunkMat.color = new Color(0.4f, 0.28f, 0.15f);
        trunkMat.SetFloat("_Glossiness", 0.1f);
        trunk.GetComponent<Renderer>().material = trunkMat;
        Destroy(trunk.GetComponent<Collider>());
        
        // Leaves - multiple spheres for Genshin-like foliage
        Material leafMat = new Material(Shader.Find("Standard"));
        Color leafColor = new Color(
            Random.Range(0.25f, 0.4f),
            Random.Range(0.55f, 0.75f),
            Random.Range(0.2f, 0.35f)
        );
        leafMat.color = leafColor;
        leafMat.SetFloat("_Glossiness", 0.2f);
        
        // Main canopy
        CreateLeafCluster(tree.transform, new Vector3(0, 5f * treeScale, 0), 2.5f * treeScale, leafMat);
        CreateLeafCluster(tree.transform, new Vector3(0.8f, 4.5f * treeScale, 0.8f), 1.8f * treeScale, leafMat);
        CreateLeafCluster(tree.transform, new Vector3(-0.8f, 4.5f * treeScale, -0.8f), 1.8f * treeScale, leafMat);
        CreateLeafCluster(tree.transform, new Vector3(0.8f, 4.5f * treeScale, -0.8f), 1.6f * treeScale, leafMat);
        CreateLeafCluster(tree.transform, new Vector3(-0.8f, 4.5f * treeScale, 0.8f), 1.6f * treeScale, leafMat);
        
        // Trunk collider
        BoxCollider col = tree.AddComponent<BoxCollider>();
        col.center = new Vector3(0, 2.5f * treeScale, 0);
        col.size = new Vector3(0.8f * treeScale, 5f * treeScale, 0.8f * treeScale);
        
        decorations.Add(tree);
    }
    
    void CreateLeafCluster(Transform parent, Vector3 pos, float size, Material mat)
    {
        GameObject leaf = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        leaf.name = "Leaves";
        leaf.transform.SetParent(parent);
        leaf.transform.localPosition = pos;
        leaf.transform.localScale = Vector3.one * size;
        leaf.GetComponent<Renderer>().material = mat;
        Destroy(leaf.GetComponent<Collider>());
    }
    
    void SpawnRock(float x, float y, float z)
    {
        GameObject rock = new GameObject("Rock");
        rock.transform.SetParent(transform);
        rock.transform.position = new Vector3(x, y, z);
        rock.transform.rotation = Quaternion.Euler(0, Random.Range(0, 360), Random.Range(-10, 10));
        
        Material rockMat = new Material(Shader.Find("Standard"));
        rockMat.color = new Color(
            Random.Range(0.4f, 0.55f),
            Random.Range(0.4f, 0.52f),
            Random.Range(0.42f, 0.55f)
        );
        rockMat.SetFloat("_Glossiness", 0.15f);
        
        // Main rock body
        float rockScale = Random.Range(0.5f, 1.2f);
        
        GameObject main = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        main.name = "RockMain";
        main.transform.SetParent(rock.transform);
        main.transform.localPosition = new Vector3(0, 0.3f * rockScale, 0);
        main.transform.localScale = new Vector3(1f * rockScale, 0.6f * rockScale, 0.8f * rockScale);
        main.GetComponent<Renderer>().material = rockMat;
        
        // Additional rock parts
        if (Random.value > 0.5f)
        {
            GameObject extra = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            extra.name = "RockExtra";
            extra.transform.SetParent(rock.transform);
            extra.transform.localPosition = new Vector3(0.3f * rockScale, 0.2f * rockScale, 0.2f * rockScale);
            extra.transform.localScale = new Vector3(0.5f * rockScale, 0.4f * rockScale, 0.5f * rockScale);
            extra.GetComponent<Renderer>().material = rockMat;
            Destroy(extra.GetComponent<Collider>());
        }
        
        decorations.Add(rock);
    }
    
    void SpawnFlower(float x, float y, float z)
    {
        GameObject flower = new GameObject("Flower");
        flower.transform.SetParent(transform);
        flower.transform.position = new Vector3(x, y, z);
        
        // Stem
        GameObject stem = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        stem.name = "Stem";
        stem.transform.SetParent(flower.transform);
        stem.transform.localPosition = new Vector3(0, 0.15f, 0);
        stem.transform.localScale = new Vector3(0.03f, 0.15f, 0.03f);
        
        Material stemMat = new Material(Shader.Find("Standard"));
        stemMat.color = new Color(0.3f, 0.55f, 0.25f);
        stem.GetComponent<Renderer>().material = stemMat;
        Destroy(stem.GetComponent<Collider>());
        
        // Flower head
        Color[] flowerColors = {
            new Color(1f, 0.4f, 0.5f),     // Pink
            new Color(1f, 0.85f, 0.3f),    // Yellow
            new Color(0.7f, 0.4f, 0.9f),   // Purple
            new Color(1f, 0.6f, 0.4f),     // Orange
            new Color(0.5f, 0.7f, 1f)      // Light blue
        };
        
        Material petalMat = new Material(Shader.Find("Standard"));
        petalMat.color = flowerColors[Random.Range(0, flowerColors.Length)];
        petalMat.SetFloat("_Glossiness", 0.3f);
        
        GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        head.name = "FlowerHead";
        head.transform.SetParent(flower.transform);
        head.transform.localPosition = new Vector3(0, 0.35f, 0);
        head.transform.localScale = new Vector3(0.12f, 0.08f, 0.12f);
        head.GetComponent<Renderer>().material = petalMat;
        Destroy(head.GetComponent<Collider>());
        
        decorations.Add(flower);
    }
    
    void SpawnGrassTuft(float x, float y, float z)
    {
        GameObject grass = new GameObject("GrassTuft");
        grass.transform.SetParent(transform);
        grass.transform.position = new Vector3(x, y, z);
        grass.transform.rotation = Quaternion.Euler(0, Random.Range(0, 360), 0);
        
        Material grassMat = new Material(Shader.Find("Standard"));
        grassMat.color = new Color(
            Random.Range(0.3f, 0.45f),
            Random.Range(0.6f, 0.75f),
            Random.Range(0.25f, 0.35f)
        );
        grassMat.SetFloat("_Glossiness", 0.1f);
        
        // Multiple grass blades
        int blades = Random.Range(3, 6);
        for (int i = 0; i < blades; i++)
        {
            GameObject blade = GameObject.CreatePrimitive(PrimitiveType.Cube);
            blade.name = "Blade";
            blade.transform.SetParent(grass.transform);
            
            float angle = i * (360f / blades);
            float dist = Random.Range(0.02f, 0.08f);
            float height = Random.Range(0.15f, 0.3f);
            
            blade.transform.localPosition = new Vector3(
                Mathf.Cos(angle * Mathf.Deg2Rad) * dist,
                height / 2,
                Mathf.Sin(angle * Mathf.Deg2Rad) * dist
            );
            blade.transform.localScale = new Vector3(0.02f, height, 0.01f);
            blade.transform.localRotation = Quaternion.Euler(Random.Range(-15, 15), angle, Random.Range(-10, 10));
            
            blade.GetComponent<Renderer>().material = grassMat;
            Destroy(blade.GetComponent<Collider>());
        }
        
        decorations.Add(grass);
    }
    
    void OnDestroy()
    {
        foreach (var d in decorations)
            if (d != null) Destroy(d);
        decorations.Clear();
    }
}

/// <summary>
/// Simple water wave animation
/// </summary>
public class WaterWave : MonoBehaviour
{
    private Vector3 startPos;
    
    void Start()
    {
        startPos = transform.localPosition;
    }
    
    void Update()
    {
        float y = startPos.y + Mathf.Sin(Time.time * 0.5f) * 0.1f;
        transform.localPosition = new Vector3(startPos.x, y, startPos.z);
    }
}
