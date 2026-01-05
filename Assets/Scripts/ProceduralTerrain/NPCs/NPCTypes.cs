using UnityEngine;
using ProceduralWorld.Buildings;

namespace ProceduralWorld.NPCs
{
    /// <summary>
    /// Tipos de NPCs que podem ser gerados
    /// </summary>
    public enum NPCType
    {
        // Moradores comuns
        Villager,           // Aldeão genérico
        Farmer,             // Fazendeiro
        Merchant,           // Comerciante
        Innkeeper,          // Estalajadeiro
        Blacksmith,         // Ferreiro
        Baker,              // Padeiro
        Apothecary,         // Boticário
        
        // Religiosos
        Priest,             // Padre/Sacerdote
        Monk,               // Monge
        
        // Autoridades
        Guard,              // Guarda
        Soldier,            // Soldado
        Captain,            // Capitão
        Noble,              // Nobre
        Mayor,              // Prefeito
        
        // Viajantes
        Traveler,           // Viajante
        Bard,               // Bardo
        
        // Crianças
        Child,              // Criança
        
        // Especiais
        Elder,              // Ancião/Sábio
        Librarian           // Bibliotecário
    }
    
    /// <summary>
    /// Estado atual do NPC
    /// </summary>
    public enum NPCState
    {
        Idle,               // Parado
        Walking,            // Andando
        Working,            // Trabalhando
        Talking,            // Conversando
        Sleeping,           // Dormindo
        Eating,             // Comendo
        Shopping            // Fazendo compras
    }
    
    /// <summary>
    /// Rotina diária do NPC
    /// </summary>
    public enum NPCRoutinePhase
    {
        Morning,            // 6h-12h
        Afternoon,          // 12h-18h
        Evening,            // 18h-22h
        Night               // 22h-6h
    }
    
    /// <summary>
    /// Dados de um NPC
    /// </summary>
    [System.Serializable]
    public class NPCData
    {
        public NPCType type;
        public string displayName;
        public string occupation;
        
        [Header("Aparência")]
        public Color skinColor = new Color(0.9f, 0.75f, 0.65f);
        public Color clothesColor = new Color(0.4f, 0.35f, 0.3f);
        public Color hairColor = new Color(0.3f, 0.2f, 0.15f);
        public float height = 1.8f;
        public bool isMale = true;
        
        [Header("Comportamento")]
        public float walkSpeed = 2f;
        public float interactionRange = 3f;
        public float visionRange = 15f;
        public bool canTalk = true;
        public bool isHostile = false;
        
        [Header("Rotina")]
        public Vector3 homePosition;
        public Vector3 workPosition;
        public float workStartHour = 8f;
        public float workEndHour = 18f;
        
        [Header("Diálogo")]
        public string[] greetings;
        public string[] farewells;
        public string[] gossip;
        
        public NPCData(NPCType npcType)
        {
            type = npcType;
            SetDefaults();
        }
        
        void SetDefaults()
        {
            switch (type)
            {
                case NPCType.Villager:
                    displayName = "Aldeão";
                    occupation = "Morador";
                    clothesColor = new Color(0.5f, 0.4f, 0.3f);
                    greetings = new[] { "Olá, viajante!", "Bom dia!", "Bem-vindo à nossa vila!" };
                    farewells = new[] { "Até mais!", "Vá com cuidado!", "Volte sempre!" };
                    gossip = new[] { "Ouvi dizer que há monstros nas montanhas...", "O comerciante tem produtos novos!" };
                    break;
                    
                case NPCType.Farmer:
                    displayName = "Fazendeiro";
                    occupation = "Agricultor";
                    clothesColor = new Color(0.45f, 0.35f, 0.2f);
                    walkSpeed = 1.8f;
                    workStartHour = 5f;
                    workEndHour = 19f;
                    greetings = new[] { "Ei, precisa de algo?", "A colheita está boa este ano!" };
                    farewells = new[] { "Tenho que voltar ao campo.", "Bom trabalho!" };
                    gossip = new[] { "As chuvas têm sido boas.", "O moinho precisa de reparos." };
                    break;
                    
                case NPCType.Merchant:
                    displayName = "Comerciante";
                    occupation = "Vendedor";
                    clothesColor = new Color(0.6f, 0.5f, 0.3f);
                    workStartHour = 9f;
                    workEndHour = 20f;
                    greetings = new[] { "Venha ver minhas mercadorias!", "Preços justos para todos!", "O que procura?" };
                    farewells = new[] { "Obrigado pela preferência!", "Volte quando precisar!" };
                    gossip = new[] { "Chegou um carregamento do leste.", "Os preços do ferro subiram." };
                    break;
                    
                case NPCType.Innkeeper:
                    displayName = "Estalajadeiro";
                    occupation = "Dono da Estalagem";
                    clothesColor = new Color(0.7f, 0.5f, 0.3f);
                    workStartHour = 10f;
                    workEndHour = 2f; // Trabalha até tarde
                    greetings = new[] { "Bem-vindo à minha estalagem!", "Precisa de um quarto?", "Temos o melhor hidromel!" };
                    farewells = new[] { "Durma bem!", "Volte para mais uma caneca!" };
                    gossip = new[] { "Ontem passou um viajante estranho...", "Há rumores de aventureiros na região." };
                    break;
                    
                case NPCType.Blacksmith:
                    displayName = "Ferreiro";
                    occupation = "Ferreiro";
                    clothesColor = new Color(0.3f, 0.25f, 0.2f);
                    height = 1.9f;
                    isMale = true;
                    workStartHour = 6f;
                    workEndHour = 18f;
                    greetings = new[] { "Precisa de uma arma?", "Forjo o melhor aço!", "O que deseja encomendar?" };
                    farewells = new[] { "Volte quando precisar de reparos.", "O aço é meu ofício!" };
                    gossip = new[] { "O minério está cada vez mais escasso.", "Guardas encomendaram novas espadas." };
                    break;
                    
                case NPCType.Priest:
                    displayName = "Sacerdote";
                    occupation = "Clérigo";
                    clothesColor = new Color(0.9f, 0.9f, 0.85f);
                    walkSpeed = 1.5f;
                    greetings = new[] { "Que a luz guie seu caminho.", "Precisa de bênçãos?", "A fé nos protege." };
                    farewells = new[] { "Vá em paz.", "Que os deuses o abençoem." };
                    gossip = new[] { "Houve um milagre na fonte.", "Os fiéis estão preocupados." };
                    break;
                    
                case NPCType.Guard:
                    displayName = "Guarda";
                    occupation = "Guarda da Vila";
                    clothesColor = new Color(0.4f, 0.4f, 0.5f);
                    height = 1.85f;
                    isMale = true;
                    walkSpeed = 2.5f;
                    greetings = new[] { "Circulando, cidadão.", "Algum problema?", "Mantenha a ordem!" };
                    farewells = new[] { "Fique longe de confusão.", "Estou de olho." };
                    gossip = new[] { "Houve relatos de bandidos na estrada.", "O capitão está nervoso ultimamente." };
                    break;
                    
                case NPCType.Child:
                    displayName = "Criança";
                    occupation = "";
                    clothesColor = new Color(0.6f, 0.7f, 0.5f);
                    height = 1.2f;
                    walkSpeed = 3f;
                    workStartHour = 0f;
                    workEndHour = 0f;
                    greetings = new[] { "Oi!", "Você é um aventureiro?!", "Quer brincar?" };
                    farewells = new[] { "Tchau!", "Mamãe está chamando!" };
                    gossip = new[] { "Eu vi um monstro no rio!", "O padeiro dá doces às vezes!" };
                    break;
                    
                case NPCType.Elder:
                    displayName = "Ancião";
                    occupation = "Sábio da Vila";
                    clothesColor = new Color(0.5f, 0.45f, 0.5f);
                    hairColor = new Color(0.8f, 0.8f, 0.8f);
                    height = 1.7f;
                    walkSpeed = 1.2f;
                    greetings = new[] { "Ah, um visitante...", "A sabedoria vem com a experiência.", "Sente-se, jovem." };
                    farewells = new[] { "Lembre-se de minhas palavras.", "Os antigos conheciam segredos..." };
                    gossip = new[] { "Há muito tempo, esta terra era diferente...", "As antigas ruínas guardam mistérios." };
                    break;
                    
                case NPCType.Librarian:
                    displayName = "Bibliotecário";
                    occupation = "Guardião do Conhecimento";
                    clothesColor = new Color(0.4f, 0.3f, 0.5f);
                    walkSpeed = 1.5f;
                    workStartHour = 8f;
                    workEndHour = 20f;
                    greetings = new[] { "Silêncio na biblioteca.", "Procura algum livro?", "O conhecimento é poder." };
                    farewells = new[] { "Devolva os livros no prazo.", "Boa leitura!" };
                    gossip = new[] { "Encontrei um manuscrito antigo.", "Há textos proibidos no subsolo." };
                    break;
                    
                case NPCType.Bard:
                    displayName = "Bardo";
                    occupation = "Músico e Contador de Histórias";
                    clothesColor = new Color(0.7f, 0.4f, 0.5f);
                    walkSpeed = 2.2f;
                    greetings = new[] { "Uma canção para o viajante!", "Quer ouvir uma história?", "Trago notícias de terras distantes!" };
                    farewells = new[] { "Que a música guie seus passos!", "Até a próxima canção!" };
                    gossip = new[] { "Cantam sobre um herói no norte.", "Há lendas sobre este lugar..." };
                    break;
                    
                case NPCType.Noble:
                    displayName = "Nobre";
                    occupation = "Aristocrata";
                    clothesColor = new Color(0.6f, 0.3f, 0.4f);
                    height = 1.8f;
                    walkSpeed = 1.8f;
                    greetings = new[] { "Hm? O que deseja, plebeu?", "Espero que tenha bons modos.", "Não tome muito meu tempo." };
                    farewells = new[] { "Pode se retirar.", "Tenho assuntos a tratar." };
                    gossip = new[] { "A política está complicada.", "Os impostos precisam aumentar." };
                    break;
                    
                default:
                    displayName = type.ToString();
                    occupation = "Desconhecido";
                    greetings = new[] { "Olá." };
                    farewells = new[] { "Adeus." };
                    gossip = new[] { "..." };
                    break;
            }
        }
        
        /// <summary>
        /// Gera um nome aleatório para o NPC
        /// </summary>
        public void GenerateRandomName(int seed)
        {
            Random.InitState(seed);
            
            string[] maleNames = { "João", "Pedro", "Miguel", "Carlos", "Antonio", "Francisco", "José", "Manoel", 
                                   "Lucas", "Rafael", "Guilherme", "Fernando", "Ricardo", "André", "Bernardo" };
            string[] femaleNames = { "Maria", "Ana", "Joana", "Isabel", "Clara", "Rosa", "Lucia", "Teresa",
                                    "Beatriz", "Gabriela", "Laura", "Sofia", "Helena", "Juliana", "Mariana" };
            string[] surnames = { "Silva", "Santos", "Oliveira", "Costa", "Pereira", "Ferreira", "Rodrigues",
                                 "Almeida", "Nascimento", "Lima", "Araújo", "Ribeiro", "Carvalho", "Gomes" };
            
            string firstName = isMale ? maleNames[Random.Range(0, maleNames.Length)] 
                                      : femaleNames[Random.Range(0, femaleNames.Length)];
            string surname = surnames[Random.Range(0, surnames.Length)];
            
            displayName = $"{firstName} {surname}";
        }
        
        /// <summary>
        /// Randomiza aparência do NPC
        /// </summary>
        public void RandomizeAppearance(int seed)
        {
            Random.InitState(seed);
            
            // Variação na cor da pele
            float skinVariation = Random.Range(-0.15f, 0.15f);
            skinColor = new Color(
                Mathf.Clamp01(skinColor.r + skinVariation),
                Mathf.Clamp01(skinColor.g + skinVariation * 0.8f),
                Mathf.Clamp01(skinColor.b + skinVariation * 0.6f)
            );
            
            // Variação na cor do cabelo
            hairColor = Random.value > 0.7f 
                ? new Color(0.8f, 0.7f, 0.5f)  // Loiro
                : Random.value > 0.5f 
                    ? new Color(0.4f, 0.25f, 0.15f)  // Castanho
                    : new Color(0.15f, 0.1f, 0.1f);  // Preto
                    
            // Variação na altura
            height += Random.Range(-0.15f, 0.15f);
            
            // 50% chance de ser mulher
            if (type != NPCType.Guard && type != NPCType.Soldier && type != NPCType.Captain)
            {
                isMale = Random.value > 0.5f;
            }
        }
    }
    
    /// <summary>
    /// Mapeamento de tipos de edifícios para tipos de NPCs
    /// </summary>
    public static class NPCBuildingMapping
    {
        /// <summary>
        /// Retorna tipos de NPCs apropriados para um tipo de edifício
        /// </summary>
        public static NPCType[] GetNPCTypesForBuilding(BuildingType buildingType)
        {
            switch (buildingType)
            {
                case BuildingType.SmallHouse:
                case BuildingType.MediumHouse:
                case BuildingType.LargeHouse:
                case BuildingType.Cottage:
                    return new[] { NPCType.Villager, NPCType.Farmer, NPCType.Child };
                    
                case BuildingType.Mansion:
                    return new[] { NPCType.Noble, NPCType.Villager };
                    
                case BuildingType.Hut:
                case BuildingType.Cabin:
                    return new[] { NPCType.Villager, NPCType.Farmer, NPCType.Elder };
                    
                case BuildingType.Shop:
                case BuildingType.Market:
                    return new[] { NPCType.Merchant };
                    
                case BuildingType.Inn:
                case BuildingType.Tavern:
                    return new[] { NPCType.Innkeeper, NPCType.Bard, NPCType.Traveler };
                    
                case BuildingType.Blacksmith:
                    return new[] { NPCType.Blacksmith };
                    
                case BuildingType.Bakery:
                    return new[] { NPCType.Villager };
                    
                case BuildingType.Apothecary:
                    return new[] { NPCType.Apothecary };
                    
                case BuildingType.Church:
                case BuildingType.Temple:
                case BuildingType.Cathedral:
                    return new[] { NPCType.Priest, NPCType.Monk };
                    
                case BuildingType.Monastery:
                    return new[] { NPCType.Monk, NPCType.Priest };
                    
                case BuildingType.TownHall:
                case BuildingType.Courthouse:
                    return new[] { NPCType.Mayor, NPCType.Noble };
                    
                case BuildingType.Barracks:
                    return new[] { NPCType.Soldier, NPCType.Captain };
                    
                case BuildingType.WatchTower:
                    return new[] { NPCType.Guard, NPCType.Soldier };
                    
                case BuildingType.Library:
                case BuildingType.Academy:
                    return new[] { NPCType.Librarian, NPCType.Elder };
                    
                case BuildingType.Barn:
                case BuildingType.Silo:
                case BuildingType.Stable:
                case BuildingType.Windmill:
                case BuildingType.WaterMill:
                    return new[] { NPCType.Farmer };
                    
                default:
                    return new[] { NPCType.Villager };
            }
        }
        
        /// <summary>
        /// Retorna quantos NPCs devem ser gerados para um tipo de edifício
        /// </summary>
        public static (int min, int max) GetNPCCountForBuilding(BuildingType buildingType)
        {
            switch (buildingType)
            {
                case BuildingType.SmallHouse:
                case BuildingType.Hut:
                case BuildingType.Cabin:
                    return (1, 2);
                    
                case BuildingType.MediumHouse:
                case BuildingType.Cottage:
                    return (2, 4);
                    
                case BuildingType.LargeHouse:
                case BuildingType.Mansion:
                    return (3, 6);
                    
                case BuildingType.Shop:
                case BuildingType.Blacksmith:
                case BuildingType.Bakery:
                case BuildingType.Apothecary:
                    return (1, 2);
                    
                case BuildingType.Inn:
                case BuildingType.Tavern:
                    return (2, 5);
                    
                case BuildingType.Market:
                    return (3, 8);
                    
                case BuildingType.Church:
                case BuildingType.Temple:
                    return (1, 3);
                    
                case BuildingType.Cathedral:
                case BuildingType.Monastery:
                    return (3, 8);
                    
                case BuildingType.TownHall:
                    return (2, 5);
                    
                case BuildingType.Barracks:
                    return (4, 10);
                    
                case BuildingType.WatchTower:
                    return (1, 2);
                    
                case BuildingType.Library:
                case BuildingType.Academy:
                    return (1, 4);
                    
                case BuildingType.Barn:
                case BuildingType.Stable:
                case BuildingType.Windmill:
                    return (1, 2);
                    
                default:
                    return (0, 1);
            }
        }
    }
}
