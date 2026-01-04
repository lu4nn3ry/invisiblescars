using UnityEngine;
using ProceduralWorld.Biomes;
using ProceduralWorld.Climate;
using ProceduralWorld.Structures;
using ProceduralWorld.Buildings;
using ProceduralWorld.Cities;
using ProceduralWorld.Core;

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
    
    [Header("World Systems")]
    public bool enableBiomes = true;
    public bool enableClimate = true;
    public bool enableStructures = true;
    public bool enableCities = true;
    public bool enableStarterVillage = true;
    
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
    
    // World systems
    private BiomeManager biomeManager;
    private ClimateManager climateManager;
    private StructureGenerator structureGenerator;
    private CityManager cityManager;
    private StarterVillageGenerator villageGenerator;
    private SpawnMarker spawnMarker;
    private DynamicSettlementGenerator dynamicSettlements;
    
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
        
        // Setup world systems before terrain
        SetupWorldSystems();
        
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
    
    void SetupWorldSystems()
    {
        Debug.Log("🌐 Setting up world systems...");
        
        // Biome Manager
        if (enableBiomes)
        {
            biomeManager = FindObjectOfType<BiomeManager>();
            if (biomeManager == null)
            {
                GameObject bmObj = new GameObject("BiomeManager");
                biomeManager = bmObj.AddComponent<BiomeManager>();
            }
            biomeManager.worldSeed = worldSeed;
            Debug.Log("🌲 BiomeManager initialized");
        }
        
        // Climate Manager
        if (enableClimate)
        {
            climateManager = FindObjectOfType<ClimateManager>();
            if (climateManager == null)
            {
                GameObject cmObj = new GameObject("ClimateManager");
                climateManager = cmObj.AddComponent<ClimateManager>();
            }
            climateManager.sunLight = directionalLight;
            climateManager.currentGameHour = 10f; // Start at morning
            Debug.Log("☀️ ClimateManager initialized");
        }
        
        // Structure Generator
        if (enableStructures)
        {
            structureGenerator = FindObjectOfType<StructureGenerator>();
            if (structureGenerator == null)
            {
                GameObject sgObj = new GameObject("StructureGenerator");
                structureGenerator = sgObj.AddComponent<StructureGenerator>();
            }
            structureGenerator.worldSeed = worldSeed;
            Debug.Log("🌳 StructureGenerator initialized");
        }
        
        // City Manager
        if (enableCities)
        {
            cityManager = FindObjectOfType<CityManager>();
            if (cityManager == null)
            {
                GameObject cityObj = new GameObject("CityManager");
                cityManager = cityObj.AddComponent<CityManager>();
            }
            cityManager.worldSeed = worldSeed;
            cityManager.GenerateWorld();
            Debug.Log("🏘️ CityManager initialized with " + cityManager.GetAllSettlements().Count + " settlements");
        }
        
        // Starter Village - Gera uma vila próxima ao spawn
        if (enableStarterVillage)
        {
            villageGenerator = FindObjectOfType<StarterVillageGenerator>();
            if (villageGenerator == null)
            {
                GameObject villageObj = new GameObject("StarterVillageGenerator");
                villageGenerator = villageObj.AddComponent<StarterVillageGenerator>();
            }
            // Posiciona a vila MUITO próxima ao spawn do jogador (25 unidades à frente)
            villageGenerator.villageCenter = new Vector3(
                playerSpawnPosition.x + 25f,
                0,
                playerSpawnPosition.z + 25f
            );
            villageGenerator.showDebug = true;
            Debug.Log($"🏠 StarterVillageGenerator initialized - vila em ({playerSpawnPosition.x + 25f}, 0, {playerSpawnPosition.z + 25f})");
        }
        
        // Spawn Marker - Cria marcadores visuais no ponto de spawn
        spawnMarker = FindObjectOfType<SpawnMarker>();
        if (spawnMarker == null)
        {
            GameObject markerObj = new GameObject("SpawnMarker");
            spawnMarker = markerObj.AddComponent<SpawnMarker>();
        }
        spawnMarker.spawnPosition = playerSpawnPosition;
        spawnMarker.villageDirection = new Vector3(25f, 0, 25f);
        Debug.Log("📍 SpawnMarker initialized - torre e placa de direção serão criados");
        
        // Dynamic Settlement Generator - Gera vilas e edifícios conforme explora
        dynamicSettlements = FindObjectOfType<DynamicSettlementGenerator>();
        if (dynamicSettlements == null)
        {
            GameObject dynObj = new GameObject("DynamicSettlementGenerator");
            dynamicSettlements = dynObj.AddComponent<DynamicSettlementGenerator>();
        }
        dynamicSettlements.enableDynamicGeneration = true;
        dynamicSettlements.generationRadius = 150f;  // Gera vilas a 150m do player
        dynamicSettlements.checkInterval = 2f;       // Checa a cada 2 segundos
        Debug.Log("🏘️ DynamicSettlementGenerator initialized - vilas aparecem conforme explora");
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
        
        // Faz o player olhar para a vila inicial (diagonal positiva X e Z)
        Vector3 villageDirection = new Vector3(25f, 0, 25f).normalized;
        playerObject.transform.rotation = Quaternion.LookRotation(villageDirection);
        
        // Add CharacterController if missing
        CharacterController cc = playerObject.GetComponent<CharacterController>();
        if (cc == null)
        {
            cc = playerObject.AddComponent<CharacterController>();
            cc.height = 2f;
            cc.radius = 0.35f;
            cc.center = new Vector3(0, 1f, 0);
        }
        
        // Remove old controller if exists
        ProceduralPlayerController oldController = playerObject.GetComponent<ProceduralPlayerController>();
        if (oldController != null)
        {
            Destroy(oldController);
        }
        
        // Add Ellysa controller
        EllysaPlayerController ellysa = playerObject.GetComponent<EllysaPlayerController>();
        if (ellysa == null)
        {
            ellysa = playerObject.AddComponent<EllysaPlayerController>();
        }
        
        // Configure Ellysa
        ellysa.walkSpeed = 5f;
        ellysa.runSpeed = 10f;
        ellysa.jumpHeight = 2.5f;
        ellysa.cameraDistance = 5f;
        ellysa.cameraHeight = 2f;
        ellysa.createDefaultModel = true;
        
        // Ellysa's signature colors
        ellysa.primaryColor = new Color(1f, 0.08f, 0.58f);      // Deep Pink #FF1493
        ellysa.secondaryColor = new Color(0.95f, 0.5f, 0.8f);   // Light Pink
        ellysa.hairColor = new Color(0.95f, 0.75f, 0.9f);       // Platinum Pink
        ellysa.glowColor = new Color(1f, 0.4f, 0.8f);           // Glow
        
        Debug.Log("💖 Ellysa criada e configurada - olhando para a vila");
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
