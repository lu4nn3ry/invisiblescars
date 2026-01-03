# TODO: StoryBook Implementation - InvisibleScars
## Complete Implementation Plan for All Story Content

**Last Updated:** 2026-01-03  
**Status:** Planning Phase  
**Priority System:** 🔴 Critical | 🟠 High | 🟡 Medium | 🟢 Low

---

## 📊 **Current Status**
- ✅ Ato 1 - Partial implementation (4 scenes: cena1-4 for Mia/Fernando)
- ❌ Ato 2 - Not implemented
- ❌ Ato 3 - Not implemented  
- ❌ Ato 4 - Not implemented
- ❌ Advanced mechanics - Not implemented
- ❌ Multiple endings system - Not implemented

---

## 🎭 **ATO 1: AMOR E MISTÉRIO** (Partially Complete)

### ✅ Implemented Scenes
- [x] Cena 1: O Começo Silencioso (Mia/Fernando perspectives)
- [x] Cena 2: O Primeiro "Erro" 
- [x] Cena 3: O Reflexo no Vidro
- [x] Cena 4: O Primeiro Loop

### 🔴 Missing Scenes from Ato 1
- [ ] **Cena 5: O Diário de Fernando**
  - [ ] Convert from markdown to Unity DialogueData
  - [ ] Fernando's mathematical analysis of anomalies
  - [ ] Pattern recognition mechanic implementation
  - [ ] Create 3 choice branches with stat effects

- [ ] **Cena 6: Experimentos de Mia**
  - [ ] Convert from markdown to Unity DialogueData
  - [ ] Mia's biological/scientific perspective
  - [ ] Lab scene with biological impossibilities
  - [ ] Create interactive observation moments

- [ ] **Cena 7: Primeira Manipulação Consciente**
  - [ ] Ellysa's first conscious intervention scene
  - [ ] Reality distortion visual effects
  - [ ] Dialogue with visible Ellysa character
  - [ ] Multiple reaction choices (fear, curiosity, anger)

- [ ] **Cena 8: Decisão de Confiança**
  - [ ] Mia/Fernando decide to trust each other
  - [ ] Critical choice: "Share all information" vs "Keep secrets"
  - [ ] Sets foundation for relationship_level stat
  - [ ] Creates branching path for Ato 2

### 🟠 Ato 1 Polish & Enhancement
- [ ] Add proper background transitions for all scenes
- [ ] Implement atmospheric audio cues for supernatural moments
- [ ] Add typewriter effect variations (faster for tense moments)
- [ ] Create particle effects for Ellysa's appearances
- [ ] Implement camera shake for reality distortions
- [ ] Add choice timer for critical decisions (optional difficulty mode)

---

## 🎭 **ATO 2: REVELAÇÕES** (Not Implemented)

### 🔴 Core Scenes Required

#### **Cena 1: Lágrimas Gentis** (Chapter X adaptation)
- [ ] Create scene label: `ato2_lagrimas_gentis_mia` / `ato2_lagrimas_gentis_fernando`
- [ ] Library setting with research dialogue
- [ ] Fernando's mathematical calculations reveal
- [ ] Mia's biological anomalies diary
- [ ] **Choices:**
  - [ ] "Mostrar as marcas no braço" (resistance +2)
  - [ ] "Pedir para Mia contar suas experiências" (relationship +3)
  - [ ] "Propor investigar juntos" (collaboration stat +3, new mechanic)

#### **Cena 2: Primeira Aparição Direta**
- [ ] Create scene: `ato2_aparicao_direta`
- [ ] School courtyard at sunset
- [ ] Ellysa becomes fully visible to both protagonists
- [ ] Revelation dialogue: "Vocês são meu experimento"
- [ ] **Choices:**
  - [ ] "Desafiar Ellysa diretamente" (resistance +3, triggers interventions)
  - [ ] "Tentar entender suas motivações" (empathy +2, unlocks backstory)
  - [ ] "Pedir para ser libertados" (freedom -2, shows weakness)

#### **Cena 3: Outros Afetados**
- [ ] Discovery of other manipulated couples
- [ ] Introduction of secondary characters
- [ ] Build alliance_strength stat
- [ ] Choice to form resistance network

#### **Cena 4: Memórias Corrompidas**
- [ ] Memory manipulation reveal
- [ ] Puzzle mechanic: reconstruct true memories
- [ ] Collect ellysa_memory_fragments (0-20)
- [ ] Choice: Trust memories or trust partner?

#### **Cena 5: Teste de Lealdade**
- [ ] Ellysa creates artificial conflict
- [ ] Test of Mia/Fernando relationship
- [ ] Jealousy mechanics trigger
- [ ] Critical branching choice

#### **Cena 6: Descoberta do Passado de Ellysa**
- [ ] Flashback sequence (if empathy ≥ 40)
- [ ] Ellysa's human life revealed
- [ ] Tragic love story backstory
- [ ] Choice: Sympathize or reject

#### **Cena 7: Primeira Resistência**
- [ ] Attempt to break free from control
- [ ] Consequence scene based on resistance_level
- [ ] Success or failure determines Ato 3 path

#### **Cena 8: Decisão do Ato 2**
- [ ] **MAJOR BRANCHING CHOICE:**
  - [ ] "Submissão" → ato2_ending = "submissao"
  - [ ] "Rebelião" → ato2_ending = "rebeliao"  
  - [ ] "Terceira Via" → ato2_ending = "terceira_via"
- [ ] Sets entire path for Ato 3

### 🟡 Ato 2 Systems & Mechanics
- [ ] Implement **collaboration stat** tracking
- [ ] Create **alliance_strength** system for secondary characters
- [ ] Add **empathy_level** stat for Ellysa relationship
- [ ] Build **memory fragment collection** system
- [ ] Create flashback scene template for reusable memories
- [ ] Implement stat-based scene unlocking (e.g., empathy ≥ 40 unlocks backstory)

---

## 🎭 **ATO 3: CONFRONTAÇÃO E CONSEQUÊNCIAS** (Not Implemented)

### 🔴 Three Major Route Implementations

#### **ROTA A: SUBMISSÃO** (`ato2_ending = "submissao"`)

**Cena 1: Vida Perfeita**
- [ ] Create scene: `ato3_submissao_vida_perfeita`
- [ ] Apartment setting created by Ellysa
- [ ] NPC neighbors acting strangely
- [ ] Growing discomfort despite perfection
- [ ] **Choices:**
  - [ ] "Aceitar a vida perfeita" (freedom -5)
  - [ ] "Questionar sutilmente" (resistance +1)
  - [ ] "Tentar sair à força" (resistance +3, triggers punishment)

**Cena 2: Fissuras na Perfeição**
- [ ] Reality glitches become visible
- [ ] Memory inconsistencies discovered
- [ ] Choice to wake up or stay asleep

**Cena 3: Despertar Gradual**
- [ ] Breaking free from controlled reality
- [ ] Rejoining other resistance members
- [ ] Transition to unified Cena 7

#### **ROTA B: REBELIÃO** (`ato2_ending = "rebeliao"`)

**Cena 1: Guerra Declarada**
- [ ] Create scene: `ato3_rebeliao_guerra`
- [ ] All-out confrontation with Ellysa
- [ ] Physical/emotional consequences
- [ ] Pain mechanics (visual distortion, stat penalties)
- [ ] **Choices:**
  - [ ] "Continuar lutando" (resistance +5, relationship -2)
  - [ ] "Proteger o parceiro" (relationship +4, resistance -1)
  - [ ] "Buscar trégua temporária" (neutral path)

**Cena 2: Consequências Severas**
- [ ] Scars of rebellion (physical/mental)
- [ ] Other victims caught in crossfire
- [ ] Moral weight increases

**Cena 3: Reforços**
- [ ] Alliance system pays off
- [ ] United front against Ellysa
- [ ] Transition to unified Cena 7

#### **ROTA C: TERCEIRA VIA** (`ato2_ending = "terceira_via"`)

**Cena 1: Busca por Compreensão**
- [ ] Create scene: `ato3_terceira_via_busca`
- [ ] Investigation of Ellysa's true nature
- [ ] Discovery of "The System" (other entities)
- [ ] Revelation: Ellysa is not the only manipulator
- [ ] **Choices:**
  - [ ] "Investigar outras entidades" (entities_awareness +1)
  - [ ] "Focar em Ellysa apenas" (limited scope)
  - [ ] "Propor negociação" (empathy +3)

**Cena 2: Negociação**
- [ ] Diplomatic approach with Ellysa
- [ ] Understanding her pain and purpose
- [ ] Complex moral choices

**Cena 3: Revelação do Sistema**
- [ ] Multiple entities revealed
- [ ] Global manipulation conspiracy
- [ ] Choice of scope: personal freedom or global change?

### 🟠 Unified Ato 3 Scenes (All Routes Converge)

**Cena 7: Teste Supremo**
- [ ] Create convergence scene: `ato3_teste_supremo`
- [ ] Ultimate choice that defines character
- [ ] **Choices vary by route but include:**
  - [ ] "Sacrificar-se pelo parceiro"
  - [ ] "Sacrificar-se pela humanidade"
  - [ ] "Encontrar solução que salve todos"
  - [ ] "Aceitar que nem todos podem ser salvos"
- [ ] Sets ato3_choice variable for Final calculation

**Cena 8: Transição para o Final**
- [ ] Bridge to Ato 4
- [ ] Stat summary screen
- [ ] Preview of consequences
- [ ] Final stat calculations begin

### 🟡 Ato 3 Complex Mechanics
- [ ] Implement **moral_weight** stat (-100 to +100)
- [ ] Create **entities_awareness** counter (0-4)
- [ ] Build **sacrifice_willingness** tracking system
- [ ] Add **global_impact** stat for world-changing choices
- [ ] Create dynamic pain/punishment visual effects
- [ ] Implement reality glitch shader effects
- [ ] Build NPC behavior system for simulated reality
- [ ] Create consequence tracking for collateral damage

---

## 🎭 **ATO 4: RESOLUÇÃO E MÚLTIPLOS FINAIS** (Not Implemented)

### 🔴 Seven Major Endings Implementation

#### **Final 1: Liberdade Total**
**Conditions:** `resistance_level ≥ 80 AND freedom_meter ≥ 80 AND empathy_level < 40`

- [ ] Create ending scene: `final_liberdade_total`
- [ ] Revolution cutscene
- [ ] Ellysa destroyed
- [ ] Humanity freed from all entities
- [ ] Epilogue: chaotic but free world
- [ ] **Unlocks:**
  - [ ] Achievement: "Revolucionário"
  - [ ] Art gallery: Freedom ending CG
  - [ ] Music track: "Liberdade"

#### **Final 2: Harmonia Negociada**
**Conditions:** `empathy_level ≥ 70 AND alliance_strength ≥ 60 AND ato3_stance = "negociacao"`

- [ ] Create ending scene: `final_harmonia_negociada`
- [ ] Truce with Ellysa
- [ ] Limited but guided freedom for humanity
- [ ] Ellysa becomes advisor not controller
- [ ] Epilogue: balanced world with gentle guidance
- [ ] **Unlocks:**
  - [ ] Achievement: "Diplomata"
  - [ ] Art gallery: Harmony ending CG
  - [ ] Music track: "Equilíbrio"

#### **Final 3: Sacrifício Redentor**
**Conditions:** `sacrifice_willingness ≥ 80 AND empathy_level ≥ 60 AND ato3_choice = "sacrificio_humanidade"`

- [ ] Create ending scene: `final_sacrificio_redentor`
- [ ] Protagonist merges with Ellysa
- [ ] Becomes new benevolent entity
- [ ] Partner continues life with bittersweet memory
- [ ] Epilogue: new era of compassionate guidance
- [ ] **Unlocks:**
  - [ ] Achievement: "Redentor"
  - [ ] Secret ending unlock condition revealed
  - [ ] Music track: "Ascensão"

#### **Final 4: Amor Eterno Aprisionado**
**Conditions:** `relationship_level ≥ 90 AND freedom_meter < 30 AND ato2_ending = "submissao"`

- [ ] Create ending scene: `final_amor_aprisionado`
- [ ] Perfect bubble reality created by Ellysa
- [ ] Eternal happiness but no free will
- [ ] Ambiguous "good" ending
- [ ] Epilogue: question if happiness without freedom is real
- [ ] **Unlocks:**
  - [ ] Achievement: "Cativeiro Dourado"
  - [ ] Philosophy discussion mode
  - [ ] Music track: "Doce Ilusão"

#### **Final 5: Destruição Mútua**
**Conditions:** `moral_weight < -50 AND ato3_stance = "guerra_total" AND resistance_level ≥ 70`

- [ ] Create ending scene: `final_destruicao_mutua`
- [ ] Both protagonists and Ellysa destroyed
- [ ] Pyrrhic victory
- [ ] Humanity freed but at ultimate cost
- [ ] Epilogue: memorial for the fallen
- [ ] **Unlocks:**
  - [ ] Achievement: "Fim Trágico"
  - [ ] Bad ending gallery
  - [ ] Music track: "Cinzas"

#### **Final 6: Transcendência**
**Conditions:** `ellysa_memory_fragments = 20 AND empathy_level ≥ 80 AND entities_awareness = 4`

- [ ] Create ending scene: `final_transcendencia`
- [ ] Understanding of universal manipulation system
- [ ] All three merge into higher consciousness
- [ ] Humanity evolves beyond need for entities
- [ ] Epilogue: next stage of human evolution
- [ ] **Unlocks:**
  - [ ] Achievement: "Iluminação"
  - [ ] True ending marker
  - [ ] New Game+ mode
  - [ ] Music track: "Eternidade"

#### **Final 7: Recomeço**
**Conditions:** `loop_count ≥ 3 AND specific choice pattern across loops`

- [ ] Create ending scene: `final_recomeco`
- [ ] Time loop broken completely
- [ ] Fresh start without entity interference
- [ ] No memories of events but lessons learned unconsciously
- [ ] Epilogue: normal life with subtle hints
- [ ] **Unlocks:**
  - [ ] Achievement: "Além do Loop"
  - [ ] Developer commentary mode
  - [ ] Music track: "Novo Amanhecer"

### 🟠 Ending System Infrastructure

- [ ] **Create ending calculator function:**
  ```csharp
  public string DetermineEnding() {
      // Complex calculation based on all stats
      // Priority system for conflicting conditions
      // Returns ending scene label
  }
  ```

- [ ] **Build stat summary screen:**
  - [ ] Visual representation of all stats
  - [ ] Highlight key decisions that led to ending
  - [ ] Show "what if" alternate paths

- [ ] **Implement epilogue system:**
  - [ ] Text-based epilogue with time skips
  - [ ] Optional playable epilogue scenes
  - [ ] Partner perspective in sacrifice endings

- [ ] **Create ending gallery:**
  - [ ] Unlock tracking for all 7 endings
  - [ ] Percentage completion display
  - [ ] Hints for undiscovered endings

### 🟡 Post-Ending Content

- [ ] **Credits sequence** with dynamic music
- [ ] **Achievement showcase** screen
- [ ] **Playthrough statistics:**
  - [ ] Total choices made
  - [ ] Playtime
  - [ ] Scenes discovered
  - [ ] Stat chart visualization

- [ ] **New Game+ mode:**
  - [ ] Carry over specific unlocks
  - [ ] Access to hidden choices
  - [ ] Fast-forward through seen dialogue
  - [ ] Scene selection mode

---

## 🎮 **ADVANCED MECHANICS IMPLEMENTATION**

### 🔴 Relationship Systems

#### **Jealousy System** (`jealousy_level: 0-100`)
- [ ] Create jealousy stat tracking
- [ ] Trigger jealousy events based on choices
- [ ] **Low (0-30):** Healthy trust
- [ ] **Medium (31-60):** Minor conflicts, insecurity dialogue
- [ ] **High (61-100):** Possessive behavior, isolation from friends
- [ ] Integrate with relationship_level calculations
- [ ] Create visual indicators (UI color shift, character expressions)

#### **Abuse Detection System** (`abuse_level: 0-100`)
- [ ] Subtle tracking of manipulative choices
- [ ] **None (0-20):** Healthy relationship
- [ ] **Psychological (21-50):** Emotional manipulation, gaslighting
- [ ] **Severe (51-100):** Toxic patterns, trigger warnings
- [ ] Hidden stat (not shown to player initially)
- [ ] Revelation scene when threshold crossed
- [ ] Creates alternate "abusive relationship" ending branch

#### **Emotional Dependency** (`dependency_level: 0-100`)
- [ ] Track codependent choices
- [ ] **Independent (0-30):** Healthy autonomy
- [ ] **Balanced (31-60):** Mutual support
- [ ] **Codependent (61-100):** Unable to function separately
- [ ] Affects decision-making in crisis scenes
- [ ] Can lead to irrational sacrifice choices

#### **Relationship Secrets** (`secrets_count: 0-20`)
- [ ] Track undisclosed information
- [ ] Each secret increases trust barrier
- [ ] Revelation scenes when confronted
- [ ] Choice to confess or hide deeper
- [ ] Affects relationship_level cap

### 🟠 Ellysa Intervention System

- [ ] **Intervention tracker** (`ellysa_intervention: 0-100`)
  - [ ] Increases with high resistance
  - [ ] Decreases with submission
  - [ ] Triggers reality manipulation events

- [ ] **Intervention types:**
  - [ ] Memory alteration (subtle retcon of previous scenes)
  - [ ] Emotional amplification (jealousy boost, fear increase)
  - [ ] Physical manifestations (time loops, reality glitches)
  - [ ] Direct confrontations (forced choices)

- [ ] **Dynamic adaptation:**
  - [ ] AI reads player choice patterns
  - [ ] Ellysa adapts manipulation tactics
  - [ ] Personalized challenges based on weak stats

### 🟡 Memory & History System

- [ ] **Save-based history tracking:**
  ```csharp
  public class EllysaHistory {
      public List<string> pastDecisions;
      public Dictionary<string, int> choicePatterns;
      public int totalPlaythroughs;
  }
  ```

- [ ] **Cross-playthrough persistence:**
  - [ ] Decisions from previous saves influence new playthroughs
  - [ ] Ellysa references past timeline choices
  - [ ] Unlock meta-commentary in loop_count ≥ 2

- [ ] **Memory fragment collection:**
  - [ ] 20 hidden fragments throughout game
  - [ ] Each reveals piece of Ellysa's backstory
  - [ ] Required for Transcendência ending
  - [ ] Create collectible UI and gallery

### 🟢 Mini-Games & Interactive Elements

#### **Fernando's Musical Composition**
- [ ] Rhythm mini-game for guitar playing
- [ ] Success improves relationship_level
- [ ] Failure creates tension scene
- [ ] Unlockable songs

#### **Mia's Scientific Experiments**
- [ ] Puzzle mini-game for biological analysis
- [ ] Success reveals anomaly clues
- [ ] Builds resistance knowledge
- [ ] Unlockable journal entries

#### **Memory Reconstruction Puzzle**
- [ ] Match fragmented memories
- [ ] Corrupted vs true memory identification
- [ ] Success grants ellysa_memory_fragment
- [ ] Failure increases confusion stat

---

## 📝 **CONTENT CONVERSION WORKFLOW**

### 🔴 Markdown to Unity Pipeline

**For each StoryBook markdown file:**

1. **Parse Content:**
   - [ ] Extract scene structure
   - [ ] Identify speaker dialogues
   - [ ] Map choices and branches
   - [ ] Note stat effects

2. **Create Ren'Py equivalent:**
   - [ ] Write .rpy file with labels
   - [ ] Define character dialogues
   - [ ] Implement menu choices
   - [ ] Add jump statements

3. **Convert to Unity:**
   - [ ] Run `python3 tools/convert_story.py`
   - [ ] Generate DialogueData assets
   - [ ] Link scenes with nextSceneName
   - [ ] Assign audio/visual assets

4. **Integration:**
   - [ ] Add to StoryDatabase.cs
   - [ ] Link to scene flow
   - [ ] Test all branches
   - [ ] Verify stat tracking

### 🟠 Asset Creation Needs

**Per Act Requirements:**

#### **Ato 2 Assets:**
- [ ] Library background
- [ ] Additional character sprites (secondary characters)
- [ ] Memory distortion visual effects
- [ ] Ellysa full appearance sprite
- [ ] Background music: suspense, revelation themes

#### **Ato 3 Assets:**
- [ ] Apartment background (submissão route)
- [ ] War/conflict visual effects (rebelião route)
- [ ] Entity space background (terceira via route)
- [ ] Pain/damage visual overlays
- [ ] Reality glitch shader
- [ ] Background music: confrontation, despair, hope themes

#### **Ato 4 Assets:**
- [ ] 7 unique ending backgrounds
- [ ] Epilogue time-skip art
- [ ] Credits sequence visuals
- [ ] Achievement icons (15+ unique)
- [ ] Ending-specific music tracks (7 unique)

---

## 🔧 **TECHNICAL IMPLEMENTATION TASKS**

### 🔴 Core Systems Enhancement

#### **Stat System Expansion**
Current stats in GameStats.cs:
- ✅ relationship_level
- ✅ freedom_meter
- ✅ resistance_level
- ✅ ellysa_intervention
- ✅ loop_count

**Need to add:**
- [ ] alliance_strength (0-100)
- [ ] empathy_level (0-100)
- [ ] moral_weight (-100 to +100)
- [ ] global_impact (0-100)
- [ ] sacrifice_willingness (0-100)
- [ ] jealousy_level (0-100)
- [ ] abuse_level (0-100) [hidden]
- [ ] dependency_level (0-100)
- [ ] secrets_count (0-20)
- [ ] ellysa_memory_fragments (0-20)
- [ ] entities_awareness (0-4)
- [ ] collaboration_stat (0-100)

#### **Save System Enhancement**
Expand SaveSystem.cs:
- [ ] Add new stat fields to SaveData
- [ ] Implement cross-playthrough persistence
- [ ] Create EllysaHistory serialization
- [ ] Add ending unlock tracking
- [ ] Save achievement progress
- [ ] Gallery unlock persistence

#### **Choice System Upgrade**
Enhance DialogueManager.cs:
- [ ] Support multi-stat effects per choice
- [ ] Conditional choice availability (stat-gated)
- [ ] Timed choices (optional hardcore mode)
- [ ] Choice consequences preview (accessibility)
- [ ] Hidden choice tracking (secrets, abuse)

#### **Scene Flow Manager**
Create new SceneFlowManager.cs:
- [ ] Route determination logic
- [ ] Conditional scene loading
- [ ] Stat-based scene unlocking
- [ ] Loop detection and tracking
- [ ] Ending calculator integration

### 🟠 Visual Effects Systems

- [ ] **Shader Effects:**
  - [ ] Reality distortion shader
  - [ ] Time loop visual effect
  - [ ] Memory fragment shimmer
  - [ ] Pain/damage screen overlay
  - [ ] Glitch effect for NPC behaviors

- [ ] **Particle Systems:**
  - [ ] Ellysa manifestation particles
  - [ ] Memory reconstruction particles
  - [ ] Emotional aura effects
  - [ ] Loop reset visual

- [ ] **Camera Effects:**
  - [ ] Shake for reality breaks
  - [ ] Blur for confusion states
  - [ ] Color grading per emotional state
  - [ ] Zoom for intense moments

### 🟡 UI/UX Enhancements

- [ ] **Extended HUD:**
  - [ ] Relationship meter visualization
  - [ ] Hidden stat reveal toggle
  - [ ] Warning indicators (abuse, danger)
  - [ ] Memory fragment counter
  - [ ] Achievement progress tracker

- [ ] **Gallery System:**
  - [ ] Ending gallery with thumbnails
  - [ ] CG art unlock gallery
  - [ ] Music room (unlockable tracks)
  - [ ] Character profile viewer
  - [ ] Lore codex

- [ ] **Accessibility:**
  - [ ] Content warnings system
  - [ ] Adjustable text speed (already exists?)
  - [ ] Choice preview mode
  - [ ] Skip seen dialogue (New Game+)
  - [ ] Auto-save frequent checkpoints

---

## 📅 **IMPLEMENTATION TIMELINE PROPOSAL**

### **Phase 1: Foundation** (Weeks 1-2)
- [ ] Expand stat system in GameStats.cs
- [ ] Enhance SaveSystem.cs with new fields
- [ ] Create SceneFlowManager.cs
- [ ] Setup route determination logic
- [ ] Convert Ato 2 markdown to .rpy files

### **Phase 2: Ato 2 Implementation** (Weeks 3-5)
- [ ] Create all 8 Ato 2 scenes
- [ ] Implement collaboration & empathy stats
- [ ] Build alliance system
- [ ] Add memory fragment collection
- [ ] Test all branches thoroughly

### **Phase 3: Ato 3 Route A+B** (Weeks 6-8)
- [ ] Implement Submissão route (3 scenes + unified)
- [ ] Implement Rebelião route (3 scenes + unified)
- [ ] Create convergence scenes (7-8)
- [ ] Add moral_weight and sacrifice stats
- [ ] Visual effects for pain/reality glitches

### **Phase 4: Ato 3 Route C + Polish** (Weeks 9-10)
- [ ] Implement Terceira Via route
- [ ] Entity awareness system
- [ ] Global impact mechanics
- [ ] Polish all Ato 3 branches
- [ ] Test route divergence

### **Phase 5: Ato 4 Endings 1-4** (Weeks 11-13)
- [ ] Implement first 4 major endings
- [ ] Build ending calculator
- [ ] Create epilogue system
- [ ] Stat summary screen
- [ ] Achievement integration

### **Phase 6: Ato 4 Endings 5-7 + Special** (Weeks 14-15)
- [ ] Implement remaining 3 endings
- [ ] Secret ending conditions
- [ ] True ending unlock
- [ ] New Game+ mode
- [ ] Ending gallery

### **Phase 7: Advanced Mechanics** (Weeks 16-18)
- [ ] Jealousy system
- [ ] Abuse detection (hidden)
- [ ] Dependency tracking
- [ ] Relationship secrets
- [ ] Ellysa adaptation AI

### **Phase 8: Polish & Content** (Weeks 19-21)
- [ ] Mini-games (music, science, puzzles)
- [ ] Visual effects polish
- [ ] Audio integration
- [ ] Gallery systems
- [ ] Achievement tuning

### **Phase 9: Testing & Balance** (Weeks 22-24)
- [ ] Full playthrough testing (all routes)
- [ ] Stat balance adjustments
- [ ] Bug fixing
- [ ] Narrative continuity checks
- [ ] Performance optimization

### **Phase 10: Final Assets & Release Prep** (Weeks 25-26)
- [ ] Final art assets
- [ ] Complete music tracks
- [ ] Credits sequence
- [ ] Build for all platforms
- [ ] Marketing materials

**Total Estimated Time: 26 weeks (~6 months)**

---

## 🎯 **PRIORITY MATRIX**

### **MUST HAVE (Critical for MVP):**
1. ✅ Ato 1 completion (already done)
2. 🔴 Ato 2 full implementation
3. 🔴 Ato 3 at least 2 routes (Submissão + Rebelião)
4. 🔴 Ato 4 endings 1, 2, 5 (minimum viable endings)
5. 🔴 Expanded stat system
6. 🔴 Route determination logic

### **SHOULD HAVE (Important for quality):**
1. 🟠 Ato 3 Terceira Via route
2. 🟠 All 7 endings implemented
3. 🟠 Jealousy & dependency systems
4. 🟠 Memory fragment collection
5. 🟠 Visual effects for supernatural events
6. 🟠 Ending gallery

### **COULD HAVE (Nice additions):**
1. 🟡 Mini-games
2. 🟡 Abuse detection system
3. 🟡 New Game+ mode
4. 🟡 Music room
5. 🟡 Character profiles
6. 🟡 Developer commentary

### **WON'T HAVE (Future DLC):**
1. 🟢 Ellysa's standalone backstory
2. 🟢 Additional perspective routes
3. 🟢 Multiplayer/co-op mode
4. 🟢 Localization beyond Portuguese
5. 🟢 Mobile ports

---

## 📊 **PROGRESS TRACKING**

### **Completion Metrics:**

**Story Content:**
- Ato 1: ████████░░ 80% (4/5 core scenes)
- Ato 2: ░░░░░░░░░░ 0% (0/8 scenes)
- Ato 3: ░░░░░░░░░░ 0% (0/15+ scenes across routes)
- Ato 4: ░░░░░░░░░░ 0% (0/7 endings)

**Systems:**
- Basic Stats: ████████░░ 80% (5/11 stats)
- Advanced Mechanics: ░░░░░░░░░░ 0% (0/8 systems)
- Visual Effects: ░░░░░░░░░░ 0%
- Audio Integration: ██░░░░░░░░ 20%
- Save System: ████░░░░░░ 40%

**Assets:**
- Character Art: ███░░░░░░░ 30%
- Backgrounds: ███░░░░░░░ 30%
- Music: ██░░░░░░░░ 20%
- UI Elements: ████░░░░░░ 40%

**Overall Project: ██░░░░░░░░ 20%**

---

## 📌 **NEXT ACTIONS (Start Here)**

### **Immediate (This Week):**
1. [ ] Read through all StoryBook markdown files
2. [ ] Create detailed scene-by-scene breakdown for Ato 2
3. [ ] Expand GameStats.cs with new stat fields
4. [ ] Write Ato 2 Cena 1 in Ren'Py format
5. [ ] Setup basic route determination function

### **Short-term (This Month):**
1. [ ] Complete all Ato 2 .rpy files
2. [ ] Convert to Unity DialogueData assets
3. [ ] Implement collaboration and empathy stats
4. [ ] Create first Ellysa direct appearance scene
5. [ ] Test Ato 1 → Ato 2 transition

### **This Quarter Goals:**
1. [ ] Full Ato 2 playable
2. [ ] At least one Ato 3 route complete
3. [ ] Basic ending system functional
4. [ ] 2-3 endings playable
5. [ ] Visual effects for key moments

---

## 🔗 **DEPENDENCIES & BLOCKERS**

### **Dependencies:**
- ✅ Unity 2022.3 project setup (DONE)
- ✅ Basic dialogue system (DONE)
- ✅ Save system foundation (DONE)
- 🔴 Character art assets (IN PROGRESS - using placeholders)
- 🔴 Background art (IN PROGRESS - using placeholders)
- 🟡 Music composition (PENDING)
- 🟡 Sound effects library (PENDING)

### **Current Blockers:**
- None critical (can use placeholder assets)

### **Risks:**
- ⚠️ Scope creep (7 endings + 3 routes is ambitious)
- ⚠️ Asset production time (art/music may delay)
- ⚠️ Complexity of stat-based branching (requires careful testing)
- ⚠️ Balance of hidden mechanics (abuse system must be subtle)

---

## 🎓 **LEARNING & RESEARCH NEEDS**

- [ ] Study visual novel branching best practices
- [ ] Research subtle UI indicators for hidden stats
- [ ] Learn Unity shader programming for effects
- [ ] Study psychological manipulation representation in games
- [ ] Review content warning implementation standards
- [ ] Research accessibility in visual novels

---

## 📝 **NOTES & CONVENTIONS**

### **Naming Conventions:**
- Scene labels: `ato{N}_{route}_{scene_name}` (e.g., `ato2_lagrimas_gentis_mia`)
- Stat names: lowercase_with_underscores
- Choice tags: descriptive lowercase (e.g., "sacrificio_humanidade")
- Ending labels: `final_{ending_name}`

### **Stat Effect Guidelines:**
- Small change: ±1-2
- Medium change: ±3-5
- Large change: ±6-10
- Critical change: ±10+

### **Content Warnings:**
- Implement optional CW system
- Tag scenes with sensitive content
- Allow player to preview warnings
- Respect player boundaries

---

**Last updated:** 2026-01-03  
**Created by:** AI Assistant  
**For:** InvisibleScars Unity Project  
**Based on:** Assets/StoryData/StoryBook/ documentation

