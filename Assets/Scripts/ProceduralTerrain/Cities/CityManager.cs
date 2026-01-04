using UnityEngine;
using System.Collections.Generic;
using ProceduralWorld.Buildings;
using ProceduralWorld.Biomes;

namespace ProceduralWorld.Cities
{
    /// <summary>
    /// Gerencia a geração de cidades e assentamentos no mundo
    /// </summary>
    public class CityManager : MonoBehaviour
    {
        public static CityManager Instance { get; private set; }
        
        [Header("World Settings")]
        public int worldSeed = 12345;
        public float worldSize = 10000f;
        
        [Header("Settlement Generation")]
        [Range(0, 20)] public int maxCapitals = 4;      // Mais capitais
        [Range(0, 50)] public int maxCities = 15;        // 3x mais cidades
        [Range(0, 100)] public int maxTowns = 40;        // Mais vilas médias
        [Range(0, 200)] public int maxVillages = 120;    // Muito mais vilas pequenas
        
        [Header("Spacing")]
        public float minCapitalDistance = 800f;   // Capitais mais próximas
        public float minCityDistance = 300f;      // Cidades mais próximas
        public float minTownDistance = 150f;      // Vilas médias mais próximas
        public float minVillageDistance = 60f;    // Vilas pequenas bem mais próximas
        
        [Header("Roads")]
        public bool generateRoads = true;
        public float roadWidth = 4f;
        public Material roadMaterial;
        
        // Dados gerados
        private List<SettlementData> settlements = new List<SettlementData>();
        private List<Road> roads = new List<Road>();
        private Dictionary<Vector2Int, SettlementData> settlementGrid = new Dictionary<Vector2Int, SettlementData>();
        
        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }
        
        /// <summary>
        /// Gera todos os assentamentos do mundo
        /// </summary>
        public void GenerateWorld()
        {
            Random.InitState(worldSeed);
            
            settlements.Clear();
            roads.Clear();
            settlementGrid.Clear();
            
            // Gera assentamentos em ordem de importância
            GenerateSettlements(SettlementType.Capital, maxCapitals, minCapitalDistance);
            GenerateSettlements(SettlementType.City, maxCities, minCityDistance);
            GenerateSettlements(SettlementType.Town, maxTowns, minTownDistance);
            GenerateSettlements(SettlementType.Village, maxVillages, minVillageDistance);
            
            // Gera estruturas especiais em biomas apropriados
            GenerateSpecialSettlements();
            
            // Conecta assentamentos com estradas
            if (generateRoads)
            {
                GenerateRoadNetwork();
            }
            
            Debug.Log($"CityManager: Gerados {settlements.Count} assentamentos e {roads.Count} estradas");
        }
        
        void GenerateSettlements(SettlementType type, int count, float minDistance)
        {
            int attempts = 0;
            int maxAttempts = count * 10;
            int generated = 0;
            
            while (generated < count && attempts < maxAttempts)
            {
                attempts++;
                
                // Posição aleatória no mundo
                Vector3 position = new Vector3(
                    Random.Range(-worldSize / 2, worldSize / 2),
                    0,
                    Random.Range(-worldSize / 2, worldSize / 2)
                );
                
                // Verifica distância de outros assentamentos
                if (!IsValidPosition(position, minDistance)) continue;
                
                // Verifica bioma
                BiomeData biome = null;
                if (BiomeManager.Instance != null)
                {
                    float height = GetTerrainHeight(position);
                    biome = BiomeManager.Instance.GetBiome(position.x, position.z, height);
                    
                    // Não gera cidades em oceano ou água profunda
                    if (biome.type == BiomeType.Ocean) continue;
                }
                
                // Cria o assentamento
                SettlementData settlement = new SettlementData(type);
                settlement.gridPosition = WorldToGrid(position);
                settlement.GenerateName(worldSeed + generated + (int)type * 1000);
                
                if (biome != null)
                {
                    settlement.dominantBiome = biome.type;
                    settlement.style = GetStyleForBiome(biome.type);
                }
                
                settlements.Add(settlement);
                settlementGrid[settlement.gridPosition] = settlement;
                generated++;
            }
        }
        
        void GenerateSpecialSettlements()
        {
            // Fortalezas em pontos estratégicos (montanhas, passagens)
            for (int i = 0; i < 5; i++)
            {
                Vector3 pos = FindStrategicPosition();
                if (pos != Vector3.zero && IsValidPosition(pos, 200f))
                {
                    SettlementData fortress = new SettlementData(SettlementType.Fortress);
                    fortress.gridPosition = WorldToGrid(pos);
                    fortress.GenerateName(worldSeed + 5000 + i);
                    settlements.Add(fortress);
                }
            }
            
            // Portos em costas
            for (int i = 0; i < 8; i++)
            {
                Vector3 pos = FindCoastalPosition();
                if (pos != Vector3.zero && IsValidPosition(pos, 300f))
                {
                    SettlementData port = new SettlementData(SettlementType.Port);
                    port.gridPosition = WorldToGrid(pos);
                    port.GenerateName(worldSeed + 6000 + i);
                    settlements.Add(port);
                }
            }
            
            // Mosteiros em locais isolados
            for (int i = 0; i < 3; i++)
            {
                Vector3 pos = FindIsolatedPosition();
                if (pos != Vector3.zero && IsValidPosition(pos, 500f))
                {
                    SettlementData monastery = new SettlementData(SettlementType.Monastery);
                    monastery.gridPosition = WorldToGrid(pos);
                    monastery.GenerateName(worldSeed + 7000 + i);
                    settlements.Add(monastery);
                }
            }
        }
        
        void GenerateRoadNetwork()
        {
            // Conecta capitais com estradas principais
            var capitals = settlements.FindAll(s => s.type == SettlementType.Capital);
            for (int i = 0; i < capitals.Count - 1; i++)
            {
                Vector3 start = GridToWorld(capitals[i].gridPosition);
                Vector3 end = GridToWorld(capitals[i + 1].gridPosition);
                roads.Add(new Road(start, end, true));
            }
            
            // Conecta cidades às capitais mais próximas
            var cities = settlements.FindAll(s => s.type == SettlementType.City);
            foreach (var city in cities)
            {
                SettlementData nearest = FindNearestSettlement(city, capitals);
                if (nearest != null)
                {
                    Vector3 start = GridToWorld(city.gridPosition);
                    Vector3 end = GridToWorld(nearest.gridPosition);
                    roads.Add(new Road(start, end, true));
                }
            }
            
            // Conecta vilas às cidades mais próximas
            var towns = settlements.FindAll(s => s.type == SettlementType.Town);
            foreach (var town in towns)
            {
                var targets = new List<SettlementData>();
                targets.AddRange(capitals);
                targets.AddRange(cities);
                
                SettlementData nearest = FindNearestSettlement(town, targets);
                if (nearest != null)
                {
                    Vector3 start = GridToWorld(town.gridPosition);
                    Vector3 end = GridToWorld(nearest.gridPosition);
                    roads.Add(new Road(start, end, false));
                }
            }
            
            // Conecta aldeias às vilas mais próximas
            var villages = settlements.FindAll(s => s.type == SettlementType.Village);
            foreach (var village in villages)
            {
                var targets = new List<SettlementData>();
                targets.AddRange(towns);
                targets.AddRange(cities);
                
                SettlementData nearest = FindNearestSettlement(village, targets, 500f);
                if (nearest != null)
                {
                    Vector3 start = GridToWorld(village.gridPosition);
                    Vector3 end = GridToWorld(nearest.gridPosition);
                    roads.Add(new Road(start, end, false));
                }
            }
        }
        
        bool IsValidPosition(Vector3 position, float minDistance)
        {
            foreach (var settlement in settlements)
            {
                Vector3 settlementPos = GridToWorld(settlement.gridPosition);
                if (Vector3.Distance(position, settlementPos) < minDistance)
                    return false;
            }
            return true;
        }
        
        Vector3 FindStrategicPosition()
        {
            // Busca posições em altitude elevada
            for (int i = 0; i < 50; i++)
            {
                Vector3 pos = new Vector3(
                    Random.Range(-worldSize / 2, worldSize / 2),
                    0,
                    Random.Range(-worldSize / 2, worldSize / 2)
                );
                
                float height = GetTerrainHeight(pos);
                if (height > 30f && height < 60f)
                {
                    return pos;
                }
            }
            return Vector3.zero;
        }
        
        Vector3 FindCoastalPosition()
        {
            // Busca posições próximas à água
            if (BiomeManager.Instance == null) return Vector3.zero;
            
            for (int i = 0; i < 100; i++)
            {
                Vector3 pos = new Vector3(
                    Random.Range(-worldSize / 2, worldSize / 2),
                    0,
                    Random.Range(-worldSize / 2, worldSize / 2)
                );
                
                float height = GetTerrainHeight(pos);
                BiomeData biome = BiomeManager.Instance.GetBiome(pos.x, pos.z, height);
                
                if (biome.type == BiomeType.CoastalWater || 
                    (height > 5f && height < 15f && biome.hasWater))
                {
                    return pos;
                }
            }
            return Vector3.zero;
        }
        
        Vector3 FindIsolatedPosition()
        {
            // Busca posições longe de outros assentamentos
            for (int i = 0; i < 50; i++)
            {
                Vector3 pos = new Vector3(
                    Random.Range(-worldSize / 2, worldSize / 2),
                    0,
                    Random.Range(-worldSize / 2, worldSize / 2)
                );
                
                if (IsValidPosition(pos, 800f))
                {
                    float height = GetTerrainHeight(pos);
                    if (height > 20f && height < 50f)
                    {
                        return pos;
                    }
                }
            }
            return Vector3.zero;
        }
        
        SettlementData FindNearestSettlement(SettlementData from, List<SettlementData> targets, float maxDistance = float.MaxValue)
        {
            SettlementData nearest = null;
            float nearestDist = maxDistance;
            
            Vector3 fromPos = GridToWorld(from.gridPosition);
            
            foreach (var target in targets)
            {
                if (target == from) continue;
                
                Vector3 targetPos = GridToWorld(target.gridPosition);
                float dist = Vector3.Distance(fromPos, targetPos);
                
                if (dist < nearestDist)
                {
                    nearestDist = dist;
                    nearest = target;
                }
            }
            
            return nearest;
        }
        
        float GetTerrainHeight(Vector3 position)
        {
            // Usa raycast ou função de altura do terreno
            if (BiomeManager.Instance != null)
            {
                return BiomeManager.Instance.GetBiomeBaseHeight(position.x, position.z);
            }
            
            // Fallback: usa Perlin noise
            return Mathf.PerlinNoise(position.x * 0.01f, position.z * 0.01f) * 50f;
        }
        
        ArchitecturalStyle GetStyleForBiome(BiomeType biome)
        {
            switch (biome)
            {
                case BiomeType.Desert:
                    return ArchitecturalStyle.Desert;
                case BiomeType.Taiga:
                case BiomeType.Tundra:
                    return ArchitecturalStyle.Nordic;
                case BiomeType.TropicalForest:
                    return ArchitecturalStyle.Tropical;
                case BiomeType.Alpine:
                    return ArchitecturalStyle.Dwarven;
                default:
                    return ArchitecturalStyle.Medieval;
            }
        }
        
        Vector2Int WorldToGrid(Vector3 worldPos)
        {
            return new Vector2Int(
                Mathf.RoundToInt(worldPos.x),
                Mathf.RoundToInt(worldPos.z)
            );
        }
        
        Vector3 GridToWorld(Vector2Int gridPos)
        {
            return new Vector3(gridPos.x, 0, gridPos.y);
        }
        
        /// <summary>
        /// Obtém assentamentos próximos a uma posição
        /// </summary>
        public List<SettlementData> GetNearbySettlements(Vector3 position, float radius)
        {
            List<SettlementData> nearby = new List<SettlementData>();
            
            foreach (var settlement in settlements)
            {
                Vector3 settlementPos = GridToWorld(settlement.gridPosition);
                if (Vector3.Distance(position, settlementPos) <= radius)
                {
                    nearby.Add(settlement);
                }
            }
            
            return nearby;
        }
        
        /// <summary>
        /// Verifica se uma posição está dentro de um assentamento
        /// </summary>
        public SettlementData GetSettlementAt(Vector3 position)
        {
            foreach (var settlement in settlements)
            {
                Vector3 settlementPos = GridToWorld(settlement.gridPosition);
                if (Vector3.Distance(position, settlementPos) <= settlement.radius)
                {
                    return settlement;
                }
            }
            return null;
        }
        
        /// <summary>
        /// Obtém estradas próximas a uma posição
        /// </summary>
        public List<Road> GetNearbyRoads(Vector3 position, float radius)
        {
            List<Road> nearby = new List<Road>();
            
            foreach (var road in roads)
            {
                // Verifica distância a qualquer waypoint
                foreach (var waypoint in road.waypoints)
                {
                    if (Vector3.Distance(position, waypoint) <= radius)
                    {
                        nearby.Add(road);
                        break;
                    }
                }
            }
            
            return nearby;
        }
        
        /// <summary>
        /// Retorna todos os assentamentos
        /// </summary>
        public List<SettlementData> GetAllSettlements()
        {
            return new List<SettlementData>(settlements);
        }
        
        /// <summary>
        /// Retorna todas as estradas
        /// </summary>
        public List<Road> GetAllRoads()
        {
            return new List<Road>(roads);
        }
    }
}
