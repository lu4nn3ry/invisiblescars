using UnityEngine;

namespace ProceduralWorld.Buildings
{
    /// <summary>
    /// Tipos de edifícios que podem ser gerados
    /// </summary>
    public enum BuildingType
    {
        // Residências
        SmallHouse,         // Casa pequena
        MediumHouse,        // Casa média
        LargeHouse,         // Casa grande
        Mansion,            // Mansão
        Cottage,            // Chalé
        Cabin,              // Cabana
        Hut,                // Cabana simples
        Tent,               // Tenda
        
        // Comércios
        Shop,               // Loja
        Inn,                // Estalagem
        Tavern,             // Taverna
        Market,             // Mercado
        Blacksmith,         // Ferreiro
        Bakery,             // Padaria
        Apothecary,         // Boticário
        
        // Serviços
        WaterWell,          // Poço
        Windmill,           // Moinho de vento
        WaterMill,          // Moinho d'água
        Barn,               // Celeiro
        Silo,               // Silo
        Stable,             // Estábulo
        
        // Religiosos
        Church,             // Igreja
        Temple,             // Templo
        Shrine,             // Santuário pequeno
        Cathedral,          // Catedral
        Monastery,          // Mosteiro
        
        // Governamentais
        TownHall,           // Prefeitura
        Courthouse,         // Tribunal
        Prison,             // Prisão
        Barracks,           // Quartel
        
        // Defesa
        WatchTower,         // Torre de vigia
        Fortress,           // Fortaleza
        Castle,             // Castelo
        Palace,             // Palácio
        CastleWall,         // Muro de castelo
        CastleTower,        // Torre de castelo
        Gate,               // Portão
        
        // Especiais
        Library,            // Biblioteca
        Academy,            // Academia
        Observatory,        // Observatório
        Lighthouse,         // Farol
        Bridge,             // Ponte
        Fountain,           // Fonte
        Statue,             // Estátua
        Monument,           // Monumento
        Storage,            // Armazém
        Ruins               // Ruínas
    }
    
    /// <summary>
    /// Estilo arquitetônico do edifício
    /// </summary>
    public enum ArchitecturalStyle
    {
        Medieval,           // Medieval europeu
        Asian,              // Asiático (Genshin Liyue)
        Nordic,             // Nórdico/Viking
        Desert,             // Deserto/Árabe
        Tropical,           // Tropical
        Modern,             // Moderno
        Elven,              // Élfico
        Dwarven,            // Anão
        Rustic              // Rústico
    }
    
    /// <summary>
    /// Dados de configuração de um edifício
    /// </summary>
    [System.Serializable]
    public class BuildingData
    {
        public BuildingType type;
        public string displayName;
        public ArchitecturalStyle preferredStyle = ArchitecturalStyle.Medieval;
        
        [Header("Size")]
        public Vector3 minSize = new Vector3(4, 3, 4);
        public Vector3 maxSize = new Vector3(8, 6, 8);
        public int minFloors = 1;
        public int maxFloors = 2;
        
        [Header("Placement")]
        public float minSpacing = 5f;
        public float maxSlope = 15f;
        public bool requiresRoad = false;
        public bool requiresWater = false;
        
        [Header("Visual")]
        public Color wallColor = new Color(0.9f, 0.85f, 0.75f);
        public Color roofColor = new Color(0.6f, 0.3f, 0.2f);
        public Color trimColor = new Color(0.4f, 0.25f, 0.15f);
        public Color doorColor = new Color(0.3f, 0.2f, 0.15f);
        
        [Header("Generation")]
        public float spawnWeight = 1f;
        public int minPopulation = 0;      // População mínima da cidade para gerar
        public int maxPopulation = 10000;  // População máxima (acima disso não gera mais)
        
        public BuildingData(BuildingType buildingType)
        {
            type = buildingType;
            SetDefaults();
        }
        
        void SetDefaults()
        {
            switch (type)
            {
                // Residências
                case BuildingType.SmallHouse:
                    displayName = "Casa Pequena";
                    minSize = new Vector3(4, 3, 4);
                    maxSize = new Vector3(6, 4, 6);
                    spawnWeight = 3f;
                    break;
                    
                case BuildingType.MediumHouse:
                    displayName = "Casa Média";
                    minSize = new Vector3(6, 4, 6);
                    maxSize = new Vector3(10, 7, 10);
                    minFloors = 1; maxFloors = 2;
                    spawnWeight = 2f;
                    minPopulation = 50;
                    break;
                    
                case BuildingType.Mansion:
                    displayName = "Mansão";
                    minSize = new Vector3(15, 8, 15);
                    maxSize = new Vector3(25, 12, 25);
                    minFloors = 2; maxFloors = 3;
                    spawnWeight = 0.3f;
                    minPopulation = 500;
                    minSpacing = 20f;
                    break;
                    
                case BuildingType.Cottage:
                    displayName = "Chalé";
                    minSize = new Vector3(5, 4, 5);
                    maxSize = new Vector3(8, 6, 8);
                    roofColor = new Color(0.5f, 0.45f, 0.35f);
                    spawnWeight = 1.5f;
                    break;
                    
                case BuildingType.Hut:
                    displayName = "Cabana";
                    minSize = new Vector3(3, 2.5f, 3);
                    maxSize = new Vector3(5, 3.5f, 5);
                    wallColor = new Color(0.5f, 0.35f, 0.2f);
                    roofColor = new Color(0.6f, 0.55f, 0.4f);
                    spawnWeight = 2f;
                    maxPopulation = 200;
                    break;
                    
                // Comércios
                case BuildingType.Shop:
                    displayName = "Loja";
                    minSize = new Vector3(5, 4, 6);
                    maxSize = new Vector3(8, 6, 10);
                    requiresRoad = true;
                    spawnWeight = 1.5f;
                    minPopulation = 30;
                    break;
                    
                case BuildingType.Inn:
                    displayName = "Estalagem";
                    minSize = new Vector3(10, 6, 12);
                    maxSize = new Vector3(15, 10, 18);
                    minFloors = 2; maxFloors = 3;
                    requiresRoad = true;
                    spawnWeight = 0.8f;
                    minPopulation = 100;
                    break;
                    
                case BuildingType.Tavern:
                    displayName = "Taverna";
                    minSize = new Vector3(8, 5, 10);
                    maxSize = new Vector3(12, 7, 14);
                    minFloors = 1; maxFloors = 2;
                    requiresRoad = true;
                    spawnWeight = 1f;
                    minPopulation = 50;
                    doorColor = new Color(0.4f, 0.2f, 0.1f);
                    break;
                    
                case BuildingType.Blacksmith:
                    displayName = "Ferreiro";
                    minSize = new Vector3(6, 4, 8);
                    maxSize = new Vector3(10, 6, 12);
                    wallColor = new Color(0.4f, 0.35f, 0.3f);
                    trimColor = new Color(0.2f, 0.2f, 0.2f);
                    spawnWeight = 0.7f;
                    minPopulation = 80;
                    break;
                    
                // Serviços
                case BuildingType.WaterWell:
                    displayName = "Poço";
                    minSize = new Vector3(2, 2, 2);
                    maxSize = new Vector3(3, 3, 3);
                    wallColor = new Color(0.5f, 0.5f, 0.55f);
                    spawnWeight = 1.5f;
                    break;
                    
                case BuildingType.Windmill:
                    displayName = "Moinho";
                    minSize = new Vector3(6, 10, 6);
                    maxSize = new Vector3(8, 15, 8);
                    wallColor = new Color(0.95f, 0.9f, 0.85f);
                    roofColor = new Color(0.7f, 0.35f, 0.25f);
                    spawnWeight = 0.4f;
                    minPopulation = 50;
                    minSpacing = 30f;
                    break;
                    
                case BuildingType.Barn:
                    displayName = "Celeiro";
                    minSize = new Vector3(10, 6, 15);
                    maxSize = new Vector3(15, 10, 25);
                    wallColor = new Color(0.6f, 0.3f, 0.2f);
                    roofColor = new Color(0.5f, 0.25f, 0.15f);
                    spawnWeight = 0.6f;
                    maxPopulation = 500;
                    break;
                    
                // Religiosos
                case BuildingType.Church:
                    displayName = "Igreja";
                    minSize = new Vector3(10, 12, 20);
                    maxSize = new Vector3(15, 20, 30);
                    wallColor = new Color(0.95f, 0.93f, 0.88f);
                    roofColor = new Color(0.3f, 0.3f, 0.35f);
                    spawnWeight = 0.5f;
                    minPopulation = 100;
                    minSpacing = 25f;
                    break;
                    
                case BuildingType.Temple:
                    displayName = "Templo";
                    minSize = new Vector3(15, 15, 15);
                    maxSize = new Vector3(25, 25, 25);
                    preferredStyle = ArchitecturalStyle.Asian;
                    wallColor = new Color(0.9f, 0.85f, 0.75f);
                    roofColor = new Color(0.2f, 0.3f, 0.5f);
                    spawnWeight = 0.3f;
                    minPopulation = 200;
                    minSpacing = 30f;
                    break;
                    
                // Defesa
                case BuildingType.WatchTower:
                    displayName = "Torre de Vigia";
                    minSize = new Vector3(4, 10, 4);
                    maxSize = new Vector3(6, 18, 6);
                    wallColor = new Color(0.5f, 0.5f, 0.55f);
                    roofColor = new Color(0.4f, 0.35f, 0.3f);
                    spawnWeight = 0.8f;
                    minPopulation = 50;
                    break;
                    
                case BuildingType.Gate:
                    displayName = "Portão";
                    minSize = new Vector3(8, 8, 4);
                    maxSize = new Vector3(12, 12, 6);
                    wallColor = new Color(0.5f, 0.5f, 0.55f);
                    requiresRoad = true;
                    spawnWeight = 0.4f;
                    minPopulation = 200;
                    break;
                    
                // Especiais
                case BuildingType.Fountain:
                    displayName = "Fonte";
                    minSize = new Vector3(3, 2, 3);
                    maxSize = new Vector3(6, 4, 6);
                    wallColor = new Color(0.8f, 0.8f, 0.85f);
                    requiresRoad = true;
                    spawnWeight = 0.6f;
                    minPopulation = 100;
                    break;
                    
                case BuildingType.Lighthouse:
                    displayName = "Farol";
                    minSize = new Vector3(5, 15, 5);
                    maxSize = new Vector3(8, 25, 8);
                    wallColor = new Color(0.95f, 0.95f, 0.9f);
                    roofColor = new Color(0.8f, 0.2f, 0.2f);
                    requiresWater = true;
                    spawnWeight = 0.2f;
                    minSpacing = 100f;
                    break;
                    
                default:
                    displayName = type.ToString();
                    break;
            }
        }
        
        /// <summary>
        /// Aplica estilo arquitetônico às cores
        /// </summary>
        public void ApplyStyle(ArchitecturalStyle style)
        {
            preferredStyle = style;
            
            switch (style)
            {
                case ArchitecturalStyle.Asian:
                    roofColor = new Color(0.2f, 0.25f, 0.4f);  // Azul escuro
                    wallColor = new Color(0.95f, 0.9f, 0.8f);  // Branco quente
                    trimColor = new Color(0.6f, 0.2f, 0.15f);  // Vermelho
                    break;
                    
                case ArchitecturalStyle.Nordic:
                    roofColor = new Color(0.4f, 0.35f, 0.3f);  // Madeira escura
                    wallColor = new Color(0.5f, 0.4f, 0.3f);   // Madeira
                    trimColor = new Color(0.3f, 0.25f, 0.2f);
                    break;
                    
                case ArchitecturalStyle.Desert:
                    roofColor = new Color(0.85f, 0.75f, 0.6f);
                    wallColor = new Color(0.95f, 0.9f, 0.8f);
                    trimColor = new Color(0.4f, 0.6f, 0.7f);   // Azul
                    break;
                    
                case ArchitecturalStyle.Elven:
                    roofColor = new Color(0.6f, 0.75f, 0.65f); // Verde claro
                    wallColor = new Color(0.95f, 0.95f, 0.9f); // Branco
                    trimColor = new Color(0.7f, 0.6f, 0.4f);   // Dourado
                    break;
            }
        }
    }
}
