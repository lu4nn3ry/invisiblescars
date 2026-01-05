using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using InvisibleScars.NPCs;

namespace InvisibleScars.UI
{
    /// <summary>
    /// Minimapa estilo GTA San Andreas
    /// Circular, com rotação, mostrando jogador, Colossus, NPCs, e waypoints
    /// </summary>
    public class GTAMinimapUI : MonoBehaviour
    {
        public static GTAMinimapUI Instance { get; private set; }

        [Header("Minimap Settings")]
        public float minimapSize = 200f;
        public float zoomLevel = 50f;
        public float minZoom = 20f;
        public float maxZoom = 150f;
        public bool rotateWithPlayer = true;

        [Header("Visual Style")]
        public Color backgroundColor = new Color(0.1f, 0.15f, 0.1f, 0.85f);
        public Color borderColor = new Color(0.8f, 0.6f, 0.2f);
        public float borderWidth = 4f;

        [Header("Icons")]
        public Color playerIconColor = Color.white;
        public Color colossusIconColor = new Color(1f, 0.2f, 0.2f);
        public Color npcIconColor = new Color(0.2f, 0.8f, 0.2f);
        public Color waypointIconColor = new Color(1f, 0.9f, 0.2f);
        public Color enemyIconColor = new Color(1f, 0.4f, 0.4f);
        public Color questIconColor = new Color(1f, 0.8f, 0f);
        public float iconSize = 12f;
        public float colossusIconSize = 20f;

        [Header("References")]
        public Transform player;
        public Transform colossusTarget;

        [Header("UI References")]
        public RectTransform minimapContainer;
        public RectTransform minimapMask;
        public RectTransform minimapContent;
        public RawImage terrainImage;
        public RectTransform iconsContainer;

        // Compass
        [Header("Compass")]
        public bool showCompass = true;
        public TextMeshProUGUI compassText;

        // Tracked objects
        private Dictionary<Transform, RectTransform> trackedIcons = new Dictionary<Transform, RectTransform>();
        private RectTransform playerIcon;
        private RectTransform colossusIcon;
        private List<RectTransform> waypointIcons = new List<RectTransform>();

        // Internal
        private Canvas canvas;
        private RenderTexture minimapTexture;
        private Camera minimapCamera;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }
        }

        private void Start()
        {
            CreateMinimapUI();
            FindReferences();
            CreateMinimapCamera();
            
            // Start auto-tracking coroutine
            StartCoroutine(AutoTrackEntities());
        }
        
        private System.Collections.IEnumerator AutoTrackEntities()
        {
            // Wait for world to load
            yield return new WaitForSeconds(3f);
            
            while (true)
            {
                // Track animals
                AnimalMob[] animals = FindObjectsOfType<AnimalMob>();
                foreach (var animal in animals)
                {
                    if (!trackedIcons.ContainsKey(animal.transform))
                    {
                        TrackObject(animal.transform, npcIconColor, IconShape.Circle);
                    }
                }
                
                // Track NPCs
                var npcs = FindObjectsOfType<InvisibleScars.NPCs.NPCShopkeeper>();
                foreach (var npc in npcs)
                {
                    if (!trackedIcons.ContainsKey(npc.transform))
                    {
                        TrackObject(npc.transform, questIconColor, IconShape.Square);
                    }
                }
                
                // Update colossus reference
                if (colossusTarget == null)
                {
                    FindColossus();
                }
                
                yield return new WaitForSeconds(5f); // Check every 5 seconds
            }
        }

        private void Update()
        {
            if (player == null)
            {
                FindPlayer();
                return;
            }

            UpdateMinimapPosition();
            UpdateIcons();
            UpdateCompass();
            
            // Zoom controls
            if (Input.GetKeyDown(KeyCode.KeypadPlus) || Input.GetKeyDown(KeyCode.Equals))
            {
                ZoomIn();
            }
            if (Input.GetKeyDown(KeyCode.KeypadMinus) || Input.GetKeyDown(KeyCode.Minus))
            {
                ZoomOut();
            }
        }

        private void CreateMinimapUI()
        {
            // Ensure we have a RectTransform
            RectTransform thisRect = GetComponent<RectTransform>();
            if (thisRect == null)
            {
                thisRect = gameObject.AddComponent<RectTransform>();
            }
            
            // Get or create canvas
            canvas = GetComponentInParent<Canvas>();
            if (canvas == null)
            {
                GameObject canvasObj = new GameObject("MinimapCanvas");
                canvas = canvasObj.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = 100;

                CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920, 1080);

                canvasObj.AddComponent<GraphicRaycaster>();
                transform.SetParent(canvasObj.transform, false);
                
                // Reset RectTransform after reparenting
                thisRect = GetComponent<RectTransform>();
            }
            
            // Setup this object's RectTransform (main container at bottom-left)
            thisRect.anchorMin = new Vector2(0, 0);
            thisRect.anchorMax = new Vector2(0, 0);
            thisRect.pivot = new Vector2(0, 0);
            thisRect.anchoredPosition = new Vector2(20, 20);
            thisRect.sizeDelta = new Vector2(minimapSize + 20, minimapSize + 60);
            
            minimapContainer = thisRect;

            // Border frame (GTA style golden border)
            GameObject borderObj = new GameObject("Border");
            borderObj.transform.SetParent(transform);
            RectTransform borderRect = borderObj.AddComponent<RectTransform>();
            borderRect.anchorMin = new Vector2(0.5f, 0.5f);
            borderRect.anchorMax = new Vector2(0.5f, 0.5f);
            borderRect.anchoredPosition = new Vector2(0, 10);
            borderRect.sizeDelta = new Vector2(minimapSize + borderWidth * 2, minimapSize + borderWidth * 2);
            Image borderImg = borderObj.AddComponent<Image>();
            borderImg.color = borderColor;

            // Circular mask
            GameObject maskObj = new GameObject("Mask");
            maskObj.transform.SetParent(transform);
            minimapMask = maskObj.AddComponent<RectTransform>();
            minimapMask.anchorMin = new Vector2(0.5f, 0.5f);
            minimapMask.anchorMax = new Vector2(0.5f, 0.5f);
            minimapMask.anchoredPosition = new Vector2(0, 10);
            minimapMask.sizeDelta = new Vector2(minimapSize, minimapSize);
            
            Image maskImg = maskObj.AddComponent<Image>();
            maskImg.color = Color.white;
            // Create circular sprite programmatically
            maskImg.sprite = CreateCircleSprite(128);
            
            Mask mask = maskObj.AddComponent<Mask>();
            mask.showMaskGraphic = true;

            // Background
            GameObject bgObj = new GameObject("Background");
            bgObj.transform.SetParent(maskObj.transform);
            RectTransform bgRect = bgObj.AddComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.offsetMin = Vector2.zero;
            bgRect.offsetMax = Vector2.zero;
            Image bgImg = bgObj.AddComponent<Image>();
            bgImg.color = backgroundColor;

            // Minimap content (terrain)
            GameObject contentObj = new GameObject("Content");
            contentObj.transform.SetParent(maskObj.transform);
            minimapContent = contentObj.AddComponent<RectTransform>();
            minimapContent.anchorMin = Vector2.zero;
            minimapContent.anchorMax = Vector2.one;
            minimapContent.offsetMin = Vector2.zero;
            minimapContent.offsetMax = Vector2.zero;

            // Terrain render texture display
            GameObject terrainObj = new GameObject("Terrain");
            terrainObj.transform.SetParent(contentObj.transform);
            RectTransform terrainRect = terrainObj.AddComponent<RectTransform>();
            terrainRect.anchorMin = Vector2.zero;
            terrainRect.anchorMax = Vector2.one;
            terrainRect.offsetMin = Vector2.zero;
            terrainRect.offsetMax = Vector2.zero;
            terrainImage = terrainObj.AddComponent<RawImage>();
            terrainImage.color = Color.white;

            // Icons container
            GameObject iconsObj = new GameObject("Icons");
            iconsObj.transform.SetParent(contentObj.transform);
            iconsContainer = iconsObj.AddComponent<RectTransform>();
            iconsContainer.anchorMin = new Vector2(0.5f, 0.5f);
            iconsContainer.anchorMax = new Vector2(0.5f, 0.5f);
            iconsContainer.sizeDelta = new Vector2(minimapSize, minimapSize);

            // Player icon (center, arrow shape)
            playerIcon = CreateIcon("PlayerIcon", iconsContainer, Vector2.zero, playerIconColor, iconSize, IconShape.Arrow);

            // Colossus icon (red skull/dot)
            colossusIcon = CreateIcon("ColossusIcon", iconsContainer, Vector2.zero, colossusIconColor, colossusIconSize, IconShape.Diamond);

            // Compass text above minimap
            if (showCompass)
            {
                GameObject compassObj = new GameObject("Compass");
                compassObj.transform.SetParent(transform);
                RectTransform compassRect = compassObj.AddComponent<RectTransform>();
                compassRect.anchorMin = new Vector2(0.5f, 1);
                compassRect.anchorMax = new Vector2(0.5f, 1);
                compassRect.pivot = new Vector2(0.5f, 0);
                compassRect.anchoredPosition = new Vector2(0, minimapSize / 2 + 15);
                compassRect.sizeDelta = new Vector2(100, 25);

                compassText = compassObj.AddComponent<TextMeshProUGUI>();
                compassText.text = "N";
                compassText.fontSize = 16;
                compassText.alignment = TextAlignmentOptions.Center;
                compassText.color = Color.white;
                compassText.fontStyle = FontStyles.Bold;
            }

            // Zone/Location name (like GTA SA shows area name)
            CreateLocationText();

            // Health/Armor bars (GTA SA style)
            CreateStatusBars();
        }

        private RectTransform CreateIcon(string name, Transform parent, Vector2 position, Color color, float size, IconShape shape)
        {
            GameObject iconObj = new GameObject(name);
            iconObj.transform.SetParent(parent);

            RectTransform rect = iconObj.AddComponent<RectTransform>();
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(size, size);

            Image img = iconObj.AddComponent<Image>();
            img.color = color;
            img.sprite = CreateShapeSprite(shape, 32);
            img.raycastTarget = false;

            return rect;
        }

        private Sprite CreateCircleSprite(int size)
        {
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float center = size / 2f;
            float radius = size / 2f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                    if (dist < radius)
                    {
                        texture.SetPixel(x, y, Color.white);
                    }
                    else
                    {
                        texture.SetPixel(x, y, Color.clear);
                    }
                }
            }

            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }

        private Sprite CreateShapeSprite(IconShape shape, int size)
        {
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float center = size / 2f;

            // Clear texture
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    texture.SetPixel(x, y, Color.clear);
                }
            }

            switch (shape)
            {
                case IconShape.Circle:
                    DrawCircle(texture, center, center, size / 2f - 2);
                    break;

                case IconShape.Arrow:
                    DrawArrow(texture, size);
                    break;

                case IconShape.Diamond:
                    DrawDiamond(texture, size);
                    break;

                case IconShape.Square:
                    DrawSquare(texture, size);
                    break;

                case IconShape.Star:
                    DrawStar(texture, size);
                    break;
            }

            texture.Apply();
            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }

        private void DrawCircle(Texture2D tex, float cx, float cy, float radius)
        {
            for (int y = 0; y < tex.height; y++)
            {
                for (int x = 0; x < tex.width; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy));
                    if (dist < radius)
                    {
                        tex.SetPixel(x, y, Color.white);
                    }
                }
            }
        }

        private void DrawArrow(Texture2D tex, int size)
        {
            int center = size / 2;
            // Triangle pointing up
            for (int y = 0; y < size; y++)
            {
                int width = (y * size) / size / 2;
                for (int x = center - width; x <= center + width; x++)
                {
                    if (x >= 0 && x < size)
                    {
                        tex.SetPixel(x, size - 1 - y, Color.white);
                    }
                }
            }
        }

        private void DrawDiamond(Texture2D tex, int size)
        {
            int center = size / 2;
            for (int y = 0; y < size; y++)
            {
                int dist = Mathf.Abs(y - center);
                int width = center - dist;
                for (int x = center - width; x <= center + width; x++)
                {
                    if (x >= 0 && x < size)
                    {
                        tex.SetPixel(x, y, Color.white);
                    }
                }
            }
        }

        private void DrawSquare(Texture2D tex, int size)
        {
            int margin = 4;
            for (int y = margin; y < size - margin; y++)
            {
                for (int x = margin; x < size - margin; x++)
                {
                    tex.SetPixel(x, y, Color.white);
                }
            }
        }

        private void DrawStar(Texture2D tex, int size)
        {
            // Simple 4-point star
            int center = size / 2;
            int radius = size / 2 - 2;
            int innerRadius = radius / 3;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                    // Check if in cross pattern
                    bool inCross = Mathf.Abs(x - center) < innerRadius || Mathf.Abs(y - center) < innerRadius;
                    if (dist < radius && inCross)
                    {
                        tex.SetPixel(x, y, Color.white);
                    }
                }
            }
        }

        private void CreateLocationText()
        {
            GameObject locObj = new GameObject("LocationText");
            locObj.transform.SetParent(transform);
            RectTransform locRect = locObj.AddComponent<RectTransform>();
            locRect.anchorMin = new Vector2(0.5f, 0);
            locRect.anchorMax = new Vector2(0.5f, 0);
            locRect.pivot = new Vector2(0.5f, 1);
            locRect.anchoredPosition = new Vector2(0, -5);
            locRect.sizeDelta = new Vector2(200, 20);

            TextMeshProUGUI locText = locObj.AddComponent<TextMeshProUGUI>();
            locText.text = "WILDERNESS";
            locText.fontSize = 12;
            locText.alignment = TextAlignmentOptions.Center;
            locText.color = new Color(1f, 1f, 1f, 0.8f);
        }

        private void CreateStatusBars()
        {
            // Health bar (red)
            CreateStatusBar("HealthBar", new Vector2(minimapSize + 30, 20), new Color(0.8f, 0.2f, 0.2f), "HP");
            
            // Stamina/Armor bar (blue)
            CreateStatusBar("StaminaBar", new Vector2(minimapSize + 30, 5), new Color(0.2f, 0.4f, 0.8f), "SP");
        }

        private void CreateStatusBar(string name, Vector2 offset, Color color, string label)
        {
            GameObject barContainer = new GameObject(name);
            barContainer.transform.SetParent(transform);
            RectTransform containerRect = barContainer.AddComponent<RectTransform>();
            containerRect.anchorMin = new Vector2(0, 0.5f);
            containerRect.anchorMax = new Vector2(0, 0.5f);
            containerRect.anchoredPosition = offset;
            containerRect.sizeDelta = new Vector2(80, 12);

            // Background
            Image bgImg = barContainer.AddComponent<Image>();
            bgImg.color = new Color(0, 0, 0, 0.5f);

            // Fill
            GameObject fillObj = new GameObject("Fill");
            fillObj.transform.SetParent(barContainer.transform);
            RectTransform fillRect = fillObj.AddComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = new Vector2(0.8f, 1);
            fillRect.offsetMin = new Vector2(2, 2);
            fillRect.offsetMax = new Vector2(-2, -2);
            Image fillImg = fillObj.AddComponent<Image>();
            fillImg.color = color;

            // Label
            GameObject labelObj = new GameObject("Label");
            labelObj.transform.SetParent(barContainer.transform);
            RectTransform labelRect = labelObj.AddComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(1, 0);
            labelRect.anchorMax = new Vector2(1, 1);
            labelRect.offsetMin = new Vector2(5, 0);
            labelRect.offsetMax = new Vector2(25, 0);
            TextMeshProUGUI labelText = labelObj.AddComponent<TextMeshProUGUI>();
            labelText.text = label;
            labelText.fontSize = 10;
            labelText.alignment = TextAlignmentOptions.Left;
            labelText.color = color;
        }

        private void CreateMinimapCamera()
        {
            // Create orthographic camera for top-down view
            GameObject camObj = new GameObject("MinimapCamera");
            minimapCamera = camObj.AddComponent<Camera>();
            minimapCamera.orthographic = true;
            minimapCamera.orthographicSize = zoomLevel;
            minimapCamera.cullingMask = ~(1 << LayerMask.NameToLayer("UI")); // Everything except UI
            minimapCamera.clearFlags = CameraClearFlags.SolidColor;
            minimapCamera.backgroundColor = backgroundColor;
            minimapCamera.depth = -10;

            // Render texture
            minimapTexture = new RenderTexture(512, 512, 16);
            minimapCamera.targetTexture = minimapTexture;

            if (terrainImage != null)
            {
                terrainImage.texture = minimapTexture;
            }

            // Position above player
            if (player != null)
            {
                camObj.transform.position = player.position + Vector3.up * 100f;
                camObj.transform.rotation = Quaternion.Euler(90, 0, 0);
            }
        }

        private void FindReferences()
        {
            FindPlayer();
            FindColossus();
        }

        private void FindPlayer()
        {
            if (player != null) return;

            // Try to find player
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null)
            {
                player = playerObj.transform;
            }
            else
            {
                // Try by name
                playerObj = GameObject.Find("Player") ?? GameObject.Find("Ellysa");
                if (playerObj != null)
                {
                    player = playerObj.transform;
                }
            }
        }

        private void FindColossus()
        {
            if (colossusTarget != null) return;

            // Find ColossusEnemy
            var colossus = FindObjectOfType<ColossusEnemy>();
            if (colossus != null)
            {
                colossusTarget = colossus.transform;
            }
        }

        private void UpdateMinimapPosition()
        {
            if (minimapCamera == null || player == null) return;

            // Update camera position
            minimapCamera.transform.position = player.position + Vector3.up * 100f;
            minimapCamera.orthographicSize = zoomLevel;

            // Rotate minimap with player
            if (rotateWithPlayer && minimapContent != null)
            {
                float playerYRotation = player.eulerAngles.y;
                minimapContent.localRotation = Quaternion.Euler(0, 0, playerYRotation);
                minimapCamera.transform.rotation = Quaternion.Euler(90, playerYRotation, 0);
            }
        }

        private void UpdateIcons()
        {
            // Player icon always at center
            if (playerIcon != null)
            {
                playerIcon.anchoredPosition = Vector2.zero;
                // Rotate icon opposite to map rotation so it always points forward
                if (rotateWithPlayer)
                {
                    playerIcon.localRotation = Quaternion.identity;
                }
            }

            // Colossus icon
            UpdateColossusIcon();

            // Update tracked objects
            List<Transform> toRemove = new List<Transform>();
            foreach (var kvp in trackedIcons)
            {
                if (kvp.Key == null)
                {
                    toRemove.Add(kvp.Key);
                    Destroy(kvp.Value.gameObject);
                    continue;
                }

                UpdateIconPosition(kvp.Key, kvp.Value);
            }

            foreach (var key in toRemove)
            {
                trackedIcons.Remove(key);
            }
        }

        private void UpdateColossusIcon()
        {
            if (colossusIcon == null) return;

            // Try to find colossus if not set
            if (colossusTarget == null)
            {
                FindColossus();
            }

            if (colossusTarget != null && player != null)
            {
                colossusIcon.gameObject.SetActive(true);
                UpdateIconPosition(colossusTarget, colossusIcon);

                // Pulse effect for colossus (danger indicator)
                float pulse = Mathf.Sin(Time.time * 3f) * 0.2f + 1f;
                colossusIcon.localScale = Vector3.one * pulse;

                // Distance indicator - color changes when closer
                float distance = Vector3.Distance(player.position, colossusTarget.position);
                if (distance < 50f)
                {
                    colossusIcon.GetComponent<Image>().color = new Color(1f, 0f, 0f); // Bright red when close
                }
                else if (distance < 100f)
                {
                    colossusIcon.GetComponent<Image>().color = new Color(1f, 0.5f, 0f); // Orange when medium
                }
                else
                {
                    colossusIcon.GetComponent<Image>().color = colossusIconColor; // Normal when far
                }
            }
            else
            {
                colossusIcon.gameObject.SetActive(false);
            }
        }

        private void UpdateIconPosition(Transform target, RectTransform icon)
        {
            if (player == null || target == null) return;

            // Get relative position
            Vector3 relativePos = target.position - player.position;
            
            // Convert to minimap coordinates
            float mapScale = minimapSize / (zoomLevel * 2f);
            Vector2 mapPos = new Vector2(relativePos.x * mapScale, relativePos.z * mapScale);

            // Clamp to minimap bounds (circular)
            float maxDist = minimapSize / 2f - 10f;
            if (mapPos.magnitude > maxDist)
            {
                mapPos = mapPos.normalized * maxDist;
            }

            icon.anchoredPosition = mapPos;
        }

        private void UpdateCompass()
        {
            if (!showCompass || compassText == null || player == null) return;

            float yRotation = player.eulerAngles.y;
            
            // Determine cardinal direction
            string[] directions = { "N", "NE", "E", "SE", "S", "SW", "W", "NW" };
            int index = Mathf.RoundToInt(yRotation / 45f) % 8;
            compassText.text = directions[index];
        }

        #region Public Methods

        public void ZoomIn()
        {
            zoomLevel = Mathf.Max(minZoom, zoomLevel - 10f);
        }

        public void ZoomOut()
        {
            zoomLevel = Mathf.Min(maxZoom, zoomLevel + 10f);
        }

        public void SetZoom(float zoom)
        {
            zoomLevel = Mathf.Clamp(zoom, minZoom, maxZoom);
        }

        public void TrackObject(Transform target, Color color, IconShape shape = IconShape.Circle)
        {
            if (trackedIcons.ContainsKey(target)) return;

            RectTransform icon = CreateIcon($"TrackedIcon_{target.name}", iconsContainer, Vector2.zero, color, iconSize, shape);
            trackedIcons[target] = icon;
        }

        public void UntrackObject(Transform target)
        {
            if (trackedIcons.TryGetValue(target, out RectTransform icon))
            {
                Destroy(icon.gameObject);
                trackedIcons.Remove(target);
            }
        }

        public void AddWaypoint(Vector3 worldPosition, string label = "")
        {
            // Create waypoint icon
            RectTransform waypoint = CreateIcon($"Waypoint_{waypointIcons.Count}", iconsContainer, 
                Vector2.zero, waypointIconColor, iconSize + 4, IconShape.Star);
            waypointIcons.Add(waypoint);

            // Store world position as name for tracking
            waypoint.name = $"Waypoint_{worldPosition.x}_{worldPosition.z}";
        }

        public void ClearWaypoints()
        {
            foreach (var waypoint in waypointIcons)
            {
                Destroy(waypoint.gameObject);
            }
            waypointIcons.Clear();
        }

        public void SetColossusTarget(Transform colossus)
        {
            colossusTarget = colossus;
        }

        public void SetPlayer(Transform playerTransform)
        {
            player = playerTransform;
        }

        public void SetLocationName(string name)
        {
            var locText = transform.Find("LocationText")?.GetComponent<TextMeshProUGUI>();
            if (locText != null)
            {
                locText.text = name.ToUpper();
            }
        }

        public void UpdateHealthBar(float normalizedValue)
        {
            var healthBar = transform.Find("HealthBar/Fill")?.GetComponent<RectTransform>();
            if (healthBar != null)
            {
                healthBar.anchorMax = new Vector2(Mathf.Clamp01(normalizedValue), 1);
            }
        }

        public void UpdateStaminaBar(float normalizedValue)
        {
            var staminaBar = transform.Find("StaminaBar/Fill")?.GetComponent<RectTransform>();
            if (staminaBar != null)
            {
                staminaBar.anchorMax = new Vector2(Mathf.Clamp01(normalizedValue), 1);
            }
        }

        #endregion

        private void OnDestroy()
        {
            if (minimapTexture != null)
            {
                minimapTexture.Release();
            }
        }
    }

    /// <summary>
    /// Forma dos ícones do minimapa
    /// </summary>
    public enum IconShape
    {
        Circle,
        Arrow,
        Diamond,
        Square,
        Star
    }
}
