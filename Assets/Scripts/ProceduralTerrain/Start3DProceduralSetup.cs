using UnityEngine;

/// <summary>
/// Sets up the Start3D scene with procedural terrain and player
/// Attach to an empty GameObject in the scene
/// </summary>
public class Start3DProceduralSetup : MonoBehaviour
{
    [Header("Scene Setup")]
    public bool autoSetup = true;
    public bool createLighting = true;
    public bool createSkybox = true;
    public bool createPlayer = true;
    public bool createTerrain = true;
    
    [Header("Spawn Settings")]
    public Vector3 playerSpawnPosition = new Vector3(0, 25, 0);
    
    [Header("Terrain Settings")]
    public int worldSeed = 12345;
    public int viewDistance = 5;
    public float maxTerrainHeight = 25f;
    
    [Header("References (Auto-created if null)")]
    public GameObject playerObject;
    public GameObject terrainGenerator;
    public Light directionalLight;
    
    void Awake()
    {
        if (autoSetup)
        {
            SetupScene();
        }
    }
    
    [ContextMenu("Setup Scene")]
    public void SetupScene()
    {
        Debug.Log("🌍 Setting up procedural terrain scene...");
        
        if (createLighting)
        {
            SetupLighting();
        }
        
        if (createSkybox)
        {
            SetupSkybox();
        }
        
        if (createTerrain)
        {
            SetupTerrain();
        }
        
        if (createPlayer)
        {
            SetupPlayer();
        }
        
        // Link player to terrain
        if (playerObject != null && terrainGenerator != null)
        {
            var terrain = terrainGenerator.GetComponent<ProceduralTerrainGenerator>();
            if (terrain != null)
            {
                terrain.player = playerObject.transform;
            }
        }
        
        Debug.Log("✅ Scene setup complete!");
    }
    
    void SetupLighting()
    {
        // Find or create directional light
        if (directionalLight == null)
        {
            Light[] lights = FindObjectsOfType<Light>();
            foreach (Light l in lights)
            {
                if (l.type == LightType.Directional)
                {
                    directionalLight = l;
                    break;
                }
            }
        }
        
        if (directionalLight == null)
        {
            GameObject lightObj = new GameObject("Directional Light");
            directionalLight = lightObj.AddComponent<Light>();
            directionalLight.type = LightType.Directional;
        }
        
        // Configure for Genshin-like aesthetic
        directionalLight.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        directionalLight.color = new Color(1f, 0.95f, 0.85f); // Warm sunlight
        directionalLight.intensity = 1.2f;
        directionalLight.shadows = LightShadows.Soft;
        directionalLight.shadowStrength = 0.6f;
        
        // Add ambient light
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.7f, 0.85f, 1f);
        RenderSettings.ambientEquatorColor = new Color(0.8f, 0.85f, 0.8f);
        RenderSettings.ambientGroundColor = new Color(0.4f, 0.35f, 0.3f);
        
        Debug.Log("💡 Lighting configured");
    }
    
    void SetupSkybox()
    {
        // Create gradient skybox material
        Material skyMat = new Material(Shader.Find("Skybox/Procedural"));
        if (skyMat != null && skyMat.shader != null)
        {
            skyMat.SetFloat("_SunSize", 0.04f);
            skyMat.SetFloat("_SunSizeConvergence", 5f);
            skyMat.SetFloat("_AtmosphereThickness", 1.0f);
            skyMat.SetColor("_SkyTint", new Color(0.5f, 0.6f, 0.8f)); // Light blue tint
            skyMat.SetFloat("_Exposure", 1.3f);
            RenderSettings.skybox = skyMat;
        }
        else
        {
            // Fallback: solid color
            Camera.main.clearFlags = CameraClearFlags.SolidColor;
            Camera.main.backgroundColor = new Color(0.5f, 0.7f, 1f);
        }
        
        // Fog for distance fade (Genshin style)
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = new Color(0.75f, 0.85f, 0.95f);
        RenderSettings.fogStartDistance = 50f;
        RenderSettings.fogEndDistance = 200f;
        
        Debug.Log("🌅 Skybox and fog configured");
    }
    
    void SetupTerrain()
    {
        // Find or create terrain generator
        if (terrainGenerator == null)
        {
            terrainGenerator = GameObject.Find("TerrainGenerator");
        }
        
        if (terrainGenerator == null)
        {
            terrainGenerator = new GameObject("TerrainGenerator");
        }
        
        // Add or configure terrain component
        var terrain = terrainGenerator.GetComponent<ProceduralTerrainGenerator>();
        if (terrain == null)
        {
            terrain = terrainGenerator.AddComponent<ProceduralTerrainGenerator>();
        }
        
        // Configure terrain settings
        terrain.worldSeed = worldSeed;
        terrain.chunkSize = 32;
        terrain.terrainScale = 1f;
        terrain.maxHeight = maxTerrainHeight;
        terrain.viewDistanceInChunks = viewDistance;
        
        // Terrain noise
        terrain.noiseScale = 0.02f;
        terrain.octaves = 5;
        terrain.persistence = 0.4f;
        terrain.lacunarity = 2.2f;
        
        // Biome levels
        terrain.waterLevel = 5f;
        terrain.beachLevel = 7f;
        terrain.grassLevel = 20f;
        terrain.rockLevel = 28f;
        
        // Genshin-style colors
        terrain.deepWaterColor = new Color(0.15f, 0.35f, 0.65f, 0.9f);
        terrain.shallowWaterColor = new Color(0.3f, 0.6f, 0.85f, 0.8f);
        terrain.sandColor = new Color(0.95f, 0.9f, 0.75f);
        terrain.grassColor1 = new Color(0.4f, 0.75f, 0.35f);
        terrain.grassColor2 = new Color(0.35f, 0.65f, 0.3f);
        terrain.grassColor3 = new Color(0.5f, 0.8f, 0.4f);
        terrain.rockColor = new Color(0.55f, 0.52f, 0.5f);
        terrain.snowColor = new Color(0.95f, 0.97f, 1f);
        
        // Decorations
        terrain.treeDensity = 0.015f;
        terrain.rockDensity = 0.008f;
        terrain.flowerDensity = 0.04f;
        terrain.grassDensity = 0.06f;
        
        Debug.Log("🏔️ Terrain generator configured");
    }
    
    void SetupPlayer()
    {
        // Find or create player
        if (playerObject == null)
        {
            playerObject = GameObject.FindGameObjectWithTag("Player");
        }
        
        if (playerObject == null)
        {
            playerObject = new GameObject("Player");
            playerObject.tag = "Player";
        }
        
        // Position player
        playerObject.transform.position = playerSpawnPosition;
        
        // Add CharacterController if missing
        CharacterController cc = playerObject.GetComponent<CharacterController>();
        if (cc == null)
        {
            cc = playerObject.AddComponent<CharacterController>();
            cc.height = 2f;
            cc.radius = 0.4f;
            cc.center = new Vector3(0, 1f, 0);
        }
        
        // Add player controller
        ProceduralPlayerController controller = playerObject.GetComponent<ProceduralPlayerController>();
        if (controller == null)
        {
            controller = playerObject.AddComponent<ProceduralPlayerController>();
        }
        
        // Configure controller
        controller.walkSpeed = 5f;
        controller.runSpeed = 10f;
        controller.jumpHeight = 2.5f;
        controller.cameraDistance = 7f;
        controller.cameraHeight = 2.5f;
        controller.outfitColor = new Color(0.54f, 0.17f, 0.89f); // Purple - Mia's color
        
        Debug.Log("🧑 Player created and configured");
    }
    
    [ContextMenu("Randomize Seed")]
    public void RandomizeSeed()
    {
        worldSeed = Random.Range(1, 999999);
        Debug.Log($"🎲 New seed: {worldSeed}");
        
        // Regenerate terrain if exists
        if (terrainGenerator != null)
        {
            var terrain = terrainGenerator.GetComponent<ProceduralTerrainGenerator>();
            if (terrain != null)
            {
                terrain.worldSeed = worldSeed;
                // Force regeneration by destroying children
                for (int i = terrainGenerator.transform.childCount - 1; i >= 0; i--)
                {
                    DestroyImmediate(terrainGenerator.transform.GetChild(i).gameObject);
                }
            }
        }
    }
    
    [ContextMenu("Teleport Player to Origin")]
    public void TeleportPlayerToOrigin()
    {
        if (playerObject != null)
        {
            var cc = playerObject.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            playerObject.transform.position = playerSpawnPosition;
            if (cc != null) cc.enabled = true;
            Debug.Log("🎯 Player teleported to origin");
        }
    }
}
