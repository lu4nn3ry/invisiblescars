# Sistema de NPCs - InvisibleScars

## Visão Geral

O sistema de NPCs permite a geração procedural de personagens não-jogáveis nas casas e edifícios do mundo 3D. Os NPCs têm rotinas diárias, podem interagir com o jogador e adicionam vida às vilas e cidades geradas.

## Componentes

### NPCTypes.cs
Define os tipos de NPCs e seus dados:

- **NPCType**: Enum com todos os tipos de NPCs (Villager, Farmer, Merchant, Guard, etc.)
- **NPCState**: Estados do NPC (Idle, Walking, Working, Talking, Sleeping)
- **NPCRoutinePhase**: Fases do dia (Morning, Afternoon, Evening, Night)
- **NPCData**: Classe com todos os dados do NPC (aparência, comportamento, diálogos)
- **NPCBuildingMapping**: Mapeamento de tipos de edifícios para NPCs apropriados

### NPCController.cs
Controla o comportamento individual de cada NPC:

- Movimento e patrulha
- Rotinas baseadas na hora do dia
- Interação com o jogador
- Sistema de estados
- Speech bubbles para diálogos

### NPCGenerator.cs
Gerencia a geração e spawning de NPCs:

- Geração automática de NPCs em edifícios
- Detecção de tipo de edifício pelo nome
- Criação visual procedural dos NPCs
- Gerenciamento de NPCs ativos
- Limpeza de NPCs distantes

### NPCInteractionUI.cs
Interface de usuário para interações:

- Prompt de interação quando perto de NPCs
- Painel de diálogo com falas
- Nome e ocupação do NPC

## Tipos de NPCs

| Tipo | Ocupação | Encontrado em |
|------|----------|---------------|
| Villager | Morador | Casas |
| Farmer | Agricultor | Celeiros, Moinhos |
| Merchant | Vendedor | Lojas |
| Innkeeper | Estalajadeiro | Estalagens, Tavernas |
| Blacksmith | Ferreiro | Ferrarias |
| Priest | Clérigo | Igrejas, Templos |
| Guard | Guarda | Torres de Vigia |
| Child | Criança | Casas |
| Elder | Sábio | Casas, Bibliotecas |
| Librarian | Bibliotecário | Bibliotecas |
| Bard | Músico | Tavernas |
| Noble | Aristocrata | Mansões |

## Mapeamento Edifício → NPC

```
SmallHouse, MediumHouse, LargeHouse → Villager, Farmer, Child
Mansion → Noble, Villager
Shop, Market → Merchant
Inn, Tavern → Innkeeper, Bard, Traveler
Blacksmith → Blacksmith
Church, Temple → Priest, Monk
WatchTower → Guard, Soldier
Library → Librarian, Elder
Barracks → Soldier, Captain
```

## Uso

### Configuração Automática
O sistema é configurado automaticamente pelo `Start3DProceduralSetup.cs`:

```csharp
[Header("World Systems")]
public bool enableNPCs = true;  // Ativa/desativa NPCs
```

### Geração Manual
```csharp
// Gera NPCs para um edifício específico
NPCGenerator.Instance.GenerateNPCsForBuilding(buildingGameObject);

// Cria um NPC específico
GameObject npc = NPCGenerator.Instance.CreateNPC(NPCType.Merchant, position);
```

### Interação
```csharp
// Obtém NPC mais próximo
NPCController npc = NPCGenerator.Instance.GetNearestNPC(position, maxDistance);

// Inicia conversa
npc.StartInteraction(playerTransform);
```

## Rotinas Diárias

Os NPCs seguem rotinas baseadas na hora do dia (ClimateManager):

- **Morning (6h-12h)**: Vão para o trabalho ou área comum
- **Afternoon (12h-18h)**: Continuam trabalhando ou patrulham
- **Evening (18h-22h)**: Voltam para casa ou vão à taverna
- **Night (22h-6h)**: Dormem em casa

## Diálogos

Cada tipo de NPC tem diálogos únicos:

```csharp
// Cumprimentos
npc.data.greetings  // ["Olá!", "Bom dia!", ...]

// Despedidas
npc.data.farewells  // ["Até mais!", "Vá com cuidado!", ...]

// Fofocas/Informações
npc.data.gossip     // ["Ouvi dizer que...", "Há rumores...", ...]
```

## Aparência

Os NPCs são gerados com aparência procedural:

- **Corpo**: Cápsula com cor das roupas
- **Cabeça**: Esfera com cor da pele
- **Cabelo**: Cubo com variação de cor (loiro, castanho, preto)
- **Braços e Pernas**: Cápsulas
- **Tag de nome**: TextMesh flutuante com billboard

### Randomização
```csharp
npc.data.GenerateRandomName(seed);      // Nome aleatório português
npc.data.RandomizeAppearance(seed);     // Varia cor de pele, cabelo, altura
```

## Configurações

### NPCGenerator
```csharp
public int maxNPCsInWorld = 100;        // Limite de NPCs no mundo
public int maxNPCsPerBuilding = 6;      // Máximo por edifício
public float generationRadius = 100f;   // Raio de geração ao redor do player
public float checkInterval = 2f;        // Intervalo de verificação
```

### NPCController
```csharp
public float walkSpeed = 2f;            // Velocidade de caminhada
public float interactionRange = 3f;     // Raio de interação
public float patrolWaitTime = 3f;       // Tempo de espera na patrulha
```

## Integração com Outros Sistemas

- **ClimateManager**: Rotinas baseadas na hora do dia
- **BuildingGenerator**: Detecta tipo de edifício para spawn
- **StarterVillageGenerator**: Gera NPCs na vila inicial
- **DynamicSettlementGenerator**: Gera NPCs em vilas dinâmicas
- **EllysaPlayerController**: Interação do jogador com NPCs
