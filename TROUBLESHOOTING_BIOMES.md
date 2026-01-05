# Troubleshooting - Biomas e Estruturas

## 🐛 PROBLEMA: Biomas não variando, apenas um bioma aparece

### Sintomas:
- Mundo parece ter apenas um bioma
- Poucas estruturas spawnam
- Animais não aparecem
- Mobs não variam

---

## ✅ SOLUÇÕES IMPLEMENTADAS

### 1. ProceduralWorldSpawner Integrado

**Problema:** Spawner não estava sendo adicionado ao terrain
**Solução:** Modificado `SetupTerrain()` para adicionar automaticamente

```csharp
// Start3DProceduralSetup.cs - SetupTerrain()
var spawner = terrainGenerator.GetComponent<ProceduralWorldSpawner>();
if (spawner == null)
{
    spawner = terrainGenerator.AddComponent<ProceduralWorldSpawner>();
}

// Configure spawner
spawner.spawnAnimals = spawnAnimals;
spawner.spawnCoconutTrees = spawnCoconutTrees;
spawner.spawnHorseCarts = spawnHorseCarts;
```

### 2. BiomeManager Configurado Corretamente

**Problema:** Escalas de bioma não estavam configuradas
**Solução:** Adicionada configuração no `SetupWorldSystems()`

```csharp
// Configure for 100m scale biomes
biomeManager.temperatureScale = 0.01f;
biomeManager.humidityScale = 0.01f;
biomeManager.elevationScale = 0.01f;
biomeManager.blendRadius = 8f;
```

### 3. Terrain Noise Scale Ajustado

**Problema:** Noise scale muito alto (0.02), causando variação rápida demais
**Solução:** Reduzido para 0.01 (100m scale)

```csharp
terrain.noiseScale = 0.01f;  // Was 0.02f
```

### 4. BiomeDebugDisplay Adicionado

**Solução:** Criado script de debug para visualizar biomas em tempo real

**Como usar:**
1. Jogue o jogo
2. Pressione **F3** para mostrar/esconder info
3. Veja:
   - Bioma atual
   - Temperatura/Umidade
   - Altura do terreno
   - Animais spawned
   - Distância do spawn

---

## 🔍 COMO DIAGNOSTICAR PROBLEMAS

### Verificar se Componentes Existem:

1. **BiomeManager existe?**
   ```
   Hierarchy → BiomeManager
   ```

2. **ProceduralWorldSpawner está no terrain?**
   ```
   Hierarchy → TerrainGenerator → Inspector → ProceduralWorldSpawner
   ```

3. **BiomeDebugDisplay está no player?**
   ```
   Hierarchy → Player → Inspector → BiomeDebugDisplay
   ```

### Usar o Debug Display (F3):

```
=== BIOME DEBUG INFO ===
Position: (150.2, 10.5, 200.3)
Distance from spawn: 250m

Biome: Savanna          ← Deve mudar a cada ~100m
Temperature: 0.75       ← 0=Frio, 1=Quente
Humidity: 0.30          ← 0=Seco, 1=Úmido

Animals in world: 45    ← Deve aumentar conforme explora
NPCs in world: 12
```

### Testar Mudança de Bioma:

1. **Spawnar em (0, 0, 0)**
2. **Andar 100m em linha reta**
3. **Verificar mudança:**
   - 0-100m: Bioma A
   - 100-200m: Transição ou Bioma B
   - 200-300m: Bioma C

Se não mudar, há problema de configuração!

---

## 🛠️ CHECKLIST DE CONFIGURAÇÃO

### No Unity Editor:

✅ **BiomeManager:**
- [ ] GameObject "BiomeManager" existe na Hierarchy
- [ ] Component BiomeManager está attached
- [ ] worldSeed está configurado
- [ ] temperatureScale = 0.01
- [ ] humidityScale = 0.01
- [ ] blendRadius = 8

✅ **TerrainGenerator:**
- [ ] GameObject "TerrainGenerator" existe
- [ ] Component ProceduralTerrainGenerator attached
- [ ] Component ProceduralWorldSpawner attached
- [ ] worldSeed igual ao BiomeManager
- [ ] noiseScale = 0.01
- [ ] viewDistanceInChunks = 4 ou mais

✅ **Player:**
- [ ] GameObject "Player" com tag "Player"
- [ ] Component EllysaPlayerController attached
- [ ] Component BiomeDebugDisplay attached
- [ ] Position inicial configurada

✅ **Start3DProceduralSetup:**
- [ ] enableBiomes = true
- [ ] spawnAnimals = true
- [ ] spawnCoconutTrees = true
- [ ] spawnHorseCarts = true

---

## 🐞 PROBLEMAS COMUNS

### 1. Bioma não muda nunca

**Causa:** noiseScale muito alto
**Solução:** 
```csharp
terrain.noiseScale = 0.01f;  // Não 0.02 ou 0.05
biomeManager.temperatureScale = 0.01f;
```

### 2. Animais não spawnam

**Causa:** ProceduralWorldSpawner não está no terrain
**Solução:** Reexecutar `SetupScene()` no Start3DProceduralSetup

### 3. Chunks não geram

**Causa:** Player não está linkado ao terrain
**Solução:**
```csharp
terrain.player = playerObject.transform;
```

### 4. Bioma sempre o mesmo tipo

**Causa:** BiomeManager não inicializado
**Solução:** Verificar se BiomeManager.Awake() executou

### 5. Muitos animais no mesmo lugar

**Causa:** minDistanceBetweenAnimals muito baixo
**Solução:**
```csharp
spawner.minDistanceBetweenAnimals = 8f;  // Não 1f ou 2f
```

### 6. Coqueiros em todo lugar

**Causa:** waterProximityMax muito alto ou bioma check removido
**Solução:**
```csharp
spawner.waterProximityMax = 20f;  // Máximo 20m da água
// E verificar bioma CoastalWater no código
```

---

## 📊 VALORES ESPERADOS

### Após 5 minutos de exploração (~500m):

| Métrica | Valor Esperado |
|---------|----------------|
| Biomas visitados | 4-6 tipos diferentes |
| Animais spawned | 50-100 |
| Coqueiros (se costa) | 10-20 |
| Carroças | 3-5 |
| NPCs em cidades | 15-30 |
| Chunks gerados | 25-40 |

Se valores muito diferentes, há problema!

---

## 🔧 SCRIPTS DE TESTE

### Forçar Spawn de Animais em Área:

```csharp
// No Console ou script de teste
var spawner = FindObjectOfType<ProceduralWorldSpawner>();
spawner.SpawnInChunk(new Vector2Int(0, 0), terrain.gameObject);
spawner.SpawnInChunk(new Vector2Int(1, 0), terrain.gameObject);
spawner.SpawnInChunk(new Vector2Int(0, 1), terrain.gameObject);
```

### Verificar Bioma em Posição:

```csharp
var biome = BiomeManager.Instance.GetBiome(100f, 100f, 10f);
Debug.Log($"Bioma em (100, 100): {biome.type}");
```

### Listar Todos Animais:

```csharp
var animals = GameObject.FindGameObjectsWithTag("Animal");
Debug.Log($"Total de animais: {animals.Length}");
foreach (var animal in animals)
{
    Debug.Log($"- {animal.name} em {animal.transform.position}");
}
```

---

## �� PRÓXIMOS PASSOS

Se ainda não funcionar após todas correções:

1. **Delete PlayerPrefs:**
   ```csharp
   PlayerPrefs.DeleteAll();
   ```

2. **Limpe builds antigas:**
   ```bash
   rm -rf Build/*
   rm -rf Library/ScriptAssemblies/*
   ```

3. **Recompile tudo:**
   - Assets → Reimport All
   - Edit → Clear All PlayerPrefs

4. **Crie nova cena:**
   - File → New Scene
   - Add Start3DProceduralSetup GameObject
   - Execute SetupScene()

5. **Verifique Console:**
   - Deve aparecer:
     ```
     🌍 Setting up procedural terrain scene...
     🌐 Setting up world systems...
     🌲 BiomeManager initialized with 100m scale
     🏔️ Terrain generator configured with procedural spawner
     ✨ ProceduralWorldSpawner added to terrain
     💖 Ellysa criada e configurada
     🔍 BiomeDebugDisplay added (press F3 to toggle)
     ```

---

## ✅ TUDO FUNCIONANDO?

Você deve ver:
- ✓ F3 mostra info de bioma
- ✓ Bioma muda a cada ~100m
- ✓ Animais aparecem (tipos variam por bioma)
- ✓ Coqueiros apenas perto de água
- ✓ Carroças em áreas planas
- ✓ Chunks geram conforme você anda
- ✓ Mundo vivo e dinâmico!

Se sim, está tudo correto! 🎉

