using UnityEngine;
using System;
using System.Collections.Generic;

namespace InvisibleScars.Inventory
{
    /// <summary>
    /// Tipos de itens no jogo
    /// </summary>
    public enum ItemType
    {
        // Armas
        Sword,
        Axe,
        Spear,
        Bow,
        Crossbow,
        Dagger,
        Staff,
        Mace,
        
        // Armaduras
        Helmet,
        Chestplate,
        Leggings,
        Boots,
        Gloves,
        Shield,
        
        // Roupas
        Shirt,
        Pants,
        Dress,
        Cloak,
        Hat,
        Scarf,
        
        // Cura/Poções
        HealthPotion,
        ManaPotion,
        StaminaPotion,
        Antidote,
        Bandage,
        Herb,
        
        // Pistas/Informações
        Map,
        Letter,
        Journal,
        Key,
        Clue,
        
        // Outros
        Food,
        Material,
        Quest,
        Misc
    }

    /// <summary>
    /// Raridade do item
    /// </summary>
    public enum ItemRarity
    {
        Common,      // Branco
        Uncommon,    // Verde
        Rare,        // Azul
        Epic,        // Roxo
        Legendary    // Dourado
    }

    /// <summary>
    /// Dados de um item
    /// </summary>
    [Serializable]
    public class ItemData
    {
        public string id;
        public string displayName;
        public string description;
        public ItemType type;
        public ItemRarity rarity;
        public Sprite icon;
        
        [Header("Economia")]
        public int buyPrice;
        public int sellPrice;
        public bool canBeSold = true;
        public bool canBeBought = true;
        
        [Header("Stats")]
        public int damage;
        public int defense;
        public int healthBonus;
        public int manaBonus;
        public int healAmount;
        
        [Header("Requisitos")]
        public int levelRequired = 1;
        public string characterRequired = ""; // Mia, Fernando, ou vazio
        
        [Header("Stacking")]
        public bool isStackable = false;
        public int maxStack = 1;
        
        public ItemData()
        {
            id = System.Guid.NewGuid().ToString().Substring(0, 8);
        }

        public ItemData(string name, ItemType itemType, int price)
        {
            id = System.Guid.NewGuid().ToString().Substring(0, 8);
            displayName = name;
            type = itemType;
            buyPrice = price;
            sellPrice = price / 2;
        }

        public Color GetRarityColor()
        {
            return rarity switch
            {
                ItemRarity.Common => Color.white,
                ItemRarity.Uncommon => new Color(0.3f, 0.8f, 0.3f),   // Verde
                ItemRarity.Rare => new Color(0.3f, 0.5f, 1f),         // Azul
                ItemRarity.Epic => new Color(0.7f, 0.3f, 0.9f),       // Roxo
                ItemRarity.Legendary => new Color(1f, 0.8f, 0.2f),    // Dourado
                _ => Color.white
            };
        }
    }

    /// <summary>
    /// Item no inventário com quantidade
    /// </summary>
    [Serializable]
    public class InventoryItem
    {
        public ItemData data;
        public int quantity;

        public InventoryItem(ItemData itemData, int qty = 1)
        {
            data = itemData;
            quantity = qty;
        }
    }

    /// <summary>
    /// Sistema de inventário do jogador
    /// </summary>
    public class PlayerInventory : MonoBehaviour
    {
        public static PlayerInventory Instance { get; private set; }

        [Header("Inventário")]
        public int maxSlots = 40;
        public int gold = 100;
        public List<InventoryItem> items = new List<InventoryItem>();

        [Header("Equipamento")]
        public ItemData equippedWeapon;
        public ItemData equippedHelmet;
        public ItemData equippedChestplate;
        public ItemData equippedLeggings;
        public ItemData equippedBoots;
        public ItemData equippedGloves;
        public ItemData equippedShield;
        public ItemData equippedCloak;

        // Eventos
        public event Action<InventoryItem> OnItemAdded;
        public event Action<InventoryItem> OnItemRemoved;
        public event Action<int> OnGoldChanged;
        public event Action<ItemData, string> OnItemEquipped;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// Adiciona item ao inventário
        /// </summary>
        public bool AddItem(ItemData item, int quantity = 1)
        {
            if (item == null) return false;

            // Se stackable, tenta adicionar ao stack existente
            if (item.isStackable)
            {
                InventoryItem existing = items.Find(i => i.data.id == item.id);
                if (existing != null)
                {
                    int canAdd = Mathf.Min(quantity, item.maxStack - existing.quantity);
                    existing.quantity += canAdd;
                    quantity -= canAdd;

                    if (quantity <= 0)
                    {
                        OnItemAdded?.Invoke(existing);
                        return true;
                    }
                }
            }

            // Adiciona novos slots
            while (quantity > 0 && items.Count < maxSlots)
            {
                int stackSize = item.isStackable ? Mathf.Min(quantity, item.maxStack) : 1;
                InventoryItem newItem = new InventoryItem(item, stackSize);
                items.Add(newItem);
                quantity -= stackSize;
                OnItemAdded?.Invoke(newItem);
            }

            return quantity == 0;
        }

        /// <summary>
        /// Remove item do inventário
        /// </summary>
        public bool RemoveItem(string itemId, int quantity = 1)
        {
            int remaining = quantity;

            for (int i = items.Count - 1; i >= 0 && remaining > 0; i--)
            {
                if (items[i].data.id == itemId)
                {
                    int toRemove = Mathf.Min(remaining, items[i].quantity);
                    items[i].quantity -= toRemove;
                    remaining -= toRemove;

                    if (items[i].quantity <= 0)
                    {
                        OnItemRemoved?.Invoke(items[i]);
                        items.RemoveAt(i);
                    }
                }
            }

            return remaining == 0;
        }

        /// <summary>
        /// Verifica se tem item
        /// </summary>
        public bool HasItem(string itemId, int quantity = 1)
        {
            int total = 0;
            foreach (var item in items)
            {
                if (item.data.id == itemId)
                    total += item.quantity;
            }
            return total >= quantity;
        }

        /// <summary>
        /// Conta quantidade de um item
        /// </summary>
        public int CountItem(string itemId)
        {
            int total = 0;
            foreach (var item in items)
            {
                if (item.data.id == itemId)
                    total += item.quantity;
            }
            return total;
        }

        /// <summary>
        /// Adiciona ouro
        /// </summary>
        public void AddGold(int amount)
        {
            gold += amount;
            OnGoldChanged?.Invoke(gold);
            Debug.Log($"[Inventário] Ouro: {gold} (+{amount})");
        }

        /// <summary>
        /// Remove ouro
        /// </summary>
        public bool SpendGold(int amount)
        {
            if (gold >= amount)
            {
                gold -= amount;
                OnGoldChanged?.Invoke(gold);
                Debug.Log($"[Inventário] Ouro: {gold} (-{amount})");
                return true;
            }
            return false;
        }

        /// <summary>
        /// Equipa um item
        /// </summary>
        public bool EquipItem(ItemData item)
        {
            if (item == null) return false;

            string slot = "";
            ItemData previousItem = null;

            switch (item.type)
            {
                case ItemType.Sword:
                case ItemType.Axe:
                case ItemType.Spear:
                case ItemType.Bow:
                case ItemType.Crossbow:
                case ItemType.Dagger:
                case ItemType.Staff:
                case ItemType.Mace:
                    previousItem = equippedWeapon;
                    equippedWeapon = item;
                    slot = "Arma";
                    break;

                case ItemType.Helmet:
                case ItemType.Hat:
                    previousItem = equippedHelmet;
                    equippedHelmet = item;
                    slot = "Cabeça";
                    break;

                case ItemType.Chestplate:
                case ItemType.Shirt:
                    previousItem = equippedChestplate;
                    equippedChestplate = item;
                    slot = "Torso";
                    break;

                case ItemType.Leggings:
                case ItemType.Pants:
                    previousItem = equippedLeggings;
                    equippedLeggings = item;
                    slot = "Pernas";
                    break;

                case ItemType.Boots:
                    previousItem = equippedBoots;
                    equippedBoots = item;
                    slot = "Pés";
                    break;

                case ItemType.Gloves:
                    previousItem = equippedGloves;
                    equippedGloves = item;
                    slot = "Mãos";
                    break;

                case ItemType.Shield:
                    previousItem = equippedShield;
                    equippedShield = item;
                    slot = "Escudo";
                    break;

                case ItemType.Cloak:
                    previousItem = equippedCloak;
                    equippedCloak = item;
                    slot = "Capa";
                    break;

                default:
                    return false;
            }

            // Retorna item anterior ao inventário
            if (previousItem != null)
            {
                AddItem(previousItem);
            }

            // Remove novo item do inventário
            RemoveItem(item.id);

            OnItemEquipped?.Invoke(item, slot);
            Debug.Log($"[Inventário] Equipou {item.displayName} em {slot}");
            return true;
        }

        /// <summary>
        /// Calcula stats totais do equipamento
        /// </summary>
        public (int damage, int defense, int health, int mana) GetTotalStats()
        {
            int damage = 0, defense = 0, health = 0, mana = 0;

            void AddStats(ItemData item)
            {
                if (item == null) return;
                damage += item.damage;
                defense += item.defense;
                health += item.healthBonus;
                mana += item.manaBonus;
            }

            AddStats(equippedWeapon);
            AddStats(equippedHelmet);
            AddStats(equippedChestplate);
            AddStats(equippedLeggings);
            AddStats(equippedBoots);
            AddStats(equippedGloves);
            AddStats(equippedShield);
            AddStats(equippedCloak);

            return (damage, defense, health, mana);
        }
    }
}
