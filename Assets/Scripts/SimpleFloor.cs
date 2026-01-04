using UnityEngine;

public class SimpleFloor : MonoBehaviour
{
    void Start()
    {
        // Create a simple floor if kitchen doesn't load
        GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.transform.position = Vector3.zero;
        floor.transform.localScale = new Vector3(10, 1, 10);
        floor.name = "Floor";
        
        // Create material
        Renderer renderer = floor.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.material.color = new Color(0.8f, 0.8f, 0.8f);
        }
        
        Debug.Log("SimpleFloor: Floor created at position " + floor.transform.position);
    }
}
