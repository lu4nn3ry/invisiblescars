using UnityEngine;
using InvisibleScars.NPCs;
using InvisibleScars.UI;
using InvisibleScars.Inventory;

namespace InvisibleScars.Player
{
    /// <summary>
    /// Sistema de interação do jogador com NPCs
    /// Detecta NPCs próximos e permite interação e combate
    /// </summary>
    public class PlayerNPCInteraction : MonoBehaviour
    {
        [Header("Interaction Settings")]
        public float interactionRange = 3f;
        public KeyCode interactKey = KeyCode.E;
        public LayerMask npcLayer = -1;

        [Header("Combat Settings")]
        public KeyCode attackKey = KeyCode.Mouse0;
        public float attackRange = 2.5f;
        public float attackDamage = 25f;
        public float attackCooldown = 0.5f;
        public bool canAttackNPCs = true;
        
        [Header("Loot Pickup")]
        public KeyCode pickupKey = KeyCode.F;
        public float pickupRange = 2f;
        public bool autoPickup = false;

        [Header("UI")]
        public GameObject interactionPrompt;
        public TMPro.TextMeshProUGUI promptText;

        [Header("Debug")]
        public bool showDebugInfo = false;

        // Estado
        private NPCShopkeeper nearestNPC;
        private bool canInteract = false;
        private float lastAttackTime = 0f;
        private LootPickup nearestLoot;
        
        // Componentes
        private PlayerInventory playerInventory;

        private void Start()
        {
            // Busca componentes
            playerInventory = PlayerInventory.Instance;
            
            // Cria prompt de interação se não existir
            if (interactionPrompt == null)
            {
                CreateInteractionPrompt();
            }

            if (interactionPrompt != null)
            {
                interactionPrompt.SetActive(false);
            }
        }

        private void Update()
        {
            // Detecta NPCs próximos
            DetectNearbyNPCs();
            
            // Detecta loot próximo
            DetectNearbyLoot();

            // Mostra/esconde prompt
            UpdatePrompt();

            // Verifica input de interação
            if (canInteract && Input.GetKeyDown(interactKey))
            {
                InteractWithNPC();
            }
            
            // Verifica input de ataque
            if (canAttackNPCs && Input.GetKeyDown(attackKey))
            {
                TryAttackNPC();
            }
            
            // Verifica input de coleta manual
            if (nearestLoot != null && Input.GetKeyDown(pickupKey))
            {
                nearestLoot.TryPickup();
            }
        }

        /// <summary>
        /// Detecta NPCs próximos
        /// </summary>
        private void DetectNearbyNPCs()
        {
            nearestNPC = null;
            canInteract = false;
            float nearestDistance = interactionRange;

            // Busca todos os NPCShopkeeper na cena
            NPCShopkeeper[] npcs = FindObjectsOfType<NPCShopkeeper>();

            foreach (var npc in npcs)
            {
                float distance = Vector3.Distance(transform.position, npc.transform.position);
                
                if (distance < nearestDistance && npc.isOpen)
                {
                    nearestDistance = distance;
                    nearestNPC = npc;
                    canInteract = !npc.isDead;
                }
            }

            if (showDebugInfo && nearestNPC != null)
            {
                Debug.Log($"[PlayerNPCInteraction] NPC próximo: {nearestNPC.npcName} ({nearestDistance:F1}m)");
            }
        }
        
        /// <summary>
        /// Detecta loot próximo
        /// </summary>
        private void DetectNearbyLoot()
        {
            nearestLoot = null;
            float nearestDistance = pickupRange;
            
            LootPickup[] loots = FindObjectsOfType<LootPickup>();
            
            foreach (var loot in loots)
            {
                float distance = Vector3.Distance(transform.position, loot.transform.position);
                
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestLoot = loot;
                }
            }
        }
        
        /// <summary>
        /// Tenta atacar NPC próximo
        /// </summary>
        private void TryAttackNPC()
        {
            // Verifica cooldown
            if (Time.time - lastAttackTime < attackCooldown) return;
            
            // Busca NPC mais próximo no range de ataque
            NPCShopkeeper targetNPC = null;
            float nearestDistance = attackRange;
            
            NPCShopkeeper[] npcs = FindObjectsOfType<NPCShopkeeper>();
            
            foreach (var npc in npcs)
            {
                if (npc.isDead || !npc.canBeKilled) continue;
                
                float distance = Vector3.Distance(transform.position, npc.transform.position);
                
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    targetNPC = npc;
                }
            }
            
            if (targetNPC != null)
            {
                AttackNPC(targetNPC);
            }
            else
            {
                // Ataque no ar - ainda consome cooldown para animação
                PerformAttackAnimation();
            }
            
            lastAttackTime = Time.time;
        }
        
        /// <summary>
        /// Ataca um NPC específico
        /// </summary>
        private void AttackNPC(NPCShopkeeper npc)
        {
            if (npc == null || npc.isDead) return;
            
            // Calcula dano (pode ser modificado por arma equipada)
            float finalDamage = CalculateDamage();
            
            // Aplica dano
            npc.TakeDamage(finalDamage);
            
            Debug.Log($"⚔️ Atacou {npc.npcName} causando {finalDamage} de dano!");
            
            // Efeito visual de ataque
            PerformAttackAnimation();
            
            // Fecha loja se estava aberta
            if (InvisibleScars.UI.ShopUI.Instance != null && InvisibleScars.UI.ShopUI.Instance.IsOpen)
            {
                InvisibleScars.UI.ShopUI.Instance.CloseShop();
            }
        }
        
        /// <summary>
        /// Calcula dano baseado em arma equipada
        /// </summary>
        private float CalculateDamage()
        {
            float damage = attackDamage;
            
            // Adiciona dano da arma equipada
            if (playerInventory != null && playerInventory.equippedWeapon != null)
            {
                damage += playerInventory.equippedWeapon.damage;
            }
            
            // Variação aleatória de 10%
            damage *= UnityEngine.Random.Range(0.9f, 1.1f);
            
            return Mathf.Round(damage);
        }
        
        /// <summary>
        /// Executa animação de ataque
        /// </summary>
        private void PerformAttackAnimation()
        {
            // Efeito visual simples - pode ser expandido com animações reais
            StartCoroutine(AttackVisualEffect());
        }
        
        private System.Collections.IEnumerator AttackVisualEffect()
        {
            // Cria efeito visual de "swing"
            GameObject swingEffect = new GameObject("AttackSwing");
            swingEffect.transform.position = transform.position + transform.forward * 1f + Vector3.up * 1f;
            
            // Linha visual do ataque
            LineRenderer line = swingEffect.AddComponent<LineRenderer>();
            line.positionCount = 2;
            line.startWidth = 0.1f;
            line.endWidth = 0.02f;
            line.material = new Material(Shader.Find("Sprites/Default"));
            line.startColor = Color.white;
            line.endColor = new Color(1f, 1f, 1f, 0f);
            
            float duration = 0.15f;
            float elapsed = 0f;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                // Arc do ataque
                float angle = Mathf.Lerp(-45f, 45f, t);
                Vector3 direction = Quaternion.Euler(0, angle, 0) * transform.forward;
                
                line.SetPosition(0, transform.position + Vector3.up * 1f);
                line.SetPosition(1, transform.position + Vector3.up * 1f + direction * attackRange);
                
                // Fade out
                Color c = line.startColor;
                c.a = 1f - t;
                line.startColor = c;
                
                yield return null;
            }
            
            Destroy(swingEffect);
        }

        /// <summary>
        /// Atualiza prompt de interação
        /// </summary>
        private void UpdatePrompt()
        {
            if (interactionPrompt == null) return;

            // Prioridade: Loot > NPC
            if (nearestLoot != null)
            {
                interactionPrompt.SetActive(true);
                
                if (promptText != null)
                {
                    string lootDesc = nearestLoot.GetDescription();
                    promptText.text = autoPickup ? 
                        $"📦 {lootDesc}" : 
                        $"Pressione [{pickupKey}] para coletar {lootDesc}";
                }
                
                // Posiciona prompt acima do loot
                if (Camera.main != null)
                {
                    Vector3 screenPos = Camera.main.WorldToScreenPoint(
                        nearestLoot.transform.position + Vector3.up * 1f
                    );
                    interactionPrompt.transform.position = screenPos;
                }
            }
            else if (nearestNPC != null && !nearestNPC.isDead)
            {
                interactionPrompt.SetActive(true);
                
                if (promptText != null)
                {
                    string attackHint = canAttackNPCs ? $" | [Click] Atacar" : "";
                    
                    if (canInteract)
                    {
                        promptText.text = $"[{interactKey}] Falar com {nearestNPC.npcName}{attackHint}";
                    }
                    else if (nearestNPC.isHostile)
                    {
                        promptText.text = $"⚔️ {nearestNPC.npcName} (Hostil) - Vida: {nearestNPC.currentHealth:F0}/{nearestNPC.maxHealth:F0}";
                    }
                    else
                    {
                        promptText.text = $"{nearestNPC.npcName}{attackHint}";
                    }
                }

                // Posiciona prompt acima do NPC
                if (Camera.main != null)
                {
                    Vector3 screenPos = Camera.main.WorldToScreenPoint(
                        nearestNPC.transform.position + Vector3.up * 2.5f
                    );
                    interactionPrompt.transform.position = screenPos;
                }
            }
            else
            {
                interactionPrompt.SetActive(false);
            }
        }

        /// <summary>
        /// Interage com o NPC
        /// </summary>
        private void InteractWithNPC()
        {
            if (nearestNPC == null) return;

            Debug.Log($"[PlayerNPCInteraction] Interagindo com {nearestNPC.npcName}");

            // Chama interação do NPC
            nearestNPC.Interact();

            // Abre UI da loja
            if (ShopUI.Instance != null)
            {
                ShopUI.Instance.OpenShop(nearestNPC);
            }
        }

        /// <summary>
        /// Cria prompt de interação
        /// </summary>
        private void CreateInteractionPrompt()
        {
            // Encontra ou cria canvas
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                GameObject canvasObj = new GameObject("InteractionCanvas");
                canvas = canvasObj.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvasObj.AddComponent<UnityEngine.UI.CanvasScaler>();
                canvasObj.AddComponent<UnityEngine.UI.GraphicRaycaster>();
            }

            // Cria prompt
            interactionPrompt = new GameObject("InteractionPrompt");
            interactionPrompt.transform.SetParent(canvas.transform);

            RectTransform rect = interactionPrompt.AddComponent<RectTransform>();
            rect.sizeDelta = new Vector2(300, 50);

            // Background
            UnityEngine.UI.Image bg = interactionPrompt.AddComponent<UnityEngine.UI.Image>();
            bg.color = new Color(0, 0, 0, 0.7f);

            // Texto
            GameObject textObj = new GameObject("Text");
            textObj.transform.SetParent(interactionPrompt.transform);
            
            RectTransform textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(10, 5);
            textRect.offsetMax = new Vector2(-10, -5);

            promptText = textObj.AddComponent<TMPro.TextMeshProUGUI>();
            promptText.fontSize = 16;
            promptText.color = Color.white;
            promptText.alignment = TMPro.TextAlignmentOptions.Center;
        }

        private void OnDrawGizmosSelected()
        {
            // Visualiza range de interação
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, interactionRange);
            
            // Visualiza range de ataque
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
            
            // Visualiza range de pickup
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, pickupRange);
        }
        
        /// <summary>
        /// Retorna o NPC mais próximo (para uso externo)
        /// </summary>
        public NPCShopkeeper GetNearestNPC()
        {
            return nearestNPC;
        }
        
        /// <summary>
        /// Retorna o loot mais próximo (para uso externo)
        /// </summary>
        public LootPickup GetNearestLoot()
        {
            return nearestLoot;
        }
        
        /// <summary>
        /// Força ataque em um NPC específico (para uso externo/AI)
        /// </summary>
        public void ForceAttack(NPCShopkeeper target)
        {
            if (target != null && canAttackNPCs)
            {
                AttackNPC(target);
            }
        }
    }
}
