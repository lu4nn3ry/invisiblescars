using UnityEngine;

public class DebugScene : MonoBehaviour
{
    void Start()
    {
        Debug.Log("=== DEBUG SCENE START ===");
        
        // Check player
        GameObject player = GameObject.Find("Ellysa_Player");
        if (player != null)
        {
            Debug.Log("✅ Player found at: " + player.transform.position);
            
            CharacterController cc = player.GetComponent<CharacterController>();
            Debug.Log(cc != null ? "✅ CharacterController found" : "❌ CharacterController missing");
            
            ThirdPersonController tpc = player.GetComponent<ThirdPersonController>();
            Debug.Log(tpc != null ? "✅ ThirdPersonController found" : "❌ ThirdPersonController missing");
            
            // List all children
            Debug.Log($"Player has {player.transform.childCount} children");
            for (int i = 0; i < player.transform.childCount; i++)
            {
                Transform child = player.transform.GetChild(i);
                Debug.Log($"  Child {i}: {child.name} at {child.position}");
            }
        }
        else
        {
            Debug.LogError("❌ Player NOT found!");
        }
        
        // Check environment
        GameObject env = GameObject.Find("Environment");
        if (env != null)
        {
            Debug.Log($"✅ Environment found with {env.transform.childCount} children");
            for (int i = 0; i < env.transform.childCount; i++)
            {
                Transform child = env.transform.GetChild(i);
                Debug.Log($"  Environment child {i}: {child.name}");
            }
        }
        else
        {
            Debug.LogError("❌ Environment NOT found!");
        }
        
        // Check all objects in scene
        GameObject[] allObjects = FindObjectsOfType<GameObject>();
        Debug.Log($"Total GameObjects in scene: {allObjects.Length}");
        
        Debug.Log("=== DEBUG SCENE END ===");
    }
    
    void Update()
    {
        // Show input
        if (Input.anyKey)
        {
            string keys = "";
            if (Input.GetKey(KeyCode.W)) keys += "W ";
            if (Input.GetKey(KeyCode.A)) keys += "A ";
            if (Input.GetKey(KeyCode.S)) keys += "S ";
            if (Input.GetKey(KeyCode.D)) keys += "D ";
            if (keys != "")
            {
                Debug.Log($"Input detected: {keys}");
            }
        }
    }
}
