using UnityEngine;
using System.Collections.Generic;
using InvisibleScars.NPCs;
using InvisibleScars.AI;
using InvisibleScars.Inventory;
using InvisibleScars.UI;
using ProceduralWorld.Buildings;
using ProceduralWorld.Cities;

namespace InvisibleScars.NPCs
{
    /// <summary>
    /// Spawner de NPCs de loja em assentamentos
    /// Integra com CityManager para posicionar NPCs em locais apropriados
    /// </summary>
    public class NPCShopSpawner : MonoBehaviour
    {
        public static NPCShopSpawner Instance { get; private set; }

        [Header("Spawn Settings")]
        public bool spawnOnStart = true;
        public int maxNPCsPerSettlement = 5;
        public int maxTotalNPCs = 20; // Limit total NPCs for performance
        public float npcSpacing = 8f;

        [Header("NPC Prefabs")]
        public GameObject blacksmithPrefab;
        public GameObject armorerPrefab;
        public GameObject tailorPrefab;
        public GameObject alchemistPrefab;
        public GameObject informantPrefab;
        public GameObject generalMerchantPrefab;

        [Header("Debug")]
        public bool debugMode = true;
        public bool spawnTestNPCs = false;
        public Vector3 testSpawnPosition = new Vector3(10, 0, 10);

        // NPCs spawados
        private List<NPCShopkeeper> spawnedNPCs = new List<NPCShopkeeper>();
        private Dictionary<Vector2Int, List<NPCShopkeeper>> npcsBySettlement = new Dictionary<Vector2Int, List<NPCShopkeeper>>();
        private Queue<GameObject> npcPool = new Queue<GameObject>();

        private void Awake()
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

        private void Start()
        {
            // Garante que sistemas necessários existam
            EnsureRequiredSystems();

            if (spawnOnStart)
            {
                SpawnNPCsForWorld();
            }

            if (spawnTestNPCs)
            {
                SpawnTestNPCs();
            }
        }

        /// <summary>
        /// Garante que sistemas necessários existam
        /// </summary>
        private void EnsureRequiredSystems()
        {
            // OllamaClient
            if (OllamaClient.Instance == null)
            {
                GameObject ollamaObj = new GameObject("OllamaClient");
                ollamaObj.AddComponent<OllamaClient>();
                Debug.Log("[NPCShopSpawner] OllamaClient criado");
            }

            // ItemDatabase
            if (ItemDatabase.Instance == null)
            {
                GameObject itemDbObj = new GameObject("ItemDatabase");
                itemDbObj.AddComponent<ItemDatabase>();
                Debug.Log("[NPCShopSpawner] ItemDatabase criado");
            }

            // PlayerInventory
            if (PlayerInventory.Instance == null)
            {
                GameObject invObj = new GameObject("PlayerInventory");
                invObj.AddComponent<PlayerInventory>();
                Debug.Log("[NPCShopSpawner] PlayerInventory criado");
            }

            // ShopUI
            if (ShopUI.Instance == null)
            {
                CreateShopUI();
            }
        }

        /// <summary>
        /// Cria UI de loja básica
        /// </summary>
        private void CreateShopUI()
        {
            // Cria Canvas se não existir
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                GameObject canvasObj = new GameObject("ShopCanvas");
                canvas = canvasObj.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
                canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();
            }

            // Cria ShopUI
            GameObject shopUIObj = new GameObject("ShopUI");
            shopUIObj.transform.SetParent(canvas.transform);
            ShopUI shopUI = shopUIObj.AddComponent<ShopUI>();

            // Cria painel principal
            shopUI.shopPanel = CreateUIPanel(shopUIObj.transform, "ShopPanel", new Vector2(800, 600));
            shopUI.shopPanel.SetActive(false);

            // Nome da loja
            shopUI.shopNameText = CreateUIText(shopUI.shopPanel.transform, "ShopName", 
                new Vector2(0, 260), new Vector2(400, 50), 24, TextAnchor.MiddleCenter);

            // Diálogo do NPC
            shopUI.npcDialogueText = CreateUIText(shopUI.shopPanel.transform, "NPCDialogue",
                new Vector2(0, 200), new Vector2(700, 80), 16, TextAnchor.UpperLeft);

            // Ouro do jogador
            shopUI.playerGoldText = CreateUIText(shopUI.shopPanel.transform, "PlayerGold",
                new Vector2(300, 260), new Vector2(150, 40), 18, TextAnchor.MiddleRight);

            // Container de itens da loja
            GameObject shopItemsObj = new GameObject("ShopItemsContainer");
            shopItemsObj.transform.SetParent(shopUI.shopPanel.transform);
            RectTransform shopItemsRect = shopItemsObj.AddComponent<RectTransform>();
            shopItemsRect.anchoredPosition = new Vector2(-150, -50);
            shopItemsRect.sizeDelta = new Vector2(350, 400);
            UnityEngine.UI.VerticalLayoutGroup shopLayout = shopItemsObj.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            shopLayout.spacing = 5;
            shopLayout.padding = new RectOffset(10, 10, 10, 10);
            shopUI.shopItemsContainer = shopItemsObj.transform;

            // Container de itens do jogador
            GameObject playerItemsObj = new GameObject("PlayerItemsContainer");
            playerItemsObj.transform.SetParent(shopUI.shopPanel.transform);
            RectTransform playerItemsRect = playerItemsObj.AddComponent<RectTransform>();
            playerItemsRect.anchoredPosition = new Vector2(150, -50);
            playerItemsRect.sizeDelta = new Vector2(350, 400);
            UnityEngine.UI.VerticalLayoutGroup playerLayout = playerItemsObj.AddComponent<UnityEngine.UI.VerticalLayoutGroup>();
            playerLayout.spacing = 5;
            playerLayout.padding = new RectOffset(10, 10, 10, 10);
            shopUI.playerItemsContainer = playerItemsObj.transform;

            // Painel de detalhes do item
            shopUI.itemDetailsPanel = CreateUIPanel(shopUI.shopPanel.transform, "ItemDetails", new Vector2(300, 200));
            RectTransform detailsRect = shopUI.itemDetailsPanel.GetComponent<RectTransform>();
            detailsRect.anchoredPosition = new Vector2(0, -220);

            // Botões
            shopUI.buyTabButton = CreateUIButton(shopUI.shopPanel.transform, "BuyTab", "Comprar",
                new Vector2(-100, 140), new Vector2(100, 35));
            shopUI.sellTabButton = CreateUIButton(shopUI.shopPanel.transform, "SellTab", "Vender",
                new Vector2(100, 140), new Vector2(100, 35));
            shopUI.gossipButton = CreateUIButton(shopUI.shopPanel.transform, "Gossip", "Fofoca",
                new Vector2(-300, 140), new Vector2(80, 35));
            shopUI.questButton = CreateUIButton(shopUI.shopPanel.transform, "Quest", "Missão",
                new Vector2(300, 140), new Vector2(80, 35));
            shopUI.closeButton = CreateUIButton(shopUI.shopPanel.transform, "Close", "X",
                new Vector2(380, 280), new Vector2(40, 40));

            // Botões de ação
            shopUI.buyButton = CreateUIButton(shopUI.itemDetailsPanel.transform, "Buy", "Comprar",
                new Vector2(-70, -80), new Vector2(100, 35));
            shopUI.sellButton = CreateUIButton(shopUI.itemDetailsPanel.transform, "Sell", "Vender",
                new Vector2(70, -80), new Vector2(100, 35));

            Debug.Log("[NPCShopSpawner] ShopUI criada");
        }

        private GameObject CreateUIPanel(Transform parent, string name, Vector2 size)
        {
            GameObject panel = new GameObject(name);
            panel.transform.SetParent(parent);
            
            RectTransform rect = panel.AddComponent<RectTransform>();
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = size;

            UnityEngine.UI.Image bg = panel.AddComponent<UnityEngine.UI.Image>();
            bg.color = new Color(0.1f, 0.1f, 0.15f, 0.95f);

            return panel;
        }

        private TMPro.TextMeshProUGUI CreateUIText(Transform parent, string name, Vector2 position, Vector2 size, int fontSize, TextAnchor alignment)
        {
            GameObject textObj = new GameObject(name);
            textObj.transform.SetParent(parent);

            RectTransform rect = textObj.AddComponent<RectTransform>();
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            TMPro.TextMeshProUGUI text = textObj.AddComponent<TMPro.TextMeshProUGUI>();
            text.fontSize = fontSize;
            text.color = Color.white;
            text.alignment = alignment == TextAnchor.MiddleCenter ? 
                TMPro.TextAlignmentOptions.Center : TMPro.TextAlignmentOptions.TopLeft;

            return text;
        }

        private UnityEngine.UI.Button CreateUIButton(Transform parent, string name, string label, Vector2 position, Vector2 size)
        {
            GameObject buttonObj = new GameObject(name);
            buttonObj.transform.SetParent(parent);

            RectTransform rect = buttonObj.AddComponent<RectTransform>();
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            UnityEngine.UI.Image bg = buttonObj.AddComponent<UnityEngine.UI.Image>();
            bg.color = new Color(0.3f, 0.3f, 0.4f);

            UnityEngine.UI.Button button = buttonObj.AddComponent<UnityEngine.UI.Button>();
            var colors = button.colors;
            colors.highlightedColor = new Color(0.4f, 0.4f, 0.6f);
            colors.pressedColor = new Color(0.2f, 0.2f, 0.3f);
            button.colors = colors;

            // Label
            GameObject labelObj = new GameObject("Label");
            labelObj.transform.SetParent(buttonObj.transform);
            RectTransform labelRect = labelObj.AddComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;

            TMPro.TextMeshProUGUI text = labelObj.AddComponent<TMPro.TextMeshProUGUI>();
            text.text = label;
            text.fontSize = 14;
            text.color = Color.white;
            text.alignment = TMPro.TextAlignmentOptions.Center;

            return button;
        }

        /// <summary>
        /// Spawna NPCs para todo o mundo
        /// </summary>
        public void SpawnNPCsForWorld()
        {
            if (CityManager.Instance == null)
            {
                Debug.LogWarning("[NPCShopSpawner] CityManager não encontrado. Spawnando NPCs de teste.");
                SpawnTestNPCs();
                return;
            }

            // Obtém assentamentos
            var settlements = GetSettlements();
            
            foreach (var settlement in settlements)
            {
                SpawnNPCsForSettlement(settlement);
            }

            Debug.Log($"[NPCShopSpawner] Spawnou {spawnedNPCs.Count} NPCs no mundo");
        }

        /// <summary>
        /// Spawna NPCs para um assentamento específico
        /// </summary>
        private void SpawnNPCsForSettlement(SettlementInfo settlement)
        {
            // Determina quais tipos de lojas baseado no tamanho do assentamento
            List<ShopType> shopTypes = GetShopTypesForSettlement(settlement.type);
            int npcCount = Mathf.Min(shopTypes.Count, maxNPCsPerSettlement);

            List<NPCShopkeeper> settlementNPCs = new List<NPCShopkeeper>();

            for (int i = 0; i < npcCount; i++)
            {
                Vector3 position = settlement.position + GetNPCOffset(i, npcCount);
                NPCShopkeeper npc = SpawnNPC(shopTypes[i], position, settlement.name);

                if (npc != null)
                {
                    settlementNPCs.Add(npc);
                    spawnedNPCs.Add(npc);
                }
            }

            npcsBySettlement[settlement.gridPosition] = settlementNPCs;

            if (debugMode)
            {
                Debug.Log($"[NPCShopSpawner] Spawnou {settlementNPCs.Count} NPCs em {settlement.name}");
            }
        }

        /// <summary>
        /// Determina tipos de loja baseado no tipo de assentamento
        /// </summary>
        private List<ShopType> GetShopTypesForSettlement(SettlementType type)
        {
            List<ShopType> shops = new List<ShopType>();

            switch (type)
            {
                case SettlementType.Capital:
                    shops.Add(ShopType.Weapons);
                    shops.Add(ShopType.Armor);
                    shops.Add(ShopType.Clothing);
                    shops.Add(ShopType.Potions);
                    shops.Add(ShopType.Clues);
                    break;

                case SettlementType.City:
                    shops.Add(ShopType.Weapons);
                    shops.Add(ShopType.Armor);
                    shops.Add(ShopType.Potions);
                    shops.Add(ShopType.Clothing);
                    break;

                case SettlementType.Town:
                    shops.Add(ShopType.Weapons);
                    shops.Add(ShopType.Potions);
                    shops.Add(ShopType.General);
                    break;

                case SettlementType.Village:
                    shops.Add(ShopType.General);
                    if (Random.value > 0.5f) shops.Add(ShopType.Potions);
                    break;

                case SettlementType.Fortress:
                    shops.Add(ShopType.Weapons);
                    shops.Add(ShopType.Armor);
                    break;

                default:
                    shops.Add(ShopType.General);
                    break;
            }

            return shops;
        }

        /// <summary>
        /// Calcula offset para posição do NPC
        /// </summary>
        private Vector3 GetNPCOffset(int index, int total)
        {
            float angle = (float)index / total * Mathf.PI * 2f;
            float radius = npcSpacing * (total > 3 ? 1.5f : 1f);
            
            return new Vector3(
                Mathf.Cos(angle) * radius,
                0,
                Mathf.Sin(angle) * radius
            );
        }

        /// <summary>
        /// Spawna um NPC específico
        /// </summary>
        public NPCShopkeeper SpawnNPC(ShopType shopType, Vector3 position, string locationName = "Vila")
        {
            if (spawnedNPCs.Count >= maxTotalNPCs)
            {
                if (debugMode) Debug.Log($"Max NPCs reached ({maxTotalNPCs}), skipping spawn");
                return null;
            }

            GameObject npcObj;

            // Usa prefab se disponível, senão cria manualmente
            GameObject prefab = GetPrefabForShopType(shopType);
            
            if (prefab != null)
            {
                npcObj = Instantiate(prefab, position, Quaternion.identity);
            }
            else
            {
                npcObj = new GameObject($"NPC_{shopType}");
                npcObj.transform.position = position;

                // Adiciona componente apropriado
                NPCShopkeeper npc = shopType switch
                {
                    ShopType.Weapons => npcObj.AddComponent<BlacksmithNPC>(),
                    ShopType.Armor => npcObj.AddComponent<ArmorerNPC>(),
                    ShopType.Clothing => npcObj.AddComponent<TailorNPC>(),
                    ShopType.Potions => npcObj.AddComponent<AlchemistNPC>(),
                    ShopType.Clues => npcObj.AddComponent<InformantNPC>(),
                    _ => npcObj.AddComponent<NPCShopkeeper>()
                };

                npc.shopLocation = locationName;
            }

            NPCShopkeeper shopkeeper = npcObj.GetComponent<NPCShopkeeper>();
            
            if (shopkeeper != null)
            {
                shopkeeper.shopLocation = locationName;
                
                // Configura eventos
                shopkeeper.OnShopOpened += () => OnNPCShopOpened(shopkeeper);
            }

            if (debugMode)
            {
                Debug.Log($"[NPCShopSpawner] Spawnou {shopType} NPC em {position}");
            }

            return shopkeeper;
        }

        /// <summary>
        /// Retorna prefab para tipo de loja
        /// </summary>
        private GameObject GetPrefabForShopType(ShopType shopType)
        {
            return shopType switch
            {
                ShopType.Weapons => blacksmithPrefab,
                ShopType.Armor => armorerPrefab,
                ShopType.Clothing => tailorPrefab,
                ShopType.Potions => alchemistPrefab,
                ShopType.Clues => informantPrefab,
                ShopType.General => generalMerchantPrefab,
                _ => null
            };
        }

        /// <summary>
        /// Chamado quando loja de um NPC é aberta
        /// </summary>
        private void OnNPCShopOpened(NPCShopkeeper shopkeeper)
        {
            if (ShopUI.Instance != null)
            {
                ShopUI.Instance.OpenShop(shopkeeper);
            }
        }

        /// <summary>
        /// Spawna NPCs de teste
        /// </summary>
        public void SpawnTestNPCs()
        {
            Debug.Log("[NPCShopSpawner] Spawnando NPCs de teste...");

            // Spawna um de cada tipo em posições de teste
            SpawnNPC(ShopType.Weapons, testSpawnPosition + new Vector3(0, 0, 0), "Vila de Teste");
            SpawnNPC(ShopType.Armor, testSpawnPosition + new Vector3(10, 0, 0), "Vila de Teste");
            SpawnNPC(ShopType.Clothing, testSpawnPosition + new Vector3(20, 0, 0), "Vila de Teste");
            SpawnNPC(ShopType.Potions, testSpawnPosition + new Vector3(0, 0, 10), "Vila de Teste");
            SpawnNPC(ShopType.Clues, testSpawnPosition + new Vector3(10, 0, 10), "Vila de Teste");
        }

        /// <summary>
        /// Obtém informações de assentamentos (stub - integra com CityManager)
        /// </summary>
        private List<SettlementInfo> GetSettlements()
        {
            List<SettlementInfo> settlements = new List<SettlementInfo>();

            // Tenta obter do CityManager via reflexão ou interface
            // Por enquanto, retorna lista vazia e depende de SpawnTestNPCs
            
            return settlements;
        }

        /// <summary>
        /// Retorna NPC mais próximo de uma posição
        /// </summary>
        public NPCShopkeeper GetNearestNPC(Vector3 position, float maxDistance = 50f)
        {
            NPCShopkeeper nearest = null;
            float nearestDist = maxDistance;

            foreach (var npc in spawnedNPCs)
            {
                if (npc == null) continue;
                
                float dist = Vector3.Distance(position, npc.transform.position);
                if (dist < nearestDist)
                {
                    nearestDist = dist;
                    nearest = npc;
                }
            }

            return nearest;
        }

        /// <summary>
        /// Retorna todos os NPCs de um tipo
        /// </summary>
        public List<NPCShopkeeper> GetNPCsByType(ShopType shopType)
        {
            List<NPCShopkeeper> result = new List<NPCShopkeeper>();

            foreach (var npc in spawnedNPCs)
            {
                if (npc != null && npc.shopType == shopType)
                {
                    result.Add(npc);
                }
            }

            return result;
        }
    }

    /// <summary>
    /// Informações básicas de um assentamento (para integração)
    /// </summary>
    public struct SettlementInfo
    {
        public string name;
        public Vector3 position;
        public Vector2Int gridPosition;
        public SettlementType type;
    }

    /// <summary>
    /// Tipo de assentamento (espelho do CityManager)
    /// </summary>
    public enum SettlementType
    {
        Village,
        Town,
        City,
        Capital,
        Fortress,
        Port,
        Outpost
    }
}
