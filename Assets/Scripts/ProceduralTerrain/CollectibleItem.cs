using UnityEngine;

/// <summary>
/// Collectible items scattered in the 3D world
/// Can be picked up by Ellysa
/// </summary>
public class CollectibleItem : MonoBehaviour
{
    [Header("Item Settings")]
    public CollectibleType itemType = CollectibleType.Resource;
    public string itemName = "Item";
    public int value = 1;
    public float rotationSpeed = 50f;
    public float floatHeight = 0.3f;
    public float floatSpeed = 2f;
    
    [Header("Appearance")]
    public Color itemColor = Color.yellow;
    public float glowIntensity = 1.5f;
    public bool createVisual = true;
    
    private Vector3 startPosition;
    private float animationTime;
    private Light glowLight;
    
    public enum CollectibleType
    {
        Resource,
        Ammo,
        Health,
        Special
    }
    
    void Start()
    {
        startPosition = transform.position;
        
        // Try to set tag (may fail if tag doesn't exist)
        try
        {
            gameObject.tag = "Collectible";
        }
        catch
        {
            // Tag doesn't exist, ignore
        }
        
        if (createVisual)
            CreateItemVisual();
    }
    
    void CreateItemVisual()
    {
        // Create item mesh
        GameObject visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
        visual.name = "ItemVisual";
        visual.transform.SetParent(transform);
        visual.transform.localPosition = Vector3.zero;
        visual.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
        
        // Apply material
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = itemColor;
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", itemColor * glowIntensity);
        mat.SetFloat("_Glossiness", 0.8f);
        visual.GetComponent<Renderer>().material = mat;
        
        // Remove collider from visual
        Collider col = visual.GetComponent<Collider>();
        if (col != null) Destroy(col);
        
        // Add glow light
        GameObject lightObj = new GameObject("ItemGlow");
        lightObj.transform.SetParent(transform);
        lightObj.transform.localPosition = Vector3.zero;
        glowLight = lightObj.AddComponent<Light>();
        glowLight.type = LightType.Point;
        glowLight.color = itemColor;
        glowLight.intensity = glowIntensity;
        glowLight.range = 3f;
    }
    
    void Update()
    {
        animationTime += Time.deltaTime;
        
        // Rotate
        transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
        
        // Float animation
        float floatOffset = Mathf.Sin(animationTime * floatSpeed) * floatHeight;
        transform.position = startPosition + Vector3.up * floatOffset;
        
        // Pulse glow
        if (glowLight != null)
        {
            glowLight.intensity = glowIntensity + Mathf.Sin(animationTime * 3f) * 0.5f;
        }
    }
    
    public void Collect()
    {
        Debug.Log($"✨ Coletado: {itemName} (+{value})");
        Destroy(gameObject);
    }
}
