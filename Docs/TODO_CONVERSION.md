# TODO: Conversão Completa Ren'Py → Unity

## 📊 Status Geral: 60% Convertido! 🎉

### ✅ JÁ FEITO

#### Estrutura Técnica (100%)
- [x] Scripts base C# criados (8 arquivos)
- [x] Sistema de diálogo implementado
- [x] Sistema de save/load implementado
- [x] 43 imagens copiadas para Unity
- [x] Cenas Unity criadas (MainMenu, GameScene)
- [x] Ferramenta de importação (RenpyStoryImporter.cs)

#### ✅ CONVERSÃO AUTOMÁTICA COMPLETA!
- [x] **Script Python de conversão criado** (`convert_story.py`)
- [x] **Parsing completo dos 3 arquivos .rpy**
- [x] **JSON gerado com sucesso:**
  - ✅ script.json (430 linhas) - 9 cenas, 51 diálogos, 6 escolhas
  - ✅ script_mia.json (240 linhas) - 5 cenas, 21 diálogos, 4 escolhas
  - ✅ script_fernando.json (172 linhas) - 1 cena, 24 diálogos, 4 escolhas
  - ✅ combined_story.json (826 linhas) - **15 cenas, 96 diálogos, 14 escolhas**

#### ✅ IMPORTADOR UNITY CRIADO!
- [x] **JSONStoryImporter.cs** - Importa JSON para DialogueData
- [x] Menu: Tools → Import Story from JSON
- [x] Conversão automática para ScriptableObjects
- [x] Atribuição automática de cores dos personagens
- [x] Carregamento automático de backgrounds
- [x] Carregamento automático de portraits

---

## 🔴 FALTA FAZER - Finalizar Migração

### FASE 3: Executar no Unity Editor (PRÓXIMO PASSO)
- [ ] Abrir projeto no Unity 2022.3
- [ ] Tools → Import Story from JSON
- [ ] Verificar DialogueData criados em Assets/StoryData/Scenes/
- [ ] Total esperado: **15 cenas**

### FASE 4: Ajustes Manuais no Unity
- [ ] Revisar cada DialogueData asset
- [ ] Ajustar jumps entre cenas (conectar referências)
- [ ] Verificar backgrounds atribuídos corretamente
- [ ] Verificar portraits dos personagens

### FASE 5: Configurar UI no Unity
- [ ] Criar prefab de DialogueUI
  - [ ] TextMeshPro para nome do personagem
  - [ ] TextMeshPro para diálogo
  - [ ] Image para retrato
  - [ ] Image para background
  - [ ] Button prefab para escolhas
- [ ] Configurar MainMenu scene
  - [ ] Botões: New Game, Continue, Options, Quit
  - [ ] AudioSource para música
- [ ] Configurar GameScene
  - [ ] Canvas com DialogueBox
  - [ ] GameManager GameObject
  - [ ] SaveSystem GameObject
  - [ ] DialogueManager GameObject
  - [ ] AudioSources (music + sfx)

### FASE 6: Conectar Fluxo da História
- [ ] Criar ScriptableObjects dos personagens
  - [ ] Mia (Purple #8A2BE2, mia.png)
  - [ ] Fernando (Blue #00BFFF, fernando.png)
  - [ ] Ellysa (Pink #FF1493, ellysa.png)
- [ ] Configurar primeira cena (start) no GameManager
- [ ] Testar seleção de personagem
- [ ] Testar primeiro diálogo
- [ ] Testar sistema de choices
- [ ] Testar save/load

### FASE 7: Áudio (OPCIONAL)
- [ ] Encontrar/criar arquivos de áudio:
  - [ ] music_room.mp3
  - [ ] school_yard.mp3
  - [ ] night_room.mp3
  - [ ] whisper.ogg
  - [ ] guitar.ogg
- [ ] Importar para Assets/Resources/Audio/
- [ ] Re-importar JSON para atribuir áudios

### FASE 8: Testes & Polish
- [ ] Testar fluxo completo Mia (5 cenas)
- [ ] Testar fluxo completo Fernando (1 cena)
- [ ] Testar todos os 14 pontos de escolha
- [ ] Verificar 96 diálogos
- [ ] Testar save/load em vários pontos
- [ ] Polish de UI
- [ ] Transições entre cenas
- [ ] Efeitos visuais

---

## 📊 Estatísticas de Conversão

### ✅ Conteúdo Extraído com Sucesso:
- **15 cenas** identificadas e estruturadas
- **96 diálogos** de personagens convertidos
- **14 escolhas** de menu mapeadas
- **3 arquivos .rpy** processados (642 linhas total)
- **4 JSON files** gerados (1668 linhas total)

### 🎯 Estrutura da História Mapeada:

#### Fluxo Principal (script.rpy):
1. **start** - Ellysa apresenta escolha de personagem
2. **continuar_historia** - Sistema de progresso
3. **historia_mia_inicio** → cena_1
4. **historia_fernando_inicio** → cena_1
5. **cena_1** - Sala de música (SHARED)
6. **cena_2** → cena_3
7. **cena_3** → cena_4
8. **cena_4**
9. **final_ato_1_unico** - Desfecho

#### Arco da Mia (script_mia.rpy):
1. **historia_mia** - Corredor escola
2. **cena_2** - Primeira anomalia
3. **cena_3** - Reflexo no vidro
4. **cena_4** (continua...)
5. Múltiplas escolhas de personalidade

#### Arco do Fernando (script_fernando.rpy):
1. **historia_fernando** - Sala de música com violão
2. Encontros sobrenaturais
3. Loops temporais
4. Investigação mistérios

---

## 🚀 Próximos Passos Imediatos

### ⏭️ AGORA (5 minutos):
1. Abrir Unity 2022.3
2. Menu: Tools → Import Story from JSON
3. Aguardar criação dos 15 DialogueData assets
4. Verificar Assets/StoryData/Scenes/

### ⏭️ DEPOIS (30-60 minutos):
5. Criar prefab de UI (dialogue box)
6. Configurar GameScene com UI
7. Testar primeira cena (character selection)
8. Ajustar referências entre cenas

### ⏭️ FINAL (1-2 horas):
9. Polish de UI
10. Testes completos
11. Build do jogo
12. ✅ MIGRAÇÃO COMPLETA!

---

## 📈 Progresso Detalhado

### Antes:
- Estrutura técnica: 100% ✅
- Conteúdo convertido: 0% 🔴
- UI montada: 0% 🔴
- Testes: 0% 🔴

### AGORA:
- Estrutura técnica: **100%** ✅
- **Conteúdo extraído e estruturado: 100%** ✅
- **Scripts de conversão: 100%** ✅
- **JSON gerado: 100%** ✅
- Importação Unity: **0%** ⚠️ (próximo passo)
- UI montada: **0%** 🔴
- Testes: **0%** 🔴

### Tempo Restante Estimado:
- ~~Script de conversão: 2-3 horas~~ ✅ FEITO
- ~~Conversão automática: 15 minutos~~ ✅ FEITO
- Importação Unity: **5 minutos** ⏭️ PRÓXIMO
- UI setup: **1-2 horas**
- Ajustes e testes: **1 hora**
- **TOTAL RESTANTE: ~2-3 horas**

---

## 🎉 GRANDE VITÓRIA!

**60% da conversão está COMPLETA!**

A parte mais difícil (parsing e estruturação) foi automatizada com sucesso.
Agora é só executar no Unity e fazer ajustes de UI.

**Arquivos Criados:**
- ✅ `convert_story.py` - Parser Python (230 linhas)
- ✅ `JSONStoryImporter.cs` - Importador Unity (212 linhas)
- ✅ 4 JSON files com toda história estruturada
- ✅ README.md em StoryData explicando estrutura

