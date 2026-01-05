# Sistemas de Gameplay - InvisibleScars

## Visão Geral
Este documento descreve os novos sistemas de gameplay adicionados ao mundo 3D.

## 1. Sistema de Colosso (ColossusEnemy.cs)

### Descrição
Um inimigo/criatura gigante que patrulha o mundo 3D próximo a Ellysa.

**NOTA**: Renomeado de `ColossusController` para `ColossusEnemy` para evitar conflito com a classe existente em `Assets/Scripts/ColossusController.cs`.

### Características
- **Tamanho**: 10x maior que o jogador (configurável)
- **Comportamento**: Patrulha em área circular
- **Visual**: Modelo procedural com corpo, cabeça, braços e pernas
- **Iluminação**: Núcleo brilhante vermelho com luz point
- **Animações**: Caminhada, respiração, movimento de cabeça

### Parâmetros Configuráveis
```csharp
public float scale = 10f;              // Tamanho do Colosso
public float patrolRadius = 30f;       // Raio de patrulha
public float moveSpeed = 2f;           // Velocidade de movimento
public bool isHostile = false;         // Se ataca o jogador
public float detectionRadius = 15f;    // Raio de detecção
```

### Spawn
O Colosso é automaticamente criado em `Start3DProceduralSetup`:
- **Posição**: 30 unidades à frente e 15 à direita do spawn do jogador
- **Altura**: Mesma altura inicial do jogador

## 2. Sistema de Coletáveis (CollectibleItem.cs)

### Tipos de Itens
1. **Resource** (Recurso) - Amarelo 💎
2. **Ammo** (Munição) - Verde 💊  
3. **Health** (Vida) - Vermelho ❤️
4. **Special** (Especial) - Customizável

### Características
- **Visual**: Cubo flutuante com rotação
- **Animação**: Flutuação suave (sin wave)
- **Iluminação**: Luz point com cor do item
- **Coleta**: Automática ao entrar no raio (2 unidades)

### Uso
```csharp
// Criar item manualmente
GameObject itemObj = new GameObject("Item");
CollectibleItem item = itemObj.AddComponent<CollectibleItem>();
item.itemType = CollectibleItem.CollectibleType.Ammo;
item.itemName = "Munição";
item.value = 10;
item.itemColor = Color.green;
```

### Spawn Automático
- **Quantidade**: 10 itens por padrão
- **Distribuição**: Aleatória em raio de 15 unidades do jogador
- **Tipos**: Mix aleatório de recursos, munição e vida

## 3. Sistema de Arma - AK47 (WeaponController.cs)

### Características
- **Modelo**: AK47 procedural detalhado
- **Munição**: 30 balas por carregador
- **Taxa de tiro**: 0.1s entre disparos (600 RPM)
- **Alcance**: 100 unidades
- **Modos**: Automático ou semi-automático

### Componentes Visuais
- Receiver (corpo)
- Barrel (cano) com muzzle flash
- Magazine (carregador)
- Stock (coronha) em madeira
- Handguard (proteção) em madeira
- Pistol grip (cabo)

### Efeitos
- **Muzzle Flash**: Sistema de partículas no cano
- **Muzzle Light**: Luz instantânea ao disparar
- **Recoil**: Recuo da arma
- **Raycast**: Detecção de acertos
- **Crosshair**: Mira central na tela

### Controles
- **Mouse 1** (Botão esquerdo): Atirar
- **R**: Recarregar
- **Auto Fire**: Ativado por padrão

### Integração com Munição
```csharp
// Coletar munição aumenta munição da arma
CollectibleItem.CollectibleType.Ammo → weapon.currentAmmo += value
```

## 4. Melhorias em Ellysa (EllysaPlayerController.cs)

### Sistema de Coleta
- **Raio de coleta**: 2 unidades (automático)
- **CheckCollectibles()**: Verifica itens próximos a cada frame
- **CollectItem()**: Processa item coletado e atualiza inventário

### Inventário
```csharp
private int resourceCount = 0;  // Recursos coletados
private int ammoCount = 0;      // Munição coletada
```

### Arma Equipada
- **Automático**: AK47 adicionada no Start()
- **Holder**: Posicionado em (0.5, 1.2, 0.5) relativo ao player
- **Rotação**: Segue câmera automaticamente

### Controle de Câmera
**MUDANÇA IMPORTANTE**: Câmera agora é controlada APENAS com mouse
- ✅ **Mouse X/Y**: Rotação da câmera
- ❌ **Setas do teclado**: Removidas (eram fallback)

### UI Atualizada
```
💖 Ellysa [Status]
💎 Recursos: X
💊 Munição: Y

WASD - Mover | Shift - Correr
Space - Pular | Q - Emote
E - Interagir | Mouse - Câmera
Mouse1 - Atirar | R - Recarregar
TAB - Cursor | ESC - Menu

🔫 30/30 [Munição arma]
+ [Crosshair central]
```

## 5. Configuração de Cena (Start3DProceduralSetup.cs)

### Novos Parâmetros
```csharp
[Header("Spawn Settings")]
public bool spawnColossus = true;
public Vector3 colossusOffset = new Vector3(30, 0, 15);
public bool spawnCollectibles = true;
public int collectiblesCount = 10;
```

### Processo de Setup
1. Configurar iluminação e skybox
2. Inicializar sistemas de mundo (biomas, clima, cidades)
3. Criar terreno procedural
4. Spawnar Ellysa com arma
5. **NOVO**: Spawnar Colosso
6. **NOVO**: Spawnar coletáveis
7. Linkar referências

### Spawns Automáticos

#### Colosso
- Posição: `playerSpawn + (30, 0, 15)`
- Collider: CapsuleCollider (h=20, r=3)
- Pacífico por padrão

#### Coletáveis
- 10 itens em círculo de 15 unidades
- Mix aleatório: 33% recursos, 33% munição, 33% vida
- SphereCollider trigger (r=0.5)
- Tag "Collectible" automática

## Tags Necessárias no Unity

Certifique-se de criar estas tags:
1. **Player** - Já existe
2. **Collectible** - NOVO (para itens)
3. **Interactable** - Para objetos interativos

## Fluxo de Gameplay

```
1. Ellysa spawna no mundo 3D com AK47 equipada
2. Colosso aparece próximo (30m à frente)
3. 10 coletáveis aparecem ao redor (raio 15m)
4. Jogador explora com mouse para câmera
5. Aproximar de coletáveis = coleta automática
6. Mouse1 = atirar no Colosso (ou alvos)
7. R = recarregar quando munição acabar
8. Munição coletada = +10 balas
```

## Dicas de Desenvolvimento

### Adicionar Vida ao Colosso
```csharp
// Em ColossusEnemy.cs
public float maxHealth = 100f;
private float currentHealth;

public void TakeDamage(float damage)
{
    currentHealth -= damage;
    if (currentHealth <= 0) Die();
}
```

### Adicionar Mais Tipos de Coletáveis
```csharp
// Em CollectibleItem.cs
public enum CollectibleType
{
    Resource, Ammo, Health, Special,
    // Adicionar novos:
    PowerUp, Key, Coin, Gem
}
```

### Customizar Arma
```csharp
// Criar nova arma baseada em WeaponController
public class SniperController : WeaponController
{
    void Start()
    {
        fireRate = 1f;        // Mais lento
        damage = 50f;         // Mais dano
        range = 300f;         // Mais alcance
        autoFire = false;     // Semi-auto
    }
}
```

## Performance

### Otimizações Implementadas
1. **Colosso**: Usa primitives, não meshes complexos
2. **Coletáveis**: Colliders trigger, sem physics
3. **Arma**: Raycast instantâneo, não projectiles
4. **Coleta**: OverlapSphere eficiente (raio pequeno)

### Recomendações
- Máximo 50 coletáveis simultâneos
- Máximo 5 Colossos por chunk
- Destruir itens coletados (já implementado)
- Pool de partículas para muzzle flash (futuro)

## Debug

### Gizmos
- **Colosso**: Esfera vermelha = detectionRadius
- **Colosso**: Esfera amarela = patrolRadius  
- **Ellysa**: Esfera rosa = interactionRadius

### Logs
```
⚔️ Colossus spawned at (x, y, z)
⚔️ Colossus model created!
✨ 10 coletáveis spawned
💖 Ellysa criada e configurada
🔫 AK47 equipada!
💥 Acertou: [nome do objeto]
✨ Coletado: [tipo] (+valor)
```
