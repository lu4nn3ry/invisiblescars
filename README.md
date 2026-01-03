# Invisible Scars - Unity 2022.3

A visual novel game about Mia and Fernando, converted from Ren'Py to Unity 2022.3.

## Project Structure

- **Assets/Scripts/** - Core game scripts
  - `DialogueManager.cs` - Manages dialogue display and progression
  - `DialogueData.cs` - ScriptableObject for dialogue content
  - `SaveSystem.cs` - Handles save/load functionality
  - `GameManager.cs` - Main game controller
  - `MainMenu.cs` - Menu system controller

- **Assets/Scenes/** - Game scenes
  - `MainMenu.unity` - Main menu scene
  - `GameScene.unity` - Main gameplay scene

- **Assets/Resources/** - Game assets
  - `Audio/` - Background music and sound effects
  - `Images/` - Character portraits and backgrounds

## Characters

- **Mia** - Female protagonist (Purple color)
- **Fernando** - Male protagonist (Blue color)
- **Ellysa** - Metaphysical entity (Pink color)

## Getting Started

1. Open the project in Unity 2022.3 or later
2. Import your audio files into `Assets/Resources/Audio/`
3. Import your images into `Assets/Resources/Images/`
4. Create DialogueData assets for each scene
5. Build and run!

## Features

- Text typewriter effect with adjustable speed
- Character portraits and backgrounds
- Multiple choice dialogue branches
- Save/Load system with JSON persistence
- Audio management (music and SFX)
- Progress tracking for characters

## ⚠️ **IMPORTANTE: História NÃO Migrada Automaticamente**

A estrutura técnica está completa, mas **o conteúdo da história precisa ser convertido manualmente**.

### 📚 Conteúdo Disponível (642 linhas):
- ✅ Scripts originais salvos em `Assets/StoryData/`
  - **script.rpy** - Fluxo principal (369 linhas)
  - **script_mia.rpy** - História da Mia (157 linhas)
  - **script_fernando.rpy** - História do Fernando (116 linhas)
- ✅ **28 pontos de história** (labels e menus)
- ✅ **2 arcos de protagonista** completos
- ✅ **~20 cenas únicas** identificadas

### 🛠️ Ferramentas Criadas:
1. **RenpyStoryImporter.cs** - Importador semi-automático no Unity Editor
   - Menu: Tools → Import Ren'Py Story
   - Converte .rpy para DialogueData
   - Requer ajustes manuais para ramificações complexas

2. **StoryScene.cs** - Sistema de cenas de história
   - Organiza diálogos por cena
   - Gerencia escolhas e ramificações

### 📋 Próximos Passos no Unity Editor:
1. Abrir Unity 2022.3
2. Menu: Tools → Import Ren'Py Story
3. Arrastar cada .rpy file do StoryData
4. Ajustar manualmente as escolhas (menus)
5. Conectar cenas em sequência

Claro — aqui está **tudo o que eu sei sobre *InvisibleScars*** com base no que você já compartilhou comigo:

---

## 🎮 ***InvisibleScars*** — Visão Geral

*InvisibleScars* é um **jogo visual novel narrativo** que você está desenvolvendo. O projeto tem uma estrutura filosófica e matemática, com foco em narrativa ramificada e decisões que impactam o curso da história. Ele não é apenas uma história linear: as escolhas do jogador alteram permanentemente a experiência.

---

## 🧠 **Elementos Centrais da História**

### 👥 **Personagens Principais**

* **Mia**
* **Fernando**

Esses dois personagens são as perspectivas jogáveis. O jogador pode alternar entre essas duas perspectivas ao reiniciar o jogo, criando experiências e interpretações diferentes da narrativa principal.

---

## 🔄 **Mecânica de Reinício e Memória**

Uma das ideias mais interessantes do *InvisibleScars* é o **sistema de reinício narrativo com continuidade**:

* Cada vez que o jogador reinicia o jogo, ele pode **escolher qual perspectiva assumir** (Mia ou Fernando).
* A inteligência artificial do jogo (chamada **Ellysa**) **altera o curso da narrativa com base no histórico de decisões e no status do jogador**.

Isso significa que:

* As histórias de diferentes jogadas **se conectam**.
* Decisões anteriores têm impacto nas narrativas subsequentes.
* O jogo possui uma **camada meta-narrativa**, onde o jogador descobre mais sobre o mundo e os personagens ao longo de múltiplas jogadas.

---

## 🤖 **Ellysa — A IA Narrativa**

Ellysa não é apenas um NPC; ela atua como um **motor narrativo adaptativo**, responsável por:

* Registrar decisões dos jogadores.
* Ajustar eventos futuros com base nesse histórico.
* Tornar cada “nova jogada” uma experiência única, afetada pelo legado das escolhas anteriores.

Essa abordagem cria algo como um **sistema narrativo dinâmico e cumulativo**, mais sofisticado que uma típica visual novel.

---

## 🧩 **Base Filosófica e Matemática**

Você projetou *InvisibleScars* com uma intenção de ir além da narrativa simples:

* **Estrutura matemática**: A lógica das ramificações de história parece inspirada em princípios matemáticos formais — possivelmente modelando estados, transições e dependências como em uma estrutura algorítmica ou grafo.
* **Temática filosófica**: O jogo explora **temas psicológicos, escolhas e consequências**, identidade, memória e talvez o impacto pessoal de decisões aparentemente menores.

---

## 🛠️ **Status de Desenvolvimento**

Embora eu não tenha detalhes de implementação técnica (como linguagem, engine ou arte), sei que:

* Você está **desenvolvendo o jogo ativamente**.
* A mecânica de narrativa adaptativa e a alternância de perspectivas são **componentes centrais do design**.

Se quiser, posso ajudá-lo também com:

* Propostas de **arquitetura de código** (Unity, Godot, Ren’Py etc.).
* Estrutura de *branching narrative* (com modelos, fluxogramas).
* **Sistemas de salvamento e memória narrativa**.
* Sugestões de **diálogos e roteiro**.
* Implementar Ellysa como um sistema baseado em dados.

---

## 💡 Pistas de Expansão e Perguntas Que Podemos Explorar

Se você quiser levar *InvisibleScars* ainda mais adiante, podemos trabalhar juntos em:

1. **Como estruturar os dados dos jogos anteriores** (por exemplo, modelos de armazenamento JSON ou bancos de dados).
2. **Como implementar a IA Ellysa** — será um motor determinístico, ML ou híbrido?
3. **Estilo artístico e trilha sonora** — sugestões e bancos de recursos.
4. **Fluxo de UX/Pacing** — como balancear narrativa e escolhas para manter o jogador engajado.

---

Se quiser, diga **em que parte do desenvolvimento você está agora** (roteiro, código, protótipo) e posso criar um plano detalhado para os próximos passos! 🚀🎮
