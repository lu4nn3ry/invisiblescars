using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using InvisibleScars.NPCs;
using InvisibleScars.Inventory;
using InvisibleScars.AI;

namespace InvisibleScars.UI
{
    /// <summary>
    /// UI de loja com diálogos LLM
    /// Interface completa para compra/venda de itens
    /// </summary>
    public class ShopUI : MonoBehaviour
    {
        public static ShopUI Instance { get; private set; }

        [Header("Main Panels")]
        public GameObject shopPanel;
        public GameObject dialoguePanel;
        public GameObject inventoryPanel;

        [Header("Shop Info")]
        public TextMeshProUGUI shopNameText;
        public TextMeshProUGUI npcDialogueText;
        public Image npcPortrait;
        public TextMeshProUGUI playerGoldText;

        [Header("Item Display")]
        public Transform shopItemsContainer;
        public Transform playerItemsContainer;
        public GameObject itemButtonPrefab;

        [Header("Item Details")]
        public GameObject itemDetailsPanel;
        public TextMeshProUGUI itemNameText;
        public TextMeshProUGUI itemDescriptionText;
        public TextMeshProUGUI itemPriceText;
        public TextMeshProUGUI itemStatsText;
        public Image itemRarityBorder;
        public Button buyButton;
        public Button sellButton;
        public Button equipButton;

        [Header("Action Buttons")]
        public Button buyTabButton;
        public Button sellTabButton;
        public Button gossipButton;
        public Button questButton;
        public Button closeButton;

        [Header("Dialogue Animation")]
        public float typewriterSpeed = 30f;
        public AudioClip typeSound;
        public AudioSource audioSource;

        [Header("Colors")]
        public Color buyTabColor = new Color(0.3f, 0.7f, 0.3f);
        public Color sellTabColor = new Color(0.7f, 0.5f, 0.3f);
        public Color selectedItemColor = new Color(1f, 0.9f, 0.5f);

        // Estado
        private NPCShopkeeper currentShopkeeper;
        private ItemData selectedItem;
        private bool isBuyMode = true;
        private bool isTyping = false;
        private Coroutine typewriterCoroutine;
        private List<GameObject> spawnedButtons = new List<GameObject>();
        private bool isShopOpen = false;
        private Queue<GameObject> itemButtonPool = new Queue<GameObject>();
        
        /// <summary>
        /// Verifica se a loja está aberta
        /// </summary>
        public bool IsOpen => isShopOpen;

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

            // Esconde UI inicialmente
            if (shopPanel != null)
                shopPanel.SetActive(false);

            SetupButtons();
        }

        private void SetupButtons()
        {
            if (buyTabButton != null)
                buyTabButton.onClick.AddListener(() => SetBuyMode(true));

            if (sellTabButton != null)
                sellTabButton.onClick.AddListener(() => SetBuyMode(false));

            if (gossipButton != null)
                gossipButton.onClick.AddListener(OnGossipClicked);

            if (questButton != null)
                questButton.onClick.AddListener(OnQuestClicked);

            if (closeButton != null)
                closeButton.onClick.AddListener(CloseShop);

            if (buyButton != null)
                buyButton.onClick.AddListener(OnBuyClicked);

            if (sellButton != null)
                sellButton.onClick.AddListener(OnSellClicked);

            if (equipButton != null)
                equipButton.onClick.AddListener(OnEquipClicked);
        }

        /// <summary>
        /// Abre a loja de um NPC
        /// </summary>
        public void OpenShop(NPCShopkeeper shopkeeper)
        {
            if (shopkeeper == null) return;

            currentShopkeeper = shopkeeper;
            isShopOpen = true;
            
            // Configura UI
            if (shopPanel != null)
                shopPanel.SetActive(true);

            if (shopNameText != null)
                shopNameText.text = shopkeeper.npcName;

            // Escuta eventos de diálogo
            shopkeeper.OnDialogueGenerated += UpdateDialogue;

            // Atualiza ouro
            UpdateGoldDisplay();

            // Inicia em modo compra
            SetBuyMode(true);

            // Pausa o jogo
            Time.timeScale = 0f;

            // Esconde cursor se necessário
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            Debug.Log($"[ShopUI] Loja de {shopkeeper.npcName} aberta");
        }

        /// <summary>
        /// Fecha a loja
        /// </summary>
        public void CloseShop()
        {
            if (currentShopkeeper != null)
            {
                currentShopkeeper.OnDialogueGenerated -= UpdateDialogue;
                currentShopkeeper.SayThanks();
            }

            if (shopPanel != null)
                shopPanel.SetActive(false);

            ClearSelectedItem();
            currentShopkeeper = null;
            isShopOpen = false;

            // Retoma o jogo
            Time.timeScale = 1f;

            // Reesconde cursor se no modo 3D
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            Debug.Log("[ShopUI] Loja fechada");
        }

        /// <summary>
        /// Alterna entre modo compra/venda
        /// </summary>
        public void SetBuyMode(bool buy)
        {
            isBuyMode = buy;

            // Visual dos tabs
            if (buyTabButton != null)
            {
                var colors = buyTabButton.colors;
                colors.normalColor = buy ? buyTabColor : Color.gray;
                buyTabButton.colors = colors;
            }

            if (sellTabButton != null)
            {
                var colors = sellTabButton.colors;
                colors.normalColor = !buy ? sellTabColor : Color.gray;
                sellTabButton.colors = colors;
            }

            // Atualiza lista de itens
            RefreshItemList();
            ClearSelectedItem();
        }

        /// <summary>
        /// Atualiza a lista de itens
        /// </summary>
        private void RefreshItemList()
        {
            // Limpa botões existentes
            ClearItemButtons();

            Transform container = isBuyMode ? shopItemsContainer : playerItemsContainer;
            List<ItemData> items = isBuyMode ? 
                currentShopkeeper?.stockItems : 
                GetPlayerSellableItems();

            if (items == null || container == null) return;

            foreach (var item in items)
            {
                CreateItemButton(item, container);
            }
        }

        /// <summary>
        /// Cria botão para um item
        /// </summary>
        private void CreateItemButton(ItemData item, Transform container)
        {
            GameObject buttonObj;

            if (itemButtonPool.Count > 0)
            {
                buttonObj = itemButtonPool.Dequeue();
                buttonObj.SetActive(true);
                buttonObj.transform.SetParent(container);
            }
            else if (itemButtonPrefab != null)
            {
                buttonObj = Instantiate(itemButtonPrefab, container);
            }
            else
            {
                // Cria botão simples se não houver prefab
                buttonObj = new GameObject(item.displayName);
                buttonObj.transform.SetParent(container);
                
                RectTransform rect = buttonObj.AddComponent<RectTransform>();
                rect.sizeDelta = new Vector2(200, 40);

                Image bg = buttonObj.AddComponent<Image>();
                bg.color = new Color(0.2f, 0.2f, 0.25f, 0.9f);

                Button btn = buttonObj.AddComponent<Button>();
                
                // Nome do item
                GameObject textObj = new GameObject("Text");
                textObj.transform.SetParent(buttonObj.transform);
                RectTransform textRect = textObj.AddComponent<RectTransform>();
                textRect.anchorMin = Vector2.zero;
                textRect.anchorMax = Vector2.one;
                textRect.offsetMin = new Vector2(10, 5);
                textRect.offsetMax = new Vector2(-50, -5);

                TextMeshProUGUI text = textObj.AddComponent<TextMeshProUGUI>();
                text.text = item.displayName;
                text.fontSize = 14;
                text.color = item.GetRarityColor();
                text.alignment = TextAlignmentOptions.MidlineLeft;

                // Preço
                GameObject priceObj = new GameObject("Price");
                priceObj.transform.SetParent(buttonObj.transform);
                RectTransform priceRect = priceObj.AddComponent<RectTransform>();
                priceRect.anchorMin = new Vector2(1, 0);
                priceRect.anchorMax = new Vector2(1, 1);
                priceRect.pivot = new Vector2(1, 0.5f);
                priceRect.offsetMin = new Vector2(-50, 5);
                priceRect.offsetMax = new Vector2(-5, -5);

                TextMeshProUGUI priceText = priceObj.AddComponent<TextMeshProUGUI>();
                int price = isBuyMode ? 
                    currentShopkeeper.GetFinalPrice(item) : 
                    item.sellPrice;
                priceText.text = $"{price}g";
                priceText.fontSize = 12;
                priceText.color = new Color(1f, 0.85f, 0.3f);
                priceText.alignment = TextAlignmentOptions.MidlineRight;

                // Borda de raridade
                GameObject borderObj = new GameObject("RarityBorder");
                borderObj.transform.SetParent(buttonObj.transform);
                borderObj.transform.SetAsFirstSibling();
                RectTransform borderRect = borderObj.AddComponent<RectTransform>();
                borderRect.anchorMin = Vector2.zero;
                borderRect.anchorMax = new Vector2(0, 1);
                borderRect.offsetMin = Vector2.zero;
                borderRect.offsetMax = new Vector2(4, 0);
                
                Image border = borderObj.AddComponent<Image>();
                border.color = item.GetRarityColor();
            }

            // Configura callback do botão
            Button button = buttonObj.GetComponent<Button>();
            if (button != null)
            {
                ItemData capturedItem = item;
                button.onClick.AddListener(() => SelectItem(capturedItem));
            }

            spawnedButtons.Add(buttonObj);
        }

        /// <summary>
        /// Limpa botões de itens
        /// </summary>
        private void ClearItemButtons()
        {
            foreach (var btn in spawnedButtons)
            {
                if (btn != null)
                {
                    btn.SetActive(false);
                    itemButtonPool.Enqueue(btn);
                }
            }
            spawnedButtons.Clear();
        }

        /// <summary>
        /// Seleciona um item
        /// </summary>
        private void SelectItem(ItemData item)
        {
            selectedItem = item;

            if (itemDetailsPanel != null)
                itemDetailsPanel.SetActive(true);

            if (itemNameText != null)
                itemNameText.text = item.displayName;

            if (itemDescriptionText != null)
                itemDescriptionText.text = item.description;

            if (itemPriceText != null)
            {
                int price = isBuyMode ? 
                    currentShopkeeper.GetFinalPrice(item) : 
                    item.sellPrice;
                itemPriceText.text = $"Preço: {price} ouro";
            }

            if (itemStatsText != null)
            {
                string stats = "";
                if (item.damage > 0) stats += $"Dano: +{item.damage}\n";
                if (item.defense > 0) stats += $"Defesa: +{item.defense}\n";
                if (item.healAmount > 0) stats += $"Cura: +{item.healAmount}\n";
                if (item.healthBonus > 0) stats += $"Vida: +{item.healthBonus}\n";
                if (item.manaBonus > 0) stats += $"Mana: +{item.manaBonus}\n";
                itemStatsText.text = stats;
            }

            if (itemRarityBorder != null)
                itemRarityBorder.color = item.GetRarityColor();

            // Mostra/esconde botões apropriados
            if (buyButton != null)
                buyButton.gameObject.SetActive(isBuyMode);

            if (sellButton != null)
                sellButton.gameObject.SetActive(!isBuyMode && item.canBeSold);

            if (equipButton != null)
            {
                bool canEquip = !isBuyMode && IsEquippable(item);
                equipButton.gameObject.SetActive(canEquip);
            }
        }

        /// <summary>
        /// Limpa seleção de item
        /// </summary>
        private void ClearSelectedItem()
        {
            selectedItem = null;
            if (itemDetailsPanel != null)
                itemDetailsPanel.SetActive(false);
        }

        /// <summary>
        /// Atualiza display de ouro
        /// </summary>
        private void UpdateGoldDisplay()
        {
            if (playerGoldText != null && PlayerInventory.Instance != null)
            {
                playerGoldText.text = $"Ouro: {PlayerInventory.Instance.gold}";
            }
        }

        /// <summary>
        /// Atualiza diálogo do NPC
        /// </summary>
        private void UpdateDialogue(string dialogue)
        {
            // Interrompe typewriter anterior se estiver rodando
            if (typewriterCoroutine != null)
                StopCoroutine(typewriterCoroutine);

            // Previne múltiplos typewriters simultâneos
            if (!isTyping)
                typewriterCoroutine = StartCoroutine(TypewriterEffect(dialogue));
        }

        /// <summary>
        /// Efeito typewriter para diálogo
        /// </summary>
        private IEnumerator TypewriterEffect(string text)
        {
            isTyping = true;
            
            if (npcDialogueText != null)
            {
                npcDialogueText.text = "";
                
                foreach (char c in text)
                {
                    npcDialogueText.text += c;
                    
                    // Som de digitação
                    if (audioSource != null && typeSound != null && c != ' ')
                    {
                        audioSource.PlayOneShot(typeSound, 0.3f);
                    }
                    
                    yield return new WaitForSecondsRealtime(1f / typewriterSpeed);
                }
            }
            
            isTyping = false;
        }

        /// <summary>
        /// Obtém itens vendíveis do jogador
        /// </summary>
        private List<ItemData> GetPlayerSellableItems()
        {
            List<ItemData> sellable = new List<ItemData>();
            
            if (PlayerInventory.Instance != null)
            {
                foreach (var invItem in PlayerInventory.Instance.items)
                {
                    if (invItem.data.canBeSold)
                    {
                        sellable.Add(invItem.data);
                    }
                }
            }
            
            return sellable;
        }

        /// <summary>
        /// Verifica se item é equipável
        /// </summary>
        private bool IsEquippable(ItemData item)
        {
            return item.type switch
            {
                ItemType.Sword or ItemType.Axe or ItemType.Spear or 
                ItemType.Bow or ItemType.Crossbow or ItemType.Dagger or 
                ItemType.Staff or ItemType.Mace or ItemType.Helmet or 
                ItemType.Chestplate or ItemType.Leggings or ItemType.Boots or 
                ItemType.Gloves or ItemType.Shield or ItemType.Hat or 
                ItemType.Cloak => true,
                _ => false
            };
        }

        // === Event Handlers ===

        private void OnBuyClicked()
        {
            if (selectedItem == null || currentShopkeeper == null) return;

            if (currentShopkeeper.TryBuyItem(selectedItem))
            {
                UpdateGoldDisplay();
                RefreshItemList();
                // Mantém item selecionado se ainda disponível
            }
        }

        private void OnSellClicked()
        {
            if (selectedItem == null || currentShopkeeper == null) return;

            if (currentShopkeeper.TrySellItem(selectedItem))
            {
                UpdateGoldDisplay();
                RefreshItemList();
                ClearSelectedItem();
            }
        }

        private void OnEquipClicked()
        {
            if (selectedItem == null || PlayerInventory.Instance == null) return;

            PlayerInventory.Instance.EquipItem(selectedItem);
            RefreshItemList();
            ClearSelectedItem();
        }

        private void OnGossipClicked()
        {
            currentShopkeeper?.AskForGossip();
        }

        private void OnQuestClicked()
        {
            currentShopkeeper?.AskForQuest();
        }

        private void Update()
        {
            // Fecha com ESC
            if (Input.GetKeyDown(KeyCode.Escape) && shopPanel != null && shopPanel.activeSelf)
            {
                CloseShop();
            }
        }

        private void OnDestroy()
        {
            if (currentShopkeeper != null)
            {
                currentShopkeeper.OnDialogueGenerated -= UpdateDialogue;
            }
        }
    }
}
