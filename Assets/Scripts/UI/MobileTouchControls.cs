using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

namespace InvisibleScars.UI
{
    /// <summary>
    /// Controles Touch para Mobile - Joystick Virtual e Botões de Ação
    /// Estilo GTA/Minecraft Pocket Edition
    /// </summary>
    public class MobileTouchControls : MonoBehaviour
    {
        public static MobileTouchControls Instance { get; private set; }

        [Header("Settings")]
        public bool enableTouchControls = true;
        public bool showOnDesktop = false;
        public float joystickSize = 200f;
        public float buttonSize = 80f;
        public float opacity = 0.6f;

        [Header("Joystick Settings")]
        public float joystickDeadzone = 0.1f;
        public float joystickSensitivity = 1f;

        [Header("Look Settings")]
        public float lookSensitivity = 0.5f;
        public bool invertY = false;

        // Input values (read by player controller)
        public Vector2 MoveInput { get; private set; }
        public Vector2 LookInput { get; private set; }
        public bool JumpPressed { get; private set; }
        public bool JumpHeld { get; private set; }
        public bool AttackPressed { get; private set; }
        public bool InteractPressed { get; private set; }
        public bool InventoryPressed { get; private set; }
        public bool SprintHeld { get; private set; }
        public bool CrouchPressed { get; private set; }
        public bool ZoomHeld { get; private set; }
        public bool ReloadPressed { get; private set; }

        // UI Elements
        private Canvas canvas;
        private RectTransform joystickBackground;
        private RectTransform joystickHandle;
        private RectTransform jumpButton;
        private RectTransform attackButton;
        private RectTransform interactButton;
        private RectTransform inventoryButton;
        private RectTransform sprintButton;
        private RectTransform crouchButton;
        private RectTransform zoomButton;
        private RectTransform reloadButton;
        private RectTransform lookArea;

        // Touch tracking
        private int joystickTouchId = -1;
        private int lookTouchId = -1;
        private Vector2 joystickStartPos;
        private Vector2 lookStartPos;
        private Dictionary<int, int> buttonTouchIds = new Dictionary<int, int>();

        // Button states
        private bool wasJumpPressed;
        private bool wasAttackPressed;
        private bool wasInteractPressed;
        private bool wasInventoryPressed;
        private bool wasCrouchPressed;
        private bool wasReloadPressed;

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
            // Check if should show controls
            bool isMobile = Application.platform == RuntimePlatform.Android ||
                           Application.platform == RuntimePlatform.IPhonePlayer;

            if (!enableTouchControls || (!isMobile && !showOnDesktop))
            {
                gameObject.SetActive(false);
                return;
            }

            CreateTouchUI();
            Debug.Log("📱 Mobile Touch Controls initialized");
        }

        private void Update()
        {
            if (!enableTouchControls) return;

            // Reset single-frame inputs
            JumpPressed = false;
            AttackPressed = false;
            InteractPressed = false;
            InventoryPressed = false;
            CrouchPressed = false;
            ReloadPressed = false;
            LookInput = Vector2.zero;

            // Process touch input
            ProcessTouchInput();

            // Process mouse input in editor for testing
#if UNITY_EDITOR
            ProcessMouseInput();
#endif
        }

        private void CreateTouchUI()
        {
            // Create Canvas
            GameObject canvasObj = new GameObject("MobileTouchCanvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 200;

            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            canvasObj.AddComponent<GraphicRaycaster>();

            transform.SetParent(canvasObj.transform);

            // Create Joystick (left side)
            CreateJoystick();

            // Create Look Area (right side - invisible touch area for camera control)
            CreateLookArea();

            // Create Action Buttons (right side)
            CreateActionButtons();
        }

        private void CreateJoystick()
        {
            // Joystick background
            GameObject bgObj = new GameObject("JoystickBackground");
            bgObj.transform.SetParent(canvas.transform);

            joystickBackground = bgObj.AddComponent<RectTransform>();
            joystickBackground.anchorMin = new Vector2(0, 0);
            joystickBackground.anchorMax = new Vector2(0, 0);
            joystickBackground.pivot = new Vector2(0, 0);
            joystickBackground.anchoredPosition = new Vector2(40, 40);
            joystickBackground.sizeDelta = new Vector2(joystickSize, joystickSize);

            Image bgImg = bgObj.AddComponent<Image>();
            bgImg.sprite = CreateCircleSprite(128);
            bgImg.color = new Color(0.2f, 0.2f, 0.2f, opacity * 0.7f);
            bgImg.raycastTarget = false;

            // Joystick handle
            GameObject handleObj = new GameObject("JoystickHandle");
            handleObj.transform.SetParent(bgObj.transform);

            joystickHandle = handleObj.AddComponent<RectTransform>();
            joystickHandle.anchorMin = new Vector2(0.5f, 0.5f);
            joystickHandle.anchorMax = new Vector2(0.5f, 0.5f);
            joystickHandle.anchoredPosition = Vector2.zero;
            joystickHandle.sizeDelta = new Vector2(joystickSize * 0.4f, joystickSize * 0.4f);

            Image handleImg = handleObj.AddComponent<Image>();
            handleImg.sprite = CreateCircleSprite(64);
            handleImg.color = new Color(0.8f, 0.8f, 0.8f, opacity);
            handleImg.raycastTarget = false;

            // Joystick center dot
            GameObject dotObj = new GameObject("CenterDot");
            dotObj.transform.SetParent(bgObj.transform);

            RectTransform dotRect = dotObj.AddComponent<RectTransform>();
            dotRect.anchorMin = new Vector2(0.5f, 0.5f);
            dotRect.anchorMax = new Vector2(0.5f, 0.5f);
            dotRect.anchoredPosition = Vector2.zero;
            dotRect.sizeDelta = new Vector2(20, 20);

            Image dotImg = dotObj.AddComponent<Image>();
            dotImg.sprite = CreateCircleSprite(32);
            dotImg.color = new Color(0.5f, 0.5f, 0.5f, opacity * 0.5f);
            dotImg.raycastTarget = false;
        }

        private void CreateLookArea()
        {
            // Invisible touch area for camera look (right half of screen)
            GameObject lookObj = new GameObject("LookArea");
            lookObj.transform.SetParent(canvas.transform);

            lookArea = lookObj.AddComponent<RectTransform>();
            lookArea.anchorMin = new Vector2(0.4f, 0);
            lookArea.anchorMax = new Vector2(1, 1);
            lookArea.offsetMin = Vector2.zero;
            lookArea.offsetMax = Vector2.zero;

            Image lookImg = lookObj.AddComponent<Image>();
            lookImg.color = new Color(0, 0, 0, 0); // Invisible
            lookImg.raycastTarget = false;
        }

        private void CreateActionButtons()
        {
            float margin = 30f;
            float spacing = buttonSize + 15f;

            // Jump button (A button - bottom right)
            jumpButton = CreateButton("JumpButton", 
                new Vector2(-margin - buttonSize, margin + buttonSize),
                new Color(0.2f, 0.8f, 0.2f, opacity), "⬆");

            // Attack button (B button - right of jump)
            attackButton = CreateButton("AttackButton",
                new Vector2(-margin, margin + buttonSize + spacing * 0.5f),
                new Color(0.8f, 0.2f, 0.2f, opacity), "⚔");

            // Interact button (X button - above jump)
            interactButton = CreateButton("InteractButton",
                new Vector2(-margin - buttonSize - spacing * 0.5f, margin + buttonSize + spacing),
                new Color(0.2f, 0.5f, 0.8f, opacity), "E");

            // Sprint button (left of joystick area, small)
            sprintButton = CreateButton("SprintButton",
                new Vector2(joystickSize + 60, 40),
                new Color(0.8f, 0.6f, 0.2f, opacity), "🏃", buttonSize * 0.7f);
            sprintButton.anchorMin = new Vector2(0, 0);
            sprintButton.anchorMax = new Vector2(0, 0);

            // Crouch button (above sprint)
            crouchButton = CreateButton("CrouchButton",
                new Vector2(joystickSize + 60, 40 + buttonSize * 0.8f),
                new Color(0.6f, 0.4f, 0.2f, opacity), "🧎", buttonSize * 0.7f);
            crouchButton.anchorMin = new Vector2(0, 0);
            crouchButton.anchorMax = new Vector2(0, 0);

            // Inventory button (top right)
            inventoryButton = CreateButton("InventoryButton",
                new Vector2(-margin, -margin),
                new Color(0.5f, 0.5f, 0.5f, opacity), "📦", buttonSize * 0.8f);
            inventoryButton.anchorMin = new Vector2(1, 1);
            inventoryButton.anchorMax = new Vector2(1, 1);
            inventoryButton.pivot = new Vector2(1, 1);
            
            // Zoom button (left of attack button)
            zoomButton = CreateButton("ZoomButton",
                new Vector2(-margin - buttonSize - 20, margin),
                new Color(0.2f, 0.6f, 0.8f, opacity), "🔍", buttonSize);
            zoomButton.anchorMin = new Vector2(1, 0);
            zoomButton.anchorMax = new Vector2(1, 0);
            zoomButton.pivot = new Vector2(1, 0);
            
            // Reload button (above attack button)
            reloadButton = CreateButton("ReloadButton",
                new Vector2(-margin, margin + buttonSize + 20),
                new Color(0.8f, 0.6f, 0.2f, opacity), "🔄", buttonSize * 0.8f);
            reloadButton.anchorMin = new Vector2(1, 0);
            reloadButton.anchorMax = new Vector2(1, 0);
            reloadButton.pivot = new Vector2(1, 0);
        }

        private RectTransform CreateButton(string name, Vector2 position, Color color, string label, float size = -1)
        {
            if (size < 0) size = buttonSize;

            GameObject btnObj = new GameObject(name);
            btnObj.transform.SetParent(canvas.transform);

            RectTransform rect = btnObj.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(1, 0);
            rect.anchorMax = new Vector2(1, 0);
            rect.pivot = new Vector2(1, 0);
            rect.anchoredPosition = position;
            rect.sizeDelta = new Vector2(size, size);

            Image img = btnObj.AddComponent<Image>();
            img.sprite = CreateCircleSprite(64);
            img.color = color;
            img.raycastTarget = false;

            // Label
            GameObject labelObj = new GameObject("Label");
            labelObj.transform.SetParent(btnObj.transform);

            RectTransform labelRect = labelObj.AddComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;

            TMPro.TextMeshProUGUI text = labelObj.AddComponent<TMPro.TextMeshProUGUI>();
            text.text = label;
            text.fontSize = size * 0.4f;
            text.alignment = TMPro.TextAlignmentOptions.Center;
            text.color = Color.white;
            text.raycastTarget = false;

            return rect;
        }

        private void ProcessTouchInput()
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                Vector2 touchPos = touch.position;

                switch (touch.phase)
                {
                    case TouchPhase.Began:
                        HandleTouchBegan(touch.fingerId, touchPos);
                        break;

                    case TouchPhase.Moved:
                    case TouchPhase.Stationary:
                        HandleTouchMoved(touch.fingerId, touchPos);
                        break;

                    case TouchPhase.Ended:
                    case TouchPhase.Canceled:
                        HandleTouchEnded(touch.fingerId);
                        break;
                }
            }

            // Update joystick visual
            if (joystickHandle != null && joystickTouchId == -1)
            {
                joystickHandle.anchoredPosition = Vector2.Lerp(
                    joystickHandle.anchoredPosition, Vector2.zero, Time.deltaTime * 10f);
            }
        }

        private void HandleTouchBegan(int touchId, Vector2 touchPos)
        {
            // Check joystick area (left side of screen)
            Rect joystickArea = GetJoystickArea();
            if (joystickArea.Contains(touchPos) && joystickTouchId == -1)
            {
                joystickTouchId = touchId;
                joystickStartPos = touchPos;
                return;
            }

            // Check buttons
            if (IsInButton(touchPos, jumpButton))
            {
                JumpPressed = true;
                JumpHeld = true;
                buttonTouchIds[touchId] = 0;
                return;
            }

            if (IsInButton(touchPos, attackButton))
            {
                AttackPressed = true;
                buttonTouchIds[touchId] = 1;
                return;
            }

            if (IsInButton(touchPos, interactButton))
            {
                InteractPressed = true;
                buttonTouchIds[touchId] = 2;
                return;
            }

            if (IsInButton(touchPos, inventoryButton))
            {
                InventoryPressed = true;
                buttonTouchIds[touchId] = 3;
                return;
            }

            if (IsInButton(touchPos, sprintButton))
            {
                SprintHeld = true;
                buttonTouchIds[touchId] = 4;
                return;
            }

            if (IsInButton(touchPos, crouchButton))
            {
                CrouchPressed = true;
                buttonTouchIds[touchId] = 5;
                return;
            }
            
            if (IsInButton(touchPos, zoomButton))
            {
                ZoomHeld = true;
                buttonTouchIds[touchId] = 6;
                return;
            }
            
            if (IsInButton(touchPos, reloadButton))
            {
                ReloadPressed = true;
                buttonTouchIds[touchId] = 7;
                return;
            }

            // Check look area (right side of screen, not on buttons)
            if (touchPos.x > Screen.width * 0.35f && lookTouchId == -1)
            {
                lookTouchId = touchId;
                lookStartPos = touchPos;
            }
        }

        private void HandleTouchMoved(int touchId, Vector2 touchPos)
        {
            // Update joystick
            if (touchId == joystickTouchId)
            {
                Vector2 delta = touchPos - joystickStartPos;
                float maxDistance = joystickSize * 0.4f;

                if (delta.magnitude > maxDistance)
                {
                    delta = delta.normalized * maxDistance;
                }

                // Update handle position
                if (joystickHandle != null)
                {
                    joystickHandle.anchoredPosition = delta;
                }

                // Calculate move input
                Vector2 input = delta / maxDistance;
                if (input.magnitude < joystickDeadzone)
                {
                    input = Vector2.zero;
                }
                MoveInput = input * joystickSensitivity;
            }

            // Update look
            if (touchId == lookTouchId)
            {
                Vector2 delta = touchPos - lookStartPos;
                lookStartPos = touchPos;

                float lookX = delta.x * lookSensitivity * 0.1f;
                float lookY = delta.y * lookSensitivity * 0.1f * (invertY ? 1 : -1);

                LookInput = new Vector2(lookX, lookY);
            }
        }

        private void HandleTouchEnded(int touchId)
        {
            // Release joystick
            if (touchId == joystickTouchId)
            {
                joystickTouchId = -1;
                MoveInput = Vector2.zero;
            }

            // Release look
            if (touchId == lookTouchId)
            {
                lookTouchId = -1;
            }

            // Release buttons
            if (buttonTouchIds.TryGetValue(touchId, out int buttonId))
            {
                switch (buttonId)
                {
                    case 0: JumpHeld = false; break;
                    case 4: SprintHeld = false; break;
                    case 6: ZoomHeld = false; break;
                }
                buttonTouchIds.Remove(touchId);
            }
        }

        private Rect GetJoystickArea()
        {
            return new Rect(0, 0, Screen.width * 0.35f, Screen.height * 0.5f);
        }

        private bool IsInButton(Vector2 screenPos, RectTransform button)
        {
            if (button == null) return false;

            Vector2 localPoint;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvas.transform as RectTransform, screenPos, null, out localPoint);

            return RectTransformUtility.RectangleContainsScreenPoint(button, screenPos);
        }

        private Sprite CreateCircleSprite(int size)
        {
            Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float center = size / 2f;
            float radius = size / 2f - 1;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                    if (dist < radius)
                    {
                        float alpha = 1f - Mathf.Clamp01((dist - radius + 2) / 2f);
                        texture.SetPixel(x, y, new Color(1, 1, 1, alpha));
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

#if UNITY_EDITOR
        private void ProcessMouseInput()
        {
            // Simulate joystick with WASD
            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
            if (h != 0 || v != 0)
            {
                MoveInput = new Vector2(h, v).normalized;
            }

            // Simulate look with mouse when right click held
            if (Input.GetMouseButton(1))
            {
                float mouseX = Input.GetAxis("Mouse X") * lookSensitivity;
                float mouseY = Input.GetAxis("Mouse Y") * lookSensitivity * (invertY ? 1 : -1);
                LookInput = new Vector2(mouseX, mouseY);
            }

            // Simulate buttons
            if (Input.GetKeyDown(KeyCode.Space))
            {
                JumpPressed = true;
                JumpHeld = true;
            }
            if (Input.GetKeyUp(KeyCode.Space))
            {
                JumpHeld = false;
            }

            if (Input.GetMouseButtonDown(0))
            {
                AttackPressed = true;
            }

            if (Input.GetKeyDown(KeyCode.E))
            {
                InteractPressed = true;
            }

            if (Input.GetKeyDown(KeyCode.I))
            {
                InventoryPressed = true;
            }

            SprintHeld = Input.GetKey(KeyCode.LeftShift);
            
            if (Input.GetKeyDown(KeyCode.C) || Input.GetKeyDown(KeyCode.LeftControl))
            {
                CrouchPressed = true;
            }
        }
#endif

        public void SetControlsVisible(bool visible)
        {
            if (canvas != null)
            {
                canvas.gameObject.SetActive(visible);
            }
        }
    }
}
