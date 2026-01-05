using UnityEngine;
using ProceduralWorld.Biomes;
using ProceduralWorld.Climate;
using ProceduralWorld.Structures;
using ProceduralWorld.Buildings;
using ProceduralWorld.Cities;
using ProceduralWorld.Core;
using ProceduralWorld.NPCs;
using InvisibleScars.UI;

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
    public bool enableNPCs = true;
    
    [Header("Spawn Settings")]
    public Vector3 playerSpawnPosition = new Vector3(0, 25, 0);
    public bool spawnColossus = true;
    public Vector3 colossusOffset = new Vector3(30, 0, 15);
    public bool spawnCollectibles = true;
    public int collectiblesCount = 10;
    
    [Header("Animal Spawning")]
    public bool spawnAnimals = true;
    public int animalCount = 20;
    public float animalSpawnRadius = 50f;
    
    [Header("Coconut Trees")]
    public bool spawnCoconutTrees = true;
    public int coconutTreeCount = 15;
    public float waterProximity = 20f;
    
    [Header("Horse Carts")]
    public bool spawnHorseCarts = true;
    public int horseCartCount = 3;
    
    [Header("UI Systems")]
    public bool createMinimapUI = true;
    public bool createInventoryUI = true;
    public bool createTouchControls = true;
    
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
    private NPCGenerator npcGenerator;
    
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
        
        // Spawn colossus
        if (spawnColossus)
        {
            SpawnColossus();
        }
        
        // Spawn collectibles
        if (spawnCollectibles)
        {
            SpawnCollectibles();
        }
        
        // Spawn animals
        if (spawnAnimals)
        {
            SpawnAnimals();
        }
        
        // Spawn coconut trees
        if (spawnCoconutTrees)
        {
            SpawnCoconutTrees();
        }
        
        // Spawn horse carts
        if (spawnHorseCarts)
        {
            SpawnHorseCarts();
        }
        
        // Setup UI Systems (minimap, inventory)
        if (createMinimapUI || createInventoryUI)
        {
            SetupUISystems();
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
            // Configure for 100m scale biomes
            biomeManager.temperatureScale = 0.01f;
            biomeManager.humidityScale = 0.01f;
            biomeManager.elevationScale = 0.01f;
            biomeManager.blendRadius = 8f;
            Debug.Log("🌲 BiomeManager initialized with 100m scale");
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
        
        // NPC Generator - Gera NPCs nas casas e edifícios
        if (enableNPCs)
        {
            npcGenerator = FindObjectOfType<NPCGenerator>();
            if (npcGenerator == null)
            {
                GameObject npcObj = new GameObject("NPCGenerator");
                npcGenerator = npcObj.AddComponent<NPCGenerator>();
            }
            npcGenerator.worldSeed = worldSeed;
            npcGenerator.autoGenerateNPCs = true;
            npcGenerator.generationRadius = 100f;
            npcGenerator.showDebug = true;
            Debug.Log("👥 NPCGenerator initialized - NPCs serão gerados nas casas");
            
            // NPC Interaction UI
            NPCInteractionUI interactionUI = FindObjectOfType<NPCInteractionUI>();
            if (interactionUI == null)
            {
                GameObject uiObj = new GameObject("NPCInteractionUI");
                uiObj.AddComponent<NPCInteractionUI>();
            }
            Debug.Log("💬 NPCInteractionUI initialized - UI de interação com NPCs");
        }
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
        
        // Configure terrain settings for 100m biome scale
        terrain.worldSeed = worldSeed;
        terrain.chunkSize = 32;
        terrain.terrainScale = 1f;
        terrain.maxHeight = maxTerrainHeight;
        terrain.viewDistanceInChunks = viewDistance;
        
        // Terrain noise - 100m scale
        terrain.noiseScale = 0.01f;  // Changed from 0.02f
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
        terrain.treeDensity = 0.02f;
        terrain.rockDensity = 0.015f;
        terrain.flowerDensity = 0.06f;
        terrain.grassDensity = 0.08f;
        
        // Add ProceduralWorldSpawner for biome-based spawning
        var spawner = terrainGenerator.GetComponent<ProceduralWorldSpawner>();
        if (spawner == null)
        {
            spawner = terrainGenerator.AddComponent<ProceduralWorldSpawner>();
            Debug.Log("✨ ProceduralWorldSpawner added to terrain");
        }
        
        // Configure spawner
        spawner.spawnAnimals = spawnAnimals;
        spawner.spawnCoconutTrees = spawnCoconutTrees;
        spawner.spawnHorseCarts = spawnHorseCarts;
        spawner.animalDensity = 0.08f;
        spawner.coconutTreeDensity = 0.04f;
        spawner.cartSpawnChance = 0.15f;
        
        Debug.Log("🏔️ Terrain generator configured with procedural spawner");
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
        
        // Add BiomeDebugDisplay for testing
        BiomeDebugDisplay debugDisplay = playerObject.GetComponent<BiomeDebugDisplay>();
        if (debugDisplay == null)
        {
            debugDisplay = playerObject.AddComponent<BiomeDebugDisplay>();
            debugDisplay.showDebugInfo = true;
            Debug.Log("🔍 BiomeDebugDisplay added (press F3 to toggle)");
        }
        
        Debug.Log("💖 Ellysa criada e configurada - olhando para a vila");
    }
    
    void SpawnColossus()
    {
        GameObject colossusObj = new GameObject("Colossus");
        Vector3 spawnPos = playerSpawnPosition + colossusOffset;
        
        // Spawn no chão - raycast para encontrar altura do terreno
        RaycastHit hit;
        if (Physics.Raycast(spawnPos + Vector3.up * 100f, Vector3.down, out hit, 200f))
        {
            spawnPos.y = hit.point.y + 1f;
        }
        else
        {
            spawnPos.y = playerSpawnPosition.y;
        }
        
        colossusObj.transform.position = spawnPos;
        
        ColossusEnemy colossus = colossusObj.AddComponent<ColossusEnemy>();
        colossus.scale = 10f;
        colossus.patrolRadius = 30f;
        colossus.moveSpeed = 2f;
        colossus.isHostile = true; // Ataca NPCs e player
        colossus.createDefaultModel = true;
        colossus.maxHealth = 500f;
        colossus.currentHealth = 500f;
        
        // Add collider
        CapsuleCollider col = colossusObj.AddComponent<CapsuleCollider>();
        col.height = 20f;
        col.radius = 3f;
        col.center = new Vector3(0, 10f, 0);
        
        Debug.Log($"⚔️ Colossus spawned at {spawnPos}");
    }
    
    void SpawnCollectibles()
    {
        for (int i = 0; i < collectiblesCount; i++)
        {
            GameObject itemObj = new GameObject($"Collectible_{i}");
            
            // Random position around player
            Vector2 randomCircle = Random.insideUnitCircle * 15f;
            Vector3 spawnPos = playerSpawnPosition + new Vector3(randomCircle.x, 1f, randomCircle.y);
            itemObj.transform.position = spawnPos;
            
            CollectibleItem item = itemObj.AddComponent<CollectibleItem>();
            
            // Random item type
            int typeRoll = Random.Range(0, 3);
            switch (typeRoll)
            {
                case 0:
                    item.itemType = CollectibleItem.CollectibleType.Resource;
                    item.itemName = "Recurso";
                    item.itemColor = Color.yellow;
                    break;
                case 1:
                    item.itemType = CollectibleItem.CollectibleType.Ammo;
                    item.itemName = "Munição";
                    item.itemColor = Color.green;
                    item.value = 10;
                    break;
                case 2:
                    item.itemType = CollectibleItem.CollectibleType.Health;
                    item.itemName = "Vida";
                    item.itemColor = Color.red;
                    break;
            }
            
            item.createVisual = true;
            
            // Add collider
            SphereCollider col = itemObj.AddComponent<SphereCollider>();
            col.radius = 0.5f;
            col.isTrigger = true;
            
            // Try to set tag
            try { itemObj.tag = "Collectible"; } catch { }
        }
        
        Debug.Log($"✨ {collectiblesCount} coletáveis spawned");
    }
    
    void SpawnAnimals()
    {
        // Spawn animals with delay to ensure terrain is loaded
        StartCoroutine(SpawnAnimalsDelayed());
    }
    
    System.Collections.IEnumerator SpawnAnimalsDelayed()
    {
        // Wait for terrain to generate and colliders to be ready
        yield return new WaitForSeconds(2f);
        
        System.Random rng = new System.Random(worldSeed + 100);
        int animalsSpawned = 0;
        
        for (int i = 0; i < animalCount; i++)
        {
            // Random position around player
            Vector2 randomCircle = new Vector2(
                (float)(rng.NextDouble() * 2 - 1),
                (float)(rng.NextDouble() * 2 - 1)
            ).normalized * (float)rng.NextDouble() * animalSpawnRadius;
            
            Vector3 spawnPos = playerSpawnPosition + new Vector3(randomCircle.x, 100f, randomCircle.y);
            
            // Raycast to find ground
            RaycastHit hit;
            if (Physics.Raycast(spawnPos, Vector3.down, out hit, 200f))
            {
                spawnPos = hit.point + Vector3.up * 0.5f;
                
                GameObject animalObj = new GameObject($"Animal_{i}");
                animalObj.transform.position = spawnPos;
                
                AnimalMob animal = animalObj.AddComponent<AnimalMob>();
                
                // Random animal type
                int typeIndex = rng.Next(0, 6);
                animal.animalType = (AnimalMob.AnimalType)typeIndex;
                animal.wanderRadius = 15f;
                animal.moveSpeed = (float)(rng.NextDouble() * 1 + 1.5);
                
                animalsSpawned++;
            }
            else
            {
                // Fallback: spawn at player height if raycast fails
                spawnPos.y = playerSpawnPosition.y;
                
                GameObject animalObj = new GameObject($"Animal_{i}");
                animalObj.transform.position = spawnPos;
                
                AnimalMob animal = animalObj.AddComponent<AnimalMob>();
                
                int typeIndex = rng.Next(0, 6);
                animal.animalType = (AnimalMob.AnimalType)typeIndex;
                animal.wanderRadius = 15f;
                animal.moveSpeed = (float)(rng.NextDouble() * 1 + 1.5);
                
                animalsSpawned++;
            }
        }
        
        Debug.Log($"🐄 {animalsSpawned} animais spawned");
    }
    
    void SpawnCoconutTrees()
    {
        System.Random rng = new System.Random(worldSeed + 200);
        int treesSpawned = 0;
        int attempts = 0;
        int maxAttempts = coconutTreeCount * 10;
        
        ProceduralTerrainGenerator terrain = terrainGenerator?.GetComponent<ProceduralTerrainGenerator>();
        if (terrain == null)
        {
            Debug.LogWarning("Terrain not found for coconut tree spawning");
            return;
        }
        
        while (treesSpawned < coconutTreeCount && attempts < maxAttempts)
        {
            attempts++;
            
            // Random position
            Vector2 randomPos = new Vector2(
                (float)(rng.NextDouble() * 2 - 1) * 100f,
                (float)(rng.NextDouble() * 2 - 1) * 100f
            );
            
            Vector3 spawnPos = playerSpawnPosition + new Vector3(randomPos.x, 100f, randomPos.y);
            
            // Raycast to find ground
            RaycastHit hit;
            if (Physics.Raycast(spawnPos, Vector3.down, out hit, 200f))
            {
                float height = hit.point.y;
                
                // Check if near water (height < waterLevel + proximity)
                if (height < terrain.waterLevel + waterProximity && height > terrain.waterLevel - 2f)
                {
                    spawnPos = hit.point;
                    
                    GameObject treeObj = new GameObject($"CoconutTree_{treesSpawned}");
                    treeObj.transform.position = spawnPos;
                    treeObj.transform.rotation = Quaternion.Euler(0, (float)rng.NextDouble() * 360f, 0);
                    
                    CoconutTree tree = treeObj.AddComponent<CoconutTree>();
                    tree.height = (float)(rng.NextDouble() * 3 + 6);
                    tree.leafCount = rng.Next(5, 8);
                    tree.coconutCount = rng.Next(2, 5);
                    
                    treesSpawned++;
                }
            }
        }
        
        Debug.Log($"🌴 {treesSpawned} coqueiros spawned perto da água");
    }
    
    void SpawnHorseCarts()
    {
        System.Random rng = new System.Random(worldSeed + 300);
        
        for (int i = 0; i < horseCartCount; i++)
        {
            // Spawn near roads/settlements
            Vector2 randomCircle = new Vector2(
                (float)(rng.NextDouble() * 2 - 1),
                (float)(rng.NextDouble() * 2 - 1)
            ).normalized * (float)rng.NextDouble() * 50f;
            
            Vector3 spawnPos = playerSpawnPosition + new Vector3(randomCircle.x, 100f, randomCircle.y);
            
            // Raycast to find ground
            RaycastHit hit;
            if (Physics.Raycast(spawnPos, Vector3.down, out hit, 200f))
            {
                spawnPos = hit.point + Vector3.up * 0.5f;
                
                GameObject cartObj = new GameObject($"HorseCart_{i}");
                cartObj.transform.position = spawnPos;
                cartObj.transform.rotation = Quaternion.Euler(0, (float)rng.NextDouble() * 360f, 0);
                
                HorseCart cart = cartObj.AddComponent<HorseCart>();
                cart.moveSpeed = (float)(rng.NextDouble() * 1 + 2);
                cart.loopPath = true;
                
                // Create waypoints in a path
                CreateCartPath(cart, rng);
            }
        }
        
        Debug.Log($"🐎 {horseCartCount} carroças com cavalos e NPCs spawned");
    }
    
    void CreateCartPath(HorseCart cart, System.Random rng)
    {
        int waypointCount = 6;
        cart.waypoints = new Transform[waypointCount];
        
        GameObject pathObj = new GameObject($"Path_{cart.name}");
        pathObj.transform.SetParent(cart.transform.parent);
        
        Vector3 center = cart.transform.position;
        float radius = 30f;
        
        for (int i = 0; i < waypointCount; i++)
        {
            float angle = (360f / waypointCount) * i * Mathf.Deg2Rad;
            Vector3 offset = new Vector3(
                Mathf.Cos(angle) * radius,
                0,
                Mathf.Sin(angle) * radius
            );
            
            Vector3 wpPos = center + offset;
            
            // Adjust to terrain height
            RaycastHit hit;
            if (Physics.Raycast(wpPos + Vector3.up * 100f, Vector3.down, out hit, 200f))
            {
                wpPos = hit.point;
            }
            
            GameObject wp = new GameObject($"WP{i}");
            wp.transform.SetParent(pathObj.transform);
            wp.transform.position = wpPos;
            cart.waypoints[i] = wp.transform;
        }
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
    
    void SetupUISystems()
    {
        Debug.Log("🖥️ Setting up UI systems...");
        
        // Create UI Canvas
        Canvas uiCanvas = FindObjectOfType<Canvas>();
        if (uiCanvas == null || uiCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            GameObject canvasObj = new GameObject("GameUICanvas");
            uiCanvas = canvasObj.AddComponent<Canvas>();
            uiCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            uiCanvas.sortingOrder = 100;
            
            UnityEngine.UI.CanvasScaler scaler = canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = UnityEngine.UI.CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            
            canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();
        }
        
        // Create EventSystem if needed
        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
        }
        
        // Create Minimap UI (GTA SA style)
        if (createMinimapUI)
        {
            GTAMinimapUI minimapUI = FindObjectOfType<GTAMinimapUI>();
            if (minimapUI == null)
            {
                GameObject minimapObj = new GameObject("GTAMinimapUI");
                minimapObj.transform.SetParent(uiCanvas.transform);
                
                RectTransform rect = minimapObj.AddComponent<RectTransform>();
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.zero;
                rect.pivot = Vector2.zero;
                rect.anchoredPosition = new Vector2(20, 20);
                rect.sizeDelta = new Vector2(220, 260);
                
                minimapUI = minimapObj.AddComponent<GTAMinimapUI>();
                
                // Set player reference
                if (playerObject != null)
                {
                    minimapUI.SetPlayer(playerObject.transform);
                }
                
                // Find colossus and set as target
                ColossusEnemy colossus = FindObjectOfType<ColossusEnemy>();
                if (colossus != null)
                {
                    minimapUI.SetColossusTarget(colossus.transform);
                }
                
                Debug.Log("🗺️ GTA SA-style Minimap created");
            }
        }
        
        // Create Inventory UI (Minecraft style)
        if (createInventoryUI)
        {
            MinecraftInventoryUI inventoryUI = FindObjectOfType<MinecraftInventoryUI>();
            if (inventoryUI == null)
            {
                GameObject inventoryObj = new GameObject("MinecraftInventoryUI");
                inventoryObj.transform.SetParent(uiCanvas.transform);
                
                RectTransform rect = inventoryObj.AddComponent<RectTransform>();
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = Vector2.zero;
                rect.offsetMax = Vector2.zero;
                
                inventoryUI = inventoryObj.AddComponent<MinecraftInventoryUI>();
                
                Debug.Log("🎒 Minecraft-style Inventory created (Press 'I' to open)");
            }
        }
        
        // Create Mobile Touch Controls
        if (createTouchControls)
        {
            MobileTouchControls touchControls = FindObjectOfType<MobileTouchControls>();
            if (touchControls == null)
            {
                bool isMobile = Application.platform == RuntimePlatform.Android ||
                               Application.platform == RuntimePlatform.IPhonePlayer;
                
                // Create touch controls (visible only on mobile by default)
                GameObject touchObj = new GameObject("MobileTouchControls");
                touchControls = touchObj.AddComponent<MobileTouchControls>();
                touchControls.enableTouchControls = true;
                touchControls.showOnDesktop = false; // Only show on mobile
                
                if (isMobile)
                {
                    Debug.Log("📱 Mobile Touch Controls created (joystick + buttons)");
                }
                else
                {
                    Debug.Log("📱 Mobile Touch Controls ready (hidden on desktop)");
                }
            }
        }
        
        Debug.Log("✅ UI systems setup complete!");
    }
}
