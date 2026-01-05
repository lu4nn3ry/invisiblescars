using UnityEngine;
using UnityEngine.UI;

namespace ProceduralWorld.NPCs
{
    /// <summary>
    /// Sistema de interação com NPCs
    /// Mostra indicadores e gerencia diálogos
    /// </summary>
    public class NPCInteractionUI : MonoBehaviour
    {
        public static NPCInteractionUI Instance { get; private set; }
        
        [Header("UI Elements")]
        public Canvas interactionCanvas;
        public GameObject interactionPrompt;
        public Text promptText;
        public Text npcNameText;
        public GameObject dialoguePanel;
        public Text dialogueText;
        
        [Header("Settings")]
        public KeyCode interactKey = KeyCode.E;
        public float promptDistance = 5f;
        public float dialogueDisplayTime = 5f;
        
        // State
        private NPCController currentNPC;
        private bool isInDialogue;
        private float dialogueTimer;
        private Transform playerTransform;
        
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
            // Encontra o player
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerTransform = player.transform;
            }
            
            // Cria UI se não existir
            if (interactionCanvas == null)
            {
                CreateInteractionUI();
            }
            
            HideAll();
        }
        
        void Update()
        {
            if (playerTransform == null) return;
            
            // Atualiza diálogo
            if (isInDialogue)
            {
                dialogueTimer -= Time.deltaTime;
                if (dialogueTimer <= 0 || Input.GetKeyDown(interactKey))
                {
                    HideDialogue();
                }
            }
            else
            {
                // Procura NPCs próximos
                CheckNearbyNPCs();
            }
        }
        
        void CheckNearbyNPCs()
        {
            if (NPCGenerator.Instance == null) return;
            
            NPCController nearestNPC = NPCGenerator.Instance.GetNearestNPC(
                playerTransform.position, 
                promptDistance
            );
            
            if (nearestNPC != null && nearestNPC != currentNPC)
            {
                currentNPC = nearestNPC;
                ShowInteractionPrompt(nearestNPC);
            }
            else if (nearestNPC == null && currentNPC != null)
            {
                currentNPC = null;
                HideInteractionPrompt();
            }
        }
        
        void CreateInteractionUI()
        {
            // Canvas
            GameObject canvasObj = new GameObject("NPCInteractionCanvas");
            canvasObj.transform.SetParent(transform);
            interactionCanvas = canvasObj.AddComponent<Canvas>();
            interactionCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            interactionCanvas.sortingOrder = 100;
            
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            
            canvasObj.AddComponent<GraphicRaycaster>();
            
            // Prompt de interação
            interactionPrompt = CreateUIPanel("InteractionPrompt", interactionCanvas.transform, 
                new Vector2(0.5f, 0.3f), new Vector2(300, 100));
            
            // Nome do NPC
            npcNameText = CreateUIText("NPCName", interactionPrompt.transform, 
                new Vector2(0.5f, 0.7f), 24, Color.white);
            npcNameText.fontStyle = FontStyle.Bold;
            
            // Texto do prompt
            promptText = CreateUIText("PromptText", interactionPrompt.transform, 
                new Vector2(0.5f, 0.3f), 18, Color.yellow);
            promptText.text = $"Pressione [{interactKey}] para falar";
            
            // Painel de diálogo
            dialoguePanel = CreateUIPanel("DialoguePanel", interactionCanvas.transform, 
                new Vector2(0.5f, 0.2f), new Vector2(600, 150));
            
            // Texto do diálogo
            dialogueText = CreateUIText("DialogueText", dialoguePanel.transform, 
                new Vector2(0.5f, 0.5f), 20, Color.white);
            dialogueText.alignment = TextAnchor.MiddleCenter;
        }
        
        GameObject CreateUIPanel(string name, Transform parent, Vector2 anchor, Vector2 size)
        {
            GameObject panel = new GameObject(name);
            panel.transform.SetParent(parent);
            
            RectTransform rect = panel.AddComponent<RectTransform>();
            rect.anchorMin = anchor;
            rect.anchorMax = anchor;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = size;
            rect.anchoredPosition = Vector2.zero;
            
            Image bg = panel.AddComponent<Image>();
            bg.color = new Color(0, 0, 0, 0.7f);
            
            return panel;
        }
        
        Text CreateUIText(string name, Transform parent, Vector2 anchor, int fontSize, Color color)
        {
            GameObject textObj = new GameObject(name);
            textObj.transform.SetParent(parent);
            
            RectTransform rect = textObj.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(1, 1);
            rect.offsetMin = new Vector2(10, 10);
            rect.offsetMax = new Vector2(-10, -10);
            rect.anchoredPosition = Vector2.zero;
            
            Text text = textObj.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = fontSize;
            text.color = color;
            text.alignment = TextAnchor.MiddleCenter;
            
            return text;
        }
        
        public void ShowInteractionPrompt(NPCController npc)
        {
            if (interactionPrompt == null) return;
            
            interactionPrompt.SetActive(true);
            
            if (npcNameText != null)
            {
                npcNameText.text = npc.data.displayName;
                if (!string.IsNullOrEmpty(npc.data.occupation))
                {
                    npcNameText.text += $"\n<size=14><color=#aaaaaa>{npc.data.occupation}</color></size>";
                }
            }
            
            if (promptText != null)
            {
                promptText.text = $"Pressione [{interactKey}] para falar";
            }
        }
        
        public void HideInteractionPrompt()
        {
            if (interactionPrompt != null)
            {
                interactionPrompt.SetActive(false);
            }
        }
        
        public void ShowDialogue(NPCController npc, string text)
        {
            if (dialoguePanel == null) return;
            
            isInDialogue = true;
            dialogueTimer = dialogueDisplayTime;
            
            HideInteractionPrompt();
            dialoguePanel.SetActive(true);
            
            if (dialogueText != null)
            {
                dialogueText.text = $"<color=#ffcc00>{npc.data.displayName}:</color>\n{text}";
            }
        }
        
        public void HideDialogue()
        {
            isInDialogue = false;
            
            if (dialoguePanel != null)
            {
                dialoguePanel.SetActive(false);
            }
        }
        
        void HideAll()
        {
            HideInteractionPrompt();
            HideDialogue();
        }
        
        /// <summary>
        /// Inicia conversa com um NPC
        /// </summary>
        public void StartConversation(NPCController npc)
        {
            if (npc == null || npc.data == null) return;
            
            // Escolhe uma fala aleatória
            string dialogue = "";
            
            float random = Random.value;
            if (random < 0.4f && npc.data.greetings != null && npc.data.greetings.Length > 0)
            {
                dialogue = npc.data.greetings[Random.Range(0, npc.data.greetings.Length)];
            }
            else if (random < 0.8f && npc.data.gossip != null && npc.data.gossip.Length > 0)
            {
                dialogue = npc.data.gossip[Random.Range(0, npc.data.gossip.Length)];
            }
            else if (npc.data.farewells != null && npc.data.farewells.Length > 0)
            {
                dialogue = npc.data.farewells[Random.Range(0, npc.data.farewells.Length)];
            }
            
            if (!string.IsNullOrEmpty(dialogue))
            {
                ShowDialogue(npc, dialogue);
            }
        }
    }
}
