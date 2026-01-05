using UnityEngine;
using System.Collections.Generic;
using ProceduralWorld.Buildings;

namespace ProceduralWorld.NPCs
{
    /// <summary>
    /// Gera NPCs proceduralmente nas casas e edifícios
    /// Gerencia a população do mundo
    /// </summary>
    public class NPCGenerator : MonoBehaviour
    {
        public static NPCGenerator Instance { get; private set; }
        
        [Header("Generation Settings")]
        public int worldSeed = 12345;
        public bool autoGenerateNPCs = true;
        public float generationRadius = 100f;
        public float checkInterval = 2f;
        
        [Header("NPC Limits")]
        public int maxNPCsInWorld = 100;
        public int maxNPCsPerBuilding = 6;
        public float minDistanceBetweenNPCs = 2f;
        
        [Header("NPC Appearance")]
        public float npcHeight = 1.8f;
        public float npcWidth = 0.5f;
        
        [Header("Colors")]
        public Color[] skinColors = {
            new Color(0.95f, 0.8f, 0.7f),   // Claro
            new Color(0.85f, 0.7f, 0.55f),  // Médio claro
            new Color(0.7f, 0.55f, 0.4f),   // Médio
            new Color(0.55f, 0.4f, 0.3f),   // Médio escuro
            new Color(0.4f, 0.3f, 0.25f)    // Escuro
        };
        
        public Color[] clothesColors = {
            new Color(0.4f, 0.35f, 0.3f),   // Marrom
            new Color(0.3f, 0.4f, 0.3f),    // Verde escuro
            new Color(0.5f, 0.4f, 0.3f),    // Bege
            new Color(0.6f, 0.3f, 0.3f),    // Vermelho escuro
            new Color(0.3f, 0.3f, 0.5f),    // Azul escuro
            new Color(0.8f, 0.75f, 0.6f)    // Creme
        };
        
        [Header("Debug")]
        public bool showDebug = true;
        
        // Dados
        private List<NPCController> activeNPCs = new List<NPCController>();
        private Dictionary<GameObject, List<NPCController>> buildingNPCs = new Dictionary<GameObject, List<NPCController>>();
        private Transform playerTransform;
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
                return;
            }
        }
        
        void Start()
        {
            Random.InitState(worldSeed);
            
            // Encontra o player
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTransform = player.transform;
            }
            
            lastCheckTime = Time.time;
            
            // Gera NPCs iniciais após delay
            if (autoGenerateNPCs)
            {
                Invoke("GenerateInitialNPCs", 2f);
            }
        }
        
        void Update()
        {
            if (!autoGenerateNPCs || playerTransform == null) return;
            
            if (Time.time - lastCheckTime >= checkInterval)
            {
                lastCheckTime = Time.time;
                CheckAndGenerateNPCs();
                CleanupDistantNPCs();
            }
        }
        
        void GenerateInitialNPCs()
        {
            if (showDebug)
            {
                Debug.Log("👥 NPCGenerator: Gerando NPCs iniciais...");
            }
            
            // Encontra todos os edifícios existentes
            var buildings = FindAllBuildings();
            
            int npcsGenerated = 0;
            foreach (var building in buildings)
            {
                if (npcsGenerated >= maxNPCsInWorld) break;
                
                int generated = GenerateNPCsForBuilding(building);
                npcsGenerated += generated;
            }
            
            if (showDebug)
            {
                Debug.Log($"✅ NPCGenerator: {npcsGenerated} NPCs gerados em {buildings.Count} edifícios");
            }
        }
        
        void CheckAndGenerateNPCs()
        {
            if (activeNPCs.Count >= maxNPCsInWorld) return;
            
            Vector3 playerPos = playerTransform.position;
            
            // Encontra edifícios próximos
            var nearbyBuildings = FindBuildingsInRadius(playerPos, generationRadius);
            
            foreach (var building in nearbyBuildings)
            {
                // Verifica se já tem NPCs suficientes
                if (!buildingNPCs.ContainsKey(building))
                {
                    GenerateNPCsForBuilding(building);
                }
            }
        }
        
        List<GameObject> FindAllBuildings()
        {
            List<GameObject> buildings = new List<GameObject>();
            
            // Procura por tipos conhecidos de edifícios
            string[] buildingNames = { "Casa", "House", "Shop", "Loja", "Tavern", "Taverna", 
                                       "Inn", "Estalagem", "Church", "Igreja", "Blacksmith", 
                                       "Ferreiro", "Library", "Biblioteca", "Barn", "Celeiro",
                                       "WatchTower", "Torre", "Cottage", "Chalé", "Mansion", "Mansão" };
            
            foreach (var obj in FindObjectsOfType<GameObject>())
            {
                foreach (var name in buildingNames)
                {
                    if (obj.name.Contains(name))
                    {
                        buildings.Add(obj);
                        break;
                    }
                }
            }
            
            // Também procura em containers de vilas
            var villageContainers = new[] { "StarterVillage", "Settlement_", "Village_" };
            foreach (var containerName in villageContainers)
            {
                foreach (var obj in FindObjectsOfType<Transform>())
                {
                    if (obj.name.Contains(containerName))
                    {
                        foreach (Transform child in obj)
                        {
                            if (!buildings.Contains(child.gameObject))
                            {
                                buildings.Add(child.gameObject);
                            }
                        }
                    }
                }
            }
            
            return buildings;
        }
        
        List<GameObject> FindBuildingsInRadius(Vector3 center, float radius)
        {
            List<GameObject> nearby = new List<GameObject>();
            
            foreach (var building in FindAllBuildings())
            {
                if (Vector3.Distance(building.transform.position, center) <= radius)
                {
                    nearby.Add(building);
                }
            }
            
            return nearby;
        }
        
        /// <summary>
        /// Gera NPCs para um edifício específico
        /// </summary>
        public int GenerateNPCsForBuilding(GameObject building)
        {
            if (building == null) return 0;
            if (activeNPCs.Count >= maxNPCsInWorld) return 0;
            
            // Detecta tipo de edifício pelo nome
            BuildingType buildingType = DetectBuildingType(building.name);
            
            // Obtém tipos de NPCs apropriados
            NPCType[] npcTypes = NPCBuildingMapping.GetNPCTypesForBuilding(buildingType);
            var (minNPCs, maxNPCs) = NPCBuildingMapping.GetNPCCountForBuilding(buildingType);
            
            // Limita máximo
            maxNPCs = Mathf.Min(maxNPCs, maxNPCsPerBuilding);
            
            int numNPCs = Random.Range(minNPCs, maxNPCs + 1);
            int generated = 0;
            
            List<NPCController> npcsInBuilding = new List<NPCController>();
            
            for (int i = 0; i < numNPCs; i++)
            {
                if (activeNPCs.Count >= maxNPCsInWorld) break;
                
                // Escolhe tipo de NPC
                NPCType type = npcTypes[Random.Range(0, npcTypes.Length)];
                
                // Posição dentro/ao redor do edifício
                Vector3 spawnPos = GetSpawnPositionForBuilding(building);
                
                // Cria o NPC
                GameObject npcObj = CreateNPC(type, spawnPos, building);
                
                if (npcObj != null)
                {
                    var controller = npcObj.GetComponent<NPCController>();
                    if (controller != null)
                    {
                        controller.data.homePosition = building.transform.position;
                        activeNPCs.Add(controller);
                        npcsInBuilding.Add(controller);
                        generated++;
                    }
                }
            }
            
            buildingNPCs[building] = npcsInBuilding;
            
            if (showDebug && generated > 0)
            {
                Debug.Log($"👥 Gerados {generated} NPCs em {building.name}");
            }
            
            return generated;
        }
        
        BuildingType DetectBuildingType(string buildingName)
        {
            string lowerName = buildingName.ToLower();
            
            if (lowerName.Contains("small") && lowerName.Contains("house") || lowerName.Contains("casa pequena"))
                return BuildingType.SmallHouse;
            if (lowerName.Contains("medium") && lowerName.Contains("house") || lowerName.Contains("casa média"))
                return BuildingType.MediumHouse;
            if (lowerName.Contains("large") && lowerName.Contains("house") || lowerName.Contains("casa grande"))
                return BuildingType.LargeHouse;
            if (lowerName.Contains("mansion") || lowerName.Contains("mansão"))
                return BuildingType.Mansion;
            if (lowerName.Contains("cottage") || lowerName.Contains("chalé"))
                return BuildingType.Cottage;
            if (lowerName.Contains("hut") || lowerName.Contains("cabana"))
                return BuildingType.Hut;
            if (lowerName.Contains("shop") || lowerName.Contains("loja"))
                return BuildingType.Shop;
            if (lowerName.Contains("inn") || lowerName.Contains("estalagem"))
                return BuildingType.Inn;
            if (lowerName.Contains("tavern") || lowerName.Contains("taverna"))
                return BuildingType.Tavern;
            if (lowerName.Contains("blacksmith") || lowerName.Contains("ferreiro"))
                return BuildingType.Blacksmith;
            if (lowerName.Contains("church") || lowerName.Contains("igreja"))
                return BuildingType.Church;
            if (lowerName.Contains("temple") || lowerName.Contains("templo"))
                return BuildingType.Temple;
            if (lowerName.Contains("library") || lowerName.Contains("biblioteca"))
                return BuildingType.Library;
            if (lowerName.Contains("barracks") || lowerName.Contains("quartel"))
                return BuildingType.Barracks;
            if (lowerName.Contains("watchtower") || lowerName.Contains("torre"))
                return BuildingType.WatchTower;
            if (lowerName.Contains("barn") || lowerName.Contains("celeiro"))
                return BuildingType.Barn;
            if (lowerName.Contains("windmill") || lowerName.Contains("moinho"))
                return BuildingType.Windmill;
            if (lowerName.Contains("well") || lowerName.Contains("poço"))
                return BuildingType.WaterWell;
                
            return BuildingType.SmallHouse;
        }
        
        Vector3 GetSpawnPositionForBuilding(GameObject building)
        {
            Vector3 buildingPos = building.transform.position;
            
            // Tenta spawnar na frente do edifício
            Vector3 forward = building.transform.forward;
            
            // Offset aleatório
            Vector3 offset = forward * Random.Range(2f, 5f);
            offset += building.transform.right * Random.Range(-3f, 3f);
            
            Vector3 spawnPos = buildingPos + offset;
            
            // Ajusta altura do terreno
            spawnPos.y = GetTerrainHeight(spawnPos) + 0.1f;
            
            return spawnPos;
        }
        
        float GetTerrainHeight(Vector3 position)
        {
            RaycastHit hit;
            if (Physics.Raycast(position + Vector3.up * 100f, Vector3.down, out hit, 200f))
            {
                return hit.point.y;
            }
            return position.y;
        }
        
        /// <summary>
        /// Cria um NPC de um tipo específico
        /// </summary>
        public GameObject CreateNPC(NPCType type, Vector3 position, GameObject homeBuilding = null)
        {
            // Cria dados do NPC
            NPCData data = new NPCData(type);
            
            // Gera nome e aparência aleatórios
            int seed = worldSeed + activeNPCs.Count + (int)(position.x * 100);
            data.GenerateRandomName(seed);
            data.RandomizeAppearance(seed + 1);
            
            // Cria o GameObject
            GameObject npcObj = new GameObject($"NPC_{data.displayName}");
            npcObj.transform.position = position;
            npcObj.layer = LayerMask.NameToLayer("Default");
            
            // Cria visual do NPC
            CreateNPCVisual(npcObj, data);
            
            // Adiciona controlador
            NPCController controller = npcObj.AddComponent<NPCController>();
            controller.data = data;
            
            if (homeBuilding != null)
            {
                data.homePosition = homeBuilding.transform.position;
            }
            
            return npcObj;
        }
        
        void CreateNPCVisual(GameObject npcObj, NPCData data)
        {
            float height = data.height;
            float width = npcWidth;
            
            // Container do visual
            GameObject visual = new GameObject("Visual");
            visual.transform.SetParent(npcObj.transform);
            visual.transform.localPosition = Vector3.zero;
            
            // Corpo (cápsula)
            GameObject body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "Body";
            body.transform.SetParent(visual.transform);
            body.transform.localPosition = new Vector3(0, height * 0.4f, 0);
            body.transform.localScale = new Vector3(width * 0.8f, height * 0.35f, width * 0.6f);
            
            // Remove colisor do visual (usamos CharacterController)
            var bodyCollider = body.GetComponent<Collider>();
            if (bodyCollider != null) Destroy(bodyCollider);
            
            // Material do corpo (roupas)
            ApplyMaterial(body, data.clothesColor);
            
            // Cabeça (esfera)
            GameObject head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.name = "Head";
            head.transform.SetParent(visual.transform);
            head.transform.localPosition = new Vector3(0, height * 0.85f, 0);
            head.transform.localScale = new Vector3(width * 0.6f, width * 0.7f, width * 0.6f);
            
            var headCollider = head.GetComponent<Collider>();
            if (headCollider != null) Destroy(headCollider);
            
            // Material da cabeça (pele)
            ApplyMaterial(head, data.skinColor);
            
            // Cabelo (cubo achatado)
            GameObject hair = GameObject.CreatePrimitive(PrimitiveType.Cube);
            hair.name = "Hair";
            hair.transform.SetParent(visual.transform);
            hair.transform.localPosition = new Vector3(0, height * 0.92f, 0);
            hair.transform.localScale = new Vector3(width * 0.65f, width * 0.25f, width * 0.65f);
            
            var hairCollider = hair.GetComponent<Collider>();
            if (hairCollider != null) Destroy(hairCollider);
            
            ApplyMaterial(hair, data.hairColor);
            
            // Pernas
            for (int i = 0; i < 2; i++)
            {
                GameObject leg = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                leg.name = $"Leg_{i}";
                leg.transform.SetParent(visual.transform);
                float side = i == 0 ? -0.15f : 0.15f;
                leg.transform.localPosition = new Vector3(side, height * 0.15f, 0);
                leg.transform.localScale = new Vector3(width * 0.25f, height * 0.2f, width * 0.25f);
                
                var legCollider = leg.GetComponent<Collider>();
                if (legCollider != null) Destroy(legCollider);
                
                ApplyMaterial(leg, data.clothesColor * 0.8f);
            }
            
            // Braços
            for (int i = 0; i < 2; i++)
            {
                GameObject arm = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                arm.name = $"Arm_{i}";
                arm.transform.SetParent(visual.transform);
                float side = i == 0 ? -width * 0.6f : width * 0.6f;
                arm.transform.localPosition = new Vector3(side, height * 0.5f, 0);
                arm.transform.localScale = new Vector3(width * 0.2f, height * 0.18f, width * 0.2f);
                
                var armCollider = arm.GetComponent<Collider>();
                if (armCollider != null) Destroy(armCollider);
                
                ApplyMaterial(arm, data.skinColor);
            }
            
            // Adiciona indicador de nome flutuante
            CreateNameTag(npcObj, data);
        }
        
        void CreateNameTag(GameObject npcObj, NPCData data)
        {
            GameObject nameTag = new GameObject("NameTag");
            nameTag.transform.SetParent(npcObj.transform);
            nameTag.transform.localPosition = new Vector3(0, data.height + 0.3f, 0);
            
            TextMesh textMesh = nameTag.AddComponent<TextMesh>();
            textMesh.text = data.displayName;
            textMesh.fontSize = 20;
            textMesh.characterSize = 0.05f;
            textMesh.anchor = TextAnchor.MiddleCenter;
            textMesh.alignment = TextAlignment.Center;
            textMesh.color = Color.white;
            
            // Adiciona outline/sombra
            GameObject shadow = new GameObject("Shadow");
            shadow.transform.SetParent(nameTag.transform);
            shadow.transform.localPosition = new Vector3(0.02f, -0.02f, 0.01f);
            
            TextMesh shadowMesh = shadow.AddComponent<TextMesh>();
            shadowMesh.text = data.displayName;
            shadowMesh.fontSize = 20;
            shadowMesh.characterSize = 0.05f;
            shadowMesh.anchor = TextAnchor.MiddleCenter;
            shadowMesh.alignment = TextAlignment.Center;
            shadowMesh.color = Color.black;
            
            // Billboard
            nameTag.AddComponent<BillboardText>();
        }
        
        void ApplyMaterial(GameObject obj, Color color)
        {
            Renderer renderer = obj.GetComponent<Renderer>();
            if (renderer != null)
            {
                Material mat = new Material(Shader.Find("Standard"));
                mat.color = color;
                renderer.material = mat;
            }
        }
        
        void CleanupDistantNPCs()
        {
            if (playerTransform == null) return;
            
            float maxDistance = generationRadius * 2f;
            Vector3 playerPos = playerTransform.position;
            
            for (int i = activeNPCs.Count - 1; i >= 0; i--)
            {
                var npc = activeNPCs[i];
                if (npc == null)
                {
                    activeNPCs.RemoveAt(i);
                    continue;
                }
                
                float distance = Vector3.Distance(npc.transform.position, playerPos);
                if (distance > maxDistance)
                {
                    // Remove NPC muito distante
                    activeNPCs.RemoveAt(i);
                    Destroy(npc.gameObject);
                }
            }
        }
        
        /// <summary>
        /// Retorna todos os NPCs ativos
        /// </summary>
        public List<NPCController> GetAllNPCs()
        {
            return new List<NPCController>(activeNPCs);
        }
        
        /// <summary>
        /// Retorna NPCs próximos a uma posição
        /// </summary>
        public List<NPCController> GetNPCsInRadius(Vector3 position, float radius)
        {
            List<NPCController> nearby = new List<NPCController>();
            
            foreach (var npc in activeNPCs)
            {
                if (npc != null && Vector3.Distance(npc.transform.position, position) <= radius)
                {
                    nearby.Add(npc);
                }
            }
            
            return nearby;
        }
        
        /// <summary>
        /// Encontra o NPC mais próximo de uma posição
        /// </summary>
        public NPCController GetNearestNPC(Vector3 position, float maxDistance = float.MaxValue)
        {
            NPCController nearest = null;
            float nearestDist = maxDistance;
            
            foreach (var npc in activeNPCs)
            {
                if (npc == null) continue;
                
                float dist = Vector3.Distance(npc.transform.position, position);
                if (dist < nearestDist)
                {
                    nearestDist = dist;
                    nearest = npc;
                }
            }
            
            return nearest;
        }
        
        void OnDrawGizmosSelected()
        {
            // Mostra área de geração
            if (playerTransform != null)
            {
                Gizmos.color = new Color(0, 1, 0, 0.2f);
                Gizmos.DrawSphere(playerTransform.position, generationRadius);
            }
        }
    }
}
