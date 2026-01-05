using UnityEngine;

/// <summary>
/// Coconut Tree - Palm trees that spawn near water
/// Generates procedural coconut palms
/// </summary>
public class CoconutTree : MonoBehaviour
{
    [Header("Tree Settings")]
    public float height = 8f;
    public float trunkRadius = 0.3f;
    public int leafCount = 6;
    public float leafLength = 3f;
    
    [Header("Coconuts")]
    public int coconutCount = 3;
    public float coconutSize = 0.3f;
    public Color coconutColor = new Color(0.6f, 0.4f, 0.2f);
    
    [Header("Colors")]
    public Color trunkColor = new Color(0.6f, 0.5f, 0.3f);
    public Color leafColor = new Color(0.2f, 0.6f, 0.2f);
    
    private Transform trunkTransform;
    private Transform leavesTransform;
    
    void Start()
    {
        CreateCoconutTree();
    }
    
    void CreateCoconutTree()
    {
        // Trunk
        trunkTransform = CreatePart("Trunk", transform, 
            new Vector3(0, height * 0.5f, 0),
            new Vector3(trunkRadius * 2, height, trunkRadius * 2),
            trunkColor, PrimitiveType.Cylinder).transform;
        
        // Trunk segments (texture)
        for (int i = 0; i < 5; i++)
        {
            float segmentY = height * 0.2f * i + height * 0.1f;
            CreatePart($"Segment{i}", transform,
                new Vector3(0, segmentY, 0),
                new Vector3(trunkRadius * 2.2f, 0.15f, trunkRadius * 2.2f),
                trunkColor * 0.8f, PrimitiveType.Cylinder);
        }
        
        // Leaves at top
        leavesTransform = new GameObject("Leaves").transform;
        leavesTransform.SetParent(transform);
        leavesTransform.localPosition = new Vector3(0, height, 0);
        
        for (int i = 0; i < leafCount; i++)
        {
            float angle = (360f / leafCount) * i;
            CreateLeaf(angle);
        }
        
        // Coconuts
        for (int i = 0; i < coconutCount; i++)
        {
            float angle = Random.Range(0f, 360f);
            float distance = Random.Range(0.3f, 0.6f);
            float coconutY = height - Random.Range(0.5f, 1f);
            
            Vector3 coconutPos = new Vector3(
                Mathf.Cos(angle * Mathf.Deg2Rad) * distance,
                coconutY,
                Mathf.Sin(angle * Mathf.Deg2Rad) * distance
            );
            
            CreatePart($"Coconut{i}", transform, coconutPos,
                Vector3.one * coconutSize, coconutColor, PrimitiveType.Sphere);
        }
        
        Debug.Log($"🌴 Coqueiro criado com {height}m de altura");
    }
    
    void CreateLeaf(float angleY)
    {
        GameObject leaf = new GameObject($"Leaf_{angleY}");
        leaf.transform.SetParent(leavesTransform);
        leaf.transform.localPosition = Vector3.zero;
        leaf.transform.localRotation = Quaternion.Euler(-30f, angleY, 0);
        
        // Leaf stem
        CreatePart("Stem", leaf.transform,
            new Vector3(0, 0, leafLength * 0.5f),
            new Vector3(0.1f, 0.1f, leafLength),
            leafColor * 0.8f, PrimitiveType.Cube);
        
        // Leaf blades (alternating sides)
        int bladeCount = 12;
        for (int i = 0; i < bladeCount; i++)
        {
            float z = (leafLength / bladeCount) * i;
            float side = (i % 2 == 0) ? 1 : -1;
            float bladeLength = Mathf.Lerp(0.3f, 0.8f, (float)i / bladeCount);
            
            CreatePart($"Blade{i}", leaf.transform,
                new Vector3(side * bladeLength * 0.5f, 0, z),
                new Vector3(bladeLength, 0.05f, 0.3f),
                leafColor, PrimitiveType.Cube);
        }
    }
    
    GameObject CreatePart(string name, Transform parent, Vector3 pos, Vector3 scale, Color color, PrimitiveType type)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(parent);
        part.transform.localPosition = pos;
        part.transform.localScale = scale;
        
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = color;
        mat.SetFloat("_Glossiness", 0.1f);
        part.GetComponent<Renderer>().material = mat;
        
        Collider col = part.GetComponent<Collider>();
        if (col != null) Destroy(col);
        
        return part;
    }
    
    void Update()
    {
        // Gentle sway in wind
        if (leavesTransform != null)
        {
            float sway = Mathf.Sin(Time.time * 0.5f) * 3f;
            leavesTransform.localRotation = Quaternion.Euler(0, sway, 0);
        }
    }
}
