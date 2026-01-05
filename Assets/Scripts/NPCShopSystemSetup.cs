using UnityEngine;
using InvisibleScars.AI;
using InvisibleScars.Inventory;
using InvisibleScars.NPCs;
using InvisibleScars.UI;

namespace InvisibleScars
{
    /// <summary>
    /// Setup inicial para o sistema de NPCs de loja com diálogos LLM
    /// Adicione este componente à cena para inicializar todos os sistemas necessários
    /// </summary>
    public class NPCShopSystemSetup : MonoBehaviour
    {
        [Header("Ollama LLM Settings")]
        public string ollamaUrl = "http://localhost:11434/api/generate";
        public string modelName = "gemma3:1b";
        public bool testConnectionOnStart = true;

        [Header("NPC Spawning")]
        public bool spawnNPCsOnStart = true;
        public bool spawnTestNPCs = true;
        public Vector3 testSpawnCenter = new Vector3(50, 0, 50);

        [Header("Player Setup")]
        public bool addInteractionToPlayer = true;

        [Header("Debug")]
        public bool showDebugInfo = true;

        private void Start()
        {
            Debug.Log("=== InvisibleScars NPC Shop System ===");
            Debug.Log("Inicializando sistema de NPCs com diálogos LLM...");

            // 1. OllamaClient
            SetupOllamaClient();

            // 2. ItemDatabase
            SetupItemDatabase();

            // 3. PlayerInventory
            SetupPlayerInventory();

            // 4. ShopUI
            SetupShopUI();

            // 5. NPCShopSpawner
            SetupNPCSpawner();

            // 6. Player Interaction
            SetupPlayerInteraction();

            Debug.Log("=== Sistema de NPCs inicializado! ===");
            Debug.Log("Pressione [E] para interagir com NPCs de loja");
            Debug.Log($"NPCs usarão Ollama ({modelName}) em {ollamaUrl}");
        }

        private void SetupOllamaClient()
        {
            if (OllamaClient.Instance == null)
            {
                GameObject ollamaObj = new GameObject("OllamaClient");
                OllamaClient client = ollamaObj.AddComponent<OllamaClient>();
                client.ollamaUrl = ollamaUrl;
                client.modelName = modelName;
                client.debugMode = showDebugInfo;

                if (testConnectionOnStart)
                {
                    client.TestConnection((success) =>
                    {
                        if (success)
                        {
                            Debug.Log($"✅ Ollama conectado com sucesso! Modelo: {modelName}");
                        }
                        else
                        {
                            Debug.LogWarning("⚠️ Ollama não encontrado. NPCs usarão diálogos fallback.");
                            Debug.LogWarning("Para habilitar LLM, inicie Ollama com: ollama run gemma3:1b");
                        }
                    });
                }

                Debug.Log("[Setup] OllamaClient criado");
            }
        }

        private void SetupItemDatabase()
        {
            if (ItemDatabase.Instance == null)
            {
                GameObject itemDbObj = new GameObject("ItemDatabase");
                itemDbObj.AddComponent<ItemDatabase>();
                Debug.Log("[Setup] ItemDatabase criado");
            }
        }

        private void SetupPlayerInventory()
        {
            if (PlayerInventory.Instance == null)
            {
                GameObject invObj = new GameObject("PlayerInventory");
                PlayerInventory inventory = invObj.AddComponent<PlayerInventory>();
                inventory.gold = 500; // Ouro inicial
                Debug.Log("[Setup] PlayerInventory criado com 500 ouro");
            }
        }

        private void SetupShopUI()
        {
            if (ShopUI.Instance == null)
            {
                // Cria Canvas se não existir
                Canvas canvas = FindObjectOfType<Canvas>();
                if (canvas == null)
                {
                    GameObject canvasObj = new GameObject("GameCanvas");
                    canvas = canvasObj.AddComponent<Canvas>();
                    canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                    canvas.sortingOrder = 100;
                    
                    UnityEngine.UI.CanvasScaler scaler = canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
                    scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
                    scaler.referenceResolution = new Vector2(1920, 1080);
                    
                    canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();
                }

                // ShopUI será criada pelo NPCShopSpawner
                Debug.Log("[Setup] Canvas preparado para ShopUI");
            }
        }

        private void SetupNPCSpawner()
        {
            if (NPCShopSpawner.Instance == null)
            {
                GameObject spawnerObj = new GameObject("NPCShopSpawner");
                NPCShopSpawner spawner = spawnerObj.AddComponent<NPCShopSpawner>();
                spawner.spawnOnStart = spawnNPCsOnStart;
                spawner.spawnTestNPCs = spawnTestNPCs;
                spawner.testSpawnPosition = testSpawnCenter;
                spawner.debugMode = showDebugInfo;
                Debug.Log("[Setup] NPCShopSpawner criado");
            }
        }

        private void SetupPlayerInteraction()
        {
            if (!addInteractionToPlayer) return;

            // Encontra o player
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                // Tenta encontrar Ellysa
                EllysaPlayerController ellysa = FindObjectOfType<EllysaPlayerController>();
                if (ellysa != null)
                {
                    player = ellysa.gameObject;
                }
            }

            if (player != null)
            {
                // Verifica se já tem o componente de interação
                if (player.GetComponent<InvisibleScars.Player.PlayerNPCInteraction>() == null)
                {
                    player.AddComponent<InvisibleScars.Player.PlayerNPCInteraction>();
                    Debug.Log("[Setup] PlayerNPCInteraction adicionado ao player");
                }
            }
            else
            {
                Debug.LogWarning("[Setup] Player não encontrado. Interação com NPCs pode não funcionar.");
            }
        }

        /// <summary>
        /// Spawna um NPC de teste manualmente
        /// </summary>
        [ContextMenu("Spawn Test NPCs")]
        public void SpawnTestNPCsManually()
        {
            if (NPCShopSpawner.Instance != null)
            {
                NPCShopSpawner.Instance.SpawnTestNPCs();
            }
        }

        /// <summary>
        /// Testa conexão com Ollama
        /// </summary>
        [ContextMenu("Test Ollama Connection")]
        public void TestOllamaConnection()
        {
            if (OllamaClient.Instance != null)
            {
                OllamaClient.Instance.TestConnection((success) =>
                {
                    Debug.Log(success ? "✅ Ollama está online!" : "❌ Ollama não encontrado");
                });
            }
        }

        /// <summary>
        /// Gera um diálogo de teste
        /// </summary>
        [ContextMenu("Test LLM Dialogue")]
        public void TestLLMDialogue()
        {
            if (OllamaClient.Instance == null)
            {
                Debug.LogError("OllamaClient não encontrado!");
                return;
            }

            NPCContext testContext = new NPCContext
            {
                npcName = "Garrick o Forjador",
                shopType = ShopType.Weapons,
                personality = NPCPersonality.Grumpy,
                situation = NPCInteraction.Greeting,
                location = "Vila de Teste"
            };

            OllamaClient.Instance.GenerateNPCDialogue(testContext,
                (response) => Debug.Log($"🗣️ Resposta LLM: {response}"),
                (error) => Debug.LogError($"❌ Erro: {error}")
            );
        }

        /// <summary>
        /// Adiciona ouro ao jogador (para testes)
        /// </summary>
        [ContextMenu("Add 1000 Gold")]
        public void AddTestGold()
        {
            if (PlayerInventory.Instance != null)
            {
                PlayerInventory.Instance.AddGold(1000);
                Debug.Log("💰 Adicionado 1000 ouro para testes");
            }
        }

        private void OnGUI()
        {
            if (!showDebugInfo) return;

            GUILayout.BeginArea(new Rect(10, 10, 300, 200));
            GUILayout.BeginVertical("box");
            
            GUILayout.Label("=== NPC Shop System ===");
            
            if (OllamaClient.Instance != null)
                GUILayout.Label($"LLM: {modelName}");
            
            if (PlayerInventory.Instance != null)
                GUILayout.Label($"Ouro: {PlayerInventory.Instance.gold}");
            
            if (ItemDatabase.Instance != null)
                GUILayout.Label($"Itens no DB: {ItemDatabase.Instance.weapons.Count + ItemDatabase.Instance.armors.Count + ItemDatabase.Instance.potions.Count}");
            
            GUILayout.Label("Pressione [E] para interagir");
            
            GUILayout.EndVertical();
            GUILayout.EndArea();
        }
    }
}
