using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Animal mob system - Minecraft-style passive animals
/// Spawns and manages animals in the procedural world
/// </summary>
public class AnimalMob : MonoBehaviour
{
    public enum AnimalType
    {
        Cow,      // Vaca
        Pig,      // Porco
        Sheep,    // Ovelha
        Chicken,  // Galinha
        Horse,    // Cavalo
        Rabbit    // Coelho
    }
    
    [Header("Animal Settings")]
    public AnimalType animalType = AnimalType.Cow;
    public string animalName = "Animal";
    public float scale = 1f;
    
    [Header("Movement")]
    public float moveSpeed = 2f;
    public float rotationSpeed = 3f;
    public float wanderRadius = 15f;
    public float idleTime = 3f;
    
    [Header("Behavior")]
    public bool isPassive = true;
    public float fleeDistance = 5f;
    public float fleeSpeed = 4f;
    
    [Header("Health")]
    public float maxHealth = 10f;
    public float currentHealth = 10f;
    
    [Header("Drops")]
    public bool dropsItems = true;
    public int dropAmount = 2;
    
    // Components
    private Vector3 wanderCenter;
    private Vector3 targetPosition;
    private float nextMoveTime;
    private bool isMoving;
    private Transform playerTransform;
    private bool isFleeing;
    
    // Visual
    private Transform bodyTransform;
    private Transform headTransform;
    private Transform[] legTransforms;
    private float animationTime;
    
    void Start()
    {
        wanderCenter = transform.position;
        SetNewWanderTarget();
        CreateAnimalModel();
        
        playerTransform = GameObject.FindGameObjectWithTag("Player")?.transform;
        
        // Add collider
        CapsuleCollider col = gameObject.AddComponent<CapsuleCollider>();
        col.height = scale * 1.5f;
        col.radius = scale * 0.5f;
        col.center = new Vector3(0, scale * 0.75f, 0);
        
        // Add rigidbody
        Rigidbody rb = gameObject.AddComponent<Rigidbody>();
        rb.mass = 50f;
        rb.drag = 1f;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        
        // Try to set tag (may fail if tag doesn't exist)
        try
        {
            gameObject.tag = "Animal";
        }
        catch
        {
            // Tag doesn't exist, ignore
        }
        
        Debug.Log($"🐄 {animalName} spawned at {transform.position}");
    }
    
    void CreateAnimalModel()
    {
        switch (animalType)
        {
            case AnimalType.Cow:
                CreateCow();
                break;
            case AnimalType.Pig:
                CreatePig();
                break;
            case AnimalType.Sheep:
                CreateSheep();
                break;
            case AnimalType.Chicken:
                CreateChicken();
                break;
            case AnimalType.Horse:
                CreateHorse();
                break;
            case AnimalType.Rabbit:
                CreateRabbit();
                break;
        }
    }
    
    void CreateCow()
    {
        animalName = "Vaca";
        scale = 1.2f;
        
        // Body
        bodyTransform = CreatePart("Body", transform, new Vector3(0, 0.8f * scale, 0),
            new Vector3(0.8f * scale, 0.6f * scale, 1.2f * scale),
            new Color(0.9f, 0.9f, 0.9f), PrimitiveType.Cube).transform;
        
        // Head
        headTransform = CreatePart("Head", transform, new Vector3(0, 1f * scale, 0.8f * scale),
            new Vector3(0.5f * scale, 0.5f * scale, 0.6f * scale),
            new Color(0.9f, 0.9f, 0.9f), PrimitiveType.Cube).transform;
        
        // Horns
        CreatePart("HornL", headTransform, new Vector3(-0.2f, 0.3f, 0),
            new Vector3(0.05f, 0.2f, 0.05f), Color.gray, PrimitiveType.Cylinder);
        CreatePart("HornR", headTransform, new Vector3(0.2f, 0.3f, 0),
            new Vector3(0.05f, 0.2f, 0.05f), Color.gray, PrimitiveType.Cylinder);
        
        // Spots
        CreatePart("Spot1", bodyTransform, new Vector3(-0.2f, 0.2f, 0),
            new Vector3(0.3f, 0.2f, 0.3f), Color.black, PrimitiveType.Sphere);
        CreatePart("Spot2", bodyTransform, new Vector3(0.3f, -0.1f, 0.2f),
            new Vector3(0.25f, 0.15f, 0.25f), Color.black, PrimitiveType.Sphere);
        
        CreateLegs(4, 0.6f * scale);
    }
    
    void CreatePig()
    {
        animalName = "Porco";
        scale = 0.9f;
        
        // Body
        bodyTransform = CreatePart("Body", transform, new Vector3(0, 0.6f * scale, 0),
            new Vector3(0.7f * scale, 0.5f * scale, 1f * scale),
            new Color(1f, 0.7f, 0.7f), PrimitiveType.Cube).transform;
        
        // Head
        headTransform = CreatePart("Head", transform, new Vector3(0, 0.7f * scale, 0.6f * scale),
            new Vector3(0.4f * scale, 0.4f * scale, 0.5f * scale),
            new Color(1f, 0.7f, 0.7f), PrimitiveType.Cube).transform;
        
        // Snout
        CreatePart("Snout", headTransform, new Vector3(0, -0.1f, 0.3f),
            new Vector3(0.3f, 0.2f, 0.2f), new Color(1f, 0.6f, 0.6f), PrimitiveType.Cube);
        
        CreateLegs(4, 0.5f * scale);
    }
    
    void CreateSheep()
    {
        animalName = "Ovelha";
        scale = 1f;
        
        // Wool body
        bodyTransform = CreatePart("Body", transform, new Vector3(0, 0.7f * scale, 0),
            new Vector3(0.9f * scale, 0.7f * scale, 1.1f * scale),
            Color.white, PrimitiveType.Cube).transform;
        
        // Head (dark)
        headTransform = CreatePart("Head", transform, new Vector3(0, 0.8f * scale, 0.7f * scale),
            new Vector3(0.4f * scale, 0.4f * scale, 0.5f * scale),
            new Color(0.2f, 0.2f, 0.2f), PrimitiveType.Cube).transform;
        
        CreateLegs(4, 0.6f * scale);
    }
    
    void CreateChicken()
    {
        animalName = "Galinha";
        scale = 0.6f;
        
        // Body
        bodyTransform = CreatePart("Body", transform, new Vector3(0, 0.4f * scale, 0),
            new Vector3(0.5f * scale, 0.6f * scale, 0.5f * scale),
            Color.white, PrimitiveType.Cube).transform;
        
        // Head
        headTransform = CreatePart("Head", transform, new Vector3(0, 0.7f * scale, 0.3f * scale),
            new Vector3(0.3f * scale, 0.3f * scale, 0.3f * scale),
            Color.white, PrimitiveType.Cube).transform;
        
        // Beak
        CreatePart("Beak", headTransform, new Vector3(0, -0.1f, 0.2f),
            new Vector3(0.1f, 0.1f, 0.15f), new Color(1f, 0.8f, 0f), PrimitiveType.Cube);
        
        // Comb (crista)
        CreatePart("Comb", headTransform, new Vector3(0, 0.2f, 0),
            new Vector3(0.1f, 0.2f, 0.1f), Color.red, PrimitiveType.Cube);
        
        CreateLegs(2, 0.4f * scale);
    }
    
    void CreateHorse()
    {
        animalName = "Cavalo";
        scale = 1.5f;
        
        // Body
        bodyTransform = CreatePart("Body", transform, new Vector3(0, 1.2f * scale, 0),
            new Vector3(0.7f * scale, 0.8f * scale, 1.3f * scale),
            new Color(0.6f, 0.4f, 0.2f), PrimitiveType.Cube).transform;
        
        // Neck
        Transform neck = CreatePart("Neck", transform, new Vector3(0, 1.5f * scale, 0.7f * scale),
            new Vector3(0.4f * scale, 0.6f * scale, 0.4f * scale),
            new Color(0.6f, 0.4f, 0.2f), PrimitiveType.Cube).transform;
        
        // Head
        headTransform = CreatePart("Head", neck, new Vector3(0, 0.4f, 0.3f),
            new Vector3(0.3f, 0.5f, 0.6f),
            new Color(0.6f, 0.4f, 0.2f), PrimitiveType.Cube).transform;
        
        // Mane
        CreatePart("Mane", neck, new Vector3(0, 0.4f, 0),
            new Vector3(0.2f, 0.3f, 0.5f), new Color(0.3f, 0.2f, 0.1f), PrimitiveType.Cube);
        
        CreateLegs(4, 1f * scale);
    }
    
    void CreateRabbit()
    {
        animalName = "Coelho";
        scale = 0.5f;
        
        // Body
        bodyTransform = CreatePart("Body", transform, new Vector3(0, 0.3f * scale, 0),
            new Vector3(0.4f * scale, 0.4f * scale, 0.6f * scale),
            Color.gray, PrimitiveType.Cube).transform;
        
        // Head
        headTransform = CreatePart("Head", transform, new Vector3(0, 0.4f * scale, 0.4f * scale),
            new Vector3(0.3f * scale, 0.3f * scale, 0.3f * scale),
            Color.gray, PrimitiveType.Cube).transform;
        
        // Ears
        CreatePart("EarL", headTransform, new Vector3(-0.15f, 0.4f, 0),
            new Vector3(0.08f, 0.4f, 0.1f), Color.gray, PrimitiveType.Cube);
        CreatePart("EarR", headTransform, new Vector3(0.15f, 0.4f, 0),
            new Vector3(0.08f, 0.4f, 0.1f), Color.gray, PrimitiveType.Cube);
        
        CreateLegs(4, 0.3f * scale);
    }
    
    void CreateLegs(int count, float height)
    {
        legTransforms = new Transform[count];
        float spacing = 0.4f * scale;
        
        for (int i = 0; i < count; i++)
        {
            float x = (i % 2 == 0) ? -spacing : spacing;
            float z = (i < 2) ? 0.3f * scale : -0.3f * scale;
            
            legTransforms[i] = CreatePart($"Leg{i}", transform,
                new Vector3(x, height * 0.5f, z),
                new Vector3(0.15f * scale, height, 0.15f * scale),
                new Color(0.4f, 0.3f, 0.2f), PrimitiveType.Cube).transform;
        }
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
    
    void Update()
    {
        animationTime += Time.deltaTime;
        
        // Check if should flee from player
        if (isPassive && playerTransform != null)
        {
            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
            
            if (distanceToPlayer < fleeDistance)
            {
                FleeFromPlayer();
                return;
            }
            else
            {
                isFleeing = false;
            }
        }
        
        // Wander behavior
        if (!isFleeing && Time.time >= nextMoveTime)
        {
            if (isMoving)
            {
                // Stop and idle
                isMoving = false;
                nextMoveTime = Time.time + idleTime;
            }
            else
            {
                // Start moving
                SetNewWanderTarget();
                isMoving = true;
                nextMoveTime = Time.time + Random.Range(3f, 8f);
            }
        }
        
        if (isMoving && !isFleeing)
        {
            MoveToTarget();
        }
        
        AnimateAnimal();
    }
    
    void SetNewWanderTarget()
    {
        Vector2 randomCircle = Random.insideUnitCircle * wanderRadius;
        targetPosition = wanderCenter + new Vector3(randomCircle.x, 0, randomCircle.y);
    }
    
    void MoveToTarget()
    {
        Vector3 direction = targetPosition - transform.position;
        direction.y = 0;
        
        if (direction.magnitude < 0.5f)
        {
            isMoving = false;
            return;
        }
        
        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        transform.position += transform.forward * moveSpeed * Time.deltaTime;
    }
    
    void FleeFromPlayer()
    {
        isFleeing = true;
        
        Vector3 fleeDirection = transform.position - playerTransform.position;
        fleeDirection.y = 0;
        fleeDirection.Normalize();
        
        Quaternion targetRotation = Quaternion.LookRotation(fleeDirection);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * 2f * Time.deltaTime);
        transform.position += fleeDirection * fleeSpeed * Time.deltaTime;
    }
    
    void AnimateAnimal()
    {
        if (legTransforms == null || legTransforms.Length == 0) return;
        
        float speed = isMoving || isFleeing ? 1f : 0f;
        float legSwing = Mathf.Sin(animationTime * 8f * speed) * 15f;
        
        for (int i = 0; i < legTransforms.Length; i++)
        {
            if (legTransforms[i] != null)
            {
                float offset = (i % 2 == 0) ? 0 : Mathf.PI;
                legTransforms[i].localRotation = Quaternion.Euler(
                    Mathf.Sin(animationTime * 8f * speed + offset) * 20f * speed, 0, 0);
            }
        }
        
        // Head bob
        if (headTransform != null && (isMoving || isFleeing))
        {
            float bob = Mathf.Sin(animationTime * 8f) * 0.05f;
            headTransform.localPosition += new Vector3(0, bob * Time.deltaTime * 10f, 0);
        }
    }
    
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        Debug.Log($"💔 {animalName} tomou {damage} de dano! Vida: {currentHealth}/{maxHealth}");
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    void Die()
    {
        Debug.Log($"💀 {animalName} morreu!");
        
        if (dropsItems)
        {
            SpawnDrops();
        }
        
        Destroy(gameObject);
    }
    
    void SpawnDrops()
    {
        for (int i = 0; i < dropAmount; i++)
        {
            // Could spawn actual item drops here
            Debug.Log($"✨ {animalName} dropou item");
        }
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(wanderCenter, wanderRadius);
        
        if (isPassive)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, fleeDistance);
        }
    }
}
