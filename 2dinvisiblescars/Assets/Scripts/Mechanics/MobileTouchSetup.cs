using UnityEngine;

namespace Platformer.Mechanics
{
    /// <summary>
    /// Automatically creates TouchController on mobile platforms
    /// Add this script to any GameObject in the scene (like GameController)
    /// </summary>
    public class MobileTouchSetup : MonoBehaviour
    {
        public bool enableTouchControls = true;
        private GameObject touchControllerObject;

        void Awake()
        {
            // Only create touch controller on mobile platforms or in editor for testing
            #if UNITY_ANDROID || UNITY_IOS || UNITY_EDITOR
            if (enableTouchControls && FindObjectOfType<TouchController>() == null)
            {
                touchControllerObject = new GameObject("TouchController");
                touchControllerObject.AddComponent<TouchController>();
                Debug.Log("TouchController created for mobile platform");
            }
            #endif
        }
    }
}
