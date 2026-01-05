using UnityEngine;
using InvisibleScars.NPCs;

/// <summary>
/// ColossusEnemy - Giant enemy/creature in the 3D world
/// Spawns near Ellysa and patrols the area
/// </summary>
public class ColossusEnemy : MonoBehaviour
{
    [Header("Colossus Settings")]
    public float scale = 10f;
    public float patrolRadius = 30f;
    public float moveSpeed = 2f;
    public float rotationSpeed = 2f;
    
    [Header("Appearance")]
    public Color primaryColor = new Color(0.3f, 0.25f, 0.35f);
    public Color glowColor = new Color(1f, 0.3f, 0.3f);
    public bool createDefaultModel = true;
    
    [Header("Behavior")]
    public bool isHostile = true;
    public float detectionRadius = 25f;
    public float attackRange = 8f;
    public float attackDamage = 15f;
    public float attackCooldown = 2f;
    
    [Header("Health")]
    public float maxHealth = 500f;
    public float currentHealth = 500f;
    
    private Transform playerTransform;
    private Vector3 patrolCenter;
    private Vector3 currentTarget;
    private float nextWaypointTime;
    private float animationTime;
    
    private Transform bodyTransform;
    private Transform headTransform;
    private Transform leftArmTransform;
    private Transform rightArmTransform;
    private Transform leftLegTransform;
    private Transform rightLegTransform;
    private Light colossusGlow;
    
    private float lastAttackTime;
    private Transform targetNPC;
    
    void Start()
    {
        patrolCenter = transform.position;
        SetNewWaypoint();
        
        if (createDefaultModel)
            CreateColossusModel();
        
        playerTransform = GameObject.FindGameObjectWithTag("Player")?.transform;
        
        // Add rigidbody for physics
        Rigidbody rb = gameObject.AddComponent<Rigidbody>();
        rb.mass = 1000f;
        rb.drag = 2f;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.useGravity = true;
        
        Debug.Log($"⚔️ Colossus spawned at {transform.position}");
    }
    
    void CreateColossusModel()
    {
        GameObject model = new GameObject("ColossusModel");
        model.transform.SetParent(transform);
        model.transform.localPosition = Vector3.zero;
        
        Material bodyMat = CreateMat(primaryColor, 0.3f);
        Material glowMat = CreateEmissiveMat(glowColor, 2f);
        Material darkMat = CreateMat(primaryColor * 0.6f, 0.2f);
        
        // Body
        bodyTransform = CreatePart("Body", model.transform, new Vector3(0, scale * 0.5f, 0), 
            new Vector3(scale * 0.4f, scale * 0.6f, scale * 0.3f), bodyMat).transform;
        CreatePart("Chest", bodyTransform, new Vector3(0, scale * 0.15f, 0), 
            new Vector3(0.9f, 0.7f, 0.8f), darkMat);
        
        // Core glow
        CreatePart("Core", bodyTransform, new Vector3(0, 0, scale * 0.16f), 
            new Vector3(0.3f, 0.3f, 0.1f), glowMat, PrimitiveType.Sphere);
        
        // Head
        headTransform = CreatePart("Head", model.transform, new Vector3(0, scale * 0.9f, 0), 
            new Vector3(scale * 0.3f, scale * 0.35f, scale * 0.3f), bodyMat).transform;
        
        // Eyes (glowing)
        CreatePart("EyeL", headTransform, new Vector3(-0.15f, 0.05f, 0.3f), 
            new Vector3(0.15f, 0.2f, 0.1f), glowMat);
        CreatePart("EyeR", headTransform, new Vector3(0.15f, 0.05f, 0.3f), 
            new Vector3(0.15f, 0.2f, 0.1f), glowMat);
        
        // Arms
        leftArmTransform = CreatePart("LeftArm", model.transform, 
            new Vector3(-scale * 0.3f, scale * 0.5f, 0), 
            new Vector3(scale * 0.15f, scale * 0.5f, scale * 0.15f), bodyMat).transform;
        rightArmTransform = CreatePart("RightArm", model.transform, 
            new Vector3(scale * 0.3f, scale * 0.5f, 0), 
            new Vector3(scale * 0.15f, scale * 0.5f, scale * 0.15f), bodyMat).transform;
        
        // Hands
        CreatePart("LeftHand", leftArmTransform, new Vector3(0, -0.35f, 0), 
            new Vector3(1.2f, 0.4f, 1.2f), darkMat);
        CreatePart("RightHand", rightArmTransform, new Vector3(0, -0.35f, 0), 
            new Vector3(1.2f, 0.4f, 1.2f), darkMat);
        
        // Legs
        leftLegTransform = CreatePart("LeftLeg", model.transform, 
            new Vector3(-scale * 0.15f, scale * 0.15f, 0), 
            new Vector3(scale * 0.15f, scale * 0.4f, scale * 0.15f), bodyMat).transform;
        rightLegTransform = CreatePart("RightLeg", model.transform, 
            new Vector3(scale * 0.15f, scale * 0.15f, 0), 
            new Vector3(scale * 0.15f, scale * 0.4f, scale * 0.15f), bodyMat).transform;
        
        // Feet
        CreatePart("LeftFoot", leftLegTransform, new Vector3(0, -0.25f, 0.1f), 
            new Vector3(1.2f, 0.3f, 1.4f), darkMat);
        CreatePart("RightFoot", rightLegTransform, new Vector3(0, -0.25f, 0.1f), 
            new Vector3(1.2f, 0.3f, 1.4f), darkMat);
        
        // Add glow light
        GameObject glowObj = new GameObject("ColossusGlow");
        glowObj.transform.SetParent(bodyTransform);
        glowObj.transform.localPosition = new Vector3(0, 0, 0.2f);
        colossusGlow = glowObj.AddComponent<Light>();
        colossusGlow.type = LightType.Point;
        colossusGlow.color = glowColor;
        colossusGlow.intensity = 2f;
        colossusGlow.range = scale * 2f;
        
        Debug.Log("⚔️ Colossus model created!");
    }
    
    Material CreateMat(Color color, float gloss = 0.2f)
    {
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = color;
        mat.SetFloat("_Glossiness", gloss);
        mat.SetFloat("_Metallic", 0.3f);
        return mat;
    }
    
    Material CreateEmissiveMat(Color color, float intensity = 1f)
    {
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = color;
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", color * intensity);
        mat.SetFloat("_Glossiness", 0.8f);
        return mat;
    }
    
    GameObject CreatePart(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat, PrimitiveType type = PrimitiveType.Cube)
    {
        GameObject part = GameObject.CreatePrimitive(type);
        part.name = name;
        part.transform.SetParent(parent);
        part.transform.localPosition = pos;
        part.transform.localScale = scale;
        part.GetComponent<Renderer>().material = mat;
        Collider col = part.GetComponent<Collider>();
        if (col != null) Destroy(col);
        return part;
    }
    
    void Update()
    {
        animationTime += Time.deltaTime;
        
        // Find nearest NPC or player
        FindTarget();
        
        if (targetNPC != null)
        {
            float distanceToTarget = Vector3.Distance(transform.position, targetNPC.position);
            
            if (isHostile && distanceToTarget < detectionRadius)
            {
                ChaseTarget(targetNPC);
                
                if (distanceToTarget < attackRange && Time.time >= lastAttackTime + attackCooldown)
                {
                    AttackTarget(targetNPC);
                }
            }
            else
            {
                Patrol();
            }
        }
        else if (playerTransform != null)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
            
            if (isHostile && distanceToPlayer < detectionRadius)
            {
                ChaseTarget(playerTransform);
                
                if (distanceToPlayer < attackRange && Time.time >= lastAttackTime + attackCooldown)
                {
                    AttackTarget(playerTransform);
                }
            }
            else
            {
                Patrol();
            }
        }
        else
        {
            Patrol();
        }
        
        AnimateColossus();
    }
    
    void FindTarget()
    {
        // Prioriza NPCs
        Collider[] colliders = Physics.OverlapSphere(transform.position, detectionRadius);
        float closestDistance = detectionRadius;
        targetNPC = null;
        
        foreach (var col in colliders)
        {
            if (col.CompareTag("NPC") || col.GetComponent<NPCShopkeeper>() != null)
            {
                float distance = Vector3.Distance(transform.position, col.transform.position);
                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    targetNPC = col.transform;
                }
            }
        }
    }
    
    void ChaseTarget(Transform target)
    {
        if (target == null) return;
        
        Vector3 direction = target.position - transform.position;
        direction.y = 0;
        
        if (direction.magnitude > attackRange)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            transform.position += transform.forward * (moveSpeed * 1.5f) * Time.deltaTime;
        }
    }
    
    void AttackTarget(Transform target)
    {
        lastAttackTime = Time.time;
        
        // Damage player
        var player = target.GetComponent<EllysaPlayerController>();
        if (player != null)
        {
            player.currentHealth -= attackDamage;
            Debug.Log($"⚔️ Colossus atacou Ellysa! Dano: {attackDamage}");
            
            if (player.currentHealth <= 0)
            {
                Debug.Log("💀 Ellysa foi derrotada!");
            }
        }
        
        // Damage NPC
        var npc = target.GetComponent<NPCShopkeeper>();
        if (npc != null)
        {
            npc.TakeDamage(attackDamage);
            Debug.Log($"⚔️ Colossus atacou {npc.npcName}! Dano: {attackDamage}");
        }
    }
    
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        Debug.Log($"💥 Colossus tomou {damage} de dano! Vida: {currentHealth}/{maxHealth}");
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    void Die()
    {
        Debug.Log("💀 Colossus foi derrotado!");
        Destroy(gameObject);
    }
    
    void Patrol()
    {
        Vector3 direction = currentTarget - transform.position;
        direction.y = 0;
        
        if (direction.magnitude < 2f || Time.time >= nextWaypointTime)
        {
            SetNewWaypoint();
        }
        else
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            transform.position += transform.forward * moveSpeed * Time.deltaTime;
        }
    }
    
    void SetNewWaypoint()
    {
        Vector2 randomCircle = Random.insideUnitCircle * patrolRadius;
        currentTarget = patrolCenter + new Vector3(randomCircle.x, 0, randomCircle.y);
        nextWaypointTime = Time.time + Random.Range(10f, 20f);
    }
    
    void AnimateColossus()
    {
        float walkCycle = animationTime * 2f;
        float breathing = Mathf.Sin(animationTime * 1.5f) * 0.02f;
        
        // Body breathing
        if (bodyTransform != null)
        {
            Vector3 bodyScale = bodyTransform.localScale;
            bodyScale.y = 1f + breathing;
            bodyTransform.localScale = bodyScale;
        }
        
        // Head look
        if (headTransform != null)
        {
            float headRotation = Mathf.Sin(animationTime * 0.3f) * 15f;
            headTransform.localRotation = Quaternion.Euler(0, headRotation, 0);
        }
        
        // Arms swing
        if (leftArmTransform != null && rightArmTransform != null)
        {
            float armSwing = Mathf.Sin(walkCycle) * 20f;
            leftArmTransform.localRotation = Quaternion.Euler(armSwing, 0, 0);
            rightArmTransform.localRotation = Quaternion.Euler(-armSwing, 0, 0);
        }
        
        // Legs swing
        if (leftLegTransform != null && rightLegTransform != null)
        {
            float legSwing = Mathf.Sin(walkCycle) * 25f;
            leftLegTransform.localRotation = Quaternion.Euler(-legSwing, 0, 0);
            rightLegTransform.localRotation = Quaternion.Euler(legSwing, 0, 0);
        }
        
        // Glow pulse
        if (colossusGlow != null)
        {
            colossusGlow.intensity = 2f + Mathf.Sin(animationTime * 3f) * 0.5f;
        }
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
        
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(patrolCenter, patrolRadius);
    }
}
