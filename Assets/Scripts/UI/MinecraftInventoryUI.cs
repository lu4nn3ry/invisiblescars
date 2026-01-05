using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections.Generic;
using InvisibleScars.Inventory;

namespace InvisibleScars.UI
{
    /// <summary>
    /// UI de Inventário estilo Minecraft
    /// Grid de slots com drag & drop, hotbar, e equipamento
    /// </summary>
    public class MinecraftInventoryUI : MonoBehaviour
    {
        public static MinecraftInventoryUI Instance { get; private set; }

        [Header("Inventory Settings")]
        public int inventoryRows = 4;
        public int inventoryCols = 9;
        public int hotbarSlots = 9;
        public int selectedHotbarSlot = 0;

        [Header("UI References")]
        public GameObject inventoryPanel;
        public Transform inventoryGrid;
        public Transform hotbarGrid;
        public Transform equipmentPanel;
        public GameObject slotPrefab;

        [Header("Drag & Drop")]
        public Transform dragItemTransform;
        public Image dragItemIcon;

        [Header("Tooltip")]
        public GameObject tooltipPanel;
        public TextMeshProUGUI tooltipName;
        public TextMeshProUGUI tooltipDescription;
        public TextMeshProUGUI tooltipStats;
        public Image tooltipRarityBar;

        [Header("Visual Settings")]
        public Color slotNormalColor = new Color(0.55f, 0.55f, 0.55f);
        public Color slotHighlightColor = new Color(0.7f, 0.7f, 0.7f);
        public Color slotSelectedColor = new Color(0.9f, 0.9f, 0.9f);
        public Color emptySlotColor = new Color(0.14f, 0.14f, 0.14f);
        public float slotSize = 50f;
        public float slotSpacing = 4f;

        [Header("Controls")]
        public KeyCode inventoryKey = KeyCode.I;
        public KeyCode dropKey = KeyCode.Q;

        // State
        private List<InventorySlot> inventorySlots = new List<InventorySlot>();
        private List<InventorySlot> hotbarUISlots = new List<InventorySlot>();
        private InventorySlot[] equipmentSlots = new InventorySlot[8]; // Head, Chest, Legs, Boots, Gloves, Shield, Weapon, Cloak
        private InventorySlot dragSourceSlot;
        private InventoryItem draggedItem;
        private bool isInventoryOpen = false;
        private Canvas canvas;

        private void Awake()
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

        private void Start()
        {
            canvas = GetComponentInParent<Canvas>();
            if (canvas == null)
            {
                CreateCanvas();
            }

            CreateInventoryUI();
            
            if (inventoryPanel != null)
                inventoryPanel.SetActive(false);

            if (tooltipPanel != null)
                tooltipPanel.SetActive(false);

            if (dragItemTransform != null)
                dragItemTransform.gameObject.SetActive(false);
        }

        private void Update()
        {
            // Toggle inventory
            if (Input.GetKeyDown(inventoryKey))
            {
                ToggleInventory();
            }

            // Hotbar number keys
            for (int i = 0; i < Mathf.Min(hotbarSlots, 9); i++)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                {
                    SelectHotbarSlot(i);
                }
            }

            // Scroll wheel for hotbar
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            if (scroll != 0 && !isInventoryOpen)
            {
                int newSlot = selectedHotbarSlot + (scroll > 0 ? -1 : 1);
                if (newSlot < 0) newSlot = hotbarSlots - 1;
                if (newSlot >= hotbarSlots) newSlot = 0;
                SelectHotbarSlot(newSlot);
            }

            // Drop item
            if (Input.GetKeyDown(dropKey) && isInventoryOpen)
            {
                DropSelectedItem();
            }

            // Update drag position
            if (draggedItem != null && dragItemTransform != null)
            {
                dragItemTransform.position = Input.mousePosition;
            }

            // Close with ESC
            if (Input.GetKeyDown(KeyCode.Escape) && isInventoryOpen)
            {
                CloseInventory();
            }
        }

        private void CreateCanvas()
        {
            GameObject canvasObj = new GameObject("InventoryCanvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;

            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);

            canvasObj.AddComponent<GraphicRaycaster>();

            transform.SetParent(canvasObj.transform);
            GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
        }

        private void CreateInventoryUI()
        {
            // Main inventory panel (Minecraft style dark gray)
            inventoryPanel = CreatePanel("InventoryPanel", transform, new Vector2(0, 0), 
                new Vector2(450, 500), new Color(0.75f, 0.75f, 0.75f));
            
            RectTransform invRect = inventoryPanel.GetComponent<RectTransform>();
            invRect.anchorMin = new Vector2(0.5f, 0.5f);
            invRect.anchorMax = new Vector2(0.5f, 0.5f);
            invRect.pivot = new Vector2(0.5f, 0.5f);

            // Title
            CreateText("InventoryTitle", inventoryPanel.transform, new Vector2(0, 220), 
                new Vector2(200, 30), "Inventário", 20, TextAlignmentOptions.Center, Color.black);

            // Equipment panel (left side)
            CreateEquipmentSlots();

            // Main inventory grid
            CreateInventoryGrid();

            // Hotbar (always visible)
            CreateHotbar();

            // Drag item holder
            CreateDragItem();

            // Tooltip
            CreateTooltip();

            // Stats display
            CreateStatsPanel();
        }

        private void CreateEquipmentSlots()
        {
            GameObject equipPanel = CreatePanel("EquipmentPanel", inventoryPanel.transform,
                new Vector2(-150, 50), new Vector2(80, 200), new Color(0.6f, 0.6f, 0.6f));

            // Equipment slots layout (Minecraft style)
            string[] slotNames = { "Cabeça", "Peito", "Pernas", "Pés", "Mãos", "Escudo", "Arma", "Capa" };
            Vector2[] positions = {
                new Vector2(0, 70),   // Head
                new Vector2(0, 20),   // Chest
                new Vector2(0, -30),  // Legs
                new Vector2(0, -80),  // Boots
                new Vector2(-30, -80), // Gloves
                new Vector2(30, 20),  // Shield
                new Vector2(-30, 20), // Weapon
                new Vector2(30, 70)   // Cloak
            };

            for (int i = 0; i < 8; i++)
            {
                InventorySlot slot = CreateSlot(equipPanel.transform, positions[i], i, SlotType.Equipment);
                slot.equipmentSlotIndex = i;
                equipmentSlots[i] = slot;
            }
        }

        private void CreateInventoryGrid()
        {
            GameObject gridPanel = CreatePanel("InventoryGrid", inventoryPanel.transform,
                new Vector2(50, -20), new Vector2(350, 200), new Color(0.6f, 0.6f, 0.6f));

            inventoryGrid = gridPanel.transform;

            // Create grid of slots
            float startX = -(inventoryCols * (slotSize + slotSpacing)) / 2f + slotSize / 2f;
            float startY = (inventoryRows * (slotSize + slotSpacing)) / 2f - slotSize / 2f;

            for (int row = 0; row < inventoryRows; row++)
            {
                for (int col = 0; col < inventoryCols; col++)
                {
                    int index = row * inventoryCols + col;
                    Vector2 pos = new Vector2(
                        startX + col * (slotSize + slotSpacing),
                        startY - row * (slotSize + slotSpacing)
                    );
                    
                    InventorySlot slot = CreateSlot(inventoryGrid, pos, index, SlotType.Inventory);
                    inventorySlots.Add(slot);
                }
            }
        }

        private void CreateHotbar()
        {
            // Hotbar panel (always visible at bottom)
            GameObject hotbarPanel = CreatePanel("HotbarPanel", transform,
                new Vector2(0, -480), new Vector2(500, 60), new Color(0, 0, 0, 0.7f));

            RectTransform hotbarRect = hotbarPanel.GetComponent<RectTransform>();
            hotbarRect.anchorMin = new Vector2(0.5f, 0);
            hotbarRect.anchorMax = new Vector2(0.5f, 0);
            hotbarRect.pivot = new Vector2(0.5f, 0);
            hotbarRect.anchoredPosition = new Vector2(0, 20);

            hotbarGrid = hotbarPanel.transform;

            // Create hotbar slots
            float startX = -(hotbarSlots * (slotSize + slotSpacing)) / 2f + slotSize / 2f;

            for (int i = 0; i < hotbarSlots; i++)
            {
                Vector2 pos = new Vector2(startX + i * (slotSize + slotSpacing), 0);
                InventorySlot slot = CreateSlot(hotbarGrid, pos, i, SlotType.Hotbar);
                hotbarUISlots.Add(slot);
            }

            SelectHotbarSlot(0);
        }

        private InventorySlot CreateSlot(Transform parent, Vector2 position, int index, SlotType type)
        {
            GameObject slotObj = new GameObject($"Slot_{index}");
            slotObj.transform.SetParent(parent);

            RectTransform rect = slotObj.AddComponent<RectTransform>();
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(slotSize, slotSize);

            // Background (Minecraft style slot)
            Image bg = slotObj.AddComponent<Image>();
            bg.color = emptySlotColor;

            // Border
            GameObject borderObj = new GameObject("Border");
            borderObj.transform.SetParent(slotObj.transform);
            RectTransform borderRect = borderObj.AddComponent<RectTransform>();
            borderRect.anchorMin = Vector2.zero;
            borderRect.anchorMax = Vector2.one;
            borderRect.offsetMin = new Vector2(-2, -2);
            borderRect.offsetMax = new Vector2(2, 2);
            Image border = borderObj.AddComponent<Image>();
            border.color = slotNormalColor;
            borderObj.transform.SetAsFirstSibling();

            // Item icon
            GameObject iconObj = new GameObject("Icon");
            iconObj.transform.SetParent(slotObj.transform);
            RectTransform iconRect = iconObj.AddComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0.1f, 0.1f);
            iconRect.anchorMax = new Vector2(0.9f, 0.9f);
            iconRect.offsetMin = Vector2.zero;
            iconRect.offsetMax = Vector2.zero;
            Image icon = iconObj.AddComponent<Image>();
            icon.color = Color.clear;

            // Quantity text
            GameObject qtyObj = new GameObject("Quantity");
            qtyObj.transform.SetParent(slotObj.transform);
            RectTransform qtyRect = qtyObj.AddComponent<RectTransform>();
            qtyRect.anchorMin = new Vector2(0.5f, 0);
            qtyRect.anchorMax = new Vector2(1, 0.5f);
            qtyRect.offsetMin = Vector2.zero;
            qtyRect.offsetMax = Vector2.zero;
            TextMeshProUGUI qtyText = qtyObj.AddComponent<TextMeshProUGUI>();
            qtyText.fontSize = 12;
            qtyText.alignment = TextAlignmentOptions.BottomRight;
            qtyText.color = Color.white;
            qtyText.fontStyle = FontStyles.Bold;
            qtyText.text = "";

            // Slot component
            InventorySlot slot = slotObj.AddComponent<InventorySlot>();
            slot.slotIndex = index;
            slot.slotType = type;
            slot.background = bg;
            slot.border = border;
            slot.itemIcon = icon;
            slot.quantityText = qtyText;
            slot.inventoryUI = this;

            // Add event trigger for drag & drop
            EventTrigger trigger = slotObj.AddComponent<EventTrigger>();
            
            EventTrigger.Entry enterEntry = new EventTrigger.Entry();
            enterEntry.eventID = EventTriggerType.PointerEnter;
            enterEntry.callback.AddListener((data) => OnSlotEnter(slot));
            trigger.triggers.Add(enterEntry);

            EventTrigger.Entry exitEntry = new EventTrigger.Entry();
            exitEntry.eventID = EventTriggerType.PointerExit;
            exitEntry.callback.AddListener((data) => OnSlotExit(slot));
            trigger.triggers.Add(exitEntry);

            EventTrigger.Entry clickEntry = new EventTrigger.Entry();
            clickEntry.eventID = EventTriggerType.PointerClick;
            clickEntry.callback.AddListener((data) => OnSlotClick(slot, (PointerEventData)data));
            trigger.triggers.Add(clickEntry);

            EventTrigger.Entry beginDragEntry = new EventTrigger.Entry();
            beginDragEntry.eventID = EventTriggerType.BeginDrag;
            beginDragEntry.callback.AddListener((data) => OnSlotBeginDrag(slot));
            trigger.triggers.Add(beginDragEntry);

            EventTrigger.Entry endDragEntry = new EventTrigger.Entry();
            endDragEntry.eventID = EventTriggerType.EndDrag;
            endDragEntry.callback.AddListener((data) => OnSlotEndDrag(slot));
            trigger.triggers.Add(endDragEntry);

            EventTrigger.Entry dropEntry = new EventTrigger.Entry();
            dropEntry.eventID = EventTriggerType.Drop;
            dropEntry.callback.AddListener((data) => OnSlotDrop(slot));
            trigger.triggers.Add(dropEntry);

            return slot;
        }

        private void CreateDragItem()
        {
            GameObject dragObj = new GameObject("DragItem");
            dragObj.transform.SetParent(transform);
            
            dragItemTransform = dragObj.transform;
            
            RectTransform rect = dragObj.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(slotSize, slotSize);
            
            dragItemIcon = dragObj.AddComponent<Image>();
            dragItemIcon.raycastTarget = false;
            
            dragObj.SetActive(false);
        }

        private void CreateTooltip()
        {
            tooltipPanel = CreatePanel("Tooltip", transform, new Vector2(200, 0),
                new Vector2(250, 150), new Color(0.1f, 0.1f, 0.15f, 0.95f));

            RectTransform tooltipRect = tooltipPanel.GetComponent<RectTransform>();
            tooltipRect.pivot = new Vector2(0, 1);

            // Rarity bar
            GameObject rarityObj = new GameObject("RarityBar");
            rarityObj.transform.SetParent(tooltipPanel.transform);
            RectTransform rarityRect = rarityObj.AddComponent<RectTransform>();
            rarityRect.anchorMin = new Vector2(0, 1);
            rarityRect.anchorMax = new Vector2(1, 1);
            rarityRect.pivot = new Vector2(0.5f, 1);
            rarityRect.offsetMin = new Vector2(0, -4);
            rarityRect.offsetMax = new Vector2(0, 0);
            tooltipRarityBar = rarityObj.AddComponent<Image>();
            tooltipRarityBar.color = Color.white;

            // Name
            tooltipName = CreateText("TooltipName", tooltipPanel.transform, new Vector2(0, -15),
                new Vector2(230, 25), "", 16, TextAlignmentOptions.TopLeft, Color.white);
            tooltipName.fontStyle = FontStyles.Bold;

            // Description
            tooltipDescription = CreateText("TooltipDesc", tooltipPanel.transform, new Vector2(0, -45),
                new Vector2(230, 50), "", 12, TextAlignmentOptions.TopLeft, new Color(0.7f, 0.7f, 0.7f));

            // Stats
            tooltipStats = CreateText("TooltipStats", tooltipPanel.transform, new Vector2(0, -100),
                new Vector2(230, 50), "", 11, TextAlignmentOptions.TopLeft, new Color(0.5f, 1f, 0.5f));

            tooltipPanel.SetActive(false);
        }

        private void CreateStatsPanel()
        {
            GameObject statsPanel = CreatePanel("StatsPanel", inventoryPanel.transform,
                new Vector2(-150, -130), new Vector2(80, 80), new Color(0.5f, 0.5f, 0.5f));

            CreateText("DamageLabel", statsPanel.transform, new Vector2(0, 25),
                new Vector2(70, 20), "⚔️ Dano: 0", 10, TextAlignmentOptions.Left, Color.white);

            CreateText("DefenseLabel", statsPanel.transform, new Vector2(0, 5),
                new Vector2(70, 20), "🛡️ Def: 0", 10, TextAlignmentOptions.Left, Color.white);

            CreateText("GoldLabel", statsPanel.transform, new Vector2(0, -15),
                new Vector2(70, 20), "💰 0g", 10, TextAlignmentOptions.Left, new Color(1f, 0.85f, 0.3f));
        }

        #region Slot Events

        public void OnSlotEnter(InventorySlot slot)
        {
            slot.border.color = slotHighlightColor;

            if (slot.item != null && tooltipPanel != null)
            {
                ShowTooltip(slot.item.data, Input.mousePosition);
            }
        }

        public void OnSlotExit(InventorySlot slot)
        {
            if (slot.slotType == SlotType.Hotbar && slot.slotIndex == selectedHotbarSlot)
            {
                slot.border.color = slotSelectedColor;
            }
            else
            {
                slot.border.color = slotNormalColor;
            }

            HideTooltip();
        }

        public void OnSlotClick(InventorySlot slot, PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Right && slot.item != null)
            {
                // Right click to use/equip
                UseItem(slot);
            }
        }

        public void OnSlotBeginDrag(InventorySlot slot)
        {
            if (slot.item == null) return;

            dragSourceSlot = slot;
            draggedItem = slot.item;

            if (dragItemIcon != null && draggedItem.data.icon != null)
            {
                dragItemIcon.sprite = draggedItem.data.icon;
                dragItemIcon.color = Color.white;
            }
            else if (dragItemIcon != null)
            {
                dragItemIcon.color = draggedItem.data.GetRarityColor();
            }

            if (dragItemTransform != null)
                dragItemTransform.gameObject.SetActive(true);

            slot.itemIcon.color = new Color(1, 1, 1, 0.3f);
        }

        public void OnSlotEndDrag(InventorySlot slot)
        {
            if (dragItemTransform != null)
                dragItemTransform.gameObject.SetActive(false);

            if (dragSourceSlot != null)
            {
                dragSourceSlot.itemIcon.color = Color.white;
            }

            dragSourceSlot = null;
            draggedItem = null;
        }

        public void OnSlotDrop(InventorySlot targetSlot)
        {
            if (draggedItem == null || dragSourceSlot == null) return;

            // Swap items
            InventoryItem tempItem = targetSlot.item;
            targetSlot.SetItem(draggedItem);
            dragSourceSlot.SetItem(tempItem);

            // Sync with PlayerInventory
            SyncWithPlayerInventory();
        }

        #endregion

        #region Public Methods

        public void ToggleInventory()
        {
            if (isInventoryOpen)
                CloseInventory();
            else
                OpenInventory();
        }

        public void OpenInventory()
        {
            isInventoryOpen = true;
            if (inventoryPanel != null)
                inventoryPanel.SetActive(true);

            RefreshInventory();

            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void CloseInventory()
        {
            isInventoryOpen = false;
            if (inventoryPanel != null)
                inventoryPanel.SetActive(false);

            HideTooltip();

            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public void RefreshInventory()
        {
            if (PlayerInventory.Instance == null) return;

            // Clear all slots
            foreach (var slot in inventorySlots)
            {
                slot.SetItem(null);
            }

            // Fill from PlayerInventory
            for (int i = 0; i < PlayerInventory.Instance.items.Count && i < inventorySlots.Count; i++)
            {
                inventorySlots[i].SetItem(PlayerInventory.Instance.items[i]);
            }

            // Update hotbar (first row of inventory)
            for (int i = 0; i < hotbarSlots && i < inventorySlots.Count; i++)
            {
                hotbarUISlots[i].SetItem(inventorySlots[i].item);
            }

            // Update equipment slots
            UpdateEquipmentSlots();

            // Update stats
            UpdateStatsDisplay();
        }

        public void SelectHotbarSlot(int index)
        {
            // Deselect previous
            if (selectedHotbarSlot < hotbarUISlots.Count)
            {
                hotbarUISlots[selectedHotbarSlot].border.color = slotNormalColor;
            }

            selectedHotbarSlot = index;

            // Select new
            if (selectedHotbarSlot < hotbarUISlots.Count)
            {
                hotbarUISlots[selectedHotbarSlot].border.color = slotSelectedColor;
            }
        }

        public InventoryItem GetSelectedHotbarItem()
        {
            if (selectedHotbarSlot < hotbarUISlots.Count)
            {
                return hotbarUISlots[selectedHotbarSlot].item;
            }
            return null;
        }

        #endregion

        #region Private Methods

        private void ShowTooltip(ItemData item, Vector3 position)
        {
            if (tooltipPanel == null) return;

            tooltipPanel.SetActive(true);
            tooltipPanel.transform.position = position + new Vector3(20, -20, 0);

            if (tooltipName != null)
            {
                tooltipName.text = item.displayName;
                tooltipName.color = item.GetRarityColor();
            }

            if (tooltipDescription != null)
                tooltipDescription.text = item.description;

            if (tooltipStats != null)
            {
                string stats = "";
                if (item.damage > 0) stats += $"+{item.damage} Dano\n";
                if (item.defense > 0) stats += $"+{item.defense} Defesa\n";
                if (item.healAmount > 0) stats += $"+{item.healAmount} Cura\n";
                if (item.buyPrice > 0) stats += $"Valor: {item.buyPrice}g";
                tooltipStats.text = stats;
            }

            if (tooltipRarityBar != null)
                tooltipRarityBar.color = item.GetRarityColor();
        }

        private void HideTooltip()
        {
            if (tooltipPanel != null)
                tooltipPanel.SetActive(false);
        }

        private void UseItem(InventorySlot slot)
        {
            if (slot.item == null) return;

            ItemData item = slot.item.data;

            // Equipable items
            if (IsEquipable(item.type))
            {
                if (PlayerInventory.Instance != null)
                {
                    PlayerInventory.Instance.EquipItem(item);
                    RefreshInventory();
                }
            }
            // Consumables
            else if (item.type == ItemType.HealthPotion || item.type == ItemType.ManaPotion ||
                     item.type == ItemType.StaminaPotion || item.type == ItemType.Food)
            {
                // Use the item
                Debug.Log($"Usando {item.displayName}: +{item.healAmount} HP");
                
                // Remove from inventory
                if (PlayerInventory.Instance != null)
                {
                    PlayerInventory.Instance.RemoveItem(item.id, 1);
                    RefreshInventory();
                }
            }
        }

        private bool IsEquipable(ItemType type)
        {
            return type == ItemType.Sword || type == ItemType.Axe || type == ItemType.Spear ||
                   type == ItemType.Bow || type == ItemType.Crossbow || type == ItemType.Dagger ||
                   type == ItemType.Staff || type == ItemType.Mace || type == ItemType.Helmet ||
                   type == ItemType.Chestplate || type == ItemType.Leggings || type == ItemType.Boots ||
                   type == ItemType.Gloves || type == ItemType.Shield || type == ItemType.Hat ||
                   type == ItemType.Cloak;
        }

        private void UpdateEquipmentSlots()
        {
            if (PlayerInventory.Instance == null) return;

            // Map equipment to slots
            ItemData[] equipped = {
                PlayerInventory.Instance.equippedHelmet,
                PlayerInventory.Instance.equippedChestplate,
                PlayerInventory.Instance.equippedLeggings,
                PlayerInventory.Instance.equippedBoots,
                PlayerInventory.Instance.equippedGloves,
                PlayerInventory.Instance.equippedShield,
                PlayerInventory.Instance.equippedWeapon,
                PlayerInventory.Instance.equippedCloak
            };

            for (int i = 0; i < 8; i++)
            {
                if (equipmentSlots[i] != null && equipped[i] != null)
                {
                    equipmentSlots[i].SetItem(new InventoryItem(equipped[i], 1));
                }
                else if (equipmentSlots[i] != null)
                {
                    equipmentSlots[i].SetItem(null);
                }
            }
        }

        private void UpdateStatsDisplay()
        {
            if (PlayerInventory.Instance == null) return;

            var (damage, defense, health, mana) = PlayerInventory.Instance.GetTotalStats();

            // Update stats text (find them by name)
            var damageText = inventoryPanel?.transform.Find("StatsPanel/DamageLabel")?.GetComponent<TextMeshProUGUI>();
            var defenseText = inventoryPanel?.transform.Find("StatsPanel/DefenseLabel")?.GetComponent<TextMeshProUGUI>();
            var goldText = inventoryPanel?.transform.Find("StatsPanel/GoldLabel")?.GetComponent<TextMeshProUGUI>();

            if (damageText != null) damageText.text = $"⚔️ Dano: {damage}";
            if (defenseText != null) defenseText.text = $"🛡️ Def: {defense}";
            if (goldText != null) goldText.text = $"💰 {PlayerInventory.Instance.gold}g";
        }

        private void DropSelectedItem()
        {
            // Would drop item in world - for now just removes it
            Debug.Log("Drop item not implemented yet");
        }

        private void SyncWithPlayerInventory()
        {
            if (PlayerInventory.Instance == null) return;

            PlayerInventory.Instance.items.Clear();
            foreach (var slot in inventorySlots)
            {
                if (slot.item != null)
                {
                    PlayerInventory.Instance.items.Add(slot.item);
                }
            }
        }

        #endregion

        #region UI Helpers

        private GameObject CreatePanel(string name, Transform parent, Vector2 position, Vector2 size, Color color)
        {
            GameObject panel = new GameObject(name);
            panel.transform.SetParent(parent);

            RectTransform rect = panel.AddComponent<RectTransform>();
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            Image bg = panel.AddComponent<Image>();
            bg.color = color;

            return panel;
        }

        private TextMeshProUGUI CreateText(string name, Transform parent, Vector2 position, Vector2 size,
            string text, int fontSize, TextAlignmentOptions alignment, Color color)
        {
            GameObject textObj = new GameObject(name);
            textObj.transform.SetParent(parent);

            RectTransform rect = textObj.AddComponent<RectTransform>();
            rect.anchoredPosition = position;
            rect.sizeDelta = size;

            TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.alignment = alignment;
            tmp.color = color;

            return tmp;
        }

        #endregion
    }

    /// <summary>
    /// Tipo de slot
    /// </summary>
    public enum SlotType
    {
        Inventory,
        Hotbar,
        Equipment
    }

    /// <summary>
    /// Componente de slot de inventário
    /// </summary>
    public class InventorySlot : MonoBehaviour
    {
        public int slotIndex;
        public SlotType slotType;
        public int equipmentSlotIndex = -1;
        
        public Image background;
        public Image border;
        public Image itemIcon;
        public TextMeshProUGUI quantityText;
        
        public MinecraftInventoryUI inventoryUI;
        public InventoryItem item;

        public void SetItem(InventoryItem newItem)
        {
            item = newItem;

            if (item != null && item.data != null)
            {
                if (item.data.icon != null)
                {
                    itemIcon.sprite = item.data.icon;
                    itemIcon.color = Color.white;
                }
                else
                {
                    // Use rarity color as placeholder
                    itemIcon.sprite = null;
                    itemIcon.color = item.data.GetRarityColor();
                }

                if (item.quantity > 1)
                {
                    quantityText.text = item.quantity.ToString();
                }
                else
                {
                    quantityText.text = "";
                }
            }
            else
            {
                itemIcon.sprite = null;
                itemIcon.color = Color.clear;
                quantityText.text = "";
            }
        }
    }
}
