using UnityEngine;

namespace ProceduralWorld.Biomes
{
    /// <summary>
    /// Gerencia a seleção e transição de biomas baseado em coordenadas do mundo
    /// Usa mapas de ruído para determinar temperatura e umidade
    /// </summary>
    public class BiomeManager : MonoBehaviour
    {
        public static BiomeManager Instance { get; private set; }
        
        [Header("World Settings")]
        public int worldSeed = 12345;
        
        [Header("Biome Generation")]
        [Range(0.001f, 0.1f)] public float temperatureScale = 0.025f;  // Maior = biomas mudam mais rápido
        [Range(0.001f, 0.1f)] public float humidityScale = 0.03f;      // Maior = biomas mudam mais rápido
        [Range(0.001f, 0.1f)] public float elevationScale = 0.015f;    // Maior = variação de elevação mais frequente
        
        [Header("Biome Blending")]
        [Range(0, 20)] public float blendRadius = 4f;  // Menor = transições mais rápidas entre biomas
        
        // Cache de biomas disponíveis
        private BiomeData[] allBiomes;
        
        // Offsets para os mapas de ruído
        private float tempOffsetX, tempOffsetY;
        private float humidOffsetX, humidOffsetY;
        private float elevOffsetX, elevOffsetY;
        
        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                InitializeBiomes();
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        void InitializeBiomes()
        {
            // Inicializa offsets de ruído baseados na seed
            Random.InitState(worldSeed);
            tempOffsetX = Random.Range(-10000f, 10000f);
            tempOffsetY = Random.Range(-10000f, 10000f);
            humidOffsetX = Random.Range(-10000f, 10000f);
            humidOffsetY = Random.Range(-10000f, 10000f);
            elevOffsetX = Random.Range(-10000f, 10000f);
            elevOffsetY = Random.Range(-10000f, 10000f);
            
            // Cria dados para todos os biomas terrestres principais
            allBiomes = new BiomeData[]
            {
                new BiomeData(BiomeType.TropicalForest),
                new BiomeData(BiomeType.TemperateForest),
                new BiomeData(BiomeType.Taiga),
                new BiomeData(BiomeType.Savanna),
                new BiomeData(BiomeType.Grassland),
                new BiomeData(BiomeType.Desert),
                new BiomeData(BiomeType.Tundra),
                new BiomeData(BiomeType.Alpine),
                new BiomeData(BiomeType.Swamp),
                new BiomeData(BiomeType.Ocean),
                new BiomeData(BiomeType.CoastalWater),
                new BiomeData(BiomeType.Mangrove)
            };
        }
        
        /// <summary>
        /// Obtém a temperatura em uma posição do mundo (0-1)
        /// </summary>
        public float GetTemperature(float worldX, float worldZ)
        {
            float noise = Mathf.PerlinNoise(
                (worldX + tempOffsetX) * temperatureScale,
                (worldZ + tempOffsetY) * temperatureScale
            );
            return Mathf.Clamp01(noise);
        }
        
        /// <summary>
        /// Obtém a umidade em uma posição do mundo (0-1)
        /// </summary>
        public float GetHumidity(float worldX, float worldZ)
        {
            float noise = Mathf.PerlinNoise(
                (worldX + humidOffsetX) * humidityScale,
                (worldZ + humidOffsetY) * humidityScale
            );
            return Mathf.Clamp01(noise);
        }
        
        /// <summary>
        /// Obtém o fator de elevação em uma posição (para biomas alpinos)
        /// </summary>
        public float GetElevationFactor(float worldX, float worldZ)
        {
            float noise = Mathf.PerlinNoise(
                (worldX + elevOffsetX) * elevationScale,
                (worldZ + elevOffsetY) * elevationScale
            );
            return Mathf.Clamp01(noise);
        }
        
        /// <summary>
        /// Determina o bioma para uma posição específica do mundo
        /// </summary>
        public BiomeData GetBiome(float worldX, float worldZ, float height)
        {
            float temp = GetTemperature(worldX, worldZ);
            float humid = GetHumidity(worldX, worldZ);
            float elev = GetElevationFactor(worldX, worldZ);
            
            // Se a altura é muito baixa, é água
            if (height < 2f)
            {
                if (humid > 0.8f && temp > 0.5f)
                    return GetBiomeData(BiomeType.Mangrove);
                return GetBiomeData(BiomeType.Ocean);
            }
            
            if (height < 5f)
            {
                return GetBiomeData(BiomeType.CoastalWater);
            }
            
            // Áreas pantanosas (baixa altura + alta umidade)
            if (height < 10f && humid > 0.8f && temp > 0.4f)
            {
                return GetBiomeData(BiomeType.Swamp);
            }
            
            // Montanhas altas
            if (height > 40f || elev > 0.85f)
            {
                return GetBiomeData(BiomeType.Alpine);
            }
            
            // Seleção baseada em temperatura e umidade
            BiomeData bestBiome = null;
            float bestScore = float.MaxValue;
            
            foreach (var biome in allBiomes)
            {
                // Pula biomas aquáticos para terreno alto
                if (biome.hasWater && height > 10f) continue;
                
                // Verifica se está dentro dos limites do bioma
                if (temp < biome.minTemperature || temp > biome.maxTemperature) continue;
                if (humid < biome.minHumidity || humid > biome.maxHumidity) continue;
                
                // Calcula pontuação (distância do centro do range)
                float tempCenter = (biome.minTemperature + biome.maxTemperature) / 2f;
                float humidCenter = (biome.minHumidity + biome.maxHumidity) / 2f;
                float score = Mathf.Abs(temp - tempCenter) + Mathf.Abs(humid - humidCenter);
                
                if (score < bestScore)
                {
                    bestScore = score;
                    bestBiome = biome;
                }
            }
            
            return bestBiome ?? GetBiomeData(BiomeType.Grassland);
        }
        
        /// <summary>
        /// Obtém dados de um bioma específico
        /// </summary>
        public BiomeData GetBiomeData(BiomeType type)
        {
            if (allBiomes == null) InitializeBiomes();
            
            foreach (var biome in allBiomes)
            {
                if (biome.type == type) return biome;
            }
            return new BiomeData(type);
        }
        
        /// <summary>
        /// Calcula a cor do terreno para uma posição, misturando biomas vizinhos
        /// </summary>
        public Color GetBlendedTerrainColor(float worldX, float worldZ, float height, float steepness)
        {
            BiomeData biome = GetBiome(worldX, worldZ, height);
            
            // Cor base (mistura entre groundColor1 e groundColor2 baseado em ruído)
            float colorNoise = Mathf.PerlinNoise(worldX * 0.1f, worldZ * 0.1f);
            Color baseColor = Color.Lerp(biome.groundColor1, biome.groundColor2, colorNoise);
            
            // Se é muito íngreme, usa cor de penhasco
            if (steepness > 0.6f)
            {
                baseColor = Color.Lerp(baseColor, biome.cliffColor, (steepness - 0.6f) * 2.5f);
            }
            
            // Adiciona neve se o bioma tem neve e altura é suficiente
            if (biome.hasSnow && height > 35f)
            {
                float snowAmount = Mathf.Clamp01((height - 35f) / 10f);
                baseColor = Color.Lerp(baseColor, Color.white * 0.95f, snowAmount);
            }
            
            return baseColor;
        }
        
        /// <summary>
        /// Obtém a densidade de vegetação para uma posição
        /// </summary>
        public void GetVegetationDensity(float worldX, float worldZ, float height,
            out float treeDensity, out float grassDensity, out float flowerDensity, out float rockDensity)
        {
            BiomeData biome = GetBiome(worldX, worldZ, height);
            
            // Variação local usando ruído
            float variation = Mathf.PerlinNoise(worldX * 0.05f, worldZ * 0.05f);
            
            treeDensity = biome.treeDensity * (0.5f + variation);
            grassDensity = biome.grassDensity * (0.5f + variation);
            flowerDensity = biome.flowerDensity * (0.5f + variation);
            rockDensity = biome.rockDensity * (0.5f + variation);
        }
        
        /// <summary>
        /// Obtém a altura base do terreno para um bioma
        /// </summary>
        public float GetBiomeBaseHeight(float worldX, float worldZ)
        {
            float temp = GetTemperature(worldX, worldZ);
            float humid = GetHumidity(worldX, worldZ);
            float elev = GetElevationFactor(worldX, worldZ);
            
            // Oceano e costa são baixos
            if (temp > 0.3f && humid > 0.6f && elev < 0.3f)
                return 0f;
            
            // Montanhas são altas
            if (elev > 0.7f)
                return 25f + (elev - 0.7f) * 100f;
            
            // Resto é intermediário
            return 8f + elev * 15f;
        }
        
        /// <summary>
        /// Modifica o ruído do terreno baseado no bioma
        /// </summary>
        public float ModifyTerrainNoise(float baseNoise, float worldX, float worldZ)
        {
            BiomeData biome = GetBiome(worldX, worldZ, baseNoise * 50f);
            
            float biomeHeight = biome.minHeight + (baseNoise * biome.heightVariation);
            
            // Mistura entre altura base do ruído e altura do bioma
            return Mathf.Lerp(baseNoise * 50f, biomeHeight, 0.6f);
        }
    }
}
