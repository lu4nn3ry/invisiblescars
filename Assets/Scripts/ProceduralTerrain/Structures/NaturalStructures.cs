using UnityEngine;

namespace ProceduralWorld.Structures
{
    /// <summary>
    /// Tipos de estruturas naturais que podem ser geradas
    /// </summary>
    public enum NaturalStructureType
    {
        // Árvores
        OakTree,            // Carvalho
        PineTree,           // Pinheiro
        BirchTree,          // Bétula
        PalmTree,           // Palmeira
        CherryTree,         // Cerejeira (estilo Genshin)
        WillowTree,         // Salgueiro
        DeadTree,           // Árvore morta
        GiantTree,          // Árvore gigante
        
        // Rochas
        SmallRock,          // Pedra pequena
        MediumRock,         // Pedra média
        LargeRock,          // Pedra grande
        RockFormation,      // Formação rochosa
        Boulder,            // Pedregulho
        Crystal,            // Cristal
        
        // Vegetação
        Bush,               // Arbusto
        FlowerPatch,        // Canteiro de flores
        GrassTuft,          // Tufo de grama
        Mushroom,           // Cogumelo
        GiantMushroom,      // Cogumelo gigante
        Fern,               // Samambaia
        Cactus,             // Cacto
        
        // Água
        Pond,               // Lagoa
        Waterfall,          // Cachoeira
        Spring,             // Nascente
        
        // Formações geológicas
        Cave,               // Caverna
        Cliff,              // Penhasco
        Arch,               // Arco natural
        Pillar,             // Pilar de pedra
        Canyon,             // Cânion
        
        // Especiais
        AncientRuins,       // Ruínas antigas
        Shrine,             // Santuário
        Totem               // Totem
    }
    
    /// <summary>
    /// Configuração de uma estrutura natural
    /// </summary>
    [System.Serializable]
    public class NaturalStructureData
    {
        public NaturalStructureType type;
        public string displayName;
        
        [Header("Spawning")]
        [Range(0, 1)] public float spawnChance = 0.1f;
        public float minSpacing = 5f;
        
        [Header("Size")]
        public Vector3 minSize = Vector3.one;
        public Vector3 maxSize = Vector3.one * 2f;
        
        [Header("Placement")]
        public float minHeight = 0f;
        public float maxHeight = 100f;
        public float maxSlope = 45f;
        
        [Header("Biome Preferences")]
        public Biomes.BiomeType[] preferredBiomes;
        public Biomes.BiomeType[] excludedBiomes;
        
        [Header("Visual")]
        public Color primaryColor = Color.white;
        public Color secondaryColor = Color.gray;
        public bool castShadows = true;
        
        public NaturalStructureData(NaturalStructureType structureType)
        {
            type = structureType;
            SetDefaults();
        }
        
        void SetDefaults()
        {
            switch (type)
            {
                // Árvores
                case NaturalStructureType.OakTree:
                    displayName = "Carvalho";
                    spawnChance = 0.15f;
                    minSize = new Vector3(1.5f, 4f, 1.5f);
                    maxSize = new Vector3(3f, 8f, 3f);
                    minSpacing = 4f;
                    primaryColor = new Color(0.4f, 0.25f, 0.1f); // Tronco
                    secondaryColor = new Color(0.3f, 0.5f, 0.2f); // Folhas
                    preferredBiomes = new[] { Biomes.BiomeType.TemperateForest, Biomes.BiomeType.Grassland };
                    break;
                    
                case NaturalStructureType.PineTree:
                    displayName = "Pinheiro";
                    spawnChance = 0.2f;
                    minSize = new Vector3(1f, 5f, 1f);
                    maxSize = new Vector3(2f, 12f, 2f);
                    minSpacing = 3f;
                    primaryColor = new Color(0.35f, 0.2f, 0.1f);
                    secondaryColor = new Color(0.15f, 0.35f, 0.15f);
                    preferredBiomes = new[] { Biomes.BiomeType.Taiga, Biomes.BiomeType.Alpine };
                    break;
                    
                case NaturalStructureType.PalmTree:
                    displayName = "Palmeira";
                    spawnChance = 0.1f;
                    minSize = new Vector3(0.8f, 4f, 0.8f);
                    maxSize = new Vector3(1.2f, 8f, 1.2f);
                    minSpacing = 5f;
                    primaryColor = new Color(0.5f, 0.35f, 0.2f);
                    secondaryColor = new Color(0.2f, 0.6f, 0.2f);
                    preferredBiomes = new[] { Biomes.BiomeType.TropicalForest, Biomes.BiomeType.CoastalWater, Biomes.BiomeType.Desert };
                    break;
                    
                case NaturalStructureType.CherryTree:
                    displayName = "Cerejeira";
                    spawnChance = 0.05f;
                    minSize = new Vector3(2f, 3f, 2f);
                    maxSize = new Vector3(4f, 6f, 4f);
                    minSpacing = 8f;
                    primaryColor = new Color(0.35f, 0.2f, 0.15f);
                    secondaryColor = new Color(1f, 0.7f, 0.8f); // Rosa
                    preferredBiomes = new[] { Biomes.BiomeType.TemperateForest, Biomes.BiomeType.Grassland };
                    break;
                    
                // Rochas
                case NaturalStructureType.SmallRock:
                    displayName = "Pedra Pequena";
                    spawnChance = 0.3f;
                    minSize = new Vector3(0.3f, 0.2f, 0.3f);
                    maxSize = new Vector3(0.8f, 0.5f, 0.8f);
                    minSpacing = 1f;
                    primaryColor = new Color(0.5f, 0.5f, 0.5f);
                    break;
                    
                case NaturalStructureType.LargeRock:
                    displayName = "Pedra Grande";
                    spawnChance = 0.05f;
                    minSize = new Vector3(2f, 1.5f, 2f);
                    maxSize = new Vector3(5f, 4f, 5f);
                    minSpacing = 10f;
                    primaryColor = new Color(0.45f, 0.45f, 0.5f);
                    preferredBiomes = new[] { Biomes.BiomeType.Alpine, Biomes.BiomeType.Tundra };
                    break;
                    
                case NaturalStructureType.Crystal:
                    displayName = "Cristal";
                    spawnChance = 0.01f;
                    minSize = new Vector3(0.5f, 1f, 0.5f);
                    maxSize = new Vector3(1.5f, 3f, 1.5f);
                    minSpacing = 20f;
                    primaryColor = new Color(0.7f, 0.9f, 1f);
                    secondaryColor = new Color(0.5f, 0.8f, 1f);
                    break;
                    
                // Vegetação
                case NaturalStructureType.Bush:
                    displayName = "Arbusto";
                    spawnChance = 0.25f;
                    minSize = new Vector3(0.5f, 0.4f, 0.5f);
                    maxSize = new Vector3(1.5f, 1.2f, 1.5f);
                    minSpacing = 2f;
                    primaryColor = new Color(0.25f, 0.45f, 0.2f);
                    break;
                    
                case NaturalStructureType.FlowerPatch:
                    displayName = "Flores";
                    spawnChance = 0.2f;
                    minSize = new Vector3(0.3f, 0.2f, 0.3f);
                    maxSize = new Vector3(1f, 0.5f, 1f);
                    minSpacing = 1.5f;
                    primaryColor = new Color(1f, 0.8f, 0.2f);
                    secondaryColor = new Color(1f, 0.3f, 0.4f);
                    preferredBiomes = new[] { Biomes.BiomeType.Grassland, Biomes.BiomeType.TemperateForest };
                    break;
                    
                case NaturalStructureType.Mushroom:
                    displayName = "Cogumelo";
                    spawnChance = 0.1f;
                    minSize = new Vector3(0.1f, 0.15f, 0.1f);
                    maxSize = new Vector3(0.3f, 0.4f, 0.3f);
                    minSpacing = 0.5f;
                    primaryColor = new Color(0.9f, 0.85f, 0.75f);
                    secondaryColor = new Color(0.8f, 0.2f, 0.2f);
                    preferredBiomes = new[] { Biomes.BiomeType.TropicalForest, Biomes.BiomeType.TemperateForest, Biomes.BiomeType.Swamp };
                    break;
                    
                case NaturalStructureType.Cactus:
                    displayName = "Cacto";
                    spawnChance = 0.08f;
                    minSize = new Vector3(0.4f, 1f, 0.4f);
                    maxSize = new Vector3(1f, 3f, 1f);
                    minSpacing = 4f;
                    primaryColor = new Color(0.3f, 0.5f, 0.25f);
                    preferredBiomes = new[] { Biomes.BiomeType.Desert };
                    excludedBiomes = new[] { Biomes.BiomeType.Taiga, Biomes.BiomeType.Tundra, Biomes.BiomeType.Ocean };
                    break;
                    
                // Formações
                case NaturalStructureType.Cave:
                    displayName = "Caverna";
                    spawnChance = 0.02f;
                    minSize = new Vector3(5f, 4f, 8f);
                    maxSize = new Vector3(15f, 10f, 20f);
                    minSpacing = 50f;
                    maxSlope = 60f;
                    primaryColor = new Color(0.3f, 0.3f, 0.35f);
                    preferredBiomes = new[] { Biomes.BiomeType.Alpine, Biomes.BiomeType.TemperateForest };
                    break;
                    
                case NaturalStructureType.Shrine:
                    displayName = "Santuário";
                    spawnChance = 0.005f;
                    minSize = new Vector3(2f, 3f, 2f);
                    maxSize = new Vector3(4f, 5f, 4f);
                    minSpacing = 100f;
                    primaryColor = new Color(0.8f, 0.8f, 0.85f);
                    secondaryColor = new Color(0.3f, 0.5f, 0.4f);
                    break;
                    
                default:
                    displayName = type.ToString();
                    spawnChance = 0.1f;
                    minSize = Vector3.one;
                    maxSize = Vector3.one * 2f;
                    break;
            }
        }
        
        /// <summary>
        /// Verifica se esta estrutura pode spawnar em um bioma
        /// </summary>
        public bool CanSpawnInBiome(Biomes.BiomeType biome)
        {
            // Verifica exclusões
            if (excludedBiomes != null)
            {
                foreach (var excluded in excludedBiomes)
                {
                    if (excluded == biome) return false;
                }
            }
            
            // Se não tem preferências, pode spawnar em qualquer lugar
            if (preferredBiomes == null || preferredBiomes.Length == 0)
                return true;
            
            // Verifica preferências
            foreach (var preferred in preferredBiomes)
            {
                if (preferred == biome) return true;
            }
            
            // Pode spawnar fora de biomas preferidos com menor chance
            return Random.value < 0.2f;
        }
    }
}
