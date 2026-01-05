using UnityEngine;
using ProceduralWorld.Biomes;

/// <summary>
/// Debug display for biome information
/// Shows current biome, temperature, humidity, and nearby spawns
/// </summary>
public class BiomeDebugDisplay : MonoBehaviour
{
    [Header("Display Settings")]
    public bool showDebugInfo = true;
    public KeyCode toggleKey = KeyCode.F3;
    public int fontSize = 16;
    
    private BiomeManager biomeManager;
    private ProceduralTerrainGenerator terrain;
    private GUIStyle style;
    
    void Start()
    {
        biomeManager = FindObjectOfType<BiomeManager>();
        terrain = FindObjectOfType<ProceduralTerrainGenerator>();
        
        style = new GUIStyle();
        style.fontSize = fontSize;
        style.normal.textColor = Color.white;
        style.padding = new RectOffset(10, 10, 10, 10);
    }
    
    void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            showDebugInfo = !showDebugInfo;
        }
    }
    
    void OnGUI()
    {
        if (!showDebugInfo) return;
        
        Vector3 pos = transform.position;
        
        // Background
        GUI.Box(new Rect(10, 10, 400, 350), "");
        
        GUILayout.BeginArea(new Rect(20, 20, 380, 330));
        
        GUILayout.Label("=== BIOME DEBUG INFO ===", style);
        GUILayout.Label($"Press {toggleKey} to toggle", style);
        GUILayout.Space(10);
        
        // Position
        GUILayout.Label($"Position: ({pos.x:F1}, {pos.y:F1}, {pos.z:F1})", style);
        GUILayout.Label($"Distance from spawn: {Vector3.Distance(pos, Vector3.zero):F0}m", style);
        GUILayout.Space(5);
        
        // Biome info
        if (biomeManager != null)
        {
            float height = terrain != null ? terrain.GetHeight(pos.x, pos.z) : pos.y;
            BiomeData biome = biomeManager.GetBiome(pos.x, pos.z, height);
            
            if (biome != null)
            {
                GUILayout.Label($"<b>Biome: {biome.type}</b>", style);
                GUILayout.Label($"Display Name: {biome.displayName}", style);
                GUILayout.Label($"Height Range: {biome.minHeight:F1} - {biome.maxHeight:F1}", style);
            }
            else
            {
                GUILayout.Label("<color=red>No biome data!</color>", style);
            }
            
            GUILayout.Space(5);
            
            // Temperature & Humidity (approximation)
            float temp = Mathf.PerlinNoise(pos.x * 0.01f + 1000, pos.z * 0.01f + 1000);
            float humidity = Mathf.PerlinNoise(pos.x * 0.01f + 2000, pos.z * 0.01f + 2000);
            
            GUILayout.Label($"Temperature: {temp:F2} (0=Cold, 1=Hot)", style);
            GUILayout.Label($"Humidity: {humidity:F2} (0=Dry, 1=Wet)", style);
        }
        else
        {
            GUILayout.Label("<color=red>BiomeManager not found!</color>", style);
        }
        
        GUILayout.Space(5);
        
        // Terrain info
        if (terrain != null)
        {
            GUILayout.Label($"Terrain Height: {terrain.GetHeight(pos.x, pos.z):F1}m", style);
            GUILayout.Label($"Water Level: {terrain.waterLevel:F1}m", style);
            GUILayout.Label($"Noise Scale: {terrain.noiseScale:F3}", style);
        }
        else
        {
            GUILayout.Label("<color=red>Terrain not found!</color>", style);
        }
        
        GUILayout.Space(5);
        
        // Nearby spawns
        int animalCount = GameObject.FindGameObjectsWithTag("Animal")?.Length ?? 0;
        int npcCount = GameObject.FindGameObjectsWithTag("NPC")?.Length ?? 0;
        
        GUILayout.Label($"Animals in world: {animalCount}", style);
        GUILayout.Label($"NPCs in world: {npcCount}", style);
        
        GUILayout.EndArea();
        
        // Draw compass on top-right
        DrawCompass();
    }
    
    void DrawCompass()
    {
        int compassX = Screen.width - 120;
        int compassY = 20;
        int compassSize = 100;
        
        GUI.Box(new Rect(compassX, compassY, compassSize, compassSize), "");
        
        Vector3 forward = transform.forward;
        forward.y = 0;
        forward.Normalize();
        
        float angle = Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg;
        
        GUIStyle compassStyle = new GUIStyle(style);
        compassStyle.alignment = TextAnchor.MiddleCenter;
        compassStyle.fontSize = 12;
        
        GUI.Label(new Rect(compassX + 40, compassY + 5, 20, 20), "N", compassStyle);
        GUI.Label(new Rect(compassX + 75, compassY + 40, 20, 20), "E", compassStyle);
        GUI.Label(new Rect(compassX + 40, compassY + 75, 20, 20), "S", compassStyle);
        GUI.Label(new Rect(compassX + 5, compassY + 40, 20, 20), "W", compassStyle);
        
        // Draw direction indicator
        Vector2 center = new Vector2(compassX + 50, compassY + 50);
        Vector2 direction = new Vector2(forward.x, forward.z) * 30;
        
        DrawLine(center, center + direction, Color.red);
    }
    
    void DrawLine(Vector2 start, Vector2 end, Color color)
    {
        Texture2D texture = new Texture2D(1, 1);
        texture.SetPixel(0, 0, color);
        texture.Apply();
        
        Vector2 delta = end - start;
        float angle = Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
        float distance = delta.magnitude;
        
        GUIUtility.RotateAroundPivot(angle, start);
        GUI.DrawTexture(new Rect(start.x, start.y, distance, 2), texture);
        GUIUtility.RotateAroundPivot(-angle, start);
    }
}
