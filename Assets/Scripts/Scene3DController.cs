using UnityEngine;
using UnityEngine.SceneManagement;

public class Scene3DController : MonoBehaviour
{
    [Header("Camera Settings")]
    public float mouseSensitivity = 2.0f;
    public float moveSpeed = 5.0f;
    public float minYAngle = -60f;
    public float maxYAngle = 60f;

    [Header("Interaction")]
    public KeyCode exitKey = KeyCode.Escape;
    public string menuSceneName = "MainMenu";

    private float rotationX = 0f;
    private float rotationY = 0f;
    private Camera mainCamera;
    private bool cursorLocked = true;

    void Start()
    {
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            mainCamera = GetComponent<Camera>();
        }

        // Lock cursor
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Initialize rotation from current transform
        Vector3 rot = transform.localRotation.eulerAngles;
        rotationY = rot.y;
        rotationX = rot.x;
    }

    void Update()
    {
        // Exit to menu
        if (Input.GetKeyDown(exitKey))
        {
            ReturnToMenu();
            return;
        }

        // Toggle cursor lock
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            ToggleCursorLock();
        }

        if (cursorLocked)
        {
            HandleCameraRotation();
            HandleMovement();
        }
    }

    void HandleCameraRotation()
    {
        // Try to use Input Axes, fallback to manual input if not configured
        float mouseX = 0f;
        float mouseY = 0f;

        try
        {
            mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        }
        catch (System.ArgumentException)
        {
            // Fallback: use raw mouse movement
            mouseX = Input.GetAxis("Horizontal") * mouseSensitivity * 10f;
            mouseY = Input.GetAxis("Vertical") * mouseSensitivity * 10f;
        }

        rotationY += mouseX;
        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, minYAngle, maxYAngle);

        transform.localRotation = Quaternion.Euler(rotationX, rotationY, 0);
    }

    void HandleMovement()
    {
        // WASD movement
        float horizontal = Input.GetAxis("Horizontal"); // A/D
        float vertical = Input.GetAxis("Vertical");     // W/S
        float upDown = 0f;

        // Q/E for up/down
        if (Input.GetKey(KeyCode.E)) upDown = 1f;
        if (Input.GetKey(KeyCode.Q)) upDown = -1f;

        Vector3 move = transform.right * horizontal + 
                       transform.forward * vertical + 
                       Vector3.up * upDown;

        transform.position += move * moveSpeed * Time.deltaTime;
    }

    void ToggleCursorLock()
    {
        cursorLocked = !cursorLocked;
        Cursor.lockState = cursorLocked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !cursorLocked;
    }

    void ReturnToMenu()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene(menuSceneName);
    }

    void OnGUI()
    {
        // Display controls
        GUI.color = Color.white;
        GUIStyle style = new GUIStyle();
        style.fontSize = 16;
        style.normal.textColor = Color.white;
        style.padding = new RectOffset(10, 10, 10, 10);

        string controls = "CONTROLES:\n" +
                         "WASD - Mover\n" +
                         "Arrow Keys - Olhar (se mouse não funcionar)\n" +
                         "Q/E - Subir/Descer\n" +
                         "TAB - Liberar cursor\n" +
                         "ESC - Voltar ao menu";

        GUI.Label(new Rect(10, 10, 400, 180), controls, style);
    }
}
