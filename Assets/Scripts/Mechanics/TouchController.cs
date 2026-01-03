using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Platformer.Mechanics
{
    /// <summary>
    /// Touch controller for mobile devices with virtual buttons
    /// </summary>
    public class TouchController : MonoBehaviour
    {
        [Header("Button Settings")]
        public float buttonSize = 100f;
        public float buttonOpacity = 0.5f;
        public Color leftButtonColor = new Color(1, 1, 1, 0.5f);
        public Color rightButtonColor = new Color(1, 1, 1, 0.5f);
        public Color jumpButtonColor = new Color(1, 1, 0, 0.5f);

        [Header("References")]
        public PlayerController player;

        private Rect leftButtonRect;
        private Rect rightButtonRect;
        private Rect jumpButtonRect;

        private bool leftPressed = false;
        private bool rightPressed = false;
        private bool jumpPressed = false;

        private int leftTouchId = -1;
        private int rightTouchId = -1;
        private int jumpTouchId = -1;

        public float horizontalInput { get; private set; }
        public bool jumpInput { get; private set; }
        public bool jumpReleased { get; private set; }

        void Start()
        {
            if (player == null)
            {
                player = FindObjectOfType<PlayerController>();
            }

            // Setup button positions
            float margin = 20f;
            float screenWidth = Screen.width;
            float screenHeight = Screen.height;

            // Left button (bottom-left)
            leftButtonRect = new Rect(margin, screenHeight - buttonSize - margin, buttonSize, buttonSize);

            // Right button (next to left button)
            rightButtonRect = new Rect(margin + buttonSize + 10, screenHeight - buttonSize - margin, buttonSize, buttonSize);

            // Jump button (bottom-right)
            jumpButtonRect = new Rect(screenWidth - buttonSize - margin, screenHeight - buttonSize - margin, buttonSize, buttonSize);
        }

        void Update()
        {
            horizontalInput = 0f;
            jumpInput = false;
            jumpReleased = false;

            // Handle touch input
            HandleTouchInput();

            // Handle mouse input for testing in editor
            #if UNITY_EDITOR
            HandleMouseInput();
            #endif

            // Calculate horizontal input
            if (leftPressed && rightPressed)
            {
                horizontalInput = 0f; // Both pressed, cancel out
            }
            else if (leftPressed)
            {
                horizontalInput = -1f;
            }
            else if (rightPressed)
            {
                horizontalInput = 1f;
            }

            // Set jump input
            jumpInput = jumpPressed;
        }

        void HandleTouchInput()
        {
            bool newLeftPressed = false;
            bool newRightPressed = false;
            bool newJumpPressed = false;

            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);
                Vector2 touchPos = touch.position;

                if (touch.phase == TouchPhase.Began || touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
                {
                    if (leftButtonRect.Contains(touchPos))
                    {
                        newLeftPressed = true;
                        leftTouchId = touch.fingerId;
                    }
                    if (rightButtonRect.Contains(touchPos))
                    {
                        newRightPressed = true;
                        rightTouchId = touch.fingerId;
                    }
                    if (jumpButtonRect.Contains(touchPos))
                    {
                        newJumpPressed = true;
                        jumpTouchId = touch.fingerId;
                    }
                }

                if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    if (touch.fingerId == leftTouchId)
                    {
                        leftTouchId = -1;
                    }
                    if (touch.fingerId == rightTouchId)
                    {
                        rightTouchId = -1;
                    }
                    if (touch.fingerId == jumpTouchId)
                    {
                        jumpReleased = true;
                        jumpTouchId = -1;
                    }
                }
            }

            leftPressed = newLeftPressed;
            rightPressed = newRightPressed;
            
            // Detect jump button release
            if (jumpPressed && !newJumpPressed)
            {
                jumpReleased = true;
            }
            
            jumpPressed = newJumpPressed;
        }

        void HandleMouseInput()
        {
            Vector2 mousePos = Input.mousePosition;

            if (Input.GetMouseButton(0))
            {
                leftPressed = leftButtonRect.Contains(mousePos);
                rightPressed = rightButtonRect.Contains(mousePos);
                
                if (jumpButtonRect.Contains(mousePos))
                {
                    jumpPressed = true;
                }
            }
            else
            {
                if (jumpPressed)
                {
                    jumpReleased = true;
                }
                leftPressed = false;
                rightPressed = false;
                jumpPressed = false;
            }
        }

        void OnGUI()
        {
            // Draw touch buttons
            DrawButton(leftButtonRect, "◄", leftButtonColor, leftPressed);
            DrawButton(rightButtonRect, "►", rightButtonColor, rightPressed);
            DrawButton(jumpButtonRect, "▲", jumpButtonColor, jumpPressed);
        }

        void DrawButton(Rect rect, string label, Color color, bool isPressed)
        {
            // Create style
            GUIStyle style = new GUIStyle(GUI.skin.button);
            style.fontSize = (int)(buttonSize * 0.5f);
            style.fontStyle = FontStyle.Bold;
            style.alignment = TextAnchor.MiddleCenter;

            // Adjust color if pressed
            Color buttonColor = color;
            if (isPressed)
            {
                buttonColor.a = 0.8f;
            }
            else
            {
                buttonColor.a = buttonOpacity;
            }

            // Draw button background
            Color oldColor = GUI.color;
            GUI.color = buttonColor;
            GUI.Box(rect, "", style);
            
            // Draw label
            GUI.color = new Color(0, 0, 0, buttonColor.a);
            GUI.Label(rect, label, style);
            
            GUI.color = oldColor;
        }
    }
}
