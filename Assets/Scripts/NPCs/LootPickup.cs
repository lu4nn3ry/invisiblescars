using UnityEngine;
using InvisibleScars.Inventory;

namespace InvisibleScars.NPCs
{
    /// <summary>
    /// Componente para itens de loot dropados por NPCs
    /// O jogador pode coletar aproximando-se ou pressionando tecla
    /// </summary>
    public class LootPickup : MonoBehaviour
    {
        [Header("Loot Data")]
        public ItemData itemData;
        public int quantity = 1;
        public int goldAmount = 0;
        
        [Header("Pickup Settings")]
        public float pickupRadius = 1.5f;
        public bool autoPickup = true;
        public KeyCode manualPickupKey = KeyCode.F;
        public float despawnTime = 120f; // 2 minutos
        
        [Header("Visual")]
        public float bobSpeed = 2f;
        public float bobHeight = 0.2f;
        public float rotationSpeed = 45f;
        public bool glowEffect = true;
        
        // Estado
        private float spawnTime;
        private Vector3 startPosition;
        private bool isPickedUp = false;
        private Transform playerTransform;
        private Light glowLight;
        
        // Eventos
        public System.Action<LootPickup> OnPickedUp;
        
        private void Start()
        {
            spawnTime = Time.time;
            startPosition = transform.position;
            
            // Busca player
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTransform = player.transform;
            }
            
            // Setup visual do glow
            if (glowEffect && (itemData == null || itemData.rarity >= ItemRarity.Uncommon))
            {
                SetupGlow();
            }
            
            // Aguarda física estabilizar antes de fixar posição
            Invoke(nameof(StabilizePosition), 1f);
        }
        
        private void StabilizePosition()
        {
            // Remove rigidbody após item pousar
            Rigidbody rb = GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.isKinematic = true;
            }
            
            startPosition = transform.position;
        }
        
        private void SetupGlow()
        {
            Color glowColor = itemData != null ? itemData.GetRarityColor() : new Color(1f, 0.85f, 0f);
            
            if (GetComponentInChildren<Light>() == null)
            {
                GameObject lightObj = new GameObject("LootGlow");
                lightObj.transform.SetParent(transform);
                lightObj.transform.localPosition = Vector3.zero;
                
                glowLight = lightObj.AddComponent<Light>();
                glowLight.type = LightType.Point;
                glowLight.color = glowColor;
                glowLight.intensity = 0.8f;
                glowLight.range = 1.5f;
            }
        }
        
        private void Update()
        {
            if (isPickedUp) return;
            
            // Animação de flutuação
            AnimateLoot();
            
            // Verifica despawn
            if (Time.time - spawnTime > despawnTime)
            {
                Despawn();
                return;
            }
            
            // Verifica proximidade do player
            if (playerTransform != null)
            {
                float distance = Vector3.Distance(transform.position, playerTransform.position);
                
                if (distance <= pickupRadius)
                {
                    // Auto pickup ou tecla manual
                    if (autoPickup || Input.GetKeyDown(manualPickupKey))
                    {
                        TryPickup();
                    }
                }
            }
        }
        
        /// <summary>
        /// Animação de flutuação e rotação
        /// </summary>
        private void AnimateLoot()
        {
            // Bob up and down
            float newY = startPosition.y + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
            transform.position = new Vector3(transform.position.x, newY, transform.position.z);
            
            // Rotação
            transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
            
            // Pulso da luz
            if (glowLight != null)
            {
                glowLight.intensity = 0.6f + Mathf.Sin(Time.time * 3f) * 0.3f;
            }
        }
        
        /// <summary>
        /// Tenta coletar o loot
        /// </summary>
        public void TryPickup()
        {
            if (isPickedUp) return;
            
            if (PlayerInventory.Instance == null)
            {
                Debug.LogWarning("[LootPickup] PlayerInventory não encontrado!");
                return;
            }
            
            bool success = false;
            
            // Coleta ouro
            if (goldAmount > 0)
            {
                PlayerInventory.Instance.AddGold(goldAmount);
                Debug.Log($"💰 Coletou {goldAmount} de ouro!");
                success = true;
            }
            
            // Coleta item
            if (itemData != null && quantity > 0)
            {
                success = PlayerInventory.Instance.AddItem(itemData, quantity);
                
                if (success)
                {
                    Debug.Log($"📦 Coletou: {quantity}x {itemData.displayName}");
                }
                else
                {
                    Debug.Log($"[LootPickup] Inventário cheio! Não foi possível coletar {itemData.displayName}");
                    return;
                }
            }
            
            if (success)
            {
                Pickup();
            }
        }
        
        /// <summary>
        /// Executa pickup com efeitos
        /// </summary>
        private void Pickup()
        {
            isPickedUp = true;
            
            // Efeito visual de coleta
            StartCoroutine(PickupEffect());
            
            // Notifica
            OnPickedUp?.Invoke(this);
        }
        
        /// <summary>
        /// Efeito visual ao coletar
        /// </summary>
        private System.Collections.IEnumerator PickupEffect()
        {
            float duration = 0.3f;
            float elapsed = 0f;
            Vector3 originalScale = transform.localScale;
            Vector3 targetPosition = transform.position + Vector3.up * 1f;
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / duration;
                
                // Move para cima e encolhe
                transform.position = Vector3.Lerp(transform.position, targetPosition, t * 2f);
                transform.localScale = Vector3.Lerp(originalScale, Vector3.zero, t);
                
                yield return null;
            }
            
            Destroy(gameObject);
        }
        
        /// <summary>
        /// Despawn por tempo
        /// </summary>
        private void Despawn()
        {
            Debug.Log($"[LootPickup] {(itemData != null ? itemData.displayName : "Ouro")} despawnou");
            
            // Fade out
            StartCoroutine(DespawnEffect());
        }
        
        private System.Collections.IEnumerator DespawnEffect()
        {
            float duration = 1f;
            float elapsed = 0f;
            
            // Pisca antes de despawnar
            Renderer[] renderers = GetComponentsInChildren<Renderer>();
            
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                
                bool visible = Mathf.Sin(elapsed * 20f) > 0;
                foreach (var r in renderers)
                {
                    r.enabled = visible;
                }
                
                yield return null;
            }
            
            Destroy(gameObject);
        }
        
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player") && autoPickup)
            {
                TryPickup();
            }
        }
        
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, pickupRadius);
        }
        
        /// <summary>
        /// Retorna descrição do loot para UI
        /// </summary>
        public string GetDescription()
        {
            if (goldAmount > 0 && itemData == null)
            {
                return $"{goldAmount} Ouro";
            }
            else if (itemData != null)
            {
                string desc = quantity > 1 ? $"{quantity}x {itemData.displayName}" : itemData.displayName;
                if (goldAmount > 0)
                {
                    desc += $" + {goldAmount} Ouro";
                }
                return desc;
            }
            return "Loot";
        }
    }
}
