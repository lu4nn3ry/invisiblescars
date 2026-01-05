# Sistema de NPCs de Loja com Diálogos LLM

## Visão Geral

Sistema completo de NPCs comerciantes com diálogos gerados dinamicamente por LLM (Ollama Gemma3:1b). Inclui vendedores de armas, armaduras, roupas, poções e pistas.

## Arquitetura

```
Assets/Scripts/
├── AI/
│   └── OllamaClient.cs          # Cliente para comunicação com Ollama LLM
├── Inventory/
│   ├── InventorySystem.cs       # Sistema de inventário do jogador
│   └── ItemDatabase.cs          # Database de todos os itens
├── NPCs/
│   ├── NPCShopkeeper.cs         # Classe base para vendedores
│   ├── SpecializedShopkeepers.cs # Vendedores especializados
│   └── NPCShopSpawner.cs        # Spawner de NPCs em assentamentos
├── Player/
│   └── PlayerNPCInteraction.cs  # Sistema de interação do jogador
├── UI/
│   └── ShopUI.cs                # Interface de loja
└── NPCShopSystemSetup.cs        # Setup inicial do sistema
```

## Requisitos

### Ollama (para diálogos LLM)

1. Instale Ollama: https://ollama.ai
2. Baixe o modelo Gemma 3 1B:
```bash
ollama pull gemma3:1b
```
3. Inicie o Ollama:
```bash
ollama serve
```

**Nota:** O sistema funciona mesmo sem Ollama, usando diálogos fallback pré-definidos.

## Como Usar

### Setup Básico

1. Adicione `NPCShopSystemSetup` a um GameObject na cena `start3d.unity`
2. Configure as opções:
   - `ollamaUrl`: URL do servidor Ollama (padrão: `http://localhost:11434/api/generate`)
   - `modelName`: Modelo LLM (padrão: `gemma3:1b`)
   - `spawnTestNPCs`: Spawna NPCs de teste automaticamente

### Interação com NPCs

- **Tecla E**: Interagir com NPC próximo
- **Tab**: Alternar entre Comprar/Vender
- **ESC**: Fechar loja
- **Botão Fofoca**: NPC conta rumores/pistas
- **Botão Missão**: NPC oferece quest (se disponível)

## Tipos de NPC

### 1. Ferreiro (BlacksmithNPC)
- **Vende:** Espadas, machados, arcos, adagas
- **Visual:** Avental de couro, bigorna, forja
- **Personalidade:** Geralmente rabugento ou orgulhoso

### 2. Armeiro (ArmorerNPC)
- **Vende:** Elmos, peitorais, grevas, escudos
- **Visual:** Armadura de exibição, aspecto militar
- **Personalidade:** Sábio ou orgulhoso

### 3. Alfaiate (TailorNPC)
- **Vende:** Roupas, vestidos, capas, chapéus
- **Visual:** Óculos, fita métrica
- **Personalidade:** Alegre ou tímido

### 4. Alquimista (AlchemistNPC)
- **Vende:** Poções de vida, mana, antídotos, bandagens
- **Visual:** Chapéu pontudo, caldeirão borbulhante
- **Personalidade:** Misterioso ou sábio

### 5. Informante (InformantNPC)
- **Vende:** Mapas, cartas, pistas, chaves
- **Visual:** Capuz, ambiente sombrio
- **Personalidade:** Sempre misterioso
- **Preços:** 50% mais caros

## Sistema de Itens

### Raridades
- **Comum (Branco):** Itens básicos
- **Incomum (Verde):** Qualidade melhorada
- **Raro (Azul):** Itens especiais
- **Épico (Roxo):** Muito raros, stats altos
- **Lendário (Dourado):** Únicos, história especial

### Exemplos de Itens

#### Armas
- Espada de Ferro (Comum, 50g, +10 dano)
- Espada de Prata (Raro, 400g, +25 dano)
- Lâmina de Ellysa (Lendário, 2000g, +50 dano) - Exclusivo Mia

#### Armaduras
- Peitoral de Couro (Comum, 80g, +5 defesa)
- Cota de Malha (Incomum, 250g, +12 defesa)
- Armadura do Guardião (Épico, 1500g, +35 defesa) - Exclusivo Fernando

#### Poções
- Poção de Vida Menor (Comum, 15g, +25 HP)
- Poção de Vida Maior (Raro, 100g, +100 HP)
- Elixir da Vida (Épico, 500g, Cura total)

## Diálogos LLM

### Contexto do NPC
```csharp
NPCContext context = new NPCContext {
    npcName = "Garrick o Forjador",
    shopType = ShopType.Weapons,
    personality = NPCPersonality.Grumpy,
    situation = NPCInteraction.Greeting,
    location = "Vila de Pedra"
};
```

### Tipos de Interação
- `Greeting` - Cumprimento inicial
- `Browsing` - Jogador olhando produtos
- `Buying` - Confirmação de compra
- `Selling` - Avaliação de item
- `Haggling` - Negociação de preço
- `NoMoney` - Jogador sem ouro
- `Thanks` - Despedida
- `Gossip` - Pedir fofocas/pistas
- `Quest` - Pedir missões

### Personalidades
- `Friendly` - Amigável e acolhedor
- `Grumpy` - Rabugento mas honesto
- `Mysterious` - Fala em enigmas
- `Cheerful` - Extremamente alegre
- `Wise` - Sábio e calmo
- `Greedy` - Ganancioso
- `Shy` - Tímido e reservado
- `Boastful` - Se gaba das mercadorias

## Integração com CityManager

NPCs são automaticamente spawnados em assentamentos:

| Tipo de Assentamento | Lojas Disponíveis |
|---------------------|-------------------|
| Capital | Armas, Armaduras, Roupas, Poções, Pistas |
| Cidade | Armas, Armaduras, Poções, Roupas |
| Vila Média | Armas, Poções, Geral |
| Vila Pequena | Geral, (50% Poções) |
| Fortaleza | Armas, Armaduras |

## API

### OllamaClient
```csharp
// Gera diálogo de NPC
OllamaClient.Instance.GenerateNPCDialogue(context, 
    onComplete: (response) => Debug.Log(response),
    onError: (error) => Debug.LogError(error)
);

// Testa conexão
OllamaClient.Instance.TestConnection((success) => {
    Debug.Log(success ? "Conectado!" : "Offline");
});
```

### PlayerInventory
```csharp
// Adiciona item
PlayerInventory.Instance.AddItem(itemData, quantity);

// Gasta ouro
if (PlayerInventory.Instance.SpendGold(100)) {
    // Compra realizada
}

// Equipa item
PlayerInventory.Instance.EquipItem(weapon);

// Obtém stats totais
var (damage, defense, health, mana) = PlayerInventory.Instance.GetTotalStats();
```

### NPCShopkeeper
```csharp
// Interage com NPC
npc.Interact();

// Tenta comprar
npc.TryBuyItem(item);

// Pede fofoca
npc.AskForGossip();
```

## Debug

### Menu de Contexto (Inspector)
- **Spawn Test NPCs** - Spawna NPCs de teste
- **Test Ollama Connection** - Testa conexão LLM
- **Test LLM Dialogue** - Gera diálogo de teste
- **Add 1000 Gold** - Adiciona ouro para testes

### Console
O sistema loga automaticamente:
- Diálogos gerados
- Transações de compra/venda
- Erros de conexão LLM

## Troubleshooting

### "Ollama não encontrado"
1. Verifique se Ollama está rodando: `curl http://localhost:11434/api/tags`
2. Verifique se o modelo foi baixado: `ollama list`
3. Reinicie o Ollama: `ollama serve`

### NPCs não aparecem
1. Verifique se `NPCShopSpawner` existe na cena
2. Ative `spawnTestNPCs` no Inspector
3. Confira a posição `testSpawnPosition`

### Diálogos não carregam
1. O sistema usa fallbacks automaticamente
2. Verifique o console para erros
3. Aumente `timeout` no OllamaClient se necessário
