using UnityEngine;
using UnityEngine.Networking;
using System;
using System.Collections;
using System.Text;

namespace InvisibleScars.AI
{
    /// <summary>
    /// Cliente para comunicação com Ollama LLM local
    /// Usa o modelo gemma3:1b para gerar diálogos de NPCs
    /// </summary>
    public class OllamaClient : MonoBehaviour
    {
        public static OllamaClient Instance { get; private set; }

        [Header("Ollama Settings")]
        public string ollamaUrl = "http://localhost:11434/api/generate";
        public string modelName = "gemma3:1b";
        public float timeout = 30f;
        public bool useStreaming = false;

        [Header("Debug")]
        public bool debugMode = true;
        public bool useFallbackOnError = true;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// Gera uma resposta do LLM de forma assíncrona
        /// </summary>
        public void GenerateResponse(string prompt, string systemPrompt, Action<string> onComplete, Action<string> onError = null)
        {
            StartCoroutine(GenerateResponseCoroutine(prompt, systemPrompt, onComplete, onError));
        }

        /// <summary>
        /// Gera diálogo de NPC baseado no contexto
        /// </summary>
        public void GenerateNPCDialogue(NPCContext context, Action<string> onComplete, Action<string> onError = null)
        {
            string systemPrompt = BuildNPCSystemPrompt(context);
            string userPrompt = BuildNPCUserPrompt(context);

            if (debugMode)
            {
                Debug.Log($"[OllamaClient] Gerando diálogo para {context.npcName} ({context.shopType})");
            }

            GenerateResponse(userPrompt, systemPrompt, onComplete, onError);
        }

        private string BuildNPCSystemPrompt(NPCContext context)
        {
            string personality = GetPersonalityDescription(context.personality);
            string shopDesc = GetShopDescription(context.shopType);

            return $@"Você é um NPC chamado {context.npcName} em um jogo de RPG/Visual Novel. 
Você é um(a) {shopDesc}.
Sua personalidade: {personality}
Localização: {context.location}
Idioma: Português brasileiro, medieval/fantasia.
Regras:
- Responda em 1-3 frases curtas
- Use linguagem de fantasia medieval
- Seja memorável e único
- Mencione seus produtos quando apropriado
- Não quebre a imersão";
        }

        private string BuildNPCUserPrompt(NPCContext context)
        {
            string situation = context.situation switch
            {
                NPCInteraction.Greeting => "O jogador acabou de se aproximar da sua loja. Cumprimente-o.",
                NPCInteraction.Browsing => "O jogador está olhando seus produtos. Ofereça ajuda ou destaque algo.",
                NPCInteraction.Buying => $"O jogador quer comprar: {context.itemName}. Confirme a venda.",
                NPCInteraction.Selling => $"O jogador quer vender: {context.itemName}. Avalie o item.",
                NPCInteraction.Haggling => "O jogador está tentando negociar o preço. Responda.",
                NPCInteraction.NoMoney => "O jogador não tem dinheiro suficiente. Informe educadamente.",
                NPCInteraction.Thanks => "O jogador agradeceu pela compra. Despeça-se.",
                NPCInteraction.Gossip => "O jogador quer saber de fofocas ou pistas. Conte algo interessante.",
                NPCInteraction.Quest => "O jogador pergunta se você tem alguma missão ou pedido.",
                _ => "Responda ao jogador de forma natural."
            };

            return situation;
        }

        private string GetPersonalityDescription(NPCPersonality personality)
        {
            return personality switch
            {
                NPCPersonality.Friendly => "Amigável e acolhedor, sempre com um sorriso",
                NPCPersonality.Grumpy => "Rabugento mas com bom coração, reclama de tudo",
                NPCPersonality.Mysterious => "Misterioso, fala em enigmas, sabe mais do que aparenta",
                NPCPersonality.Cheerful => "Extremamente alegre e entusiasmado",
                NPCPersonality.Wise => "Sábio e calmo, oferece conselhos",
                NPCPersonality.Greedy => "Ganancioso, sempre tentando lucrar mais",
                NPCPersonality.Shy => "Tímido e reservado, fala pouco",
                NPCPersonality.Boastful => "Orgulhoso, sempre se gabando de suas mercadorias",
                _ => "Personalidade equilibrada e profissional"
            };
        }

        private string GetShopDescription(ShopType shopType)
        {
            return shopType switch
            {
                ShopType.Weapons => "ferreiro e vendedor de armas",
                ShopType.Armor => "armeiro especializado em proteções",
                ShopType.Clothing => "alfaiate e vendedor de roupas",
                ShopType.Potions => "alquimista e curandeiro",
                ShopType.Clues => "informante e vendedor de mapas e pistas",
                ShopType.General => "comerciante geral",
                ShopType.Magic => "mago vendedor de itens mágicos",
                ShopType.Food => "cozinheiro e vendedor de comida",
                _ => "comerciante"
            };
        }

        private IEnumerator GenerateResponseCoroutine(string prompt, string systemPrompt, Action<string> onComplete, Action<string> onError)
        {
            OllamaRequest request = new OllamaRequest
            {
                model = modelName,
                prompt = prompt,
                system = systemPrompt,
                stream = useStreaming,
                options = new OllamaOptions
                {
                    temperature = 0.8f,
                    top_p = 0.9f,
                    num_predict = 150
                }
            };

            string jsonBody = JsonUtility.ToJson(request);
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonBody);

            using (UnityWebRequest webRequest = new UnityWebRequest(ollamaUrl, "POST"))
            {
                webRequest.uploadHandler = new UploadHandlerRaw(bodyRaw);
                webRequest.downloadHandler = new DownloadHandlerBuffer();
                webRequest.SetRequestHeader("Content-Type", "application/json");
                webRequest.timeout = (int)timeout;

                if (debugMode)
                {
                    Debug.Log($"[OllamaClient] Enviando request para {ollamaUrl}");
                }

                yield return webRequest.SendWebRequest();

                if (webRequest.result == UnityWebRequest.Result.Success)
                {
                    try
                    {
                        string responseText = webRequest.downloadHandler.text;
                        OllamaResponse response = JsonUtility.FromJson<OllamaResponse>(responseText);

                        if (debugMode)
                        {
                            Debug.Log($"[OllamaClient] Resposta recebida: {response.response}");
                        }

                        onComplete?.Invoke(response.response);
                    }
                    catch (Exception e)
                    {
                        Debug.LogError($"[OllamaClient] Erro ao parsear resposta: {e.Message}");
                        HandleError(onComplete, onError, "Erro ao processar resposta");
                    }
                }
                else
                {
                    string error = $"Erro HTTP: {webRequest.error}";
                    Debug.LogError($"[OllamaClient] {error}");
                    HandleError(onComplete, onError, error);
                }
            }
        }

        private void HandleError(Action<string> onComplete, Action<string> onError, string error)
        {
            if (useFallbackOnError)
            {
                string fallback = GetFallbackDialogue();
                onComplete?.Invoke(fallback);
            }
            else
            {
                onError?.Invoke(error);
            }
        }

        private string GetFallbackDialogue()
        {
            string[] fallbacks = new string[]
            {
                "Bem-vindo à minha humilde loja, viajante!",
                "Olhe à vontade, temos as melhores mercadorias da região!",
                "Posso ajudá-lo em algo, aventureiro?",
                "Produtos de qualidade por preços justos!",
                "Hmm, você parece alguém de bom gosto. Veja isto!",
                "Os tempos estão difíceis, mas sempre tenho algo especial...",
                "Ah, mais um herói em busca de equipamento? Veio ao lugar certo!"
            };

            return fallbacks[UnityEngine.Random.Range(0, fallbacks.Length)];
        }

        /// <summary>
        /// Testa a conexão com o Ollama
        /// </summary>
        public void TestConnection(Action<bool> callback)
        {
            StartCoroutine(TestConnectionCoroutine(callback));
        }

        private IEnumerator TestConnectionCoroutine(Action<bool> callback)
        {
            using (UnityWebRequest webRequest = UnityWebRequest.Get(ollamaUrl.Replace("/api/generate", "/api/tags")))
            {
                webRequest.timeout = 5;
                yield return webRequest.SendWebRequest();
                callback?.Invoke(webRequest.result == UnityWebRequest.Result.Success);
            }
        }
    }

    #region Data Classes

    [Serializable]
    public class OllamaRequest
    {
        public string model;
        public string prompt;
        public string system;
        public bool stream;
        public OllamaOptions options;
    }

    [Serializable]
    public class OllamaOptions
    {
        public float temperature;
        public float top_p;
        public int num_predict;
    }

    [Serializable]
    public class OllamaResponse
    {
        public string model;
        public string response;
        public bool done;
    }

    /// <summary>
    /// Contexto do NPC para geração de diálogos
    /// </summary>
    [Serializable]
    public class NPCContext
    {
        public string npcName;
        public ShopType shopType;
        public NPCPersonality personality;
        public NPCInteraction situation;
        public string location;
        public string itemName;
        public int playerGold;
        public int itemPrice;
    }

    public enum ShopType
    {
        Weapons,    // Armas
        Armor,      // Armaduras
        Clothing,   // Roupas
        Potions,    // Poções/Cura
        Clues,      // Pistas/Informações
        General,    // Geral
        Magic,      // Magia
        Food        // Comida
    }

    public enum NPCPersonality
    {
        Friendly,
        Grumpy,
        Mysterious,
        Cheerful,
        Wise,
        Greedy,
        Shy,
        Boastful
    }

    public enum NPCInteraction
    {
        Greeting,
        Browsing,
        Buying,
        Selling,
        Haggling,
        NoMoney,
        Thanks,
        Gossip,
        Quest,
        Farewell,
        Hostile,      // NPC foi atacado
        Dying,        // NPC está morrendo
        Begging       // NPC implora por vida
    }

    #endregion
}
