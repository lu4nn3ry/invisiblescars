using UnityEngine;
using System.Collections.Generic;
using ProceduralWorld.Buildings;
using ProceduralWorld.Cities;
using ProceduralWorld.Biomes;

namespace ProceduralWorld.Core
{
    /// <summary>
    /// Gera vilas e edifícios dinamicamente conforme o jogador explora
    /// Garante que sempre haja construções interessantes por perto
    /// </summary>
    public class DynamicSettlementGenerator : MonoBehaviour
    {
        public static DynamicSettlementGenerator Instance { get; private set; }
        
        [Header("Generation Settings")]
        public bool enableDynamicGeneration = true;
        public float generationRadius = 200f;        // Raio ao redor do player
        public float checkInterval = 3f;             // Checar a cada 3 segundos
        public int maxSettlementsPerCheck = 2;       // Máximo de vilas por checagem
        
        [Header("Settlement Density")]
        public float minDistanceBetweenSettlements = 80f;
        public float chanceToGenerateSettlement = 0.4f;  // 40% de chance por check
        
        [Header("Building Density")]
        public float isolatedBuildingChance = 0.2f;  // 20% chance de edifício isolado
        public float minDistanceBetweenBuildings = 25f;
        
        [Header("Debug")]
        public bool showDebug = true;
        
        private Transform playerTransform;
        private List<Vector3> generatedSettlementPositions = new List<Vector3>();
        private List<GameObject> generatedObjects = new List<GameObject>();
        private float lastCheckTime;
        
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
        
        void Start()
        {
            // Encontra o player
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTransform = player.transform;
            }
            
            lastCheckTime = Time.time;
        }
        
        void Update()
        {
            if (!enableDynamicGeneration || playerTransform == null) return;
            
            if (Time.time - lastCheckTime >= checkInterval)
            {
                lastCheckTime = Time.time;
                CheckAndGenerateSettlements();
            }
        }
        
        void CheckAndGenerateSettlements()
        {
            Vector3 playerPos = playerTransform.position;
            int generated = 0;
            
            // Tenta gerar assentamentos em várias direções
            for (int i = 0; i < 8 && generated < maxSettlementsPerCheck; i++)
            {
                float angle = i * 45f + Random.Range(-20f, 20f);
                float distance = Random.Range(generationRadius * 0.5f, generationRadius);
                
                Vector3 direction = Quaternion.Euler(0, angle, 0) * Vector3.forward;
                Vector3 potentialPos = playerPos + direction * distance;
                
                // Verifica se já existe assentamento próximo
                if (IsPositionAvailable(potentialPos, minDistanceBetweenSettlements))
                {
                    if (Random.value < chanceToGenerateSettlement)
                    {
                        GenerateSettlementAt(potentialPos);
                        generated++;
                    }
                }
                
                // Chance de edifício isolado
                if (Random.value < isolatedBuildingChance)
                {
                    Vector3 buildingPos = playerPos + direction * (distance * 0.7f);
                    buildingPos += new Vector3(Random.Range(-20f, 20f), 0, Random.Range(-20f, 20f));
                    
                    if (IsPositionAvailable(buildingPos, minDistanceBetweenBuildings))
                    {
                        GenerateIsolatedBuilding(buildingPos);
                    }
                }
            }
            
            // Limpa objetos muito distantes
            CleanupDistantObjects(playerPos, generationRadius * 3f);
        }
        
        bool IsPositionAvailable(Vector3 pos, float minDistance)
        {
            foreach (var existingPos in generatedSettlementPositions)
            {
                if (Vector3.Distance(pos, existingPos) < minDistance)
                {
                    return false;
                }
            }
            return true;
        }
        
        void GenerateSettlementAt(Vector3 position)
        {
            float height = GetTerrainHeight(position);
            
            // Não gera na água
            if (height < 6f) return;
            
            position.y = height;
            
            // Determina tipo de assentamento baseado em bioma
            BiomeData biome = null;
            SettlementType settlementType = SettlementType.Village;
            
            if (BiomeManager.Instance != null)
            {
                biome = BiomeManager.Instance.GetBiome(position.x, position.z, height);
                
                // Não gera em biomas aquáticos
                if (biome.type == BiomeType.Ocean || biome.type == BiomeType.CoastalWater)
                    return;
                
                // Biomas específicos têm tipos diferentes
                if (biome.type == BiomeType.Desert)
                    settlementType = Random.value > 0.7f ? SettlementType.Outpost : SettlementType.Village;
                else if (biome.type == BiomeType.Alpine || biome.type == BiomeType.Tundra)
                    settlementType = SettlementType.Outpost;
            }
            
            // Cria o assentamento
            GameObject settlement = CreateSettlement(position, settlementType, biome);
            
            generatedSettlementPositions.Add(position);
            generatedObjects.Add(settlement);
            
            if (showDebug)
            {
                Debug.Log($"🏘️ Gerado {settlementType} em {position}");
            }
        }
        
        GameObject CreateSettlement(Vector3 position, SettlementType type, BiomeData biome)
        {
            GameObject container = new GameObject($"Settlement_{type}_{generatedSettlementPositions.Count}");
            container.transform.position = position;
            
            // Número de edifícios baseado no tipo
            int numBuildings = type switch
            {
                SettlementType.Capital => Random.Range(20, 35),
                SettlementType.City => Random.Range(12, 20),
                SettlementType.Town => Random.Range(8, 14),
                SettlementType.Village => Random.Range(4, 8),
                SettlementType.Outpost => Random.Range(2, 4),
                _ => Random.Range(3, 6)
            };
            
            // Estilo arquitetônico baseado no bioma
            ArchitecturalStyle style = GetStyleForBiome(biome?.type ?? BiomeType.Grassland);
            
            // Gera edifícios
            List<BuildingType> availableTypes = GetBuildingTypesForSettlement(type);
            float spacing = type == SettlementType.Capital ? 15f : 10f;
            
            for (int i = 0; i < numBuildings; i++)
            {
                float angle = Random.Range(0f, 360f);
                int ring = i / 6 + 1;
                float distance = ring * spacing + Random.Range(-3f, 3f);
                
                Vector3 offset = Quaternion.Euler(0, angle, 0) * new Vector3(distance, 0, 0);
                Vector3 buildingPos = position + offset;
                
                float buildingHeight = GetTerrainHeight(buildingPos);
                if (buildingHeight < 6f) continue;
                
                buildingPos.y = buildingHeight;
                
                BuildingType buildingType = availableTypes[Random.Range(0, availableTypes.Count)];
                CreateBuildingAtPosition(container.transform, buildingType, buildingPos, style);
            }
            
            // Adiciona decorações
            AddSettlementDecorations(container.transform, position, numBuildings);
            
            return container;
        }
        
        void GenerateIsolatedBuilding(Vector3 position)
        {
            float height = GetTerrainHeight(position);
            if (height < 6f) return;
            
            position.y = height;
            
            // Tipos de edifícios que fazem sentido isolados
            BuildingType[] isolatedTypes = new BuildingType[]
            {
                BuildingType.WatchTower,
                BuildingType.Windmill,
                BuildingType.Barn,
                BuildingType.Cottage,
                BuildingType.Shrine,
                BuildingType.Stable,
                BuildingType.Ruins
            };
            
            BuildingType type = isolatedTypes[Random.Range(0, isolatedTypes.Length)];
            
            GameObject building = CreateBuildingAtPosition(null, type, position, ArchitecturalStyle.Medieval);
            building.name = $"Isolated_{type}";
            
            generatedSettlementPositions.Add(position);
            generatedObjects.Add(building);
            
            if (showDebug)
            {
                Debug.Log($"🏠 Gerado edifício isolado: {type} em {position}");
            }
        }
        
        GameObject CreateBuildingAtPosition(Transform parent, BuildingType type, Vector3 position, ArchitecturalStyle style)
        {
            BuildingData data = new BuildingData(type);
            data.ApplyStyle(style);
            
            Quaternion rotation = Quaternion.Euler(0, Random.Range(0, 360), 0);
            
            GameObject building;
            
            if (BuildingGenerator.Instance != null)
            {
                building = BuildingGenerator.Instance.CreateBuilding(data, position, rotation);
            }
            else
            {
                building = CreateSimpleBuilding(data, position, rotation);
            }
            
            if (parent != null)
            {
                building.transform.SetParent(parent);
            }
            
            return building;
        }
        
        GameObject CreateSimpleBuilding(BuildingData data, Vector3 position, Quaternion rotation)
        {
            GameObject building = new GameObject(data.displayName);
            building.transform.position = position;
            building.transform.rotation = rotation;
            
            Vector3 size = new Vector3(
                Random.Range(data.minSize.x, data.maxSize.x),
                Random.Range(data.minSize.y, data.maxSize.y),
                Random.Range(data.minSize.z, data.maxSize.z)
            );
            
            // Paredes
            GameObject walls = GameObject.CreatePrimitive(PrimitiveType.Cube);
            walls.name = "Walls";
            walls.transform.SetParent(building.transform);
            walls.transform.localPosition = new Vector3(0, size.y / 2, 0);
            walls.transform.localScale = size;
            
            Material wallMat = new Material(Shader.Find("Standard"));
            wallMat.color = data.wallColor;
            walls.GetComponent<Renderer>().material = wallMat;
            
            // Telhado
            GameObject roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
            roof.name = "Roof";
            roof.transform.SetParent(building.transform);
            roof.transform.localPosition = new Vector3(0, size.y + 0.5f, 0);
            roof.transform.localScale = new Vector3(size.x * 1.2f, 1f, size.z * 1.2f);
            
            Material roofMat = new Material(Shader.Find("Standard"));
            roofMat.color = data.roofColor;
            roof.GetComponent<Renderer>().material = roofMat;
            
            return building;
        }
        
        List<BuildingType> GetBuildingTypesForSettlement(SettlementType type)
        {
            List<BuildingType> types = new List<BuildingType>
            {
                BuildingType.SmallHouse,
                BuildingType.SmallHouse,
                BuildingType.Cottage
            };
            
            if (type >= SettlementType.Village)
            {
                types.AddRange(new[] { BuildingType.MediumHouse, BuildingType.Shop, BuildingType.Barn });
            }
            
            if (type >= SettlementType.Town)
            {
                types.AddRange(new[] { BuildingType.LargeHouse, BuildingType.Tavern, BuildingType.Blacksmith, 
                    BuildingType.Church, BuildingType.WatchTower, BuildingType.Stable });
            }
            
            if (type >= SettlementType.City)
            {
                types.AddRange(new[] { BuildingType.Library, BuildingType.Inn, BuildingType.Barracks,
                    BuildingType.Windmill, BuildingType.Storage });
            }
            
            if (type == SettlementType.Capital)
            {
                types.AddRange(new[] { BuildingType.Castle, BuildingType.Palace, BuildingType.Cathedral,
                    BuildingType.Mansion, BuildingType.Market });
            }
            
            return types;
        }
        
        ArchitecturalStyle GetStyleForBiome(BiomeType biome)
        {
            return biome switch
            {
                BiomeType.Desert => ArchitecturalStyle.Desert,
                BiomeType.TropicalForest => ArchitecturalStyle.Tropical,
                BiomeType.Tundra or BiomeType.Alpine => ArchitecturalStyle.Nordic,
                BiomeType.Swamp or BiomeType.Mangrove => ArchitecturalStyle.Rustic,
                _ => ArchitecturalStyle.Medieval
            };
        }
        
        void AddSettlementDecorations(Transform parent, Vector3 center, int numBuildings)
        {
            int numDecorations = numBuildings * 2;
            
            for (int i = 0; i < numDecorations; i++)
            {
                float angle = Random.Range(0f, 360f);
                float distance = Random.Range(5f, numBuildings * 8f);
                
                Vector3 pos = center + Quaternion.Euler(0, angle, 0) * new Vector3(distance, 0, 0);
                float height = GetTerrainHeight(pos);
                if (height < 6f) continue;
                
                pos.y = height;
                
                // Tipos de decoração
                int decorType = Random.Range(0, 5);
                switch (decorType)
                {
                    case 0:
                        CreateTorchDecoration(parent, pos);
                        break;
                    case 1:
                        CreateBarrelDecoration(parent, pos);
                        break;
                    case 2:
                        CreateCrateDecoration(parent, pos);
                        break;
                    case 3:
                        CreateBenchDecoration(parent, pos);
                        break;
                    case 4:
                        CreateCartDecoration(parent, pos);
                        break;
                }
            }
        }
        
        void CreateTorchDecoration(Transform parent, Vector3 pos)
        {
            GameObject torch = new GameObject("Torch");
            torch.transform.SetParent(parent);
            torch.transform.position = pos;
            
            GameObject post = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            post.transform.SetParent(torch.transform);
            post.transform.localPosition = new Vector3(0, 1.2f, 0);
            post.transform.localScale = new Vector3(0.12f, 1.2f, 0.12f);
            post.GetComponent<Renderer>().material = CreateMaterial(new Color(0.35f, 0.22f, 0.12f));
            
            // Luz
            Light light = torch.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.7f, 0.4f);
            light.intensity = 1.2f;
            light.range = 12f;
            torch.transform.position = pos + Vector3.up * 2.5f;
        }
        
        void CreateBarrelDecoration(Transform parent, Vector3 pos)
        {
            GameObject barrel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            barrel.name = "Barrel";
            barrel.transform.SetParent(parent);
            barrel.transform.position = pos + Vector3.up * 0.5f;
            barrel.transform.localScale = new Vector3(0.7f, 0.5f, 0.7f);
            barrel.GetComponent<Renderer>().material = CreateMaterial(new Color(0.5f, 0.35f, 0.2f));
        }
        
        void CreateCrateDecoration(Transform parent, Vector3 pos)
        {
            GameObject crate = GameObject.CreatePrimitive(PrimitiveType.Cube);
            crate.name = "Crate";
            crate.transform.SetParent(parent);
            crate.transform.position = pos + Vector3.up * 0.4f;
            crate.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
            crate.transform.rotation = Quaternion.Euler(0, Random.Range(0, 45), 0);
            crate.GetComponent<Renderer>().material = CreateMaterial(new Color(0.55f, 0.4f, 0.25f));
        }
        
        void CreateBenchDecoration(Transform parent, Vector3 pos)
        {
            GameObject bench = new GameObject("Bench");
            bench.transform.SetParent(parent);
            bench.transform.position = pos;
            bench.transform.rotation = Quaternion.Euler(0, Random.Range(0, 360), 0);
            
            // Assento
            GameObject seat = GameObject.CreatePrimitive(PrimitiveType.Cube);
            seat.transform.SetParent(bench.transform);
            seat.transform.localPosition = new Vector3(0, 0.4f, 0);
            seat.transform.localScale = new Vector3(1.5f, 0.1f, 0.5f);
            seat.GetComponent<Renderer>().material = CreateMaterial(new Color(0.45f, 0.3f, 0.15f));
            
            // Pernas
            for (int i = 0; i < 2; i++)
            {
                GameObject leg = GameObject.CreatePrimitive(PrimitiveType.Cube);
                leg.transform.SetParent(bench.transform);
                leg.transform.localPosition = new Vector3(i == 0 ? -0.6f : 0.6f, 0.2f, 0);
                leg.transform.localScale = new Vector3(0.1f, 0.4f, 0.4f);
                leg.GetComponent<Renderer>().material = CreateMaterial(new Color(0.4f, 0.28f, 0.13f));
            }
        }
        
        void CreateCartDecoration(Transform parent, Vector3 pos)
        {
            GameObject cart = new GameObject("Cart");
            cart.transform.SetParent(parent);
            cart.transform.position = pos;
            cart.transform.rotation = Quaternion.Euler(0, Random.Range(0, 360), 0);
            
            // Corpo da carroça
            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.transform.SetParent(cart.transform);
            body.transform.localPosition = new Vector3(0, 0.6f, 0);
            body.transform.localScale = new Vector3(1.5f, 0.6f, 2.5f);
            body.GetComponent<Renderer>().material = CreateMaterial(new Color(0.5f, 0.35f, 0.2f));
            
            // Rodas
            for (int i = 0; i < 4; i++)
            {
                GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                wheel.transform.SetParent(cart.transform);
                float x = i < 2 ? -0.8f : 0.8f;
                float z = i % 2 == 0 ? -0.9f : 0.9f;
                wheel.transform.localPosition = new Vector3(x, 0.4f, z);
                wheel.transform.localRotation = Quaternion.Euler(0, 0, 90);
                wheel.transform.localScale = new Vector3(0.8f, 0.1f, 0.8f);
                wheel.GetComponent<Renderer>().material = CreateMaterial(new Color(0.3f, 0.2f, 0.1f));
            }
        }
        
        void CleanupDistantObjects(Vector3 playerPos, float maxDistance)
        {
            for (int i = generatedObjects.Count - 1; i >= 0; i--)
            {
                if (generatedObjects[i] == null)
                {
                    generatedObjects.RemoveAt(i);
                    if (i < generatedSettlementPositions.Count)
                        generatedSettlementPositions.RemoveAt(i);
                    continue;
                }
                
                float dist = Vector3.Distance(playerPos, generatedObjects[i].transform.position);
                if (dist > maxDistance)
                {
                    Destroy(generatedObjects[i]);
                    generatedObjects.RemoveAt(i);
                    if (i < generatedSettlementPositions.Count)
                        generatedSettlementPositions.RemoveAt(i);
                }
            }
        }
        
        Material CreateMaterial(Color color)
        {
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = color;
            return mat;
        }
        
        float GetTerrainHeight(Vector3 pos)
        {
            RaycastHit hit;
            if (Physics.Raycast(pos + Vector3.up * 100f, Vector3.down, out hit, 200f))
            {
                return hit.point.y;
            }
            return Mathf.PerlinNoise(pos.x * 0.02f, pos.z * 0.02f) * 25f + 8f;
        }
        
        void OnDrawGizmosSelected()
        {
            if (!showDebug || playerTransform == null) return;
            
            Gizmos.color = new Color(0, 1, 0, 0.3f);
            Gizmos.DrawWireSphere(playerTransform.position, generationRadius);
            
            Gizmos.color = Color.yellow;
            foreach (var pos in generatedSettlementPositions)
            {
                Gizmos.DrawWireSphere(pos, 5f);
            }
        }
    }
}
