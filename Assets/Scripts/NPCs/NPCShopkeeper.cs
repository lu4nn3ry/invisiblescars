using UnityEngine;
using System.Collections.Generic;
using InvisibleScars.AI;
using InvisibleScars.Inventory;

namespace InvisibleScars.NPCs
{
    /// <summary>
    /// NPC Shopkeeper - Vendedor com diálogos gerados por LLM
    /// Base para todos os tipos de vendedores
    /// </summary>
    public class NPCShopkeeper : MonoBehaviour
    {
        [Header("NPC Identity")]
        public string npcName = "Comerciante";
        public ShopType shopType = ShopType.General;
        public NPCPersonality personality = NPCPersonality.Friendly;
        public string shopLocation = "Vila";
        public NPCGender gender = NPCGender.Male; // NEW: Gender selection

        [Header("Visual")]
        public Color primaryColor = Color.white;
        public Color secondaryColor = Color.gray;
        public Color clothingColor = Color.blue; // NEW: Clothing color
        public bool createDefaultModel = true;
        
        [Header("Movement & Animation")]
        public bool canWalk = true;
        public float walkSpeed = 1.5f;
        public float wanderRadius = 10f;
        public float wanderInterval = 5f;
        private Vector3 wanderTarget;
        private float nextWanderTime;
        private bool isWalking = false;
        
        // Animation states
        private float walkCycle = 0f;
        private Vector3 lastPosition;
        private Transform leftLeg;
        private Transform rightLeg;
        private Transform leftArm;
        private Transform rightArm;

        [Header("Shop Settings")]
        public List<ItemData> stockItems = new List<ItemData>();
        public float priceModifier = 1.0f; // Multiplicador de preço
        public bool randomizeStock = true;
        public int stockSize = 8;

        [Header("Interaction")]
        public float interactionRadius = 3f;
        public bool isOpen = true;
        public string closedMessage = "Volte amanhã, estou fechado.";

        [Header("Dialogue")]
        public bool useLLMDialogue = true;
        public float dialogueDelay = 0.5f;
        public string currentDialogue = "";
        public bool isGeneratingDialogue = false;
        
        [Header("NPC Stats")]
        public float maxHealth = 100f;
        public float currentHealth = 100f;
        public bool isHostile = false;
        public bool canBeKilled = true;
        
        [Header("Loot Settings")]
        public bool dropsLoot = true;
        public int goldDropMin = 10;
        public int goldDropMax = 100;
        public float itemDropChance = 0.5f;
        public int maxItemDrops = 3;
        
        // Estado de combate
        public bool isDead { get; private set; } = false;
        public System.Action<NPCShopkeeper> OnNPCDied;
        public System.Action<NPCShopkeeper, float> OnNPCDamaged;

        // Componentes
        private Transform playerTransform;
        private bool playerInRange = false;
        private NPCContext currentContext;
        private SphereCollider interactionTrigger;

        // Visual components
        protected Transform modelRoot;
        protected Transform head;
        protected Transform body;
        protected Light shopLight;

        // Estado
        private float lastInteractionTime;
        private bool hasGreeted = false;

        // Eventos
        public System.Action<string> OnDialogueGenerated;
        public System.Action OnShopOpened;
        public System.Action OnShopClosed;

        protected virtual void Awake()
        {
            // Define tag
            gameObject.tag = "NPC";
            
            // Cria trigger de interação
            SetupInteractionTrigger();

            // Cria modelo visual padrão se necessário
            if (createDefaultModel)
            {
                CreateDefaultModel();
            }

            // Inicializa contexto
            currentContext = new NPCContext
            {
                npcName = npcName,
                shopType = shopType,
                personality = personality,
                location = shopLocation
            };
        }

        protected virtual void Start()
        {
            // Busca player
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTransform = player.transform;
            }

            // Inicializa estoque
            InitializeStock();
        }

        protected virtual void Update()
        {
            // Movement AI
            if (canWalk && !isDead)
            {
                HandleWandering();
                AnimateWalking();
            }
            
            // Verifica distância do player
            if (playerTransform != null)
            {
                float distance = Vector3.Distance(transform.position, playerTransform.position);
                bool wasInRange = playerInRange;
                playerInRange = distance <= interactionRadius;

                // Player entrou no range
                if (playerInRange && !wasInRange && !hasGreeted)
                {
                    Greet();
                    // Stop wandering when player approaches
                    isWalking = false;
                }

                // Player saiu do range
                if (!playerInRange && wasInRange)
                {
                    hasGreeted = false;
                }
            }

            // Animação idle/look at player
            if (head != null && !isWalking)
            {
                head.localRotation = Quaternion.Euler(
                    Mathf.Sin(Time.time * 0.5f) * 3f,
                    playerInRange && playerTransform != null ? 
                        Quaternion.LookRotation(playerTransform.position - transform.position).eulerAngles.y - transform.eulerAngles.y : 0,
                    0
                );
            }
        }

        /// <summary>
        /// Configura trigger de interação
        /// </summary>
        private void SetupInteractionTrigger()
        {
            interactionTrigger = gameObject.AddComponent<SphereCollider>();
            interactionTrigger.isTrigger = true;
            interactionTrigger.radius = interactionRadius;
            
            // Add capsule collider para física
            CapsuleCollider physicsCollider = gameObject.AddComponent<CapsuleCollider>();
            physicsCollider.height = 2f;
            physicsCollider.radius = 0.3f;
            physicsCollider.center = new Vector3(0, 1f, 0);
            physicsCollider.isTrigger = false;
        }
        
        /// <summary>
        /// Recebe dano
        /// </summary>
        public virtual void TakeDamage(float damage)
        {
            if (isDead || !canBeKilled) return;
            
            currentHealth -= damage;
            OnNPCDamaged?.Invoke(this, damage);
            
            Debug.Log($"💔 {npcName} tomou {damage} de dano! Vida: {currentHealth}/{maxHealth}");
            
            // Efeito visual de dano
            StartCoroutine(DamageFlash());
            
            // Torna hostil quando atacado
            if (!isHostile)
            {
                isHostile = true;
                GenerateDialogue(NPCInteraction.Hostile);
            }
            
            if (currentHealth <= 0)
            {
                Die();
            }
        }
        
        /// <summary>
        /// Efeito visual de dano
        /// </summary>
        private System.Collections.IEnumerator DamageFlash()
        {
            if (body != null)
            {
                Renderer renderer = body.GetComponent<Renderer>();
                if (renderer != null)
                {
                    Color originalColor = renderer.material.color;
                    renderer.material.color = Color.red;
                    yield return new WaitForSeconds(0.1f);
                    renderer.material.color = originalColor;
                }
            }
        }
        
        /// <summary>
        /// NPC morre e dropa itens
        /// </summary>
        protected virtual void Die()
        {
            if (isDead) return;
            isDead = true;
            
            Debug.Log($"💀 {npcName} morreu!");
            
            // Fecha loja se aberta
            isOpen = false;
            OnShopClosed?.Invoke();
            
            // Dropa loot
            if (dropsLoot)
            {
                DropLoot();
            }
            
            // Notifica morte
            OnNPCDied?.Invoke(this);
            
            // Efeito de morte
            StartCoroutine(DeathEffect());
        }
        
        /// <summary>
        /// Dropa itens e ouro ao morrer
        /// </summary>
        protected virtual void DropLoot()
        {
            // Dropa ouro
            int goldAmount = UnityEngine.Random.Range(goldDropMin, goldDropMax + 1);
            if (goldAmount > 0)
            {
                SpawnLootItem(null, goldAmount);
                Debug.Log($"💰 {npcName} dropou {goldAmount} de ouro!");
            }
            
            // Dropa itens do estoque
            List<ItemData> possibleDrops = new List<ItemData>(stockItems);
            int droppedCount = 0;
            
            foreach (var item in possibleDrops)
            {
                if (droppedCount >= maxItemDrops) break;
                
                // Chance de drop baseada na raridade
                float dropChance = GetDropChanceByRarity(item.rarity);
                
                if (UnityEngine.Random.value < dropChance)
                {
                    SpawnLootItem(item, 1);
                    droppedCount++;
                    Debug.Log($"📦 {npcName} dropou: {item.displayName}!");
                }
            }
            
            // Dropa itens extras baseado no tipo de NPC
            DropSpecialLoot();
        }
        
        /// <summary>
        /// Retorna chance de drop baseada na raridade
        /// </summary>
        protected float GetDropChanceByRarity(ItemRarity rarity)
        {
            return rarity switch
            {
                ItemRarity.Common => itemDropChance * 1.0f,
                ItemRarity.Uncommon => itemDropChance * 0.7f,
                ItemRarity.Rare => itemDropChance * 0.4f,
                ItemRarity.Epic => itemDropChance * 0.2f,
                ItemRarity.Legendary => itemDropChance * 0.05f,
                _ => itemDropChance
            };
        }
        
        /// <summary>
        /// Loot especial baseado no tipo de loja
        /// </summary>
        protected virtual void DropSpecialLoot()
        {
            // Subclasses podem sobrescrever para drops especiais
        }
        
        /// <summary>
        /// Spawna item de loot no mundo
        /// </summary>
        protected void SpawnLootItem(ItemData item, int quantity)
        {
            // Posição aleatória perto do NPC
            Vector3 dropPosition = transform.position + new Vector3(
                UnityEngine.Random.Range(-1f, 1f),
                0.5f,
                UnityEngine.Random.Range(-1f, 1f)
            );
            
            // Cria objeto de loot
            GameObject lootObj = new GameObject(item != null ? $"Loot_{item.displayName}" : "Loot_Gold");
            lootObj.transform.position = dropPosition;
            lootObj.tag = "Loot";
            
            // Adiciona componente de loot pickup
            LootPickup lootPickup = lootObj.AddComponent<LootPickup>();
            lootPickup.itemData = item;
            lootPickup.goldAmount = item == null ? quantity : 0;
            lootPickup.quantity = item != null ? quantity : 0;
            
            // Visual do loot
            CreateLootVisual(lootObj, item);
            
            // Adiciona física para "pular" do corpo
            Rigidbody rb = lootObj.AddComponent<Rigidbody>();
            rb.mass = 0.5f;
            rb.AddForce(
                new Vector3(UnityEngine.Random.Range(-2f, 2f), 5f, UnityEngine.Random.Range(-2f, 2f)),
                ForceMode.Impulse
            );
            
            // Collider para pickup
            SphereCollider col = lootObj.AddComponent<SphereCollider>();
            col.radius = 0.3f;
            col.isTrigger = true;
        }
        
        /// <summary>
        /// Cria visual do item de loot
        /// </summary>
        private void CreateLootVisual(GameObject lootObj, ItemData item)
        {
            // Cria mesh baseado no tipo de item
            GameObject visual;
            Color lootColor;
            
            if (item == null) // Ouro
            {
                visual = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                visual.transform.localScale = new Vector3(0.3f, 0.1f, 0.3f);
                lootColor = new Color(1f, 0.85f, 0f); // Dourado
            }
            else
            {
                // Cor baseada na raridade
                lootColor = item.GetRarityColor();
                
                // Forma baseada no tipo
                if (IsWeapon(item.type))
                {
                    visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    visual.transform.localScale = new Vector3(0.1f, 0.4f, 0.1f);
                }
                else if (IsArmor(item.type))
                {
                    visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    visual.transform.localScale = new Vector3(0.3f, 0.3f, 0.1f);
                }
                else if (IsPotion(item.type))
                {
                    visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                    visual.transform.localScale = new Vector3(0.15f, 0.2f, 0.15f);
                }
                else
                {
                    visual = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    visual.transform.localScale = new Vector3(0.25f, 0.25f, 0.25f);
                }
            }
            
            visual.transform.SetParent(lootObj.transform);
            visual.transform.localPosition = Vector3.zero;
            Destroy(visual.GetComponent<Collider>());
            
            // Aplica material
            Renderer renderer = visual.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                renderer.material.color = lootColor;
                // Emissão para itens raros
                if (item != null && item.rarity >= ItemRarity.Rare)
                {
                    renderer.material.EnableKeyword("_EMISSION");
                    renderer.material.SetColor("_EmissionColor", lootColor * 0.5f);
                }
            }
            
            // Adiciona luz para itens raros
            if (item != null && item.rarity >= ItemRarity.Epic)
            {
                Light light = lootObj.AddComponent<Light>();
                light.type = LightType.Point;
                light.color = lootColor;
                light.intensity = 1f;
                light.range = 2f;
            }
        }
        
        private bool IsWeapon(ItemType type)
        {
            return type == ItemType.Sword || type == ItemType.Axe || type == ItemType.Spear ||
                   type == ItemType.Bow || type == ItemType.Crossbow || type == ItemType.Dagger ||
                   type == ItemType.Staff || type == ItemType.Mace;
        }
        
        private bool IsArmor(ItemType type)
        {
            return type == ItemType.Helmet || type == ItemType.Chestplate || type == ItemType.Leggings ||
                   type == ItemType.Boots || type == ItemType.Gloves || type == ItemType.Shield;
        }
        
        private bool IsPotion(ItemType type)
        {
            return type == ItemType.HealthPotion || type == ItemType.ManaPotion || 
                   type == ItemType.StaminaPotion || type == ItemType.Antidote;
        }
        
        /// <summary>
        /// Handles NPC wandering behavior
        /// </summary>
        void HandleWandering()
        {
            if (Time.time >= nextWanderTime && !playerInRange)
            {
                // Pick new wander target
                Vector2 randomCircle = Random.insideUnitCircle * wanderRadius;
                wanderTarget = transform.position + new Vector3(randomCircle.x, 0, randomCircle.y);
                nextWanderTime = Time.time + wanderInterval;
                isWalking = true;
            }

            if (isWalking)
            {
                // Move towards target
                Vector3 direction = (wanderTarget - transform.position);
                direction.y = 0;
                
                if (direction.magnitude > 0.5f)
                {
                    transform.position += direction.normalized * walkSpeed * Time.deltaTime;
                    transform.rotation = Quaternion.Slerp(transform.rotation, 
                        Quaternion.LookRotation(direction), Time.deltaTime * 3f);
                }
                else
                {
                    isWalking = false;
                }
            }
        }

        /// <summary>
        /// Animates walking - legs and arms swing
        /// </summary>
        void AnimateWalking()
        {
            Vector3 currentPos = transform.position;
            float velocity = Vector3.Distance(currentPos, lastPosition) / Time.deltaTime;
            lastPosition = currentPos;

            if (velocity > 0.1f) // Is moving
            {
                walkCycle += Time.deltaTime * 8f;

                // Legs swing
                if (leftLeg != null)
                    leftLeg.localRotation = Quaternion.Euler(Mathf.Sin(walkCycle) * 30f, 0, 0);
                if (rightLeg != null)
                    rightLeg.localRotation = Quaternion.Euler(Mathf.Sin(walkCycle + Mathf.PI) * 30f, 0, 0);

                // Arms swing (opposite to legs)
                if (leftArm != null)
                    leftArm.localRotation = Quaternion.Euler(Mathf.Sin(walkCycle + Mathf.PI) * 20f, 0, 0);
                if (rightArm != null)
                    rightArm.localRotation = Quaternion.Euler(Mathf.Sin(walkCycle) * 20f, 0, 0);

                // Body bob
                if (body != null)
                {
                    Vector3 bodyPos = body.localPosition;
                    bodyPos.y = 1f + Mathf.Abs(Mathf.Sin(walkCycle * 2f)) * 0.05f;
                    body.localPosition = bodyPos;
                }
            }
            else // Idle
            {
                // Reset to idle pose
                if (leftLeg != null)
                    leftLeg.localRotation = Quaternion.Lerp(leftLeg.localRotation, Quaternion.identity, Time.deltaTime * 5f);
                if (rightLeg != null)
                    rightLeg.localRotation = Quaternion.Lerp(rightLeg.localRotation, Quaternion.identity, Time.deltaTime * 5f);
                if (leftArm != null)
                    leftArm.localRotation = Quaternion.Lerp(leftArm.localRotation, Quaternion.identity, Time.deltaTime * 5f);
                if (rightArm != null)
                    rightArm.localRotation = Quaternion.Lerp(rightArm.localRotation, Quaternion.identity, Time.deltaTime * 5f);
            }
        }
        
        /// <summary>
        /// Efeito visual de morte
        /// </summary>
        private System.Collections.IEnumerator DeathEffect()
        {
            // Desativa interação
            if (interactionTrigger != null)
                interactionTrigger.enabled = false;
            
            // Fade out e encolhe
            float duration = 1f;
            float elapsed = 0f;
            Vector3 originalScale = modelRoot != null ? modelRoot.localScale : Vector3.one;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                if (modelRoot != null)
                {
                    // Encolhe
                    modelRoot.localScale = Vector3.Lerp(originalScale, Vector3.zero, t);
                    // Roda
                    modelRoot.Rotate(Vector3.up, 360f * Time.deltaTime);
                }
                
                // Fade da luz
                if (shopLight != null)
                {
                    shopLight.intensity = Mathf.Lerp(1.5f, 0f, t);
                }
                
                yield return null;
            }
            
            // Destroi objeto
            Destroy(gameObject);
        }

        /// <summary>
        /// Cria modelo visual padrão similar à Ellysa
        /// </summary>
        protected virtual void CreateDefaultModel()
        {
            modelRoot = new GameObject("Model").transform;
            modelRoot.SetParent(transform);
            modelRoot.localPosition = Vector3.zero;
            
            // Get profession-based colors
            (Color bodyColor, Color clothesColor, Color hairColor) = GetProfessionColors();

            // === CORPO (Torso) ===
            body = GameObject.CreatePrimitive(PrimitiveType.Capsule).transform;
            body.name = "Body";
            body.SetParent(modelRoot);
            body.localPosition = new Vector3(0, 1f, 0);
            body.localScale = gender == NPCGender.Female ? 
                new Vector3(0.5f, 0.8f, 0.5f) : // Female: more slender
                new Vector3(0.6f, 0.9f, 0.6f);   // Male: broader
            ApplyMaterial(body.gameObject, clothesColor);
            Destroy(body.GetComponent<Collider>());

            // === CABEÇA ===
            head = GameObject.CreatePrimitive(PrimitiveType.Sphere).transform;
            head.name = "Head";
            head.SetParent(modelRoot);
            head.localPosition = new Vector3(0, 1.95f, 0);
            head.localScale = new Vector3(0.4f, 0.45f, 0.4f);
            ApplyMaterial(head.gameObject, GetSkinColor());
            Destroy(head.GetComponent<Collider>());

            // === CABELO ===
            Transform hair = GameObject.CreatePrimitive(PrimitiveType.Sphere).transform;
            hair.name = "Hair";
            hair.SetParent(head);
            hair.localPosition = new Vector3(0, 0.15f, 0);
            hair.localScale = gender == NPCGender.Female ?
                new Vector3(1.4f, 1.3f, 1.2f) :  // Female: longer hair
                new Vector3(1.2f, 0.8f, 1.1f);   // Male: shorter hair
            ApplyMaterial(hair.gameObject, hairColor);
            Destroy(hair.GetComponent<Collider>());

            // === BRAÇOS ===
            // Braço Esquerdo
            leftArm = GameObject.CreatePrimitive(PrimitiveType.Capsule).transform;
            leftArm.name = "LeftArm";
            leftArm.SetParent(modelRoot);
            leftArm.localPosition = new Vector3(-0.45f, 1.2f, 0);
            leftArm.localScale = new Vector3(0.15f, 0.4f, 0.15f);
            leftArm.localRotation = Quaternion.Euler(0, 0, 0);
            ApplyMaterial(leftArm.gameObject, GetSkinColor());
            Destroy(leftArm.GetComponent<Collider>());

            // Braço Direito
            rightArm = GameObject.CreatePrimitive(PrimitiveType.Capsule).transform;
            rightArm.name = "RightArm";
            rightArm.SetParent(modelRoot);
            rightArm.localPosition = new Vector3(0.45f, 1.2f, 0);
            rightArm.localScale = new Vector3(0.15f, 0.4f, 0.15f);
            rightArm.localRotation = Quaternion.Euler(0, 0, 0);
            ApplyMaterial(rightArm.gameObject, GetSkinColor());
            Destroy(rightArm.GetComponent<Collider>());

            // === PERNAS ===
            // Perna Esquerda
            leftLeg = GameObject.CreatePrimitive(PrimitiveType.Capsule).transform;
            leftLeg.name = "LeftLeg";
            leftLeg.SetParent(modelRoot);
            leftLeg.localPosition = new Vector3(-0.15f, 0.4f, 0);
            leftLeg.localScale = new Vector3(0.15f, 0.4f, 0.15f);
            ApplyMaterial(leftLeg.gameObject, clothesColor * 0.8f);
            Destroy(leftLeg.GetComponent<Collider>());

            // Perna Direita
            rightLeg = GameObject.CreatePrimitive(PrimitiveType.Capsule).transform;
            rightLeg.name = "RightLeg";
            rightLeg.SetParent(modelRoot);
            rightLeg.localPosition = new Vector3(0.15f, 0.4f, 0);
            rightLeg.localScale = new Vector3(0.15f, 0.4f, 0.15f);
            ApplyMaterial(rightLeg.gameObject, clothesColor * 0.8f);
            Destroy(rightLeg.GetComponent<Collider>());

            // === ACESSÓRIOS DA PROFISSÃO ===
            CreateShopSpecificVisuals();

            // === LUZ DA LOJA ===
            GameObject lightObj = new GameObject("ShopLight");
            lightObj.transform.SetParent(transform);
            lightObj.transform.localPosition = new Vector3(0, 3, 0);
            shopLight = lightObj.AddComponent<Light>();
            shopLight.type = LightType.Point;
            shopLight.color = GetShopLightColor();
            shopLight.intensity = 1.5f;
            shopLight.range = 5f;

            // Collider para interação física
            CapsuleCollider col = gameObject.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0, 1, 0);
            col.height = 2f;
            col.radius = 0.3f;
        }

        /// <summary>
        /// Cria visuais específicos do tipo de loja
        /// </summary>
        protected virtual void CreateShopSpecificVisuals()
        {
            Transform accessory = null;

            switch (shopType)
            {
                case ShopType.Weapons:
                    // Martelo de ferreiro
                    accessory = GameObject.CreatePrimitive(PrimitiveType.Cube).transform;
                    accessory.name = "Hammer";
                    accessory.SetParent(modelRoot);
                    accessory.localPosition = new Vector3(0.5f, 1f, 0);
                    accessory.localScale = new Vector3(0.15f, 0.4f, 0.15f);
                    ApplyMaterial(accessory.gameObject, new Color(0.3f, 0.25f, 0.2f));
                    Destroy(accessory.GetComponent<Collider>());
                    break;

                case ShopType.Armor:
                    // Escudo exposto
                    accessory = GameObject.CreatePrimitive(PrimitiveType.Cylinder).transform;
                    accessory.name = "DisplayShield";
                    accessory.SetParent(modelRoot);
                    accessory.localPosition = new Vector3(-0.6f, 1.2f, 0);
                    accessory.localScale = new Vector3(0.5f, 0.05f, 0.5f);
                    accessory.localRotation = Quaternion.Euler(0, 0, 90);
                    ApplyMaterial(accessory.gameObject, new Color(0.6f, 0.6f, 0.65f));
                    Destroy(accessory.GetComponent<Collider>());
                    break;

                case ShopType.Clothing:
                    // Chapéu elegante
                    accessory = GameObject.CreatePrimitive(PrimitiveType.Cylinder).transform;
                    accessory.name = "Hat";
                    accessory.SetParent(head);
                    accessory.localPosition = new Vector3(0, 0.5f, 0);
                    accessory.localScale = new Vector3(1.5f, 0.3f, 1.5f);
                    ApplyMaterial(accessory.gameObject, secondaryColor);
                    Destroy(accessory.GetComponent<Collider>());
                    break;

                case ShopType.Potions:
                    // Frasco de poção
                    accessory = GameObject.CreatePrimitive(PrimitiveType.Capsule).transform;
                    accessory.name = "Potion";
                    accessory.SetParent(modelRoot);
                    accessory.localPosition = new Vector3(0.4f, 1.2f, 0);
                    accessory.localScale = new Vector3(0.1f, 0.15f, 0.1f);
                    ApplyMaterial(accessory.gameObject, new Color(0.8f, 0.2f, 0.3f));
                    Destroy(accessory.GetComponent<Collider>());
                    
                    // Luz mística
                    if (shopLight != null)
                    {
                        shopLight.color = new Color(0.6f, 0.3f, 0.8f);
                    }
                    break;

                case ShopType.Clues:
                    // Livro/Pergaminho
                    accessory = GameObject.CreatePrimitive(PrimitiveType.Cube).transform;
                    accessory.name = "Book";
                    accessory.SetParent(modelRoot);
                    accessory.localPosition = new Vector3(0.4f, 1.2f, 0);
                    accessory.localScale = new Vector3(0.2f, 0.25f, 0.15f);
                    ApplyMaterial(accessory.gameObject, new Color(0.4f, 0.25f, 0.15f));
                    Destroy(accessory.GetComponent<Collider>());
                    break;
            }
        }

        /// <summary>
        /// Inicializa estoque de itens
        /// </summary>
        protected virtual void InitializeStock()
        {
            if (randomizeStock && ItemDatabase.Instance != null)
            {
                stockItems = ItemDatabase.Instance.GetRandomStock(shopType, stockSize);
            }

            // Aplica modificador de preço
            foreach (var item in stockItems)
            {
                // Preços são aplicados na hora da venda, não modificamos o item original
            }

            Debug.Log($"[{npcName}] Estoque inicializado com {stockItems.Count} itens");
        }

        /// <summary>
        /// Cumprimento inicial
        /// </summary>
        public virtual void Greet()
        {
            if (!isOpen)
            {
                SetDialogue(closedMessage);
                return;
            }

            hasGreeted = true;
            GenerateDialogue(NPCInteraction.Greeting);
        }

        /// <summary>
        /// Interação principal (chamada quando player pressiona E)
        /// </summary>
        public virtual void Interact()
        {
            if (!playerInRange) return;

            if (!isOpen)
            {
                SetDialogue(closedMessage);
                return;
            }

            // Abre loja
            OnShopOpened?.Invoke();
            
            // Gera diálogo de browsing
            GenerateDialogue(NPCInteraction.Browsing);
        }

        /// <summary>
        /// Tenta comprar item
        /// </summary>
        public virtual bool TryBuyItem(ItemData item)
        {
            if (item == null || PlayerInventory.Instance == null) return false;

            int finalPrice = Mathf.RoundToInt(item.buyPrice * priceModifier);

            currentContext.itemName = item.displayName;
            currentContext.itemPrice = finalPrice;
            currentContext.playerGold = PlayerInventory.Instance.gold;

            if (PlayerInventory.Instance.gold < finalPrice)
            {
                GenerateDialogue(NPCInteraction.NoMoney);
                return false;
            }

            if (PlayerInventory.Instance.SpendGold(finalPrice))
            {
                PlayerInventory.Instance.AddItem(item);
                GenerateDialogue(NPCInteraction.Buying);
                return true;
            }

            return false;
        }

        /// <summary>
        /// Tenta vender item
        /// </summary>
        public virtual bool TrySellItem(ItemData item)
        {
            if (item == null || !item.canBeSold || PlayerInventory.Instance == null) return false;

            currentContext.itemName = item.displayName;
            currentContext.itemPrice = item.sellPrice;

            if (PlayerInventory.Instance.RemoveItem(item.id))
            {
                PlayerInventory.Instance.AddGold(item.sellPrice);
                GenerateDialogue(NPCInteraction.Selling);
                return true;
            }

            return false;
        }

        /// <summary>
        /// Pede fofoca/pista
        /// </summary>
        public virtual void AskForGossip()
        {
            GenerateDialogue(NPCInteraction.Gossip);
        }

        /// <summary>
        /// Pede quest
        /// </summary>
        public virtual void AskForQuest()
        {
            GenerateDialogue(NPCInteraction.Quest);
        }

        /// <summary>
        /// Agradece e sai
        /// </summary>
        public virtual void SayThanks()
        {
            GenerateDialogue(NPCInteraction.Thanks);
            OnShopClosed?.Invoke();
        }

        /// <summary>
        /// Gera diálogo usando LLM
        /// </summary>
        protected virtual void GenerateDialogue(NPCInteraction interaction)
        {
            if (isGeneratingDialogue) return;

            currentContext.situation = interaction;

            if (useLLMDialogue && OllamaClient.Instance != null)
            {
                isGeneratingDialogue = true;
                SetDialogue("...");

                OllamaClient.Instance.GenerateNPCDialogue(
                    currentContext,
                    (response) =>
                    {
                        isGeneratingDialogue = false;
                        SetDialogue(response);
                    },
                    (error) =>
                    {
                        isGeneratingDialogue = false;
                        SetDialogue(GetFallbackDialogue(interaction));
                        Debug.LogWarning($"[{npcName}] Erro LLM: {error}");
                    }
                );
            }
            else
            {
                SetDialogue(GetFallbackDialogue(interaction));
            }
        }

        /// <summary>
        /// Define diálogo atual
        /// </summary>
        protected void SetDialogue(string dialogue)
        {
            currentDialogue = dialogue;
            OnDialogueGenerated?.Invoke(dialogue);
            Debug.Log($"[{npcName}]: {dialogue}");
        }

        /// <summary>
        /// Diálogos fallback quando LLM não disponível
        /// </summary>
        protected virtual string GetFallbackDialogue(NPCInteraction interaction)
        {
            return interaction switch
            {
                NPCInteraction.Greeting => GetGreetingFallback(),
                NPCInteraction.Browsing => "Olhe à vontade! Temos produtos de qualidade.",
                NPCInteraction.Buying => "Excelente escolha! Aproveite bem!",
                NPCInteraction.Selling => "Hmm, um item interessante. Aceito a negociação.",
                NPCInteraction.Haggling => "Meus preços já são justos, amigo.",
                NPCInteraction.NoMoney => "Parece que você não tem moedas suficientes...",
                NPCInteraction.Thanks => "Volte sempre! Foi um prazer negociar.",
                NPCInteraction.Gossip => GetGossipFallback(),
                NPCInteraction.Quest => "No momento não tenho nenhum pedido especial.",
                NPCInteraction.Farewell => "Até logo, viajante!",
                NPCInteraction.Hostile => GetHostileFallback(),
                _ => "Em que posso ajudar?"
            };
        }

        /// <summary>
        /// Cumprimentos fallback baseados na personalidade
        /// </summary>
        protected string GetGreetingFallback()
        {
            return personality switch
            {
                NPCPersonality.Friendly => "Bem-vindo, querido viajante! Entre e fique à vontade!",
                NPCPersonality.Grumpy => "Hmpf, mais um cliente... O que quer?",
                NPCPersonality.Mysterious => "Ah... O destino trouxe você até minha loja...",
                NPCPersonality.Cheerful => "Oh! Um visitante! Que alegria! Olhe meus produtos!",
                NPCPersonality.Wise => "Saudações, jovem aventureiro. Posso ajudá-lo?",
                NPCPersonality.Greedy => "Cliente! Ouro! Digo... bem-vindo à minha loja!",
                NPCPersonality.Shy => "O-olá... posso... ajudar em algo?",
                NPCPersonality.Boastful => "Ah! Você veio ao lugar certo! Tenho os melhores produtos da região!",
                _ => "Bem-vindo à minha loja!"
            };
        }

        /// <summary>
        /// Fofocas fallback baseadas no tipo de loja
        /// </summary>
        protected string GetGossipFallback()
        {
            return shopType switch
            {
                ShopType.Weapons => "Dizem que há monstros perigosos nas montanhas ao norte...",
                ShopType.Armor => "Ouvi dizer que guardas da cidade estão inquietos ultimamente.",
                ShopType.Clothing => "A nobreza local está preparando um grande baile em breve!",
                ShopType.Potions => "Cuidado com os cogumelos da floresta... nem todos são seguros.",
                ShopType.Clues => "Há rumores de um tesouro escondido nas ruínas antigas...",
                _ => "Os tempos estão estranhos ultimamente..."
            };
        }
        
        /// <summary>
        /// Diálogos hostis quando NPC é atacado
        /// </summary>
        protected string GetHostileFallback()
        {
            return personality switch
            {
                NPCPersonality.Friendly => "Por que está fazendo isso?! Eu pensei que éramos amigos!",
                NPCPersonality.Grumpy => "Hmpf! Eu sabia que você era problema! Guardas!",
                NPCPersonality.Mysterious => "Interessante... Você escolheu o caminho das sombras...",
                NPCPersonality.Cheerful => "Ai! Por quê?! O que eu fiz de errado?!",
                NPCPersonality.Wise => "Violência nunca é a resposta, jovem... Você vai se arrepender.",
                NPCPersonality.Greedy => "Meu ouro! Meus produtos! Você vai pagar por isso!",
                NPCPersonality.Shy => "N-não! Por favor, pare! Socorro!",
                NPCPersonality.Boastful => "Você ousa me atacar?! Eu vou acabar com você!",
                _ => "Socorro! Estão me atacando!"
            };
        }

        /// <summary>
        /// Aplica material/cor a um objeto
        /// </summary>
        protected void ApplyMaterial(GameObject obj, Color color)
        {
            Renderer renderer = obj.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                renderer.material.color = color;
            }
        }

        /// <summary>
        /// Cor de pele baseada na personalidade
        /// </summary>
        /// <summary>
        /// Get profession-based colors for body, clothes and hair
        /// </summary>
        (Color body, Color clothes, Color hair) GetProfessionColors()
        {
            Color bodyColor = GetSkinColor();
            Color clothesColor;
            Color hairColor;

            switch (shopType)
            {
                case ShopType.Weapons: // Blacksmith
                    clothesColor = new Color(0.3f, 0.25f, 0.2f); // Dark brown/leather
                    hairColor = new Color(0.15f, 0.12f, 0.1f);   // Dark hair
                    break;

                case ShopType.Armor: // Armorer
                    clothesColor = new Color(0.5f, 0.5f, 0.55f); // Gray metal
                    hairColor = new Color(0.4f, 0.35f, 0.3f);    // Brown hair
                    break;

                case ShopType.Clothing: // Tailor
                    clothesColor = gender == NPCGender.Female ?
                        new Color(0.9f, 0.4f, 0.7f) :  // Pink for female
                        new Color(0.3f, 0.5f, 0.8f);   // Blue for male
                    hairColor = gender == NPCGender.Female ?
                        new Color(0.9f, 0.7f, 0.4f) :  // Blonde for female
                        new Color(0.2f, 0.18f, 0.15f); // Dark for male
                    break;

                case ShopType.Potions: // Alchemist
                    clothesColor = new Color(0.5f, 0.2f, 0.6f); // Purple robes
                    hairColor = new Color(0.8f, 0.8f, 0.85f);   // White/silver hair
                    break;

                case ShopType.Magic: // Mage
                    clothesColor = new Color(0.2f, 0.3f, 0.7f); // Blue robes
                    hairColor = new Color(0.5f, 0.4f, 0.7f);    // Purple-ish hair
                    break;

                case ShopType.Clues: // Info broker
                    clothesColor = new Color(0.3f, 0.3f, 0.4f); // Dark gray/black
                    hairColor = new Color(0.25f, 0.2f, 0.18f);  // Dark brown
                    break;

                default: // General merchant
                    clothesColor = gender == NPCGender.Female ?
                        new Color(0.8f, 0.6f, 0.4f) :  // Tan/brown for female
                        new Color(0.4f, 0.6f, 0.3f);   // Green for male
                    hairColor = Random.value > 0.5f ?
                        new Color(0.5f, 0.4f, 0.3f) :  // Brown
                        new Color(0.2f, 0.15f, 0.12f); // Dark
                    break;
            }

            return (bodyColor, clothesColor, hairColor);
        }

        protected Color GetSkinColor()
        {
            // Variação sutil de tons de pele
            float variation = (float)personality / 10f;
            return new Color(
                0.9f + variation * 0.1f,
                0.75f + variation * 0.05f,
                0.65f + variation * 0.05f
            );
        }

        /// <summary>
        /// Cor da luz da loja baseada no tipo
        /// </summary>
        protected Color GetShopLightColor()
        {
            return shopType switch
            {
                ShopType.Weapons => new Color(1f, 0.6f, 0.3f),    // Laranja (forja)
                ShopType.Armor => new Color(0.9f, 0.9f, 1f),       // Branco azulado
                ShopType.Clothing => new Color(1f, 0.95f, 0.8f),   // Branco quente
                ShopType.Potions => new Color(0.6f, 0.3f, 0.8f),   // Roxo místico
                ShopType.Clues => new Color(0.4f, 0.6f, 0.9f),     // Azul misterioso
                ShopType.Magic => new Color(0.8f, 0.4f, 1f),       // Magenta
                _ => new Color(1f, 0.9f, 0.7f)                     // Amarelo quente
            };
        }

        /// <summary>
        /// Retorna o preço final de um item (com modificador)
        /// </summary>
        public int GetFinalPrice(ItemData item)
        {
            return Mathf.RoundToInt(item.buyPrice * priceModifier);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                playerInRange = true;
                if (!hasGreeted)
                {
                    Greet();
                }
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                playerInRange = false;
                hasGreeted = false;
            }
        }

        private void OnDrawGizmosSelected()
        {
            // Visualiza raio de interação
            Gizmos.color = new Color(0, 1, 0, 0.3f);
            Gizmos.DrawWireSphere(transform.position, interactionRadius);
            
            // Visualiza wander radius
            if (canWalk)
            {
                Gizmos.color = new Color(1, 1, 0, 0.2f);
                Gizmos.DrawWireSphere(transform.position, wanderRadius);
            }
        }
    }
    
    /// <summary>
    /// NPC Gender for visual variation
    /// </summary>
    public enum NPCGender
    {
        Male,
        Female
    }
}
