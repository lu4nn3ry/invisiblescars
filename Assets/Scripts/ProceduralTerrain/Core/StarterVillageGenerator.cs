using UnityEngine;
using System.Collections.Generic;
using ProceduralWorld.Buildings;
using ProceduralWorld.Cities;

namespace ProceduralWorld.Core
{
    /// <summary>
    /// Gera a vila inicial e edifícios próximos ao jogador
    /// Garante que sempre haja uma vila no spawn
    /// </summary>
    public class StarterVillageGenerator : MonoBehaviour
    {
        public static StarterVillageGenerator Instance { get; private set; }
        
        [Header("Starter Village")]
        public bool generateStarterVillage = true;
        public Vector3 villageCenter = new Vector3(50, 0, 50);
        public float villageRadius = 120f;    // Vila maior
        public int minBuildings = 15;          // Mais edifícios mínimo
        public int maxBuildings = 25;          // Mais edifícios máximo
        
        [Header("Building Settings")]
        public float buildingSpacing = 8f;    // Edifícios mais próximos
        public ArchitecturalStyle villageStyle = ArchitecturalStyle.Medieval;
        
        [Header("Debug")]
        public bool showDebug = true;
        
        private List<GameObject> villageBuildings = new List<GameObject>();
        private bool villageGenerated = false;
        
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
            if (generateStarterVillage && !villageGenerated)
            {
                Debug.Log($"🏘️ StarterVillageGenerator iniciado - vila será criada em {villageCenter} após 1.5s");
                Invoke("GenerateStarterVillage", 1.5f); // Delay maior para terreno carregar completamente
            }
        }
        
        [ContextMenu("Generate Starter Village")]
        public void GenerateStarterVillage()
        {
            if (villageGenerated)
            {
                Debug.Log("Vila inicial já foi gerada!");
                return;
            }
            
            Debug.Log($"🏘️ Gerando vila inicial em {villageCenter}...");
            
            // Limpa construções anteriores
            ClearVillage();
            
            // Encontra altura do terreno no centro
            float centerHeight = GetTerrainHeight(villageCenter);
            villageCenter.y = centerHeight;
            
            // Cria o container da vila
            GameObject villageContainer = new GameObject("StarterVillage");
            villageContainer.transform.position = villageCenter;
            
            // Define edifícios da vila inicial - mais variedade!
            List<BuildingType> buildingTypes = new List<BuildingType>
            {
                BuildingType.WaterWell,      // Centro - Poço
                BuildingType.SmallHouse,
                BuildingType.SmallHouse,
                BuildingType.SmallHouse,
                BuildingType.SmallHouse,
                BuildingType.MediumHouse,
                BuildingType.MediumHouse,
                BuildingType.LargeHouse,
                BuildingType.Cottage,
                BuildingType.Cottage,
                BuildingType.Shop,
                BuildingType.Shop,
                BuildingType.Tavern,
                BuildingType.Blacksmith,
                BuildingType.Barn,
                BuildingType.Barn,
                BuildingType.Stable,
                BuildingType.Church,
                BuildingType.WatchTower,
                BuildingType.WatchTower,
                BuildingType.Windmill,
                BuildingType.Library,
                BuildingType.Barracks,
                BuildingType.Storage,
                BuildingType.Inn
            };
            
            int numBuildings = Random.Range(minBuildings, maxBuildings + 1);
            numBuildings = Mathf.Min(numBuildings, buildingTypes.Count);
            
            // Posiciona o poço no centro
            CreateBuilding(villageContainer.transform, BuildingType.WaterWell, villageCenter);
            
            // Gera edifícios em círculo ao redor do centro
            int buildingsPlaced = 1;
            int ring = 1;
            int attempts = 0;
            
            while (buildingsPlaced < numBuildings && attempts < 100)
            {
                attempts++;
                
                float angle = Random.Range(0f, 360f);
                float distance = ring * buildingSpacing + Random.Range(-3f, 3f);
                
                Vector3 offset = Quaternion.Euler(0, angle, 0) * new Vector3(distance, 0, 0);
                Vector3 buildingPos = villageCenter + offset;
                
                // Verifica altura do terreno
                float height = GetTerrainHeight(buildingPos);
                buildingPos.y = height;
                
                // Verifica se não está na água e terreno não muito íngreme
                if (height < 6f) continue;
                
                // Verifica distância de outros edifícios
                bool tooClose = false;
                foreach (var building in villageBuildings)
                {
                    if (Vector3.Distance(building.transform.position, buildingPos) < buildingSpacing * 0.7f)
                    {
                        tooClose = true;
                        break;
                    }
                }
                
                if (tooClose) continue;
                
                // Cria o edifício
                BuildingType type = buildingTypes[buildingsPlaced % buildingTypes.Count];
                CreateBuilding(villageContainer.transform, type, buildingPos);
                buildingsPlaced++;
                
                // Avança para próximo anel se necessário
                if (buildingsPlaced % 5 == 0) ring++;
            }
            
            // Cria estradas conectando ao centro
            CreateVillageRoads(villageContainer.transform);
            
            // Adiciona decorações
            CreateVillageDecorations(villageContainer.transform);
            
            villageGenerated = true;
            Debug.Log($"✅ Vila inicial gerada com {villageBuildings.Count} edifícios!");
        }
        
        void CreateBuilding(Transform parent, BuildingType type, Vector3 position)
        {
            BuildingData data = new BuildingData(type);
            data.ApplyStyle(villageStyle);
            
            // Rotação aleatória ou voltada para o centro
            Vector3 toCenter = (villageCenter - position).normalized;
            float angle = Mathf.Atan2(toCenter.x, toCenter.z) * Mathf.Rad2Deg;
            Quaternion rotation = Quaternion.Euler(0, angle + Random.Range(-30f, 30f), 0);
            
            GameObject building;
            
            if (BuildingGenerator.Instance != null)
            {
                building = BuildingGenerator.Instance.CreateBuilding(data, position, rotation);
            }
            else
            {
                building = CreateSimpleBuilding(data, position, rotation);
            }
            
            building.transform.SetParent(parent);
            villageBuildings.Add(building);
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
            roof.transform.localRotation = Quaternion.Euler(0, 45, 0);
            
            Material roofMat = new Material(Shader.Find("Standard"));
            roofMat.color = data.roofColor;
            roof.GetComponent<Renderer>().material = roofMat;
            
            // Porta
            GameObject door = GameObject.CreatePrimitive(PrimitiveType.Cube);
            door.name = "Door";
            door.transform.SetParent(building.transform);
            door.transform.localPosition = new Vector3(0, 1.2f, size.z / 2 + 0.05f);
            door.transform.localScale = new Vector3(1.2f, 2.4f, 0.1f);
            
            Material doorMat = new Material(Shader.Find("Standard"));
            doorMat.color = data.doorColor;
            door.GetComponent<Renderer>().material = doorMat;
            
            return building;
        }
        
        void CreateVillageRoads(Transform parent)
        {
            // Cria caminhos de terra conectando edifícios ao centro
            foreach (var building in villageBuildings)
            {
                CreateRoadSegment(parent, building.transform.position, villageCenter);
            }
        }
        
        void CreateRoadSegment(Transform parent, Vector3 start, Vector3 end)
        {
            GameObject road = GameObject.CreatePrimitive(PrimitiveType.Cube);
            road.name = "Road";
            road.transform.SetParent(parent);
            
            Vector3 midpoint = (start + end) / 2f;
            midpoint.y = GetTerrainHeight(midpoint) + 0.05f;
            
            float distance = Vector3.Distance(new Vector3(start.x, 0, start.z), new Vector3(end.x, 0, end.z));
            Vector3 direction = (end - start).normalized;
            float angle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            
            road.transform.position = midpoint;
            road.transform.rotation = Quaternion.Euler(0, angle, 0);
            road.transform.localScale = new Vector3(3f, 0.1f, distance);
            
            Material roadMat = new Material(Shader.Find("Standard"));
            roadMat.color = new Color(0.5f, 0.4f, 0.3f); // Cor de terra
            road.GetComponent<Renderer>().material = roadMat;
            
            // Remove collider das estradas
            Destroy(road.GetComponent<Collider>());
        }
        
        void CreateVillageDecorations(Transform parent)
        {
            // Adiciona decorações como tochas, barris, etc
            int numDecorations = Random.Range(10, 20);
            
            for (int i = 0; i < numDecorations; i++)
            {
                float angle = Random.Range(0f, 360f);
                float distance = Random.Range(5f, villageRadius * 0.8f);
                
                Vector3 pos = villageCenter + Quaternion.Euler(0, angle, 0) * new Vector3(distance, 0, 0);
                pos.y = GetTerrainHeight(pos);
                
                if (pos.y < 6f) continue;
                
                // Tipo aleatório de decoração
                int type = Random.Range(0, 4);
                
                switch (type)
                {
                    case 0:
                        CreateTorch(parent, pos);
                        break;
                    case 1:
                        CreateBarrel(parent, pos);
                        break;
                    case 2:
                        CreateCrate(parent, pos);
                        break;
                    case 3:
                        CreateFence(parent, pos);
                        break;
                }
            }
        }
        
        void CreateTorch(Transform parent, Vector3 pos)
        {
            GameObject torch = new GameObject("Torch");
            torch.transform.SetParent(parent);
            torch.transform.position = pos;
            
            // Poste
            GameObject post = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            post.transform.SetParent(torch.transform);
            post.transform.localPosition = new Vector3(0, 1f, 0);
            post.transform.localScale = new Vector3(0.1f, 1f, 0.1f);
            
            Material postMat = new Material(Shader.Find("Standard"));
            postMat.color = new Color(0.3f, 0.2f, 0.1f);
            post.GetComponent<Renderer>().material = postMat;
            
            // Chama (esfera laranja)
            GameObject flame = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            flame.name = "Flame";
            flame.transform.SetParent(torch.transform);
            flame.transform.localPosition = new Vector3(0, 2.2f, 0);
            flame.transform.localScale = new Vector3(0.3f, 0.4f, 0.3f);
            
            Material flameMat = new Material(Shader.Find("Standard"));
            flameMat.color = new Color(1f, 0.6f, 0.2f);
            flameMat.EnableKeyword("_EMISSION");
            flameMat.SetColor("_EmissionColor", new Color(1f, 0.5f, 0.1f) * 2f);
            flame.GetComponent<Renderer>().material = flameMat;
            
            Destroy(flame.GetComponent<Collider>());
            
            // Adiciona luz
            Light light = torch.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.7f, 0.4f);
            light.intensity = 1.5f;
            light.range = 10f;
            torch.transform.position = pos + Vector3.up * 2.2f;
        }
        
        void CreateBarrel(Transform parent, Vector3 pos)
        {
            GameObject barrel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            barrel.name = "Barrel";
            barrel.transform.SetParent(parent);
            barrel.transform.position = pos + Vector3.up * 0.5f;
            barrel.transform.localScale = new Vector3(0.6f, 0.5f, 0.6f);
            barrel.transform.rotation = Quaternion.Euler(0, Random.Range(0f, 360f), 0);
            
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.45f, 0.3f, 0.15f);
            barrel.GetComponent<Renderer>().material = mat;
        }
        
        void CreateCrate(Transform parent, Vector3 pos)
        {
            GameObject crate = GameObject.CreatePrimitive(PrimitiveType.Cube);
            crate.name = "Crate";
            crate.transform.SetParent(parent);
            crate.transform.position = pos + Vector3.up * 0.4f;
            crate.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);
            crate.transform.rotation = Quaternion.Euler(0, Random.Range(0f, 360f), 0);
            
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.55f, 0.4f, 0.2f);
            crate.GetComponent<Renderer>().material = mat;
        }
        
        void CreateFence(Transform parent, Vector3 pos)
        {
            GameObject fence = GameObject.CreatePrimitive(PrimitiveType.Cube);
            fence.name = "Fence";
            fence.transform.SetParent(parent);
            fence.transform.position = pos + Vector3.up * 0.5f;
            fence.transform.localScale = new Vector3(2f, 1f, 0.15f);
            fence.transform.rotation = Quaternion.Euler(0, Random.Range(0f, 360f), 0);
            
            Material mat = new Material(Shader.Find("Standard"));
            mat.color = new Color(0.5f, 0.35f, 0.2f);
            fence.GetComponent<Renderer>().material = mat;
        }
        
        float GetTerrainHeight(Vector3 pos)
        {
            RaycastHit hit;
            if (Physics.Raycast(pos + Vector3.up * 100f, Vector3.down, out hit, 200f))
            {
                return hit.point.y;
            }
            
            // Fallback usando Perlin noise
            float height = Mathf.PerlinNoise(pos.x * 0.02f, pos.z * 0.02f) * 25f + 8f;
            return height;
        }
        
        void ClearVillage()
        {
            foreach (var building in villageBuildings)
            {
                if (building != null)
                {
                    Destroy(building);
                }
            }
            villageBuildings.Clear();
            
            GameObject oldVillage = GameObject.Find("StarterVillage");
            if (oldVillage != null)
            {
                Destroy(oldVillage);
            }
            
            villageGenerated = false;
        }
        
        [ContextMenu("Regenerate Village")]
        public void RegenerateVillage()
        {
            ClearVillage();
            GenerateStarterVillage();
        }
        
        void OnDrawGizmos()
        {
            if (!showDebug) return;
            
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(villageCenter, villageRadius);
            
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(villageCenter, 2f);
        }
    }
}
