using UnityEngine;
using System;

public class ColossusWeakPoint : MonoBehaviour
{
    [Header("Weak Point Settings")]
    public float health = 100f;
    public float damageRequiredToDestroy = 100f;
    public bool requiresChargedAttack = true;
    public float minStaminaRequired = 50f;
    
    [Header("Visual")]
    public GameObject glowEffect;
    public Color normalColor = Color.red;
    public Color attackableColor = Color.yellow;
    
    public Action onDestroyed;
    
    private Renderer meshRenderer;
    private bool playerGrabbed = false;
    private MiaController playerController;
    private float currentHealth;
    
    void Start()
    {
        currentHealth = health;
        meshRenderer = GetComponent<Renderer>();
        
        if (glowEffect != null)
        {
            glowEffect.SetActive(false);
        }
        
        UpdateVisual();
    }
    
    void Update()
    {
        UpdateVisual();
        
        if (playerGrabbed && Input.GetKeyDown(KeyCode.F))
        {
            AttemptAttack();
        }
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerController = other.GetComponent<MiaController>();
            if (playerController != null)
            {
                playerGrabbed = true;
                Debug.Log("Player grabbed weak point! Press F to attack");
            }
        }
    }
    
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerGrabbed = false;
            playerController = null;
        }
    }
    
    void AttemptAttack()
    {
        if (!playerGrabbed || playerController == null)
        {
            Debug.Log("Not grabbed!");
            return;
        }
        
        // Check stamina (placeholder - MiaController would need to expose stamina)
        // For now, just deal damage
        
        float damage = requiresChargedAttack ? 50f : 25f;
        TakeDamage(damage);
    }
    
    void TakeDamage(float damage)
    {
        currentHealth -= damage;
        Debug.Log($"Weak point damaged! Health: {currentHealth}/{health}");
        
        if (currentHealth <= 0)
        {
            DestroyWeakPoint();
        }
    }
    
    void DestroyWeakPoint()
    {
        Debug.Log("Weak point destroyed!");
        
        if (onDestroyed != null)
        {
            onDestroyed.Invoke();
        }
        
        // Spawn particles, play sound, etc.
        Destroy(gameObject);
    }
    
    void UpdateVisual()
    {
        if (meshRenderer == null) return;
        
        Color targetColor = playerGrabbed ? attackableColor : normalColor;
        meshRenderer.material.color = Color.Lerp(meshRenderer.material.color, targetColor, Time.deltaTime * 5f);
        
        if (glowEffect != null)
        {
            glowEffect.SetActive(playerGrabbed);
        }
    }
    
    void OnGUI()
    {
        if (!playerGrabbed) return;
        
        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position);
        if (screenPos.z > 0)
        {
            GUI.Label(new Rect(screenPos.x - 50, Screen.height - screenPos.y - 30, 100, 30),
                $"[F] Atacar\nHP: {Mathf.RoundToInt(currentHealth)}");
        }
    }
}
