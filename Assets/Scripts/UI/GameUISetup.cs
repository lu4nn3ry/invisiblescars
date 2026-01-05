using UnityEngine;

namespace InvisibleScars.UI
{
    /// <summary>
    /// Setup para UI de Inventário Minecraft e Minimapa GTA SA
    /// Adicione este script a um GameObject vazio na cena
    /// </summary>
    public class GameUISetup : MonoBehaviour
    {
        [Header("UI Systems")]
        public bool createMinecraftInventory = true;
        public bool createGTAMinimap = true;

        [Header("Auto-Find References")]
        public bool autoFindPlayer = true;
        public bool autoFindColossus = true;

        [Header("Manual References (optional)")]
        public Transform playerTransform;
        public Transform colossusTransform;

        private MinecraftInventoryUI inventoryUI;
        private GTAMinimapUI minimapUI;

        void Start()
        {
            // Create UI Canvas
            Canvas mainCanvas = CreateMainCanvas();

            // Create Inventory UI
            if (createMinecraftInventory)
            {
                CreateInventoryUI(mainCanvas.transform);
            }

            // Create Minimap UI
            if (createGTAMinimap)
            {
                CreateMinimapUI(mainCanvas.transform);
            }

            // Auto-find references
            if (autoFindPlayer)
            {
                FindPlayerReference();
            }

            if (autoFindColossus)
            {
                FindColossusReference();
            }

            // Apply references
            ApplyReferences();

            Debug.Log("[GameUISetup] UI systems initialized!");
        }

        private Canvas CreateMainCanvas()
        {
            // Check if canvas already exists
            Canvas existingCanvas = FindObjectOfType<Canvas>();
            if (existingCanvas != null && existingCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                return existingCanvas;
            }

            // Create new canvas
            GameObject canvasObj = new GameObject("GameUICanvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            UnityEngine.UI.CanvasScaler scaler = canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
            scaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = UnityEngine.UI.CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();

            // Add EventSystem if needed
            if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                GameObject eventSystem = new GameObject("EventSystem");
                eventSystem.AddComponent<UnityEngine.EventSystems.EventSystem>();
                eventSystem.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }

            return canvas;
        }

        private void CreateInventoryUI(Transform parent)
        {
            GameObject inventoryObj = new GameObject("MinecraftInventoryUI");
            inventoryObj.transform.SetParent(parent);

            RectTransform rect = inventoryObj.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            inventoryUI = inventoryObj.AddComponent<MinecraftInventoryUI>();

            Debug.Log("[GameUISetup] Minecraft Inventory UI created. Press 'I' to toggle.");
        }

        private void CreateMinimapUI(Transform parent)
        {
            GameObject minimapObj = new GameObject("GTAMinimapUI");
            minimapObj.transform.SetParent(parent);

            RectTransform rect = minimapObj.AddComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.zero;
            rect.pivot = Vector2.zero;
            rect.anchoredPosition = new Vector2(20, 20);
            rect.sizeDelta = new Vector2(220, 260);

            minimapUI = minimapObj.AddComponent<GTAMinimapUI>();

            Debug.Log("[GameUISetup] GTA SA Minimap UI created.");
        }

        private void FindPlayerReference()
        {
            if (playerTransform != null) return;

            // Try by tag
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTransform = player.transform;
                return;
            }

            // Try by common names
            string[] playerNames = { "Player", "Ellysa", "EllysaPlayer", "PlayerCharacter" };
            foreach (string name in playerNames)
            {
                player = GameObject.Find(name);
                if (player != null)
                {
                    playerTransform = player.transform;
                    return;
                }
            }

            // Try by component
            var playerController = FindObjectOfType<CharacterController>();
            if (playerController != null)
            {
                playerTransform = playerController.transform;
            }
        }

        private void FindColossusReference()
        {
            if (colossusTransform != null) return;

            // Find ColossusEnemy component
            ColossusEnemy colossus = FindObjectOfType<ColossusEnemy>();
            if (colossus != null)
            {
                colossusTransform = colossus.transform;
                return;
            }

            // Try by name
            string[] colossusNames = { "Colossus", "ColossusEnemy", "Giant", "Boss" };
            foreach (string name in colossusNames)
            {
                GameObject obj = GameObject.Find(name);
                if (obj != null)
                {
                    colossusTransform = obj.transform;
                    return;
                }
            }
        }

        private void ApplyReferences()
        {
            if (minimapUI != null)
            {
                if (playerTransform != null)
                {
                    minimapUI.SetPlayer(playerTransform);
                    Debug.Log($"[GameUISetup] Player set: {playerTransform.name}");
                }

                if (colossusTransform != null)
                {
                    minimapUI.SetColossusTarget(colossusTransform);
                    Debug.Log($"[GameUISetup] Colossus target set: {colossusTransform.name}");
                }
            }
        }

        void Update()
        {
            // Retry finding references if not set
            if (playerTransform == null && autoFindPlayer)
            {
                FindPlayerReference();
                if (playerTransform != null && minimapUI != null)
                {
                    minimapUI.SetPlayer(playerTransform);
                }
            }

            if (colossusTransform == null && autoFindColossus)
            {
                FindColossusReference();
                if (colossusTransform != null && minimapUI != null)
                {
                    minimapUI.SetColossusTarget(colossusTransform);
                }
            }
        }
    }
}
