using UnityEngine;
using ProceduralWorld.Biomes;

/// <summary>
/// Procedural World Spawner - Spawns animals, trees, and carts based on biome and terrain
/// Integrates with chunk generation system
/// </summary>
public class ProceduralWorldSpawner : MonoBehaviour
{
    [Header("Animal Spawning - Large Scale")]
    public bool spawnAnimals = true;
    public float animalDensity = 0.08f; // 8 animais por 100m² em média
    public float minDistanceBetweenAnimals = 8f;
    
    [Header("Coconut Trees - Coastal Areas")]
    public bool spawnCoconutTrees = true;
    public float coconutTreeDensity = 0.04f; // 4 árvores por 100m² perto da água
    public float waterProximityMin = 2f;
    public float waterProximityMax = 20f;
    
    [Header("Horse Carts - Roads")]
    public bool spawnHorseCarts = true;
    public float cartSpawnChance = 0.15f; // 15% chance por chunk (~256m²)
    
    [Header("References")]
    public ProceduralTerrainGenerator terrain;
    public BiomeManager biomeManager;
    
    private System.Random rng;
    private int worldSeed;
    
    void Start()
    {
        if (terrain == null)
            terrain = GetComponent<ProceduralTerrainGenerator>();
        
        if (biomeManager == null)
            biomeManager = FindObjectOfType<BiomeManager>();
        
        worldSeed = terrain != null ? terrain.worldSeed : 12345;
        rng = new System.Random(worldSeed);
    }
    
    /// <summary>
    /// Spawns content in a chunk based on biome and terrain
    /// Called by terrain generator when chunk is created
    /// </summary>
    public void SpawnInChunk(Vector2Int chunkCoord, GameObject chunkObject)
    {
        int chunkSeed = GetChunkSeed(chunkCoord);
        System.Random chunkRng = new System.Random(chunkSeed);
        
        float chunkWorldX = chunkCoord.x * 16f;
        float chunkWorldZ = chunkCoord.y * 16f;
        
        // Spawn animals based on biome
        if (spawnAnimals)
        {
            SpawnAnimalsInChunk(chunkWorldX, chunkWorldZ, chunkRng);
        }
        
        // Spawn coconut trees near water
        if (spawnCoconutTrees)
        {
            SpawnCoconutTreesInChunk(chunkWorldX, chunkWorldZ, chunkRng);
        }
        
        // Spawn horse carts on roads/flat areas
        if (spawnHorseCarts && chunkRng.NextDouble() < cartSpawnChance)
        {
            SpawnHorseCartInChunk(chunkWorldX, chunkWorldZ, chunkRng);
        }
    }
    
    void SpawnAnimalsInChunk(float chunkX, float chunkZ, System.Random chunkRng)
    {
        if (terrain == null || biomeManager == null) return;
        
        // Sample biome at chunk center
        Vector3 centerPos = new Vector3(chunkX + 8f, 0, chunkZ + 8f);
        float height = terrain.GetHeightAtPosition(centerPos.x, centerPos.z);
        BiomeData biome = biomeManager.GetBiome(centerPos.x, centerPos.z, height);
        
        // Different biomes have different animal spawn rates
        float biomeModifier = GetAnimalSpawnModifier(biome);
        if (biomeModifier <= 0) return;
        
        int animalCount = Mathf.RoundToInt(animalDensity * biomeModifier * chunkRng.Next(0, 5));
        
        for (int i = 0; i < animalCount; i++)
        {
            // Random position within chunk
            float x = chunkX + (float)chunkRng.NextDouble() * 16f;
            float z = chunkZ + (float)chunkRng.NextDouble() * 16f;
            
            height = terrain.GetHeightAtPosition(x, z);
            
            // Don't spawn in water or too steep terrain
            if (height < terrain.waterLevel + 1f) continue;
            if (GetTerrainSteepness(x, z) > 30f) continue;
            
            Vector3 spawnPos = new Vector3(x, height + 0.5f, z);
            
            // Check distance to other animals (simple optimization)
            if (!IsPositionValid(spawnPos, minDistanceBetweenAnimals, "Animal")) continue;
            
            SpawnAnimal(spawnPos, biome, chunkRng);
        }
    }
    
    void SpawnCoconutTreesInChunk(float chunkX, float chunkZ, System.Random chunkRng)
    {
        if (terrain == null) return;
        
        int treeAttempts = Mathf.RoundToInt(coconutTreeDensity * 16f * 16f);
        
        for (int i = 0; i < treeAttempts; i++)
        {
            float x = chunkX + (float)chunkRng.NextDouble() * 16f;
            float z = chunkZ + (float)chunkRng.NextDouble() * 16f;
            
            float height = terrain.GetHeightAtPosition(x, z);
            float distanceToWater = Mathf.Abs(height - terrain.waterLevel);
            
            // Only spawn near water
            if (distanceToWater < waterProximityMin || distanceToWater > waterProximityMax) continue;
            if (height < terrain.waterLevel) continue; // Not in water
            
            // Check if on beach/sand
            BiomeData biome = biomeManager?.GetBiome(x, z, height);
            if (biome != null && biome.type != BiomeType.CoastalWater && biome.type != BiomeType.Ocean) continue;
            
            Vector3 spawnPos = new Vector3(x, height, z);
            
            // Check spacing
            if (!IsPositionValid(spawnPos, 8f, "CoconutTree")) continue;
            
            SpawnCoconutTree(spawnPos, chunkRng);
        }
    }
    
    void SpawnHorseCartInChunk(float chunkX, float chunkZ, System.Random chunkRng)
    {
        if (terrain == null) return;
        
        // Try to spawn on flat areas (potential roads)
        for (int attempts = 0; attempts < 5; attempts++)
        {
            float x = chunkX + (float)chunkRng.NextDouble() * 16f;
            float z = chunkZ + (float)chunkRng.NextDouble() * 16f;
            
            float height = terrain.GetHeightAtPosition(x, z);
            float steepness = GetTerrainSteepness(x, z);
            
            // Flat ground only
            if (steepness > 15f) continue;
            if (height < terrain.waterLevel + 2f) continue;
            
            Vector3 spawnPos = new Vector3(x, height + 0.5f, z);
            
            // Check spacing from other carts
            if (!IsPositionValid(spawnPos, 30f, "HorseCart")) continue;
            
            SpawnHorseCart(spawnPos, chunkRng);
            break; // One cart per chunk max
        }
    }
    
    float GetAnimalSpawnModifier(BiomeData biome)
    {
        if (biome == null) return 1f;
        
        switch (biome.type)
        {
            case BiomeType.Grassland:
                return 2.5f; // Lots of animals
            case BiomeType.TemperateForest:
            case BiomeType.TropicalForest:
                return 1.5f; // Some animals
            case BiomeType.Savanna:
                return 2.0f; // Many animals
            case BiomeType.Tundra:
                return 0.8f; // Few animals
            case BiomeType.Desert:
            case BiomeType.CoastalWater:
                return 0.3f; // Very few
            case BiomeType.Alpine:
            case BiomeType.Frozen:
                return 0.5f; // Rare
            default:
                return 1f;
        }
    }
    
    AnimalMob.AnimalType GetBiomeAnimalType(BiomeData biome, System.Random rng)
    {
        if (biome == null) return (AnimalMob.AnimalType)rng.Next(0, 6);
        
        // Biome-specific animals
        switch (biome.type)
        {
            case BiomeType.Grassland:
                // Cows, horses, sheep common
                int plains = rng.Next(0, 10);
                if (plains < 3) return AnimalMob.AnimalType.Cow;
                if (plains < 6) return AnimalMob.AnimalType.Horse;
                if (plains < 9) return AnimalMob.AnimalType.Sheep;
                return AnimalMob.AnimalType.Chicken;
                
            case BiomeType.TemperateForest:
            case BiomeType.TropicalForest:
                // Rabbits, pigs, chickens
                int forest = rng.Next(0, 10);
                if (forest < 4) return AnimalMob.AnimalType.Rabbit;
                if (forest < 7) return AnimalMob.AnimalType.Pig;
                return AnimalMob.AnimalType.Chicken;
                
            case BiomeType.Savanna:
                // Horses, cows
                return rng.Next(0, 2) == 0 ? AnimalMob.AnimalType.Horse : AnimalMob.AnimalType.Cow;
                
            case BiomeType.Tundra:
            case BiomeType.Frozen:
                // Mostly rabbits, some sheep
                return rng.Next(0, 3) == 0 ? AnimalMob.AnimalType.Sheep : AnimalMob.AnimalType.Rabbit;
                
            case BiomeType.Desert:
                // Rare animals - chickens, rabbits
                return rng.Next(0, 2) == 0 ? AnimalMob.AnimalType.Chicken : AnimalMob.AnimalType.Rabbit;
                
            default:
                return (AnimalMob.AnimalType)rng.Next(0, 6);
        }
    }
    
    void SpawnAnimal(Vector3 position, BiomeData biome, System.Random rng)
    {
        GameObject animalObj = new GameObject($"Animal_{position.x:F0}_{position.z:F0}");
        animalObj.transform.position = position;
        
        AnimalMob animal = animalObj.AddComponent<AnimalMob>();
        animal.animalType = GetBiomeAnimalType(biome, rng);
        animal.wanderRadius = (float)(rng.NextDouble() * 10 + 10);
        animal.moveSpeed = (float)(rng.NextDouble() * 1 + 1.5);
    }
    
    void SpawnCoconutTree(Vector3 position, System.Random rng)
    {
        GameObject treeObj = new GameObject($"CoconutTree_{position.x:F0}_{position.z:F0}");
        treeObj.transform.position = position;
        treeObj.transform.rotation = Quaternion.Euler(0, (float)rng.NextDouble() * 360f, 0);
        
        CoconutTree tree = treeObj.AddComponent<CoconutTree>();
        tree.height = (float)(rng.NextDouble() * 3 + 6);
        tree.leafCount = rng.Next(5, 8);
        tree.coconutCount = rng.Next(2, 5);
    }
    
    void SpawnHorseCart(Vector3 position, System.Random rng)
    {
        GameObject cartObj = new GameObject($"HorseCart_{position.x:F0}_{position.z:F0}");
        cartObj.transform.position = position;
        cartObj.transform.rotation = Quaternion.Euler(0, (float)rng.NextDouble() * 360f, 0);
        
        HorseCart cart = cartObj.AddComponent<HorseCart>();
        cart.moveSpeed = (float)(rng.NextDouble() * 1 + 2.5);
        cart.loopPath = true;
        
        // Create waypoints
        CreateCartWaypoints(cart, rng);
    }
    
    void CreateCartWaypoints(HorseCart cart, System.Random rng)
    {
        int waypointCount = 6;
        cart.waypoints = new Transform[waypointCount];
        
        GameObject pathObj = new GameObject($"Path_{cart.name}");
        pathObj.transform.SetParent(cart.transform.parent);
        
        Vector3 center = cart.transform.position;
        float radius = (float)(rng.NextDouble() * 15 + 25);
        
        for (int i = 0; i < waypointCount; i++)
        {
            float angle = (360f / waypointCount) * i * Mathf.Deg2Rad;
            Vector3 offset = new Vector3(
                Mathf.Cos(angle) * radius,
                0,
                Mathf.Sin(angle) * radius
            );
            
            Vector3 wpPos = center + offset;
            
            if (terrain != null)
            {
                float height = terrain.GetHeightAtPosition(wpPos.x, wpPos.z);
                wpPos.y = height;
            }
            
            GameObject wp = new GameObject($"WP{i}");
            wp.transform.SetParent(pathObj.transform);
            wp.transform.position = wpPos;
            cart.waypoints[i] = wp.transform;
        }
    }
    
    float GetTerrainSteepness(float x, float z)
    {
        if (terrain == null) return 0f;
        
        float centerHeight = terrain.GetHeightAtPosition(x, z);
        float rightHeight = terrain.GetHeightAtPosition(x + 1f, z);
        float frontHeight = terrain.GetHeightAtPosition(x, z + 1f);
        
        float dx = Mathf.Abs(rightHeight - centerHeight);
        float dz = Mathf.Abs(frontHeight - centerHeight);
        
        return Mathf.Atan(Mathf.Max(dx, dz)) * Mathf.Rad2Deg;
    }
    
    bool IsPositionValid(Vector3 position, float minDistance, string tag)
    {
        Collider[] nearby = Physics.OverlapSphere(position, minDistance);
        foreach (var col in nearby)
        {
            if (col.CompareTag(tag) || col.name.Contains(tag))
                return false;
        }
        return true;
    }
    
    int GetChunkSeed(Vector2Int chunkCoord)
    {
        // Generate unique seed for each chunk
        return worldSeed ^ (chunkCoord.x * 73856093) ^ (chunkCoord.y * 19349663);
    }
}
