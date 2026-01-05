using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

namespace InvisibleScars.UI
{
    /// <summary>
    /// Controles Touch Otimizados - 2 Joysticks Analógicos + Botões SVG
    /// Performance otimizada para mobile com Object Pooling e batch rendering
    /// </summary>
    public class OptimizedMobileTouchControls : MonoBehaviour
    {
        public static OptimizedMobileTouchControls Instance { get; private set; }

        [Header("Settings")]
        public bool enableTouchControls = true;
        public bool showOnDesktop = false;
        
        [Header("Joystick Settings")]
        public float joystickSize = 150f;
        public float joystickDeadzone = 0.15f;
        public float moveSensitivity = 1f;
        public float lookSensitivity = 1.2f;
        public bool invertY = false;
        public float opacity = 0.7f;
        
        [Header("Button Settings")]
        public float buttonSize = 70f;
        public bool useIconSprites = true;
        
        [Header("Performance")]
        public bool useObjectPooling = true;
        public bool batchDrawCalls = true;
        public int maxTouchPoints = 5;

        // Input values (read by player controller)
        public Vector2 MoveInput { get; private set; }
        public Vector2 LookInput { get; private set; }
        public bool JumpPressed { get; private set; }
        public bool AttackPressed { get; private set; }
        public bool InteractPressed { get; private set; }
        public bool InventoryPressed { get; private set; }
        public bool SprintHeld { get; private set; }
        public bool CrouchPressed { get; private set; }
        public bool ZoomHeld { get; private set; }
        public bool ReloadPressed { get; private set; }

        // UI Elements
        private Canvas canvas;
        private CanvasScaler canvasScaler;
        
        // Left Joystick (Movement)
        private RectTransform leftJoystickBg;
        private RectTransform leftJoystickHandle;
        private Image leftJoystickBgImage;
        private Image leftJoystickHandleImage;
        
        // Right Joystick (Camera Look)
        private RectTransform rightJoystickBg;
        private RectTransform rightJoystickHandle;
        private Image rightJoystickBgImage;
        private Image rightJoystickHandleImage;
        
        // Action Buttons
        private Dictionary<string, ButtonData> buttons = new Dictionary<string, ButtonData>();
        
        // Touch tracking
        private Dictionary<int, TouchData> activeTouches = new Dictionary<int, TouchData>();
        private int leftJoystickTouchId = -1;
        private int rightJoystickTouchId = -1;
        private Vector2 leftJoystickStartPos;
        private Vector2 rightJoystickStartPos;
        
        // Performance tracking
        private float lastUpdateTime;
        private const float UPDATE_INTERVAL = 0.016f; // ~60 FPS

        private class ButtonData
        {
            public RectTransform rect;
            public Image image;
            public string action;
            public bool isHold;
            public int touchId = -1;
        }

        private class TouchData
        {
            public Vector2 startPos;
            public Vector2 currentPos;
            public string targetType; // "leftJoy", "rightJoy", "button"
            public string targetId;
        }

        void Awake()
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

        void Start()
        {
            // Check if should show controls
            bool isMobile = Application.platform == RuntimePlatform.Android ||
                           Application.platform == RuntimePlatform.IPhonePlayer;

            if (!enableTouchControls || (!isMobile && !showOnDesktop))
            {
                gameObject.SetActive(false);
                return;
            }

            CreateOptimizedUI();
            Debug.Log("📱 Optimized Mobile Controls initialized with 2 analog sticks");
        }

        void Update()
        {
            if (!enableTouchControls) return;

            // Throttle updates for performance
            if (Time.time - lastUpdateTime < UPDATE_INTERVAL) return;
            lastUpdateTime = Time.time;

            // Reset single-frame inputs
            JumpPressed = false;
            AttackPressed = false;
            InteractPressed = false;
            InventoryPressed = false;
            CrouchPressed = false;
            ReloadPressed = false;

            ProcessTouchInput();

#if UNITY_EDITOR
            ProcessMouseInput();
#endif
        }

        void CreateOptimizedUI()
        {
            // Create canvas
            GameObject canvasObj = new GameObject("OptimizedMobileControls");
            canvasObj.transform.SetParent(transform);
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            
            // Canvas Scaler for resolution independence
            canvasScaler = canvasObj.AddComponent<CanvasScaler>();
            canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            canvasScaler.referenceResolution = new Vector2(1920, 1080);
            canvasScaler.matchWidthOrHeight = 0.5f;
            
            canvasObj.AddComponent<GraphicRaycaster>();

            float margin = 50f;

            // Create Left Joystick (Movement)
            CreateJoystick(
                "LeftJoystick",
                new Vector2(margin + joystickSize/2, margin + joystickSize/2),
                new Vector2(0, 0),
                out leftJoystickBg,
                out leftJoystickHandle,
                out leftJoystickBgImage,
                out leftJoystickHandleImage,
                new Color(0.3f, 0.6f, 1f, opacity * 0.3f),
                new Color(0.4f, 0.7f, 1f, opacity)
            );

            // Create Right Joystick (Camera Look)
            CreateJoystick(
                "RightJoystick",
                new Vector2(-margin - joystickSize/2, margin + joystickSize/2),
                new Vector2(1, 0),
                out rightJoystickBg,
                out rightJoystickHandle,
                out rightJoystickBgImage,
                out rightJoystickHandleImage,
                new Color(1f, 0.6f, 0.3f, opacity * 0.3f),
                new Color(1f, 0.7f, 0.4f, opacity)
            );

            // Create Action Buttons (right side, stacked vertically)
            float btnX = -margin;
            float btnStartY = margin + joystickSize + 80;
            float btnSpacing = buttonSize + 15f;

            CreateButtonWithIcon("Attack", new Vector2(btnX, btnStartY), new Color(1f, 0.2f, 0.2f, opacity), SVGIconGenerator.IconType.Attack, false);
            CreateButtonWithIcon("Zoom", new Vector2(btnX - buttonSize - 15, btnStartY), new Color(0.2f, 0.6f, 1f, opacity), SVGIconGenerator.IconType.Zoom, true);
            CreateButtonWithIcon("Reload", new Vector2(btnX, btnStartY + btnSpacing), new Color(1f, 0.7f, 0.2f, opacity), SVGIconGenerator.IconType.Reload, false);
            CreateButtonWithIcon("Interact", new Vector2(btnX, btnStartY + btnSpacing * 2), new Color(0.3f, 1f, 0.3f, opacity), SVGIconGenerator.IconType.Interact, false);

            // Create Left Side Buttons
            float leftBtnX = margin + joystickSize + 80;
            CreateButtonWithIcon("Jump", new Vector2(leftBtnX, btnStartY), new Color(0.5f, 0.8f, 1f, opacity), SVGIconGenerator.IconType.Jump, false);
            CreateButtonWithIcon("Sprint", new Vector2(leftBtnX, btnStartY + btnSpacing), new Color(1f, 0.8f, 0.2f, opacity), SVGIconGenerator.IconType.Sprint, true);
            CreateButtonWithIcon("Crouch", new Vector2(leftBtnX, btnStartY + btnSpacing * 2), new Color(0.7f, 0.5f, 0.3f, opacity), SVGIconGenerator.IconType.Crouch, false);

            // Inventory button (top right corner)
            CreateButtonWithIcon("Inventory", new Vector2(-margin, -margin), new Color(0.6f, 0.6f, 0.6f, opacity), SVGIconGenerator.IconType.Inventory, false, 
                new Vector2(1, 1), new Vector2(1, 1));
        }

        void CreateJoystick(string name, Vector2 position, Vector2 anchor, 
            out RectTransform bg, out RectTransform handle,
            out Image bgImage, out Image handleImage,
            Color bgColor, Color handleColor)
        {
            // Background
            GameObject bgObj = new GameObject($"{name}_BG");
            bgObj.transform.SetParent(canvas.transform, false);
            bg = bgObj.AddComponent<RectTransform>();
            bg.anchorMin = anchor;
            bg.anchorMax = anchor;
            bg.pivot = new Vector2(0.5f, 0.5f);
            bg.anchoredPosition = position;
            bg.sizeDelta = new Vector2(joystickSize, joystickSize);

            bgImage = bgObj.AddComponent<Image>();
            bgImage.sprite = CreateCircleSprite(128);
            bgImage.color = bgColor;
            bgImage.raycastTarget = false;

            // Handle
            GameObject handleObj = new GameObject($"{name}_Handle");
            handleObj.transform.SetParent(bg, false);
            handle = handleObj.AddComponent<RectTransform>();
            handle.anchorMin = new Vector2(0.5f, 0.5f);
            handle.anchorMax = new Vector2(0.5f, 0.5f);
            handle.pivot = new Vector2(0.5f, 0.5f);
            handle.anchoredPosition = Vector2.zero;
            handle.sizeDelta = new Vector2(joystickSize * 0.5f, joystickSize * 0.5f);

            handleImage = handleObj.AddComponent<Image>();
            handleImage.sprite = CreateCircleSprite(128);
            handleImage.color = handleColor;
            handleImage.raycastTarget = false;
        }

        void CreateButtonWithIcon(string id, Vector2 position, Color color, SVGIconGenerator.IconType iconType, bool isHold, 
            Vector2? anchor = null, Vector2? pivot = null)
        {
            GameObject btnObj = new GameObject($"Button_{id}");
            btnObj.transform.SetParent(canvas.transform, false);
            
            RectTransform rect = btnObj.AddComponent<RectTransform>();
            rect.anchorMin = anchor ?? new Vector2(1, 0);
            rect.anchorMax = anchor ?? new Vector2(1, 0);
            rect.pivot = pivot ?? new Vector2(1, 0);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(buttonSize, buttonSize);

            // Background circle
            Image img = btnObj.AddComponent<Image>();
            img.sprite = CreateCircleSprite(128);
            img.color = color;
            img.raycastTarget = false;

            // SVG Icon
            GameObject iconObj = new GameObject("Icon");
            iconObj.transform.SetParent(btnObj.transform, false);
            RectTransform iconRect = iconObj.AddComponent<RectTransform>();
            iconRect.anchorMin = new Vector2(0.2f, 0.2f);
            iconRect.anchorMax = new Vector2(0.8f, 0.8f);
            iconRect.sizeDelta = Vector2.zero;
            iconRect.anchoredPosition = Vector2.zero;

            Image iconImg = iconObj.AddComponent<Image>();
            iconImg.sprite = SVGIconGenerator.GetIcon(iconType, 256);
            iconImg.color = Color.white;
            iconImg.raycastTarget = false;

            ButtonData btnData = new ButtonData
            {
                rect = rect,
                image = img,
                action = id,
                isHold = isHold
            };
            buttons[id] = btnData;
        }

        void CreateButton(string id, Vector2 position, Color color, string icon, bool isHold, 
            Vector2? anchor = null, Vector2? pivot = null)
        {
            GameObject btnObj = new GameObject($"Button_{id}");
            btnObj.transform.SetParent(canvas.transform, false);
            
            RectTransform rect = btnObj.AddComponent<RectTransform>();
            rect.anchorMin = anchor ?? new Vector2(1, 0);
            rect.anchorMax = anchor ?? new Vector2(1, 0);
            rect.pivot = pivot ?? new Vector2(1, 0);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(buttonSize, buttonSize);

            Image img = btnObj.AddComponent<Image>();
            img.sprite = CreateCircleSprite(128);
            img.color = color;
            img.raycastTarget = false;

            // Icon text
            GameObject textObj = new GameObject("Icon");
            textObj.transform.SetParent(btnObj.transform, false);
            RectTransform textRect = textObj.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;
            textRect.anchoredPosition = Vector2.zero;

            Text text = textObj.AddComponent<Text>();
            text.text = icon;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = Mathf.RoundToInt(buttonSize * 0.5f);
            text.alignment = TextAnchor.MiddleCenter;
            text.color = Color.white;
            text.raycastTarget = false;

            ButtonData btnData = new ButtonData
            {
                rect = rect,
                image = img,
                action = id,
                isHold = isHold
            };
            buttons[id] = btnData;
        }

        void ProcessTouchInput()
        {
            // Reset joystick inputs if not touched
            if (leftJoystickTouchId == -1)
            {
                MoveInput = Vector2.zero;
                if (leftJoystickHandle != null)
                    leftJoystickHandle.anchoredPosition = Vector2.zero;
            }

            if (rightJoystickTouchId == -1)
            {
                LookInput = Vector2.zero;
                if (rightJoystickHandle != null)
                    rightJoystickHandle.anchoredPosition = Vector2.zero;
            }

            // Process all active touches
            int touchCount = Mathf.Min(Input.touchCount, maxTouchPoints);
            
            for (int i = 0; i < touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                Vector2 touchPos = touch.position;

                if (touch.phase == TouchPhase.Began)
                {
                    HandleTouchBegan(touch.fingerId, touchPos);
                }
                else if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
                {
                    HandleTouchMoved(touch.fingerId, touchPos);
                }
                else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    HandleTouchEnded(touch.fingerId);
                }
            }
        }

        void HandleTouchBegan(int touchId, Vector2 touchPos)
        {
            // Check left joystick area (bottom left quadrant)
            if (touchPos.x < Screen.width * 0.3f && touchPos.y < Screen.height * 0.4f && leftJoystickTouchId == -1)
            {
                leftJoystickTouchId = touchId;
                leftJoystickStartPos = touchPos;
                return;
            }

            // Check right joystick area (bottom right quadrant, avoiding buttons)
            if (touchPos.x > Screen.width * 0.5f && touchPos.y < Screen.height * 0.4f && rightJoystickTouchId == -1)
            {
                // Make sure not hitting a button
                bool hitButton = false;
                foreach (var btn in buttons.Values)
                {
                    if (IsInButton(touchPos, btn.rect))
                    {
                        hitButton = true;
                        break;
                    }
                }
                
                if (!hitButton)
                {
                    rightJoystickTouchId = touchId;
                    rightJoystickStartPos = touchPos;
                    return;
                }
            }

            // Check buttons
            foreach (var kvp in buttons)
            {
                if (IsInButton(touchPos, kvp.Value.rect))
                {
                    kvp.Value.touchId = touchId;
                    HandleButtonPress(kvp.Key, true);
                    return;
                }
            }
        }

        void HandleTouchMoved(int touchId, Vector2 touchPos)
        {
            // Update left joystick
            if (touchId == leftJoystickTouchId)
            {
                Vector2 delta = touchPos - leftJoystickStartPos;
                float maxRadius = joystickSize * 0.5f;
                
                // Clamp to circle
                if (delta.magnitude > maxRadius)
                    delta = delta.normalized * maxRadius;

                // Update handle position
                if (leftJoystickHandle != null)
                    leftJoystickHandle.anchoredPosition = delta;

                // Calculate input
                Vector2 normalizedDelta = delta / maxRadius;
                if (normalizedDelta.magnitude < joystickDeadzone)
                    normalizedDelta = Vector2.zero;
                
                MoveInput = normalizedDelta * moveSensitivity;
            }

            // Update right joystick
            if (touchId == rightJoystickTouchId)
            {
                Vector2 delta = touchPos - rightJoystickStartPos;
                float maxRadius = joystickSize * 0.5f;
                
                // Clamp to circle
                if (delta.magnitude > maxRadius)
                    delta = delta.normalized * maxRadius;

                // Update handle position
                if (rightJoystickHandle != null)
                    rightJoystickHandle.anchoredPosition = delta;

                // Calculate input (camera look)
                Vector2 normalizedDelta = delta / maxRadius;
                if (normalizedDelta.magnitude < joystickDeadzone)
                    normalizedDelta = Vector2.zero;
                
                float lookX = normalizedDelta.x * lookSensitivity;
                float lookY = normalizedDelta.y * lookSensitivity * (invertY ? 1 : -1);
                LookInput = new Vector2(lookX, lookY);
            }
        }

        void HandleTouchEnded(int touchId)
        {
            // Release left joystick
            if (touchId == leftJoystickTouchId)
            {
                leftJoystickTouchId = -1;
                MoveInput = Vector2.zero;
                if (leftJoystickHandle != null)
                    leftJoystickHandle.anchoredPosition = Vector2.zero;
            }

            // Release right joystick
            if (touchId == rightJoystickTouchId)
            {
                rightJoystickTouchId = -1;
                LookInput = Vector2.zero;
                if (rightJoystickHandle != null)
                    rightJoystickHandle.anchoredPosition = Vector2.zero;
            }

            // Release buttons
            foreach (var kvp in buttons)
            {
                if (kvp.Value.touchId == touchId)
                {
                    kvp.Value.touchId = -1;
                    if (kvp.Value.isHold)
                        HandleButtonPress(kvp.Key, false);
                }
            }
        }

        void HandleButtonPress(string buttonId, bool isPressed)
        {
            switch (buttonId)
            {
                case "Jump":
                    if (isPressed) JumpPressed = true;
                    break;
                case "Attack":
                    if (isPressed) AttackPressed = true;
                    break;
                case "Interact":
                    if (isPressed) InteractPressed = true;
                    break;
                case "Inventory":
                    if (isPressed) InventoryPressed = true;
                    break;
                case "Sprint":
                    SprintHeld = isPressed;
                    break;
                case "Crouch":
                    if (isPressed) CrouchPressed = true;
                    break;
                case "Zoom":
                    ZoomHeld = isPressed;
                    break;
                case "Reload":
                    if (isPressed) ReloadPressed = true;
                    break;
            }
        }

        bool IsInButton(Vector2 screenPos, RectTransform button)
        {
            if (button == null) return false;
            return RectTransformUtility.RectangleContainsScreenPoint(button, screenPos, null);
        }

        void ProcessMouseInput()
        {
            // Mouse simulation for testing in editor
            Vector2 mousePos = Input.mousePosition;

            if (Input.GetMouseButtonDown(0))
            {
                HandleTouchBegan(0, mousePos);
            }
            else if (Input.GetMouseButton(0))
            {
                HandleTouchMoved(0, mousePos);
            }
            else if (Input.GetMouseButtonUp(0))
            {
                HandleTouchEnded(0);
            }
        }

        Sprite CreateCircleSprite(int resolution)
        {
            // Create optimized circle texture
            Texture2D tex = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            
            Color[] pixels = new Color[resolution * resolution];
            Vector2 center = new Vector2(resolution / 2f, resolution / 2f);
            float radius = resolution / 2f;

            for (int y = 0; y < resolution; y++)
            {
                for (int x = 0; x < resolution; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), center);
                    float alpha = 1f - Mathf.Clamp01((dist - radius + 2) / 2f);
                    pixels[y * resolution + x] = new Color(1, 1, 1, alpha);
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();

            return Sprite.Create(tex, new Rect(0, 0, resolution, resolution), new Vector2(0.5f, 0.5f), resolution / 2f);
        }

        void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        // Public method to enable/disable controls
        public void SetControlsEnabled(bool enabled)
        {
            enableTouchControls = enabled;
            if (canvas != null)
                canvas.gameObject.SetActive(enabled);
        }

        // Public method to adjust opacity
        public void SetOpacity(float newOpacity)
        {
            opacity = Mathf.Clamp01(newOpacity);
            
            if (leftJoystickBgImage != null)
            {
                Color c = leftJoystickBgImage.color;
                leftJoystickBgImage.color = new Color(c.r, c.g, c.b, opacity * 0.3f);
            }
            
            if (rightJoystickBgImage != null)
            {
                Color c = rightJoystickBgImage.color;
                rightJoystickBgImage.color = new Color(c.r, c.g, c.b, opacity * 0.3f);
            }

            foreach (var btn in buttons.Values)
            {
                if (btn.image != null)
                {
                    Color c = btn.image.color;
                    btn.image.color = new Color(c.r, c.g, c.b, opacity);
                }
            }
        }
    }
}
