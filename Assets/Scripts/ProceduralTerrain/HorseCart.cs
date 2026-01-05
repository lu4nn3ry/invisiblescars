using UnityEngine;
using InvisibleScars.NPCs;

/// <summary>
/// Horse Cart - Wagon with horse and NPC driver
/// Travels along roads between settlements
/// </summary>
public class HorseCart : MonoBehaviour
{
    [Header("Cart Settings")]
    public float moveSpeed = 3f;
    public float rotationSpeed = 2f;
    public bool isMoving = true;
    
    [Header("Path")]
    public Transform[] waypoints;
    public bool loopPath = true;
    private int currentWaypointIndex = 0;
    
    [Header("Colors")]
    public Color cartColor = new Color(0.6f, 0.4f, 0.2f);
    public Color wheelColor = new Color(0.3f, 0.2f, 0.1f);
    public Color horseColor = new Color(0.5f, 0.3f, 0.15f);
    
    // Components
    private Transform cartTransform;
    private Transform horseTransform;
    private Transform driverTransform;
    private Transform[] wheels;
    private float wheelRotation;
    private float animationTime;
    
    void Start()
    {
        CreateHorseCart();
        
        if (waypoints == null || waypoints.Length == 0)
        {
            CreateSimplePath();
        }
    }
    
    void CreateHorseCart()
    {
        // Create horse
        CreateHorse();
        
        // Create cart
        CreateCart();
        
        // Create driver NPC
        CreateDriver();
        
        Debug.Log("🐎 Carroça com cavalo e NPC criada!");
    }
    
    void CreateHorse()
    {
        GameObject horseObj = new GameObject("Horse");
        horseObj.transform.SetParent(transform);
        horseObj.transform.localPosition = new Vector3(0, 0, 2f);
        horseTransform = horseObj.transform;
        
        // Body
        CreatePart("Body", horseTransform, new Vector3(0, 1.2f, 0),
            new Vector3(0.6f, 0.7f, 1.2f), horseColor);
        
        // Neck
        CreatePart("Neck", horseTransform, new Vector3(0, 1.5f, 0.7f),
            new Vector3(0.35f, 0.6f, 0.35f), horseColor);
        
        // Head
        CreatePart("Head", horseTransform, new Vector3(0, 1.8f, 1f),
            new Vector3(0.3f, 0.4f, 0.5f), horseColor);
        
        // Mane
        CreatePart("Mane", horseTransform, new Vector3(0, 1.7f, 0.7f),
            new Vector3(0.2f, 0.3f, 0.4f), horseColor * 0.7f);
        
        // Legs
        CreatePart("LegFL", horseTransform, new Vector3(-0.25f, 0.5f, 0.5f),
            new Vector3(0.15f, 1f, 0.15f), horseColor * 0.8f);
        CreatePart("LegFR", horseTransform, new Vector3(0.25f, 0.5f, 0.5f),
            new Vector3(0.15f, 1f, 0.15f), horseColor * 0.8f);
        CreatePart("LegBL", horseTransform, new Vector3(-0.25f, 0.5f, -0.5f),
            new Vector3(0.15f, 1f, 0.15f), horseColor * 0.8f);
        CreatePart("LegBR", horseTransform, new Vector3(0.25f, 0.5f, -0.5f),
            new Vector3(0.15f, 1f, 0.15f), horseColor * 0.8f);
        
        // Tail
        CreatePart("Tail", horseTransform, new Vector3(0, 1.2f, -0.7f),
            new Vector3(0.1f, 0.6f, 0.1f), horseColor * 0.7f);
    }
    
    void CreateCart()
    {
        GameObject cartObj = new GameObject("Cart");
        cartObj.transform.SetParent(transform);
        cartObj.transform.localPosition = Vector3.zero;
        cartTransform = cartObj.transform;
        
        // Cart base/platform
        CreatePart("Base", cartTransform, new Vector3(0, 0.8f, 0),
            new Vector3(1.5f, 0.2f, 2f), cartColor);
        
        // Cart walls
        CreatePart("WallFront", cartTransform, new Vector3(0, 1.3f, 1.1f),
            new Vector3(1.5f, 0.8f, 0.1f), cartColor);
        CreatePart("WallBack", cartTransform, new Vector3(0, 1.3f, -1.1f),
            new Vector3(1.5f, 0.8f, 0.1f), cartColor);
        CreatePart("WallLeft", cartTransform, new Vector3(-0.75f, 1.3f, 0),
            new Vector3(0.1f, 0.8f, 2f), cartColor);
        CreatePart("WallRight", cartTransform, new Vector3(0.75f, 1.3f, 0),
            new Vector3(0.1f, 0.8f, 2f), cartColor);
        
        // Cargo (caixas)
        CreatePart("Cargo1", cartTransform, new Vector3(-0.3f, 1.3f, -0.3f),
            new Vector3(0.4f, 0.4f, 0.4f), new Color(0.7f, 0.5f, 0.3f));
        CreatePart("Cargo2", cartTransform, new Vector3(0.3f, 1.3f, 0.3f),
            new Vector3(0.5f, 0.3f, 0.5f), new Color(0.6f, 0.4f, 0.2f));
        
        // Wheels
        wheels = new Transform[4];
        wheels[0] = CreatePart("WheelFL", cartTransform, new Vector3(-0.9f, 0.4f, 0.9f),
            new Vector3(0.7f, 0.15f, 0.7f), wheelColor, PrimitiveType.Cylinder).transform;
        wheels[1] = CreatePart("WheelFR", cartTransform, new Vector3(0.9f, 0.4f, 0.9f),
            new Vector3(0.7f, 0.15f, 0.7f), wheelColor, PrimitiveType.Cylinder).transform;
        wheels[2] = CreatePart("WheelBL", cartTransform, new Vector3(-0.9f, 0.4f, -0.9f),
            new Vector3(0.7f, 0.15f, 0.7f), wheelColor, PrimitiveType.Cylinder).transform;
        wheels[3] = CreatePart("WheelBR", cartTransform, new Vector3(0.9f, 0.4f, -0.9f),
            new Vector3(0.7f, 0.15f, 0.7f), wheelColor, PrimitiveType.Cylinder).transform;
        
        // Rotate wheels to horizontal
        foreach (var wheel in wheels)
        {
            wheel.localRotation = Quaternion.Euler(0, 0, 90);
        }
        
        // Harness connecting cart to horse
        CreatePart("Harness", cartTransform, new Vector3(0, 0.9f, 1.5f),
            new Vector3(0.1f, 0.1f, 1f), new Color(0.4f, 0.3f, 0.2f));
    }
    
    void CreateDriver()
    {
        GameObject driverObj = new GameObject("Driver");
        driverObj.transform.SetParent(cartTransform);
        driverObj.transform.localPosition = new Vector3(0, 1.8f, 0.8f);
        driverTransform = driverObj.transform;
        
        // Body
        CreatePart("Body", driverTransform, Vector3.zero,
            new Vector3(0.5f, 0.6f, 0.3f), new Color(0.3f, 0.3f, 0.7f));
        
        // Head
        CreatePart("Head", driverTransform, new Vector3(0, 0.5f, 0),
            new Vector3(0.3f, 0.3f, 0.3f), new Color(0.9f, 0.8f, 0.7f), PrimitiveType.Sphere);
        
        // Hat
        CreatePart("Hat", driverTransform, new Vector3(0, 0.7f, 0),
            new Vector3(0.4f, 0.15f, 0.4f), new Color(0.5f, 0.3f, 0.2f), PrimitiveType.Cylinder);
        
        // Arms
        CreatePart("ArmL", driverTransform, new Vector3(-0.35f, 0, 0),
            new Vector3(0.15f, 0.5f, 0.15f), new Color(0.3f, 0.3f, 0.7f));
        CreatePart("ArmR", driverTransform, new Vector3(0.35f, 0, 0),
            new Vector3(0.15f, 0.5f, 0.15f), new Color(0.3f, 0.3f, 0.7f));
        
        // Reins (rédeas)
        CreatePart("Reins", driverTransform, new Vector3(0, 0.2f, 0.5f),
            new Vector3(0.05f, 0.05f, 1f), new Color(0.4f, 0.3f, 0.2f));
    }
    
    GameObject CreatePart(string name, Transform parent, Vector3 pos, Vector3 scale, Color color, PrimitiveType type = PrimitiveType.Cube)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(parent);
        part.transform.localPosition = pos;
        part.transform.localScale = scale;
        
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = color;
        mat.SetFloat("_Glossiness", 0.2f);
        part.GetComponent<Renderer>().material = mat;
        
        Collider col = part.GetComponent<Collider>();
        if (col != null) Destroy(col);
        
        return part;
    }
    
    void CreateSimplePath()
    {
        // Create simple circular path if no waypoints provided
        waypoints = new Transform[8];
        GameObject pathObj = new GameObject("Path");
        pathObj.transform.SetParent(transform.parent);
        
        float radius = 30f;
        for (int i = 0; i < waypoints.Length; i++)
        {
            float angle = (360f / waypoints.Length) * i * Mathf.Deg2Rad;
            Vector3 pos = transform.position + new Vector3(
                Mathf.Cos(angle) * radius,
                0,
                Mathf.Sin(angle) * radius
            );
            
            GameObject wp = new GameObject($"Waypoint{i}");
            wp.transform.SetParent(pathObj.transform);
            wp.transform.position = pos;
            waypoints[i] = wp.transform;
        }
    }
    
    void Update()
    {
        animationTime += Time.deltaTime;
        
        if (isMoving && waypoints != null && waypoints.Length > 0)
        {
            MoveAlongPath();
            AnimateWheels();
            AnimateHorse();
        }
    }
    
    void MoveAlongPath()
    {
        if (currentWaypointIndex >= waypoints.Length)
        {
            if (loopPath)
                currentWaypointIndex = 0;
            else
            {
                isMoving = false;
                return;
            }
        }
        
        Transform target = waypoints[currentWaypointIndex];
        Vector3 direction = target.position - transform.position;
        direction.y = 0;
        
        if (direction.magnitude < 2f)
        {
            currentWaypointIndex++;
            return;
        }
        
        // Rotate towards target
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        
        // Move forward
        transform.position += transform.forward * moveSpeed * Time.deltaTime;
    }
    
    void AnimateWheels()
    {
        wheelRotation += moveSpeed * Time.deltaTime * 100f;
        
        foreach (var wheel in wheels)
        {
            if (wheel != null)
            {
                wheel.localRotation = Quaternion.Euler(wheelRotation, 0, 90);
            }
        }
    }
    
    void AnimateHorse()
    {
        if (horseTransform == null) return;
        
        // Bob horse up and down
        float bob = Mathf.Sin(animationTime * 4f) * 0.1f;
        horseTransform.localPosition = new Vector3(0, bob, 2f);
        
        // Sway head slightly
        Transform head = horseTransform.Find("Head");
        if (head != null)
        {
            float headBob = Mathf.Sin(animationTime * 4f) * 5f;
            head.localRotation = Quaternion.Euler(headBob, 0, 0);
        }
    }
    
    void OnDrawGizmos()
    {
        if (waypoints == null || waypoints.Length == 0) return;
        
        Gizmos.color = Color.cyan;
        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] == null) continue;
            
            Gizmos.DrawWireSphere(waypoints[i].position, 1f);
            
            int nextIndex = (i + 1) % waypoints.Length;
            if (loopPath || nextIndex > i)
            {
                if (waypoints[nextIndex] != null)
                {
                    Gizmos.DrawLine(waypoints[i].position, waypoints[nextIndex].position);
                }
            }
        }
    }
}
