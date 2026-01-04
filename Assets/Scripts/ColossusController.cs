using UnityEngine;

public class ColossusController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 2f;
    public Transform[] waypoints;
    public float waypointReachDistance = 5f;
    
    [Header("Body Sway")]
    public float swayAmount = 0.5f;
    public float swaySpeed = 1f;
    
    [Header("Weak Points")]
    public ColossusWeakPoint[] weakPoints;
    
    private int currentWaypointIndex = 0;
    private float swayTime = 0f;
    private int weakPointsDestroyed = 0;
    
    void Start()
    {
        // Register all weak points
        weakPoints = GetComponentsInChildren<ColossusWeakPoint>();
        foreach (var wp in weakPoints)
        {
            wp.onDestroyed += OnWeakPointDestroyed;
        }
    }
    
    void Update()
    {
        if (waypoints != null && waypoints.Length > 0)
        {
            MoveTowardsWaypoint();
        }
        
        ApplyBodySway();
    }
    
    void MoveTowardsWaypoint()
    {
        Transform target = waypoints[currentWaypointIndex];
        Vector3 direction = (target.position - transform.position).normalized;
        direction.y = 0; // Keep on ground
        
        transform.position += direction * walkSpeed * Time.deltaTime;
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            Quaternion.LookRotation(direction),
            Time.deltaTime
        );
        
        if (Vector3.Distance(transform.position, target.position) < waypointReachDistance)
        {
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
        }
    }
    
    void ApplyBodySway()
    {
        swayTime += Time.deltaTime * swaySpeed;
        float sway = Mathf.Sin(swayTime) * swayAmount;
        
        // Apply slight rotation sway
        Vector3 currentRotation = transform.localEulerAngles;
        currentRotation.z = sway;
        transform.localEulerAngles = currentRotation;
    }
    
    void OnWeakPointDestroyed()
    {
        weakPointsDestroyed++;
        Debug.Log($"Weak point destroyed! {weakPointsDestroyed}/{weakPoints.Length}");
        
        if (weakPointsDestroyed >= weakPoints.Length)
        {
            OnColossusDefeated();
        }
    }
    
    void OnColossusDefeated()
    {
        Debug.Log("COLOSSUS DEFEATED!");
        // Play defeat animation, particles, etc.
        Destroy(gameObject, 3f);
    }
}
