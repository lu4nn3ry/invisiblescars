using UnityEngine;
using System.Collections.Generic;
using ProceduralWorld.Buildings;
using ProceduralWorld.Biomes;

namespace ProceduralWorld.Cities
{
    /// <summary>
    /// Tipos de assentamentos que podem ser gerados
    /// </summary>
    public enum SettlementType
    {
        Hamlet,         // Povoado (5-20 construções)
        Village,        // Vila (20-100 construções)
        Town,           // Cidade pequena (100-500)
        City,           // Cidade (500-2000)
        Capital,        // Capital (2000+)
        Outpost,        // Posto avançado (2-10)
        Camp,           // Acampamento (1-5)
        Port,           // Porto
        Fortress,       // Fortaleza
        Monastery       // Mosteiro
    }
    
    /// <summary>
    /// Dados de configuração de um assentamento
    /// </summary>
    [System.Serializable]
    public class SettlementData
    {
        public SettlementType type;
        public string name;
        public Vector2Int gridPosition;
        
        [Header("Size")]
        public int population;
        public float radius;
        public int maxBuildings;
        
        [Header("Style")]
        public ArchitecturalStyle style = ArchitecturalStyle.Medieval;
        public BiomeType dominantBiome;
        
        [Header("Economy")]
        [Range(0, 1)] public float commerceLevel = 0.3f;
        [Range(0, 1)] public float industryLevel = 0.2f;
        [Range(0, 1)] public float religionLevel = 0.2f;
        
        [Header("Defense")]
        [Range(0, 1)] public float defenseLevel = 0.3f;
        public bool hasWalls = false;
        
        public SettlementData(SettlementType settlementType)
        {
            type = settlementType;
            SetDefaults();
        }
        
        void SetDefaults()
        {
            switch (type)
            {
                case SettlementType.Hamlet:
                    population = Random.Range(20, 100);
                    radius = 50f;
                    maxBuildings = 15;
                    commerceLevel = 0.1f;
                    defenseLevel = 0.1f;
                    break;
                    
                case SettlementType.Village:
                    population = Random.Range(100, 500);
                    radius = 100f;
                    maxBuildings = 50;
                    commerceLevel = 0.3f;
                    defenseLevel = 0.2f;
                    religionLevel = 0.3f;
                    break;
                    
                case SettlementType.Town:
                    population = Random.Range(500, 2000);
                    radius = 200f;
                    maxBuildings = 150;
                    commerceLevel = 0.5f;
                    industryLevel = 0.4f;
                    defenseLevel = 0.4f;
                    hasWalls = true;
                    break;
                    
                case SettlementType.City:
                    population = Random.Range(2000, 10000);
                    radius = 400f;
                    maxBuildings = 400;
                    commerceLevel = 0.7f;
                    industryLevel = 0.6f;
                    religionLevel = 0.5f;
                    defenseLevel = 0.6f;
                    hasWalls = true;
                    break;
                    
                case SettlementType.Capital:
                    population = Random.Range(10000, 50000);
                    radius = 800f;
                    maxBuildings = 1000;
                    commerceLevel = 0.9f;
                    industryLevel = 0.8f;
                    religionLevel = 0.7f;
                    defenseLevel = 0.8f;
                    hasWalls = true;
                    break;
                    
                case SettlementType.Outpost:
                    population = Random.Range(10, 50);
                    radius = 30f;
                    maxBuildings = 8;
                    defenseLevel = 0.6f;
                    break;
                    
                case SettlementType.Camp:
                    population = Random.Range(5, 20);
                    radius = 20f;
                    maxBuildings = 5;
                    defenseLevel = 0.2f;
                    break;
                    
                case SettlementType.Port:
                    population = Random.Range(500, 5000);
                    radius = 250f;
                    maxBuildings = 200;
                    commerceLevel = 0.8f;
                    industryLevel = 0.5f;
                    break;
                    
                case SettlementType.Fortress:
                    population = Random.Range(50, 500);
                    radius = 150f;
                    maxBuildings = 30;
                    defenseLevel = 0.95f;
                    hasWalls = true;
                    break;
                    
                case SettlementType.Monastery:
                    population = Random.Range(20, 200);
                    radius = 80f;
                    maxBuildings = 20;
                    religionLevel = 0.95f;
                    defenseLevel = 0.3f;
                    break;
            }
        }
        
        /// <summary>
        /// Gera um nome aleatório para o assentamento
        /// </summary>
        public void GenerateName(int seed)
        {
            Random.InitState(seed);
            
            string[] prefixes = { "Nova", "São", "Santa", "Porto", "Vila", "Alto", "Baixo", "Grande", "Forte" };
            string[] roots = { "vale", "monte", "campo", "rio", "lago", "pedra", "flor", "sol", "estrela", "vento" };
            string[] suffixes = { "burg", "ville", "ton", "polis", "heim", "grad", "ford", "haven" };
            
            int nameType = Random.Range(0, 3);
            
            switch (nameType)
            {
                case 0:
                    name = prefixes[Random.Range(0, prefixes.Length)] + " " + 
                           char.ToUpper(roots[Random.Range(0, roots.Length)][0]) + 
                           roots[Random.Range(0, roots.Length)].Substring(1);
                    break;
                case 1:
                    string root = roots[Random.Range(0, roots.Length)];
                    name = char.ToUpper(root[0]) + root.Substring(1) + suffixes[Random.Range(0, suffixes.Length)];
                    break;
                default:
                    name = prefixes[Random.Range(0, prefixes.Length)] + " " +
                           char.ToUpper(roots[Random.Range(0, roots.Length)][0]) +
                           roots[Random.Range(0, roots.Length)].Substring(1) + "ia";
                    break;
            }
        }
    }
    
    /// <summary>
    /// Estrutura de uma estrada entre assentamentos
    /// </summary>
    [System.Serializable]
    public class Road
    {
        public Vector3 start;
        public Vector3 end;
        public float width = 4f;
        public List<Vector3> waypoints = new List<Vector3>();
        public bool isMainRoad = false;
        
        public Road(Vector3 startPos, Vector3 endPos, bool main = false)
        {
            start = startPos;
            end = endPos;
            isMainRoad = main;
            width = main ? 6f : 4f;
            
            // Gera waypoints para curvas naturais
            GenerateWaypoints();
        }
        
        void GenerateWaypoints()
        {
            waypoints.Clear();
            waypoints.Add(start);
            
            float distance = Vector3.Distance(start, end);
            int numWaypoints = Mathf.Max(2, Mathf.RoundToInt(distance / 50f));
            
            for (int i = 1; i < numWaypoints; i++)
            {
                float t = (float)i / numWaypoints;
                Vector3 point = Vector3.Lerp(start, end, t);
                
                // Adiciona variação para parecer mais natural
                point.x += Random.Range(-10f, 10f);
                point.z += Random.Range(-10f, 10f);
                
                waypoints.Add(point);
            }
            
            waypoints.Add(end);
        }
    }
}
