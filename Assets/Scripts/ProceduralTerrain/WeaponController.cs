using UnityEngine;
using InvisibleScars.NPCs;

/// <summary>
/// Weapon controller for Ellysa - Sniper weapon system
/// Handles shooting, ammo, and weapon visuals
/// </summary>
public class WeaponController : MonoBehaviour
{
    [Header("Weapon Settings")]
    public int maxAmmo = 5;
    public int currentAmmo = 5;
    public float fireRate = 1.5f;
    public float damage = 50f;
    public float range = 200f;
    public float recoil = 2f;
    public float zoomFOV = 20f;
    
    [Header("Controls")]
    public KeyCode shootKey = KeyCode.Mouse0;
    public KeyCode shootKeyAlt = KeyCode.RightControl;
    public KeyCode reloadKey = KeyCode.R;
    public KeyCode zoomKey = KeyCode.Mouse1;
    public bool autoFire = false;
    
    [Header("Visual")]
    public bool createWeaponModel = true;
    public Color weaponColor = Color.black;
    public Transform weaponHolder;
    
    private float nextFireTime;
    private Transform weaponTransform;
    private Transform barrelTransform;
    private Camera playerCamera;
    private ParticleSystem muzzleFlash;
    private Light muzzleLight;
    private float normalFOV;
    private bool isZoomed = false;
    
    void Start()
    {
        playerCamera = Camera.main;
        if (playerCamera != null)
            normalFOV = playerCamera.fieldOfView;
        
        if (weaponHolder == null)
        {
            GameObject holderObj = new GameObject("WeaponHolder");
            holderObj.transform.SetParent(transform);
            holderObj.transform.localPosition = new Vector3(0.5f, 1.2f, 0.5f);
            weaponHolder = holderObj.transform;
        }
        
        if (createWeaponModel)
            CreateSniperModel();
        
        Debug.Log("🎯 Sniper equipada!");
    }
    
    void CreateSniperModel()
    {
        GameObject weapon = new GameObject("Sniper");
        weapon.transform.SetParent(weaponHolder);
        weapon.transform.localPosition = Vector3.zero;
        weapon.transform.localRotation = Quaternion.Euler(0, 90, 0);
        weaponTransform = weapon.transform;
        
        Material weaponMat = CreateMat(weaponColor, 0.5f);
        Material metalMat = CreateMat(new Color(0.3f, 0.3f, 0.3f), 0.9f);
        Material scopeMat = CreateMat(new Color(0.1f, 0.1f, 0.15f), 0.8f);
        
        // Receiver (corpo principal - mais longo)
        CreatePart("Receiver", weapon.transform, new Vector3(0, 0, 0), 
            new Vector3(0.8f, 0.12f, 0.09f), weaponMat);
        
        // Barrel (cano - muito longo)
        barrelTransform = CreatePart("Barrel", weapon.transform, new Vector3(0.5f, 0, 0), 
            new Vector3(0.6f, 0.04f, 0.04f), metalMat).transform;
        
        // Scope (mira telescópica)
        CreatePart("ScopeBody", weapon.transform, new Vector3(-0.05f, 0.15f, 0), 
            new Vector3(0.4f, 0.08f, 0.08f), scopeMat, PrimitiveType.Cylinder);
        CreatePart("ScopeLens1", weapon.transform, new Vector3(0.15f, 0.15f, 0), 
            new Vector3(0.06f, 0.085f, 0.06f), CreateMat(new Color(0.3f, 0.5f, 0.8f, 0.3f), 0.9f), PrimitiveType.Cylinder);
        CreatePart("ScopeLens2", weapon.transform, new Vector3(-0.25f, 0.15f, 0), 
            new Vector3(0.06f, 0.085f, 0.06f), CreateMat(new Color(0.3f, 0.5f, 0.8f, 0.3f), 0.9f), PrimitiveType.Cylinder);
        
        // Magazine (carregador pequeno)
        CreatePart("Magazine", weapon.transform, new Vector3(-0.15f, -0.1f, 0), 
            new Vector3(0.06f, 0.12f, 0.04f), weaponMat);
        
        // Stock (coronha)
        CreatePart("Stock", weapon.transform, new Vector3(-0.5f, 0, 0), 
            new Vector3(0.3f, 0.1f, 0.08f), weaponMat);
        
        // Bipod (suporte)
        CreatePart("BipodL", weapon.transform, new Vector3(0.2f, -0.08f, -0.05f), 
            new Vector3(0.02f, 0.15f, 0.02f), metalMat);
        CreatePart("BipodR", weapon.transform, new Vector3(0.2f, -0.08f, 0.05f), 
            new Vector3(0.02f, 0.15f, 0.02f), metalMat);
        
        // Muzzle flash
        GameObject flashObj = new GameObject("MuzzleFlash");
        flashObj.transform.SetParent(barrelTransform);
        flashObj.transform.localPosition = new Vector3(0.35f, 0, 0);
        muzzleFlash = flashObj.AddComponent<ParticleSystem>();
        
        var main = muzzleFlash.main;
        main.startLifetime = 0.1f;
        main.startSpeed = 5f;
        main.startSize = 0.3f;
        main.startColor = new Color(1f, 0.9f, 0.4f);
        main.maxParticles = 20;
        
        var emission = muzzleFlash.emission;
        emission.enabled = false;
        
        // Muzzle light
        GameObject lightObj = new GameObject("MuzzleLight");
        lightObj.transform.SetParent(barrelTransform);
        lightObj.transform.localPosition = new Vector3(0.35f, 0, 0);
        muzzleLight = lightObj.AddComponent<Light>();
        muzzleLight.type = LightType.Point;
        muzzleLight.color = new Color(1f, 0.9f, 0.4f);
        muzzleLight.intensity = 0f;
        muzzleLight.range = 8f;
        
        Debug.Log("🎯 Modelo Sniper criado!");
    }
    
    Material CreateMat(Color color, float gloss = 0.2f)
    {
        Material mat = new Material(Shader.Find("Standard"));
        mat.color = color;
        mat.SetFloat("_Glossiness", gloss);
        mat.SetFloat("_Metallic", 0.5f);
        return mat;
    }
    
    GameObject CreatePart(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat)
    {
        GameObject part = GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name = name;
        part.transform.SetParent(parent);
        part.transform.localPosition = pos;
        part.transform.localScale = scale;
        part.GetComponent<Renderer>().material = mat;
        Collider col = part.GetComponent<Collider>();
        if (col != null) Destroy(col);
        return part;
    }
    
    GameObject CreatePart(string name, Transform parent, Vector3 pos, Vector3 scale, Material mat, PrimitiveType type)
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
        if (weaponTransform != null && playerCamera != null)
        {
            // Weapon follows camera
            weaponTransform.rotation = Quaternion.Slerp(
                weaponTransform.rotation, 
                playerCamera.transform.rotation * Quaternion.Euler(0, 90, 0), 
                Time.deltaTime * 10f
            );
        }
        
        // Zoom
        if (Input.GetKey(zoomKey) && !isZoomed)
        {
            isZoomed = true;
            if (playerCamera != null)
                playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, zoomFOV, Time.deltaTime * 10f);
        }
        else if (!Input.GetKey(zoomKey) && isZoomed)
        {
            isZoomed = false;
            if (playerCamera != null)
                playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, normalFOV, Time.deltaTime * 10f);
        }
        
        // Apply zoom smoothly
        if (playerCamera != null)
        {
            float targetFOV = isZoomed ? zoomFOV : normalFOV;
            playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, targetFOV, Time.deltaTime * 15f);
        }
        
        // Shooting - Mouse ou RCtrl
        bool wantsToShoot = autoFire ? 
            (Input.GetKey(shootKey) || Input.GetKey(shootKeyAlt)) : 
            (Input.GetKeyDown(shootKey) || Input.GetKeyDown(shootKeyAlt));
        
        if (wantsToShoot && Time.time >= nextFireTime && currentAmmo > 0)
        {
            Shoot();
        }
        
        // Reload
        if (Input.GetKeyDown(reloadKey))
        {
            Reload();
        }
        
        // Fade muzzle light
        if (muzzleLight != null && muzzleLight.intensity > 0)
        {
            muzzleLight.intensity = Mathf.Lerp(muzzleLight.intensity, 0, Time.deltaTime * 20f);
        }
    }
    
    public void TryShoot()
    {
        if (Time.time >= nextFireTime && currentAmmo > 0)
        {
            Shoot();
        }
    }
    
    void Shoot()
    {
        nextFireTime = Time.time + fireRate;
        currentAmmo--;
        
        // Muzzle flash
        if (muzzleFlash != null)
        {
            muzzleFlash.Emit(10);
        }
        
        if (muzzleLight != null)
        {
            muzzleLight.intensity = 3f;
        }
        
        // Weapon recoil
        if (weaponTransform != null)
        {
            weaponTransform.localPosition += Vector3.back * recoil * 0.05f;
        }
        
        // Raycast to detect hit
        if (playerCamera != null)
        {
            RaycastHit hit;
            Vector3 shootDirection = playerCamera.transform.forward;
            
            if (Physics.Raycast(playerCamera.transform.position, shootDirection, out hit, range))
            {
                Debug.Log($"💥 Acertou: {hit.collider.gameObject.name}");
                
                // Damage Colossus
                var enemy = hit.collider.GetComponent<ColossusEnemy>();
                if (enemy != null)
                {
                    enemy.TakeDamage(damage);
                    Debug.Log($"💥 Dano no Colossus! -{damage} HP");
                }
                
                // Check for old ColossusController
                var oldEnemy = hit.collider.GetComponent<ColossusController>();
                if (oldEnemy != null)
                {
                    Debug.Log("💥 Dano no Colossus!");
                }
                
                // Damage NPCs
                var npc = hit.collider.GetComponent<NPCShopkeeper>();
                if (npc != null)
                {
                    npc.TakeDamage(damage);
                    Debug.Log($"💥 Acertou NPC: {npc.npcName} -{damage} HP");
                }
                
                // Damage Animals
                var animal = hit.collider.GetComponent<AnimalMob>();
                if (animal != null)
                {
                    animal.TakeDamage(damage);
                    Debug.Log($"💥 Acertou {animal.animalName} -{damage} HP");
                }
                
                // Check parent for components
                if (npc == null && animal == null && hit.collider.transform.parent != null)
                {
                    npc = hit.collider.transform.parent.GetComponent<NPCShopkeeper>();
                    if (npc != null)
                    {
                        npc.TakeDamage(damage);
                        Debug.Log($"💥 Acertou NPC: {npc.npcName} -{damage} HP");
                    }
                    
                    animal = hit.collider.transform.parent.GetComponent<AnimalMob>();
                    if (animal != null)
                    {
                        animal.TakeDamage(damage);
                        Debug.Log($"💥 Acertou {animal.animalName} -{damage} HP");
                    }
                }
            }
        }
        
        Debug.Log($"🎯 Sniper disparou! Munição: {currentAmmo}/{maxAmmo}");
    }
    
    void Reload()
    {
        if (currentAmmo < maxAmmo)
        {
            currentAmmo = maxAmmo;
            Debug.Log("🔄 Recarregada!");
        }
    }
    
    void OnGUI()
    {
        GUIStyle style = new GUIStyle();
        style.fontSize = 18;
        style.fontStyle = FontStyle.Bold;
        style.normal.textColor = Color.white;
        style.alignment = TextAnchor.MiddleCenter;
        
        // Ammo display
        GUI.color = new Color(0, 0, 0, 0.6f);
        GUI.Box(new Rect(Screen.width - 180, Screen.height - 80, 170, 70), "");
        GUI.color = Color.white;
        
        style.fontSize = 16;
        GUI.Label(new Rect(Screen.width - 175, Screen.height - 75, 160, 30), "🎯 SNIPER", style);
        
        style.fontSize = 24;
        style.fontStyle = FontStyle.Bold;
        string ammoText = $"{currentAmmo}/{maxAmmo}";
        GUI.Label(new Rect(Screen.width - 175, Screen.height - 50, 160, 40), ammoText, style);
        
        // Crosshair - mira de sniper
        float centerX = Screen.width / 2f;
        float centerY = Screen.height / 2f;
        
        if (isZoomed)
        {
            // Mira telescópica quando em zoom
            GUI.color = new Color(0, 0, 0, 0.5f);
            
            // Cruz central
            float crossSize = 40f;
            float thickness = 2f;
            float gap = 10f;
            
            // Vertical
            GUI.Box(new Rect(centerX - thickness/2, centerY - crossSize - gap, thickness, crossSize), "");
            GUI.Box(new Rect(centerX - thickness/2, centerY + gap, thickness, crossSize), "");
            
            // Horizontal
            GUI.Box(new Rect(centerX - crossSize - gap, centerY - thickness/2, crossSize, thickness), "");
            GUI.Box(new Rect(centerX + gap, centerY - thickness/2, crossSize, thickness), "");
            
            // Círculos de mira
            int segments = 32;
            float radius1 = 50f;
            float radius2 = 100f;
            
            DrawCircle(centerX, centerY, radius1, segments);
            DrawCircle(centerX, centerY, radius2, segments);
            
            // Ponto central
            GUI.Box(new Rect(centerX - 2, centerY - 2, 4, 4), "");
        }
        else
        {
            // Mira simples quando não em zoom
            GUI.color = new Color(1, 1, 1, 0.8f);
            float crosshairSize = 12f;
            float thickness = 2f;
            
            GUI.Box(new Rect(centerX - thickness/2, centerY - crosshairSize, thickness, crosshairSize * 2), "");
            GUI.Box(new Rect(centerX - crosshairSize, centerY - thickness/2, crosshairSize * 2, thickness), "");
        }
        
        // Zoom indicator
        if (isZoomed)
        {
            GUI.color = new Color(1, 1, 1, 0.7f);
            style.fontSize = 14;
            GUI.Label(new Rect(Screen.width/2 - 50, Screen.height - 40, 100, 30), "🔍 ZOOM", style);
        }
        
        // Boss HP (se estiver próximo)
        ColossusEnemy[] colossi = FindObjectsOfType<ColossusEnemy>();
        if (colossi.Length > 0)
        {
            foreach (var boss in colossi)
            {
                float distance = Vector3.Distance(transform.position, boss.transform.position);
                if (distance < 50f)
                {
                    DrawBossHP(boss);
                    break;
                }
            }
        }
        
        // NPCs HP (próximos)
        DrawNearbyNPCsHP();
    }
    
    void DrawCircle(float centerX, float centerY, float radius, int segments)
    {
        for (int i = 0; i < segments; i++)
        {
            float angle1 = (i / (float)segments) * Mathf.PI * 2f;
            float angle2 = ((i + 1) / (float)segments) * Mathf.PI * 2f;
            
            float x1 = centerX + Mathf.Cos(angle1) * radius;
            float y1 = centerY + Mathf.Sin(angle1) * radius;
            float x2 = centerX + Mathf.Cos(angle2) * radius;
            float y2 = centerY + Mathf.Sin(angle2) * radius;
            
            GUI.Box(new Rect(x1, y1, Vector2.Distance(new Vector2(x1, y1), new Vector2(x2, y2)), 1), "");
        }
    }
    
    void DrawBossHP(ColossusEnemy boss)
    {
        float hpPercent = boss.currentHealth / boss.maxHealth;
        
        GUI.color = new Color(0, 0, 0, 0.7f);
        GUI.Box(new Rect(Screen.width/2 - 200, 30, 400, 60), "");
        
        GUI.color = Color.white;
        GUIStyle style = new GUIStyle();
        style.fontSize = 18;
        style.fontStyle = FontStyle.Bold;
        style.alignment = TextAnchor.MiddleCenter;
        style.normal.textColor = new Color(1f, 0.3f, 0.3f);
        GUI.Label(new Rect(Screen.width/2 - 200, 35, 400, 25), "⚔️ COLOSSUS", style);
        
        // HP Bar background
        GUI.color = new Color(0.3f, 0, 0, 0.8f);
        GUI.Box(new Rect(Screen.width/2 - 180, 60, 360, 20), "");
        
        // HP Bar fill
        GUI.color = hpPercent > 0.5f ? new Color(1f, 0.3f, 0.3f) : (hpPercent > 0.25f ? new Color(1f, 0.5f, 0) : new Color(1f, 0f, 0f));
        GUI.Box(new Rect(Screen.width/2 - 180, 60, 360 * hpPercent, 20), "");
        
        GUI.color = Color.white;
        style.fontSize = 14;
        style.normal.textColor = Color.white;
        GUI.Label(new Rect(Screen.width/2 - 180, 60, 360, 20), $"{Mathf.Ceil(boss.currentHealth)}/{boss.maxHealth} HP", style);
    }
    
    void DrawNearbyNPCsHP()
    {
        NPCShopkeeper[] npcs = FindObjectsOfType<NPCShopkeeper>();
        int displayCount = 0;
        float startY = 110;
        
        foreach (var npc in npcs)
        {
            float distance = Vector3.Distance(transform.position, npc.transform.position);
            if (distance < 30f && displayCount < 3)
            {
                GUI.color = new Color(0, 0, 0, 0.6f);
                GUI.Box(new Rect(10, startY + displayCount * 35, 200, 30), "");
                
                GUI.color = Color.white;
                GUIStyle style = new GUIStyle();
                style.fontSize = 12;
                style.fontStyle = FontStyle.Bold;
                style.normal.textColor = new Color(0.7f, 0.9f, 1f);
                
                GUI.Label(new Rect(15, startY + displayCount * 35 + 5, 190, 20), 
                    $"👤 {npc.npcName} ({Mathf.Ceil(distance)}m)", style);
                
                displayCount++;
            }
        }
    }
}
