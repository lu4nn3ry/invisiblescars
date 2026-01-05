using UnityEngine;

namespace ProceduralWorld.NPCs
{
    /// <summary>
    /// Controla o comportamento de um NPC individual
    /// Gerencia movimento, rotina diária e interação
    /// </summary>
    public class NPCController : MonoBehaviour
    {
        [Header("NPC Data")]
        public NPCData data;
        public NPCState currentState = NPCState.Idle;
        public NPCRoutinePhase currentRoutine = NPCRoutinePhase.Morning;
        
        [Header("Movement")]
        public float currentSpeed;
        public Vector3 targetPosition;
        public float arrivalThreshold = 0.5f;
        public float rotationSpeed = 5f;
        
        [Header("Patrol")]
        public Vector3[] patrolPoints;
        public int currentPatrolIndex;
        public float patrolWaitTime = 3f;
        private float patrolWaitTimer;
        
        [Header("Interaction")]
        public bool isInteracting;
        public Transform interactionTarget;
        public float talkDuration = 5f;
        private float talkTimer;
        
        [Header("Visual")]
        public GameObject visualModel;
        public GameObject speechBubble;
        
        // Componentes
        private CharacterController controller;
        private Vector3 velocity;
        private float gravity = -9.81f;
        private bool isGrounded;
        
        // Referências
        private Transform playerTransform;
        private ProceduralWorld.Climate.ClimateManager climateManager;
        
        void Awake()
        {
            controller = GetComponent<CharacterController>();
            if (controller == null)
            {
                controller = gameObject.AddComponent<CharacterController>();
                controller.height = data?.height ?? 1.8f;
                controller.radius = 0.3f;
                controller.center = new Vector3(0, controller.height / 2, 0);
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
            
            // Encontra o ClimateManager para rotinas baseadas em hora
            climateManager = FindObjectOfType<ProceduralWorld.Climate.ClimateManager>();
            
            // Configura dados se não definidos
            if (data == null)
            {
                data = new NPCData(NPCType.Villager);
            }
            
            currentSpeed = data.walkSpeed;
            
            // Define posição inicial como home
            if (data.homePosition == Vector3.zero)
            {
                data.homePosition = transform.position;
            }
            
            // Cria pontos de patrulha ao redor da casa
            GeneratePatrolPoints();
            
            // Inicia com idle
            ChangeState(NPCState.Idle);
        }
        
        void Update()
        {
            // Atualiza rotina baseada na hora do dia
            UpdateRoutinePhase();
            
            // Atualiza estado atual
            UpdateCurrentState();
            
            // Aplica gravidade
            ApplyGravity();
            
            // Verifica interação com player
            CheckPlayerInteraction();
        }
        
        void UpdateRoutinePhase()
        {
            if (climateManager == null) return;
            
            float hour = climateManager.currentGameHour;
            
            NPCRoutinePhase newPhase;
            if (hour >= 6 && hour < 12)
                newPhase = NPCRoutinePhase.Morning;
            else if (hour >= 12 && hour < 18)
                newPhase = NPCRoutinePhase.Afternoon;
            else if (hour >= 18 && hour < 22)
                newPhase = NPCRoutinePhase.Evening;
            else
                newPhase = NPCRoutinePhase.Night;
            
            if (newPhase != currentRoutine)
            {
                currentRoutine = newPhase;
                OnRoutineChanged();
            }
        }
        
        void OnRoutineChanged()
        {
            switch (currentRoutine)
            {
                case NPCRoutinePhase.Morning:
                    // Acorda, vai para o trabalho ou área comum
                    if (data.workPosition != Vector3.zero && data.workStartHour <= 6)
                    {
                        SetTargetPosition(data.workPosition);
                        ChangeState(NPCState.Walking);
                    }
                    else
                    {
                        ChangeState(NPCState.Idle);
                    }
                    break;
                    
                case NPCRoutinePhase.Afternoon:
                    // Continua trabalhando ou patrulha
                    if (currentState != NPCState.Working)
                    {
                        ChangeState(NPCState.Walking);
                    }
                    break;
                    
                case NPCRoutinePhase.Evening:
                    // Volta para casa ou taverna
                    if (data.type == NPCType.Villager || data.type == NPCType.Farmer)
                    {
                        SetTargetPosition(data.homePosition);
                        ChangeState(NPCState.Walking);
                    }
                    break;
                    
                case NPCRoutinePhase.Night:
                    // Dorme em casa
                    SetTargetPosition(data.homePosition);
                    if (Vector3.Distance(transform.position, data.homePosition) < 5f)
                    {
                        ChangeState(NPCState.Sleeping);
                    }
                    else
                    {
                        ChangeState(NPCState.Walking);
                    }
                    break;
            }
        }
        
        void UpdateCurrentState()
        {
            switch (currentState)
            {
                case NPCState.Idle:
                    UpdateIdle();
                    break;
                    
                case NPCState.Walking:
                    UpdateWalking();
                    break;
                    
                case NPCState.Working:
                    UpdateWorking();
                    break;
                    
                case NPCState.Talking:
                    UpdateTalking();
                    break;
                    
                case NPCState.Sleeping:
                    // NPC fica parado dormindo
                    break;
            }
        }
        
        void UpdateIdle()
        {
            patrolWaitTimer -= Time.deltaTime;
            
            if (patrolWaitTimer <= 0)
            {
                // Decide próxima ação
                float random = Random.value;
                
                if (random < 0.5f && patrolPoints.Length > 0)
                {
                    // Vai para próximo ponto de patrulha
                    currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
                    SetTargetPosition(patrolPoints[currentPatrolIndex]);
                    ChangeState(NPCState.Walking);
                }
                else if (random < 0.7f)
                {
                    // Anda aleatoriamente perto da casa
                    Vector3 randomOffset = new Vector3(
                        Random.Range(-10f, 10f),
                        0,
                        Random.Range(-10f, 10f)
                    );
                    SetTargetPosition(data.homePosition + randomOffset);
                    ChangeState(NPCState.Walking);
                }
                else
                {
                    // Continua idle
                    patrolWaitTimer = Random.Range(2f, patrolWaitTime);
                }
            }
            
            // Olha ao redor ocasionalmente
            if (Random.value < 0.01f)
            {
                transform.Rotate(0, Random.Range(-45f, 45f), 0);
            }
        }
        
        void UpdateWalking()
        {
            if (targetPosition == Vector3.zero)
            {
                ChangeState(NPCState.Idle);
                return;
            }
            
            Vector3 direction = targetPosition - transform.position;
            direction.y = 0;
            
            float distance = direction.magnitude;
            
            if (distance < arrivalThreshold)
            {
                // Chegou ao destino
                ChangeState(NPCState.Idle);
                patrolWaitTimer = Random.Range(2f, patrolWaitTime);
                return;
            }
            
            // Move em direção ao alvo
            Vector3 moveDirection = direction.normalized;
            
            // Rotaciona suavemente
            if (moveDirection != Vector3.zero)
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
            
            // Aplica movimento
            Vector3 move = moveDirection * currentSpeed * Time.deltaTime;
            move.y = velocity.y * Time.deltaTime;
            
            if (controller != null && controller.enabled)
            {
                controller.Move(move);
            }
            else
            {
                transform.position += move;
            }
        }
        
        void UpdateWorking()
        {
            // NPC fica no local de trabalho
            // Pode ter animação de trabalho futuramente
            
            // Verifica se horário de trabalho acabou
            if (climateManager != null)
            {
                float hour = climateManager.currentGameHour;
                if (hour >= data.workEndHour || hour < data.workStartHour)
                {
                    SetTargetPosition(data.homePosition);
                    ChangeState(NPCState.Walking);
                }
            }
        }
        
        void UpdateTalking()
        {
            talkTimer -= Time.deltaTime;
            
            // Olha para o alvo da interação
            if (interactionTarget != null)
            {
                Vector3 lookDir = interactionTarget.position - transform.position;
                lookDir.y = 0;
                if (lookDir != Vector3.zero)
                {
                    Quaternion targetRot = Quaternion.LookRotation(lookDir);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, rotationSpeed * Time.deltaTime);
                }
            }
            
            if (talkTimer <= 0)
            {
                StopInteraction();
            }
        }
        
        void ApplyGravity()
        {
            if (controller != null)
            {
                isGrounded = controller.isGrounded;
            }
            else
            {
                isGrounded = Physics.Raycast(transform.position, Vector3.down, 0.3f);
            }
            
            if (isGrounded && velocity.y < 0)
            {
                velocity.y = -2f;
            }
            else
            {
                velocity.y += gravity * Time.deltaTime;
            }
        }
        
        void CheckPlayerInteraction()
        {
            if (playerTransform == null || !data.canTalk || isInteracting) return;
            
            float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);
            
            if (distanceToPlayer <= data.interactionRange)
            {
                // Player está perto - pode mostrar indicador de interação
                // Futuramente: UI de "Pressione E para falar"
            }
        }
        
        void GeneratePatrolPoints()
        {
            // Gera 3-5 pontos de patrulha ao redor da posição inicial
            int numPoints = Random.Range(3, 6);
            patrolPoints = new Vector3[numPoints];
            
            float patrolRadius = 15f;
            
            for (int i = 0; i < numPoints; i++)
            {
                float angle = i * (360f / numPoints) + Random.Range(-30f, 30f);
                float distance = Random.Range(5f, patrolRadius);
                
                Vector3 offset = Quaternion.Euler(0, angle, 0) * new Vector3(distance, 0, 0);
                patrolPoints[i] = data.homePosition + offset;
            }
        }
        
        public void ChangeState(NPCState newState)
        {
            if (currentState == newState) return;
            
            // Sai do estado atual
            OnExitState(currentState);
            
            // Entra no novo estado
            currentState = newState;
            OnEnterState(newState);
        }
        
        void OnExitState(NPCState state)
        {
            switch (state)
            {
                case NPCState.Talking:
                    isInteracting = false;
                    HideSpeechBubble();
                    break;
            }
        }
        
        void OnEnterState(NPCState state)
        {
            switch (state)
            {
                case NPCState.Idle:
                    currentSpeed = 0;
                    patrolWaitTimer = Random.Range(1f, patrolWaitTime);
                    break;
                    
                case NPCState.Walking:
                    currentSpeed = data.walkSpeed;
                    break;
                    
                case NPCState.Talking:
                    currentSpeed = 0;
                    isInteracting = true;
                    talkTimer = talkDuration;
                    break;
                    
                case NPCState.Sleeping:
                    currentSpeed = 0;
                    break;
            }
        }
        
        public void SetTargetPosition(Vector3 position)
        {
            targetPosition = position;
        }
        
        /// <summary>
        /// Inicia interação com o player
        /// </summary>
        public void StartInteraction(Transform target)
        {
            interactionTarget = target;
            ChangeState(NPCState.Talking);
            
            // Mostra diálogo
            ShowGreeting();
        }
        
        /// <summary>
        /// Para a interação
        /// </summary>
        public void StopInteraction()
        {
            interactionTarget = null;
            ChangeState(NPCState.Idle);
        }
        
        void ShowGreeting()
        {
            if (data.greetings != null && data.greetings.Length > 0)
            {
                string greeting = data.greetings[Random.Range(0, data.greetings.Length)];
                ShowSpeechBubble(greeting);
            }
        }
        
        void ShowSpeechBubble(string text)
        {
            // Cria ou mostra speech bubble
            if (speechBubble == null)
            {
                speechBubble = CreateSpeechBubble();
            }
            
            speechBubble.SetActive(true);
            
            // Atualiza texto (se tiver TextMesh)
            var textMesh = speechBubble.GetComponentInChildren<TextMesh>();
            if (textMesh != null)
            {
                textMesh.text = text;
            }
            
            Debug.Log($"[{data.displayName}]: {text}");
        }
        
        void HideSpeechBubble()
        {
            if (speechBubble != null)
            {
                speechBubble.SetActive(false);
            }
        }
        
        GameObject CreateSpeechBubble()
        {
            GameObject bubble = new GameObject("SpeechBubble");
            bubble.transform.SetParent(transform);
            bubble.transform.localPosition = new Vector3(0, data.height + 0.5f, 0);
            
            // Fundo da bolha
            GameObject background = GameObject.CreatePrimitive(PrimitiveType.Quad);
            background.name = "Background";
            background.transform.SetParent(bubble.transform);
            background.transform.localPosition = Vector3.zero;
            background.transform.localScale = new Vector3(2f, 0.6f, 1f);
            
            // Remove colisor
            var collider = background.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            
            // Material branco
            var renderer = background.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material = new Material(Shader.Find("Unlit/Color"));
                renderer.material.color = new Color(1f, 1f, 1f, 0.9f);
            }
            
            // Texto
            GameObject textObj = new GameObject("Text");
            textObj.transform.SetParent(bubble.transform);
            textObj.transform.localPosition = new Vector3(0, 0, -0.01f);
            
            var textMesh = textObj.AddComponent<TextMesh>();
            textMesh.fontSize = 24;
            textMesh.characterSize = 0.05f;
            textMesh.anchor = TextAnchor.MiddleCenter;
            textMesh.alignment = TextAlignment.Center;
            textMesh.color = Color.black;
            textMesh.text = "";
            
            // Billboard - sempre olha para câmera
            bubble.AddComponent<BillboardText>();
            
            return bubble;
        }
        
        /// <summary>
        /// Retorna uma fala de gossip aleatória
        /// </summary>
        public string GetRandomGossip()
        {
            if (data.gossip != null && data.gossip.Length > 0)
            {
                return data.gossip[Random.Range(0, data.gossip.Length)];
            }
            return "...";
        }
        
        void OnDrawGizmosSelected()
        {
            // Mostra área de interação
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, data?.interactionRange ?? 3f);
            
            // Mostra pontos de patrulha
            if (patrolPoints != null)
            {
                Gizmos.color = Color.blue;
                foreach (var point in patrolPoints)
                {
                    Gizmos.DrawSphere(point, 0.3f);
                }
            }
            
            // Linha para o target
            if (targetPosition != Vector3.zero)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawLine(transform.position, targetPosition);
            }
        }
    }
    
    /// <summary>
    /// Componente para fazer objetos sempre olharem para a câmera
    /// </summary>
    public class BillboardText : MonoBehaviour
    {
        void LateUpdate()
        {
            Camera cam = Camera.main;
            if (cam != null)
            {
                transform.LookAt(transform.position + cam.transform.rotation * Vector3.forward,
                                 cam.transform.rotation * Vector3.up);
            }
        }
    }
}
