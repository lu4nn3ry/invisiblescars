using UnityEngine;
using System.Collections.Generic;

namespace InvisibleScars.Inventory
{
    /// <summary>
    /// Database de todos os itens do jogo
    /// </summary>
    public class ItemDatabase : MonoBehaviour
    {
        public static ItemDatabase Instance { get; private set; }

        // Dicionário de itens por ID
        private Dictionary<string, ItemData> allItems = new Dictionary<string, ItemData>();

        // Listas por categoria
        public List<ItemData> weapons = new List<ItemData>();
        public List<ItemData> armors = new List<ItemData>();
        public List<ItemData> clothing = new List<ItemData>();
        public List<ItemData> potions = new List<ItemData>();
        public List<ItemData> clues = new List<ItemData>();
        public List<ItemData> misc = new List<ItemData>();

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitializeItems();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void InitializeItems()
        {
            // === ARMAS ===
            CreateWeapon("espada_ferro", "Espada de Ferro", "Uma espada básica mas confiável.", 
                ItemRarity.Common, 50, 10);
            CreateWeapon("espada_aco", "Espada de Aço", "Lâmina forjada com aço de qualidade.", 
                ItemRarity.Uncommon, 150, 18);
            CreateWeapon("espada_prata", "Espada Prateada", "Eficaz contra criaturas sombrias.", 
                ItemRarity.Rare, 400, 25);
            CreateWeapon("espada_ellysa", "Lâmina de Ellysa", "Uma espada imbuída com a essência de Ellysa. Brilha em rosa.", 
                ItemRarity.Legendary, 2000, 50, "Mia");

            CreateWeapon("adaga_simples", "Adaga Simples", "Pequena mas letal.", 
                ItemRarity.Common, 30, 6, itemType: ItemType.Dagger);
            CreateWeapon("adaga_assassino", "Adaga do Assassino", "Feita para golpes precisos.", 
                ItemRarity.Rare, 350, 22, itemType: ItemType.Dagger);

            CreateWeapon("machado_lenhador", "Machado de Lenhador", "Pode cortar mais que árvores.", 
                ItemRarity.Common, 45, 12, itemType: ItemType.Axe);
            CreateWeapon("machado_guerra", "Machado de Guerra", "Pesado e devastador.", 
                ItemRarity.Uncommon, 180, 24, itemType: ItemType.Axe);

            CreateWeapon("arco_curto", "Arco Curto", "Bom para caça e combate à distância.", 
                ItemRarity.Common, 60, 8, itemType: ItemType.Bow);
            CreateWeapon("arco_longo", "Arco Longo", "Alcance superior.", 
                ItemRarity.Uncommon, 200, 15, itemType: ItemType.Bow);
            CreateWeapon("arco_composto", "Arco Composto", "Tecnologia avançada de arquearia.", 
                ItemRarity.Rare, 500, 28, itemType: ItemType.Bow);

            CreateWeapon("cajado_aprendiz", "Cajado de Aprendiz", "Canaliza magia básica.", 
                ItemRarity.Common, 70, 5, itemType: ItemType.Staff);
            CreateWeapon("cajado_mago", "Cajado do Mago", "Amplifica poderes arcanos.", 
                ItemRarity.Rare, 450, 20, itemType: ItemType.Staff);

            CreateWeapon("lanca_guarda", "Lança da Guarda", "Padrão das forças militares.", 
                ItemRarity.Common, 55, 11, itemType: ItemType.Spear);
            CreateWeapon("lanca_dragao", "Lança do Dragão", "Dizem que perfurou escamas de dragão.", 
                ItemRarity.Epic, 1200, 42, itemType: ItemType.Spear);

            // === ARMADURAS ===
            CreateArmor("elmo_couro", "Elmo de Couro", "Proteção básica para a cabeça.", 
                ItemType.Helmet, ItemRarity.Common, 40, 3);
            CreateArmor("elmo_ferro", "Elmo de Ferro", "Proteção sólida.", 
                ItemType.Helmet, ItemRarity.Uncommon, 120, 8);
            CreateArmor("elmo_cavaleiro", "Elmo de Cavaleiro", "Usado por cavaleiros veteranos.", 
                ItemType.Helmet, ItemRarity.Rare, 350, 15);

            CreateArmor("peitoral_couro", "Peitoral de Couro", "Armadura leve de couro curtido.", 
                ItemType.Chestplate, ItemRarity.Common, 80, 5);
            CreateArmor("peitoral_malha", "Cota de Malha", "Milhares de anéis entrelaçados.", 
                ItemType.Chestplate, ItemRarity.Uncommon, 250, 12);
            CreateArmor("peitoral_placas", "Armadura de Placas", "Proteção máxima.", 
                ItemType.Chestplate, ItemRarity.Rare, 600, 22);
            CreateArmor("peitoral_guardiao", "Armadura do Guardião", "Forjada para proteger os inocentes.", 
                ItemType.Chestplate, ItemRarity.Epic, 1500, 35, "Fernando");

            CreateArmor("calcas_couro", "Calças de Couro", "Confortáveis e protetoras.", 
                ItemType.Leggings, ItemRarity.Common, 50, 3);
            CreateArmor("grevas_ferro", "Grevas de Ferro", "Proteção para as pernas.", 
                ItemType.Leggings, ItemRarity.Uncommon, 150, 8);

            CreateArmor("botas_viajante", "Botas do Viajante", "Feitas para longas jornadas.", 
                ItemType.Boots, ItemRarity.Common, 35, 2);
            CreateArmor("botas_ferro", "Botas de Ferro", "Pesadas mas protetoras.", 
                ItemType.Boots, ItemRarity.Uncommon, 100, 5);
            CreateArmor("botas_velozes", "Botas Velozes", "Aumentam a velocidade de movimento.", 
                ItemType.Boots, ItemRarity.Rare, 400, 4);

            CreateArmor("luvas_couro", "Luvas de Couro", "Protegem as mãos.", 
                ItemType.Gloves, ItemRarity.Common, 25, 1);
            CreateArmor("manoplas_ferro", "Manoplas de Ferro", "Punhos de aço.", 
                ItemType.Gloves, ItemRarity.Uncommon, 90, 4);

            CreateArmor("escudo_madeira", "Escudo de Madeira", "Básico mas funcional.", 
                ItemType.Shield, ItemRarity.Common, 45, 5);
            CreateArmor("escudo_ferro", "Escudo de Ferro", "Resistente a golpes pesados.", 
                ItemType.Shield, ItemRarity.Uncommon, 180, 12);
            CreateArmor("escudo_torre", "Escudo Torre", "Cobre o corpo inteiro.", 
                ItemType.Shield, ItemRarity.Rare, 450, 20);

            // === ROUPAS ===
            CreateClothing("camisa_simples", "Camisa Simples", "Uma camisa comum de tecido.", 
                ItemType.Shirt, ItemRarity.Common, 15);
            CreateClothing("camisa_seda", "Camisa de Seda", "Elegante e confortável.", 
                ItemType.Shirt, ItemRarity.Uncommon, 80);
            CreateClothing("tunica_nobre", "Túnica Nobre", "Vestimenta da aristocracia.", 
                ItemType.Shirt, ItemRarity.Rare, 300);

            CreateClothing("calcas_comuns", "Calças Comuns", "Vestimenta básica.", 
                ItemType.Pants, ItemRarity.Common, 12);
            CreateClothing("calcas_finas", "Calças Finas", "Tecido de qualidade.", 
                ItemType.Pants, ItemRarity.Uncommon, 60);

            CreateClothing("vestido_camponesa", "Vestido de Camponesa", "Simples mas bonito.", 
                ItemType.Dress, ItemRarity.Common, 25);
            CreateClothing("vestido_baile", "Vestido de Baile", "Para ocasiões especiais.", 
                ItemType.Dress, ItemRarity.Rare, 500);
            CreateClothing("vestido_noite", "Vestido da Noite", "Misterioso e elegante.", 
                ItemType.Dress, ItemRarity.Epic, 1000, "Mia");

            CreateClothing("capa_viajante", "Capa do Viajante", "Protege do frio e da chuva.", 
                ItemType.Cloak, ItemRarity.Common, 40);
            CreateClothing("capa_sombras", "Capa das Sombras", "Ajuda a se esconder.", 
                ItemType.Cloak, ItemRarity.Rare, 350);
            CreateClothing("manto_arcano", "Manto Arcano", "Imbuído com energia mágica.", 
                ItemType.Cloak, ItemRarity.Epic, 800);

            CreateClothing("chapeu_palha", "Chapéu de Palha", "Protege do sol.", 
                ItemType.Hat, ItemRarity.Common, 10);
            CreateClothing("chapeu_pluma", "Chapéu com Pluma", "Estiloso.", 
                ItemType.Hat, ItemRarity.Uncommon, 75);

            CreateClothing("cachecol_la", "Cachecol de Lã", "Quente e aconchegante.", 
                ItemType.Scarf, ItemRarity.Common, 20);
            CreateClothing("echarpe_seda", "Echarpe de Seda", "Elegância refinada.", 
                ItemType.Scarf, ItemRarity.Uncommon, 90);

            // === POÇÕES E CURA ===
            CreatePotion("pocao_vida_menor", "Poção de Vida Menor", "Restaura 25 de vida.", 
                ItemRarity.Common, 15, 25);
            CreatePotion("pocao_vida", "Poção de Vida", "Restaura 50 de vida.", 
                ItemRarity.Uncommon, 40, 50);
            CreatePotion("pocao_vida_maior", "Poção de Vida Maior", "Restaura 100 de vida.", 
                ItemRarity.Rare, 100, 100);
            CreatePotion("elixir_vida", "Elixir da Vida", "Restaura toda a vida.", 
                ItemRarity.Epic, 500, 999);

            CreatePotion("pocao_mana_menor", "Poção de Mana Menor", "Restaura 20 de mana.", 
                ItemRarity.Common, 20, 20, ItemType.ManaPotion);
            CreatePotion("pocao_mana", "Poção de Mana", "Restaura 50 de mana.", 
                ItemRarity.Uncommon, 50, 50, ItemType.ManaPotion);
            CreatePotion("pocao_mana_maior", "Poção de Mana Maior", "Restaura 100 de mana.", 
                ItemRarity.Rare, 120, 100, ItemType.ManaPotion);

            CreatePotion("pocao_vigor", "Poção de Vigor", "Restaura stamina.", 
                ItemRarity.Common, 18, 30, ItemType.StaminaPotion);

            CreatePotion("antidoto", "Antídoto", "Cura envenenamento.", 
                ItemRarity.Uncommon, 35, 0, ItemType.Antidote);

            CreatePotion("bandagem", "Bandagem", "Cura lentamente ao longo do tempo.", 
                ItemRarity.Common, 8, 15, ItemType.Bandage);
            CreatePotion("kit_medico", "Kit Médico", "Tratamento completo.", 
                ItemRarity.Uncommon, 60, 40, ItemType.Bandage);

            CreatePotion("erva_curativa", "Erva Curativa", "Pode ser usada crua ou em poções.", 
                ItemRarity.Common, 5, 10, ItemType.Herb);
            CreatePotion("erva_rara", "Erva Rara", "Ingrediente valioso para alquimia.", 
                ItemRarity.Rare, 80, 0, ItemType.Herb);

            // === PISTAS E INFORMAÇÕES ===
            CreateClue("mapa_regiao", "Mapa da Região", "Mostra a área local.", 
                ItemRarity.Common, 30);
            CreateClue("mapa_tesouro", "Mapa do Tesouro", "X marca o local!", 
                ItemRarity.Rare, 200);
            CreateClue("mapa_mundo", "Mapa do Mundo", "O mundo inteiro em suas mãos.", 
                ItemRarity.Epic, 500);

            CreateClue("carta_misteriosa", "Carta Misteriosa", "Contém uma mensagem codificada.", 
                ItemRarity.Uncommon, 50);
            CreateClue("carta_amor", "Carta de Amor", "Uma declaração apaixonada.", 
                ItemRarity.Common, 10);
            CreateClue("carta_ameaca", "Carta de Ameaça", "Alguém não está feliz com você.", 
                ItemRarity.Uncommon, 25);

            CreateClue("diario_velho", "Diário Velho", "Memórias de alguém do passado.", 
                ItemRarity.Uncommon, 75);
            CreateClue("diario_ellysa", "Fragmento de Memória de Ellysa", "Um pedaço das memórias de Ellysa.", 
                ItemRarity.Legendary, 1000);

            CreateClue("chave_enferrujada", "Chave Enferrujada", "Abre algo... em algum lugar.", 
                ItemRarity.Common, 15, ItemType.Key);
            CreateClue("chave_dourada", "Chave Dourada", "Parece importante.", 
                ItemRarity.Rare, 100, ItemType.Key);
            CreateClue("chave_mestre", "Chave Mestra", "Abre muitas portas.", 
                ItemRarity.Epic, 400, ItemType.Key);

            CreateClue("pista_assassino", "Pista do Assassino", "Uma evidência crucial.", 
                ItemRarity.Rare, 150, ItemType.Clue);
            CreateClue("pista_fernando", "Evidência sobre Fernando", "Revela algo sobre o passado de Fernando.", 
                ItemRarity.Epic, 300, ItemType.Clue);
            CreateClue("pista_mia", "Segredo de Mia", "Uma verdade escondida.", 
                ItemRarity.Epic, 300, ItemType.Clue);

            Debug.Log($"[ItemDatabase] Inicializado com {allItems.Count} itens");
        }

        private void CreateWeapon(string id, string name, string desc, ItemRarity rarity, int price, int damage, string charRequired = "", ItemType itemType = ItemType.Sword)
        {
            ItemData item = new ItemData
            {
                id = id,
                displayName = name,
                description = desc,
                type = itemType,
                rarity = rarity,
                buyPrice = price,
                sellPrice = price / 2,
                damage = damage,
                characterRequired = charRequired
            };
            
            weapons.Add(item);
            allItems[id] = item;
        }

        private void CreateArmor(string id, string name, string desc, ItemType type, ItemRarity rarity, int price, int defense, string charRequired = "")
        {
            ItemData item = new ItemData
            {
                id = id,
                displayName = name,
                description = desc,
                type = type,
                rarity = rarity,
                buyPrice = price,
                sellPrice = price / 2,
                defense = defense,
                characterRequired = charRequired
            };
            
            armors.Add(item);
            allItems[id] = item;
        }

        private void CreateClothing(string id, string name, string desc, ItemType type, ItemRarity rarity, int price, string charRequired = "")
        {
            ItemData item = new ItemData
            {
                id = id,
                displayName = name,
                description = desc,
                type = type,
                rarity = rarity,
                buyPrice = price,
                sellPrice = price / 2,
                characterRequired = charRequired
            };
            
            clothing.Add(item);
            allItems[id] = item;
        }

        private void CreatePotion(string id, string name, string desc, ItemRarity rarity, int price, int healAmount, ItemType type = ItemType.HealthPotion)
        {
            ItemData item = new ItemData
            {
                id = id,
                displayName = name,
                description = desc,
                type = type,
                rarity = rarity,
                buyPrice = price,
                sellPrice = price / 2,
                healAmount = healAmount,
                isStackable = true,
                maxStack = 99
            };
            
            potions.Add(item);
            allItems[id] = item;
        }

        private void CreateClue(string id, string name, string desc, ItemRarity rarity, int price, ItemType type = ItemType.Map)
        {
            ItemData item = new ItemData
            {
                id = id,
                displayName = name,
                description = desc,
                type = type,
                rarity = rarity,
                buyPrice = price,
                sellPrice = price / 3,
                canBeSold = type != ItemType.Clue // Pistas não podem ser vendidas
            };
            
            clues.Add(item);
            allItems[id] = item;
        }

        /// <summary>
        /// Busca item por ID
        /// </summary>
        public ItemData GetItem(string id)
        {
            return allItems.TryGetValue(id, out ItemData item) ? item : null;
        }

        /// <summary>
        /// Retorna itens por tipo de loja
        /// </summary>
        public List<ItemData> GetItemsForShop(InvisibleScars.AI.ShopType shopType)
        {
            return shopType switch
            {
                InvisibleScars.AI.ShopType.Weapons => weapons,
                InvisibleScars.AI.ShopType.Armor => armors,
                InvisibleScars.AI.ShopType.Clothing => clothing,
                InvisibleScars.AI.ShopType.Potions => potions,
                InvisibleScars.AI.ShopType.Clues => clues,
                InvisibleScars.AI.ShopType.General => GetGeneralItems(),
                _ => new List<ItemData>()
            };
        }

        private List<ItemData> GetGeneralItems()
        {
            List<ItemData> general = new List<ItemData>();
            
            // Adiciona alguns itens de cada categoria
            if (weapons.Count > 0) general.Add(weapons[Random.Range(0, Mathf.Min(3, weapons.Count))]);
            if (potions.Count > 0) general.Add(potions[Random.Range(0, Mathf.Min(5, potions.Count))]);
            if (clothing.Count > 0) general.Add(clothing[Random.Range(0, Mathf.Min(3, clothing.Count))]);
            
            return general;
        }

        /// <summary>
        /// Retorna itens aleatórios para um NPC
        /// </summary>
        public List<ItemData> GetRandomStock(InvisibleScars.AI.ShopType shopType, int count = 8)
        {
            List<ItemData> source = GetItemsForShop(shopType);
            List<ItemData> stock = new List<ItemData>();
            
            if (source.Count == 0) return stock;

            // Garante variedade
            List<ItemData> shuffled = new List<ItemData>(source);
            for (int i = shuffled.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (shuffled[i], shuffled[j]) = (shuffled[j], shuffled[i]);
            }

            for (int i = 0; i < Mathf.Min(count, shuffled.Count); i++)
            {
                stock.Add(shuffled[i]);
            }

            return stock;
        }
    }
}
