using UnityEngine;
using ProceduralWorld.Biomes;
using ProceduralWorld.Climate;
using ProceduralWorld.Structures;
using ProceduralWorld.Buildings;
using ProceduralWorld.Cities;

namespace ProceduralWorld.Core
{
    /// <summary>
    /// Integra todos os sistemas do mundo procedural
    /// Este é o ponto de entrada principal para inicializar o mundo
    /// </summary>
    public class WorldManager : MonoBehaviour
    {
        public static WorldManager Instance { get; private set; }
        
        [Header("World Settings")]
        public int worldSeed = 12345;
        public float worldSize = 10000f;
        
        [Header("Systems")]
        public bool enableBiomes = true;
        public bool enableClimate = true;
        public bool enableStructures = true;
        public bool enableBuildings = true;
        public bool enableCities = true;
        
        [Header("Debug")]
        public bool showDebugInfo = false;
        
        // Referências aos sistemas
        private BiomeManager biomeManager;
        private ClimateManager climateManager;
        private StructureGenerator structureGenerator;
        private BuildingGenerator buildingGenerator;
        private CityManager cityManager;
        
        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }
        
        void Start()
        {
            InitializeWorld();
        }
        
        /// <summary>
        /// Inicializa todos os sistemas do mundo
        /// </summary>
        public void InitializeWorld()
        {
            Debug.Log($"WorldManager: Inicializando mundo com seed {worldSeed}");
            
            // Aplica seed global
            Random.InitState(worldSeed);
            
            // Cria os managers necessários
            if (enableBiomes)
            {
                biomeManager = GetOrCreateManager<BiomeManager>();
                biomeManager.worldSeed = worldSeed;
                Debug.Log("WorldManager: BiomeManager inicializado");
            }
            
            if (enableClimate)
            {
                climateManager = GetOrCreateManager<ClimateManager>();
                Debug.Log("WorldManager: ClimateManager inicializado");
            }
            
            if (enableStructures)
            {
                structureGenerator = GetOrCreateManager<StructureGenerator>();
                structureGenerator.worldSeed = worldSeed;
                Debug.Log("WorldManager: StructureGenerator inicializado");
            }
            
            if (enableBuildings)
            {
                buildingGenerator = GetOrCreateManager<BuildingGenerator>();
                buildingGenerator.worldSeed = worldSeed;
                Debug.Log("WorldManager: BuildingGenerator inicializado");
            }
            
            if (enableCities)
            {
                cityManager = GetOrCreateManager<CityManager>();
                cityManager.worldSeed = worldSeed;
                cityManager.worldSize = worldSize;
                cityManager.GenerateWorld();
                Debug.Log("WorldManager: CityManager inicializado e mundo gerado");
            }
            
            Debug.Log("WorldManager: Todos os sistemas inicializados com sucesso!");
        }
        
        T GetOrCreateManager<T>() where T : Component
        {
            T manager = GetComponent<T>();
            if (manager == null)
            {
                manager = gameObject.AddComponent<T>();
            }
            return manager;
        }
        
        /// <summary>
        /// Obtém informações sobre uma posição do mundo
        /// </summary>
        public WorldPositionInfo GetWorldInfo(Vector3 position)
        {
            WorldPositionInfo info = new WorldPositionInfo();
            info.position = position;
            
            // Informações de bioma
            if (biomeManager != null)
            {
                float height = GetTerrainHeight(position);
                info.biome = biomeManager.GetBiome(position.x, position.z, height);
                info.temperature = biomeManager.GetTemperature(position.x, position.z);
                info.humidity = biomeManager.GetHumidity(position.x, position.z);
            }
            
            // Informações de clima
            if (climateManager != null)
            {
                info.weather = climateManager.currentWeather;
                info.season = climateManager.currentSeason;
                info.timeOfDay = climateManager.currentGameHour;
            }
            
            // Informações de assentamento
            if (cityManager != null)
            {
                info.settlement = cityManager.GetSettlementAt(position);
            }
            
            return info;
        }
        
        float GetTerrainHeight(Vector3 position)
        {
            // Tenta usar raycast
            RaycastHit hit;
            if (Physics.Raycast(position + Vector3.up * 100f, Vector3.down, out hit, 200f))
            {
                return hit.point.y;
            }
            
            // Fallback para BiomeManager
            if (biomeManager != null)
            {
                return biomeManager.GetBiomeBaseHeight(position.x, position.z);
            }
            
            return 0f;
        }
        
        void OnGUI()
        {
            if (!showDebugInfo) return;
            
            GUILayout.BeginArea(new Rect(10, 10, 300, 400));
            GUILayout.Label("=== World Debug Info ===");
            GUILayout.Label($"Seed: {worldSeed}");
            
            if (climateManager != null)
            {
                GUILayout.Label($"Hora: {climateManager.currentGameHour:F1}h");
                GUILayout.Label($"Dia: {climateManager.currentDay}");
                GUILayout.Label($"Estação: {climateManager.currentSeason}");
                GUILayout.Label($"Clima: {climateManager.currentWeather}");
            }
            
            if (cityManager != null)
            {
                GUILayout.Label($"Assentamentos: {cityManager.GetAllSettlements().Count}");
                GUILayout.Label($"Estradas: {cityManager.GetAllRoads().Count}");
            }
            
            GUILayout.EndArea();
        }
    }
    
    /// <summary>
    /// Informações sobre uma posição específica do mundo
    /// </summary>
    public class WorldPositionInfo
    {
        public Vector3 position;
        public BiomeData biome;
        public float temperature;
        public float humidity;
        public WeatherType weather;
        public Season season;
        public float timeOfDay;
        public SettlementData settlement;
    }
}
