using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ClimbableSurface : MonoBehaviour
{
    [Header("Climbable Settings")]
    public bool isClimbable = true;
    public float climbSpeedMultiplier = 1f;
    
    void Start()
    {
        // Make sure this is on the climbable layer
        gameObject.layer = LayerMask.NameToLayer("Climbable");
        
        // Ensure collider is not trigger
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = false;
        }
    }
    
    void OnDrawGizmos()
    {
        Gizmos.color = new Color(0, 1, 0, 0.3f);
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            Gizmos.DrawCube(transform.position, col.bounds.size);
        }
    }
}
