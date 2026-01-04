# 🌍 PROCEDURAL TERRAIN - GUIA DE CONFIGURAÇÃO

## 📋 Visão Geral

Sistema de terreno procedural lowpoly estilo **Minecraft + Genshin Impact** para a cena `start3d.unity`.

### ✨ Características:
- **Geração infinita** de chunks de terreno
- **Biomas** com cores estilizadas (água, areia, grama, pedra, neve)
- **Decorações procedurais** (árvores, pedras, flores)
- **Personagem jogável** com modelo lowpoly estilo anime
- **Câmera terceira pessoa** estilo Genshin Impact
- **Sistema de natação** quando entra na água

---

## 🚀 CONFIGURAÇÃO RÁPIDA

### No Unity Editor:

1. **Abra a cena `start3d.unity`**:
   ```
   Assets/Scenes/start3d.unity
   ```

2. **Delete objetos antigos** (se houver):
   - Ellysa_Player
   - Floor
   - Terrain antigo

3. **Crie o Setup Object**:
   ```
   GameObject → Create Empty → Nome: "ProceduralSetup"
   Add Component → Start3DProceduralSetup
   ```

4. **Play!** - O sistema cria tudo automaticamente:
   - Terreno procedural com chunks
   - Player com modelo lowpoly roxo (Mia)
   - Iluminação estilo Genshin
   - Skybox e névoa

---

## 🎮 CONTROLES

| Tecla | Ação |
|-------|------|
| **WASD** | Mover |
| **Mouse** | Rotacionar câmera |
| **Shift** | Correr |
| **Space** | Pular / Nadar para cima |
| **Ctrl** | Nadar para baixo |
| **Tab** | Mostrar/esconder cursor |
| **ESC** | Voltar ao menu |

---

## ⚙️ PARÂMETROS CONFIGURÁVEIS

### Start3DProceduralSetup:

| Parâmetro | Descrição | Valor Padrão |
|-----------|-----------|--------------|
| `worldSeed` | Seed do mundo (0 = aleatório) | 12345 |
| `viewDistance` | Distância de visão em chunks | 5 |
| `maxTerrainHeight` | Altura máxima do terreno | 25 |
| `playerSpawnPosition` | Posição inicial do jogador | (0, 25, 0) |

### ProceduralTerrainGenerator:

| Parâmetro | Descrição |
|-----------|-----------|
| `chunkSize` | Tamanho de cada chunk (16x16 blocos) |
| `blockSize` | Tamanho de cada bloco (1 metro) |
| `noiseScale` | Escala do ruído Perlin |
| `octaves` | Camadas de detalhe |
| `waterLevel` | Nível da água |
| `grassLevel` | Até onde vai a grama |

### ProceduralPlayerController:

| Parâmetro | Descrição |
|-----------|-----------|
| `walkSpeed` | Velocidade ao andar |
| `runSpeed` | Velocidade ao correr |
| `jumpHeight` | Altura do pulo |
| `cameraDistance` | Distância da câmera |
| `playerColor` | Cor do personagem |

---

## 🎨 BIOMAS E CORES

O terreno tem diferentes biomas baseados na altura:

```
Altura 0-4:   💧 Água (azul translúcido)
Altura 4-6:   🏖️ Areia (bege)
Altura 6-18:  🌿 Grama (verde variado)
Altura 18-28: ⛰️ Pedra (cinza)
Altura 28+:   ❄️ Neve (branco)
```

### Decorações por bioma:
- **Grama**: Árvores lowpoly, flores coloridas
- **Areia**: Pedras
- **Pedra**: Pedras maiores

---

## 📁 ARQUIVOS CRIADOS

```
Assets/
├── Scripts/
│   └── ProceduralTerrain/
│       ├── ProceduralTerrainGenerator.cs  # Gerador de terreno
│       ├── TerrainChunk.cs                # Chunk individual
│       ├── ProceduralPlayerController.cs  # Controlador do jogador
│       └── Start3DProceduralSetup.cs      # Setup automático
│
└── Shaders/
    ├── LowPolyVertexColor.shader          # Shader de vertex colors
    └── StylizedWater.shader               # Shader de água estilizada
```

---

## 🔧 CONFIGURAÇÃO MANUAL (Sem Auto-Setup)

Se preferir configurar manualmente:

### 1. Criar TerrainGenerator:
```
GameObject → Create Empty → "TerrainGenerator"
Add Component → ProceduralTerrainGenerator
```

### 2. Criar Player:
```
GameObject → Create Empty → "Player"
Tag: Player
Add Component → Character Controller
Add Component → ProceduralPlayerController
Position: (0, 25, 0)
```

### 3. Linkar Player ao Terrain:
```
Selecione TerrainGenerator
Arraste Player para o campo "Player" no Inspector
```

### 4. Configurar Iluminação:
```
Window → Rendering → Lighting
Environment → Skybox Material: None (usa procedural)
Ambient Mode: Trilight
```

---

## 🐛 SOLUÇÃO DE PROBLEMAS

### Player cai infinitamente:
- Aumente `playerSpawnPosition.y` para 30+
- Verifique se o terreno está gerando (veja chunks na Hierarchy)

### Terreno não aparece:
- Verifique se `ProceduralTerrainGenerator` está ativo
- Confira se o player está atribuído
- No Console, procure por erros de shader

### Performance baixa:
- Reduza `viewDistanceInChunks` para 3
- Reduza `chunkSize` para 12
- Desative decorações (treeChance = 0)

### Cores estranhas no terreno:
- O shader "Particles/Standard Unlit" é usado para vertex colors
- Se não funcionar, o terreno usa branco sólido

### Player invisível:
- Verifique se `createDefaultModel = true`
- Shader "Standard" deve estar disponível

---

## 🎯 PRÓXIMOS PASSOS

1. **Melhorar modelo do player** - Importar modelo 3D real
2. **Adicionar animações** - Andar, correr, nadar
3. **Sistema de dia/noite** - Rotação do sol
4. **Mais biomas** - Floresta, deserto, vulcão
5. **NPCs e inimigos** - Criaturas procedurais
6. **Sistema de construção** - Colocar/remover blocos

---

## 💡 DICAS

- Use **seeds específicas** para mundos reproduzíveis
- **F11** (no Windows) para fullscreen
- O sistema carrega/descarrega chunks automaticamente
- Cada chunk tem ~500-1000 triângulos (lowpoly!)

---

*Criado para InvisibleScars - Visual Novel com exploração 3D*
