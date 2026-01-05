# Configuração de Escala de Biomas e Estruturas

## 🌍 ESCALA DE MUDANÇA: 100 METROS

Todos os sistemas foram ajustados para ter transições significativas a cada **100 metros**.

---

## 📊 CONFIGURAÇÕES APLICADAS

### BiomeManager.cs

```csharp
[Header("Biome Generation")]
public float temperatureScale = 0.01f;  // Mudança a cada ~100m
public float humidityScale = 0.01f;     // Mudança a cada ~100m
public float elevationScale = 0.01f;    // Mudança a cada ~100m

[Header("Biome Blending")]
public float blendRadius = 8f;          // Transição suave de 8m
```

**EXPLICAÇÃO:**
- `scale = 0.01` significa que o ruído Perlin tem frequência de 1/100
- A cada 100 unidades (metros), o valor de temperatura/umidade muda significativamente
- `blendRadius = 8f` cria transição suave de 8 metros entre biomas

---

### ProceduralTerrainGenerator.cs

```csharp
[Header("Terrain Shape")]
public float noiseScale = 0.01f;        // Mudança a cada ~100m
public int octaves = 5;                 // 5 camadas de detalhe
public float persistence = 0.4f;        // Cada octave é 40% da anterior
public float lacunarity = 2.2f;         // Frequência aumenta 2.2x

[Header("Decoration Density - Per 100m²")]
public float treeDensity = 0.02f;       // 2 árvores por 100m²
public float rockDensity = 0.015f;      // 1.5 rochas por 100m²
public float flowerDensity = 0.06f;     // 6 flores por 100m²
public float grassDensity = 0.08f;      // 8 tufos de grama por 100m²
```

**EXPLICAÇÃO:**
- Terreno base muda a cada 100m
- Octaves adicionam detalhes em escalas menores (50m, 25m, 12.5m, etc)
- Densidades são por 100m² (10m x 10m)

---

### ProceduralWorldSpawner.cs

```csharp
[Header("Animal Spawning")]
public float animalDensity = 0.08f;     // 8 animais por 100m²
public float minDistanceBetweenAnimals = 8f;

[Header("Coconut Trees")]
public float coconutTreeDensity = 0.04f;  // 4 coqueiros por 100m²
public float waterProximityMax = 20f;     // Até 20m da água

[Header("Horse Carts")]
public float cartSpawnChance = 0.15f;   // 15% por chunk (16m x 16m)
```

**EXPLICAÇÃO:**
- Animais: ~8 por área de 100m²
- Espaçamento mínimo: 8m entre animais
- Coqueiros: apenas perto de água (2-20m)
- Carroças: 15% de chance em cada chunk de 256m²

---

## 🎯 ESCALA VISUAL

```
0m ────────── 100m ────────── 200m ────────── 300m
│              │                │                │
│ Floresta    │ Savana        │ Deserto       │ Montanha
│ Temperada   │               │               │
│              │                │                │
│ • 2 árvores │ • 2 árvores   │ • Poucas      │ • Rochas
│ • 8 animais │ • 10 animais  │ • 2 animais   │ • Poucos
│ • Flores    │ • Grama       │ • Cactos      │   animais
│              │                │                │
└──────────────┴────────────────┴────────────────┘
   Bioma 1        Bioma 2         Bioma 3        Bioma 4
```

---

## 📐 MATEMÁTICA

### Frequência de Perlin Noise

```
frequency = scale
wavelength = 1 / frequency = 1 / 0.01 = 100 metros
```

**Quando você anda 100 metros:**
- Temperatura muda completamente (0 → 1 ou 1 → 0)
- Umidade muda completamente
- Bioma pode mudar de Floresta → Deserto → Savana

### Octaves (Detalhes)

```
Octave 1: wavelength = 100m   (base)
Octave 2: wavelength = 45m    (100 / 2.2)
Octave 3: wavelength = 20m    (45 / 2.2)
Octave 4: wavelength = 9m     (20 / 2.2)
Octave 5: wavelength = 4m     (9 / 2.2)
```

Resultado: Terreno varia em múltiplas escalas!

---

## 🌲 DENSIDADE DE ESTRUTURAS

### Por Área de 100m² (10m x 10m)

| Estrutura      | Densidade | Quantidade | Espaçamento |
|----------------|-----------|------------|-------------|
| Árvores        | 0.02      | ~2         | ~50m        |
| Rochas         | 0.015     | ~1.5       | ~70m        |
| Flores         | 0.06      | ~6         | ~15m        |
| Grama          | 0.08      | ~8         | ~12m        |
| Animais        | 0.08      | ~8         | 8m mín      |
| Coqueiros      | 0.04      | ~4*        | 20m (água)  |

*Apenas em biomas costeiros

---

## 🐄 SPAWN DE ANIMAIS POR BIOMA

### Modificadores (a cada 100m²)

```csharp
Grassland:        2.5x → 20 animais por 100m²
Savanna:          2.0x → 16 animais
TemperateForest:  1.5x → 12 animais
TropicalForest:   1.5x → 12 animais
Tundra:           0.8x → 6 animais
Desert:           0.3x → 2 animais (raros)
Alpine:           0.5x → 4 animais
Frozen:           0.5x → 4 animais
```

---

## 🎮 EXPERIÊNCIA DO JOGADOR

### Explorando o Mundo

**0-100m:** Floresta temperada
- Muitas árvores
- Coelhos, porcos
- Grama densa

**100-200m:** Transição para savana
- Árvores espaçadas
- Cavalos, vacas aparecem
- Grama seca

**200-300m:** Savana completa
- Poucas árvores
- Muitos cavalos e vacas
- Grama amarelada

**300-400m:** Deserto
- Sem árvores
- Raros animais
- Terreno arenoso

### Chunks

Cada **chunk = 16m x 16m = 256m²**
- Jogador vê ~3x3 chunks = 48m x 48m
- Novos chunks geram a cada ~16m de movimento
- Bioma pode mudar em 6-7 chunks (~100m)

---

## 🔧 AJUSTE FINO

### Para Biomas MAIORES (200m):

```csharp
temperatureScale = 0.005f;  // 1/200 = 0.005
humidityScale = 0.005f;
noiseScale = 0.005f;
```

### Para Biomas MENORES (50m):

```csharp
temperatureScale = 0.02f;   // 1/50 = 0.02
humidityScale = 0.02f;
noiseScale = 0.02f;
```

### Para Mais Estruturas:

```csharp
treeDensity = 0.04f;      // 4 árvores por 100m²
animalDensity = 0.15f;    // 15 animais por 100m²
```

### Para Menos Estruturas:

```csharp
treeDensity = 0.01f;      // 1 árvore por 100m²
animalDensity = 0.03f;    // 3 animais por 100m²
```

---

## 📊 VALIDAÇÃO

### Como Testar no Unity:

1. **Spawn no (0, 0)**
2. **Andar 100m em linha reta**
3. **Verificar mudança de bioma**

```csharp
// Debug script
void OnGUI()
{
    Vector3 pos = transform.position;
    BiomeData biome = BiomeManager.Instance.GetBiome(pos.x, pos.z, pos.y);
    
    GUILayout.Label($"Posição: {pos.x:F0}, {pos.z:F0}");
    GUILayout.Label($"Bioma: {biome.type}");
    GUILayout.Label($"Distância: {Vector3.Distance(Vector3.zero, pos):F0}m");
}
```

### Esperado:
- 0-100m: Bioma A
- 100-200m: Bioma B ou transição
- 200-300m: Bioma C

---

## ✅ RESUMO

### Escala de 100m Aplicada Em:

✓ **BiomeManager** - Temperatura/Umidade  
✓ **ProceduralTerrainGenerator** - Noise do terreno  
✓ **ProceduralWorldSpawner** - Densidade de animais  
✓ **Estruturas** - Árvores, rochas, flores  
✓ **Transições** - Suaves (8m de blend)

### Resultado:
Mundo varia de forma significativa a cada 100 metros, criando experiência dinâmica e variada! 🌍

