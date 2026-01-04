using UnityEngine;

namespace ProceduralWorld.Biomes
{
    /// <summary>
    /// Tipos de biomas disponíveis no mundo
    /// Baseado em biomas reais terrestres e aquáticos
    /// </summary>
    public enum BiomeType
    {
        // Biomas Terrestres
        TropicalForest,     // Floresta Tropical (Amazônia, Congo)
        TemperateForest,    // Floresta Temperada (Europa, Sul do Brasil)
        Taiga,              // Floresta Boreal (Canadá, Sibéria)
        Savanna,            // Savana (África, Cerrado)
        Grassland,          // Campos/Pradarias (Pampas)
        Desert,             // Deserto (Saara, Atacama)
        Tundra,             // Tundra (Ártico)
        Alpine,             // Alpino (Andes, Himalaia)
        
        // Biomas Aquáticos
        Ocean,              // Oceano profundo
        CoastalWater,       // Água costeira/rasa
        River,              // Rio
        Lake,               // Lago
        Mangrove,           // Manguezal
        Swamp,              // Pântano
        CoralReef,          // Recife de coral
        
        // Biomas Especiais
        Volcanic,           // Vulcânico
        Frozen,             // Congelado
        Mushroom,           // Cogumelos (fantasia)
        Crystal             // Cristal (fantasia)
    }
    
    /// <summary>
    /// Dados de configuração de um bioma
    /// </summary>
    [System.Serializable]
    public class BiomeData
    {
        public BiomeType type;
        public string displayName;
        
        [Header("Terrain")]
        public float minHeight = 0f;
        public float maxHeight = 30f;
        public float heightVariation = 10f;
        
        [Header("Colors")]
        public Color groundColor1;
        public Color groundColor2;
        public Color cliffColor;
        
        [Header("Climate Requirements")]
        [Range(0, 1)] public float minTemperature = 0f;
        [Range(0, 1)] public float maxTemperature = 1f;
        [Range(0, 1)] public float minHumidity = 0f;
        [Range(0, 1)] public float maxHumidity = 1f;
        
        [Header("Vegetation")]
        [Range(0, 1)] public float treeDensity = 0.1f;
        [Range(0, 1)] public float grassDensity = 0.5f;
        [Range(0, 1)] public float flowerDensity = 0.1f;
        [Range(0, 1)] public float rockDensity = 0.05f;
        
        [Header("Features")]
        public bool hasWater = false;
        public bool hasSnow = false;
        public bool hasSand = false;
        
        public BiomeData(BiomeType biomeType)
        {
            type = biomeType;
            SetDefaults();
        }
        
        void SetDefaults()
        {
            switch (type)
            {
                case BiomeType.TropicalForest:
                    displayName = "Floresta Tropical";
                    groundColor1 = new Color(0.2f, 0.5f, 0.15f);
                    groundColor2 = new Color(0.25f, 0.45f, 0.2f);
                    cliffColor = new Color(0.4f, 0.35f, 0.25f);
                    minTemperature = 0.7f; maxTemperature = 1f;
                    minHumidity = 0.7f; maxHumidity = 1f;
                    treeDensity = 0.4f; grassDensity = 0.6f;
                    flowerDensity = 0.15f; heightVariation = 15f;
                    break;
                    
                case BiomeType.TemperateForest:
                    displayName = "Floresta Temperada";
                    groundColor1 = new Color(0.35f, 0.55f, 0.25f);
                    groundColor2 = new Color(0.4f, 0.5f, 0.3f);
                    cliffColor = new Color(0.45f, 0.4f, 0.35f);
                    minTemperature = 0.3f; maxTemperature = 0.7f;
                    minHumidity = 0.4f; maxHumidity = 0.8f;
                    treeDensity = 0.25f; grassDensity = 0.5f;
                    flowerDensity = 0.12f; heightVariation = 20f;
                    break;
                    
                case BiomeType.Taiga:
                    displayName = "Taiga";
                    groundColor1 = new Color(0.3f, 0.4f, 0.3f);
                    groundColor2 = new Color(0.25f, 0.35f, 0.25f);
                    cliffColor = new Color(0.5f, 0.5f, 0.55f);
                    minTemperature = 0.1f; maxTemperature = 0.4f;
                    minHumidity = 0.3f; maxHumidity = 0.6f;
                    treeDensity = 0.3f; grassDensity = 0.2f;
                    flowerDensity = 0.02f; hasSnow = true;
                    heightVariation = 25f;
                    break;
                    
                case BiomeType.Savanna:
                    displayName = "Savana";
                    groundColor1 = new Color(0.7f, 0.6f, 0.35f);
                    groundColor2 = new Color(0.6f, 0.55f, 0.3f);
                    cliffColor = new Color(0.55f, 0.45f, 0.35f);
                    minTemperature = 0.6f; maxTemperature = 0.9f;
                    minHumidity = 0.2f; maxHumidity = 0.5f;
                    treeDensity = 0.05f; grassDensity = 0.7f;
                    flowerDensity = 0.05f; heightVariation = 8f;
                    break;
                    
                case BiomeType.Grassland:
                    displayName = "Pradaria";
                    groundColor1 = new Color(0.5f, 0.65f, 0.3f);
                    groundColor2 = new Color(0.55f, 0.6f, 0.35f);
                    cliffColor = new Color(0.5f, 0.45f, 0.35f);
                    minTemperature = 0.3f; maxTemperature = 0.7f;
                    minHumidity = 0.3f; maxHumidity = 0.5f;
                    treeDensity = 0.02f; grassDensity = 0.8f;
                    flowerDensity = 0.1f; heightVariation = 5f;
                    break;
                    
                case BiomeType.Desert:
                    displayName = "Deserto";
                    groundColor1 = new Color(0.9f, 0.8f, 0.6f);
                    groundColor2 = new Color(0.85f, 0.75f, 0.55f);
                    cliffColor = new Color(0.7f, 0.6f, 0.5f);
                    minTemperature = 0.7f; maxTemperature = 1f;
                    minHumidity = 0f; maxHumidity = 0.2f;
                    treeDensity = 0.005f; grassDensity = 0.02f;
                    flowerDensity = 0.01f; rockDensity = 0.08f;
                    hasSand = true; heightVariation = 12f;
                    break;
                    
                case BiomeType.Tundra:
                    displayName = "Tundra";
                    groundColor1 = new Color(0.7f, 0.75f, 0.7f);
                    groundColor2 = new Color(0.6f, 0.65f, 0.6f);
                    cliffColor = new Color(0.5f, 0.55f, 0.6f);
                    minTemperature = 0f; maxTemperature = 0.2f;
                    minHumidity = 0.2f; maxHumidity = 0.5f;
                    treeDensity = 0f; grassDensity = 0.15f;
                    flowerDensity = 0.02f; hasSnow = true;
                    heightVariation = 3f;
                    break;
                    
                case BiomeType.Alpine:
                    displayName = "Alpino";
                    groundColor1 = new Color(0.5f, 0.55f, 0.5f);
                    groundColor2 = new Color(0.6f, 0.6f, 0.55f);
                    cliffColor = new Color(0.4f, 0.42f, 0.45f);
                    minTemperature = 0f; maxTemperature = 0.3f;
                    minHumidity = 0.3f; maxHumidity = 0.7f;
                    treeDensity = 0.1f; grassDensity = 0.3f;
                    rockDensity = 0.15f; hasSnow = true;
                    minHeight = 25f; heightVariation = 35f;
                    break;
                    
                case BiomeType.Ocean:
                    displayName = "Oceano";
                    groundColor1 = new Color(0.1f, 0.3f, 0.5f);
                    groundColor2 = new Color(0.15f, 0.35f, 0.55f);
                    cliffColor = groundColor1;
                    hasWater = true;
                    maxHeight = 5f; heightVariation = 2f;
                    break;
                    
                case BiomeType.CoastalWater:
                    displayName = "Costa";
                    groundColor1 = new Color(0.2f, 0.5f, 0.6f);
                    groundColor2 = new Color(0.25f, 0.55f, 0.65f);
                    cliffColor = new Color(0.9f, 0.85f, 0.7f);
                    hasWater = true; hasSand = true;
                    maxHeight = 8f; heightVariation = 5f;
                    break;
                    
                case BiomeType.Swamp:
                    displayName = "Pântano";
                    groundColor1 = new Color(0.3f, 0.35f, 0.2f);
                    groundColor2 = new Color(0.25f, 0.3f, 0.18f);
                    cliffColor = new Color(0.35f, 0.3f, 0.2f);
                    minTemperature = 0.4f; maxTemperature = 0.8f;
                    minHumidity = 0.8f; maxHumidity = 1f;
                    treeDensity = 0.15f; grassDensity = 0.4f;
                    hasWater = true; heightVariation = 3f;
                    break;
                    
                case BiomeType.Mangrove:
                    displayName = "Manguezal";
                    groundColor1 = new Color(0.35f, 0.4f, 0.25f);
                    groundColor2 = new Color(0.3f, 0.35f, 0.2f);
                    cliffColor = new Color(0.4f, 0.35f, 0.25f);
                    minTemperature = 0.6f; maxTemperature = 0.9f;
                    minHumidity = 0.7f; maxHumidity = 1f;
                    treeDensity = 0.25f; hasWater = true;
                    heightVariation = 4f;
                    break;
                    
                default:
                    displayName = type.ToString();
                    groundColor1 = new Color(0.4f, 0.6f, 0.3f);
                    groundColor2 = new Color(0.35f, 0.55f, 0.25f);
                    cliffColor = new Color(0.5f, 0.5f, 0.5f);
                    break;
            }
        }
    }
}
