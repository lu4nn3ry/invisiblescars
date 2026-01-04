# InvisibleScars - AI Coding Agent Instructions
Use only CLI commands and code relevant to the InvisibleScars project without need a Unity Editor.

Toda vez que puder migre ate ficar com  essa estrutura base de pastas e arquivos:
Assets/Scripts/
├── _Bootstrap/                      # Inicialização do jogo
│   └── GameBootstrapper.cs          # Ponto de entrada único
│
├── Services/                        # Serviços globais (Singletons organizados)
│   ├── ServiceLocator.cs            # Registro central de serviços
│   ├── SaveService.cs               # Persistência
│   ├── AudioService.cs              # Áudio centralizado
│   └── SceneService.cs              # Transições de cena
│
├── Features/                        # Agrupado por funcionalidade
│   ├── Dialogue/
│   │   ├── DialogueController.cs    # Lógica de fluxo
│   │   ├── DialogueUI.cs            # Apenas renderização
│   │   └── DialogueData.cs          # ScriptableObject
│   │
│   ├── Terrain/
│   │   ├── TerrainGenerator.cs      # Apenas geração de altura
│   │   ├── TerrainMesher.cs         # Apenas criação de mesh
│   │   ├── TerrainDecorator.cs      # Apenas decorações
│   │   └── ChunkManager.cs          # Apenas gerenciamento de chunks
│   │
│   ├── Character/
│   │   ├── CharacterController.cs
│   │   ├── CharacterData.cs
│   │   └── CharacterSelect/
│   │
│   └── Combat/                      # (Colossus, etc)
│       ├── ColossusController.cs
│       └── WeakPointSystem.cs
│
├── Shared/                          # Utilitários reutilizáveis
│   ├── Extensions/
│   ├── Events/                      # Sistema de eventos
│   └── Utils/
│
└── Data/                            # ScriptableObjects e configs
    ├── Characters/
    ├── Dialogues/
    └── Settings/


## Project Overview
InvisibleScars is a visual novel game converted from Ren'Py to Unity 2022.3, featuring branching narratives with character perspectives (Mia/Fernando) and adaptive AI (Ellysa) that modifies story based on player history. The game explores psychological themes through cumulative decision-making across playthroughs.

## Architecture
- **Unity Core**: `Assets/` directory contains scripts, scenes, and story data. Main gameplay in `GameScene.unity`
- **Story Data**: `Assets/StoryData/` contains original Ren'Py scripts and converted JSON. Converted to `DialogueData` ScriptableObjects with `DialogueLine` lists, `Choice` options, and media references
- **Data Flow**: Player choices update persistent `SaveData` (JSON with `CharacterStatus` for Mia/Fernando progress/decisions; `ellysaHistory` list); Unity handles UI rendering via `DialogueManager` and save system via `SaveSystem`
- **Ellysa Integration**: Decisions logged to `ellysaHistory` in save JSON; history read via `SaveSystem.GetEllysaHistory()` for adaptive storytelling

## Key Patterns
- **Character Definition**: In Ren'Py: `define m = Character('Mia', color="#8A2BE2")`; In Unity: `Character` ScriptableObjects with name, `textColor` (Mia: #8A2BE2 purple, Fernando: #00BFFF blue, Ellysa: #FF1493 pink), portrait Sprite, `textSpeed`
- **Persistent State**: Track progress/decisions in `SaveData` JSON with keys: "progresso", "decisoes", "ellysaHistory"; accessed via `SaveSystem.Instance.GetMiaStatus().progresso`
- **Navigation**: In Ren'Py: `jump` for scene transitions, `menu` for choices; In Unity: `DialogueManager.StartDialogue(DialogueData)` handles progression; choices load scenes via `SceneManager.LoadScene(choice.nextSceneName)`
- **Ellysa Adaptation**: Log decisions with `SaveSystem.Instance.LogDecision(choice.text)` on choice selection; history influences future narratives (implementation pending)
- **Unity Dialogue**: Create `DialogueData` assets with `dialogueLines` (character + text), `choices` (text + nextSceneName), `backgroundMusic`/`backgroundImage` references from `Resources/`

## Development Workflows
- **Setup Project**: Execute `python3 tools/auto_setup_unity.py` to automatically convert Ren'Py story to JSON, generate Unity assets (scenes, prefabs, DialogueData), and create meta files (no Unity Editor needed)
- **Convert Story**: Run `python3 tools/convert_story.py` to parse .rpy files to JSON in `Assets/StoryData/Converted/`; use `RenpyStoryImporter.cs` in Unity Editor (Tools → Import Ren'Py Story) to create DialogueData assets
- **Run Game**: Open project in Unity 2022.3+, build to target platform using Unity's build settings or `./tools/build_linux.sh` for Linux standalone
- **Fix Script Errors**: Check `logs/errors.txt`, `logs/log.txt`, `logs/traceback.txt` for issues; ensure JSON structure matches expected DialogueData format (e.g., character names match defined Characters)
- **Build via CLI**: Use Unity batch mode: `Unity -quit -batchmode -projectPath . -buildLinux64Player Build/Linux/InvisibleScars.x86_64`

## Conventions
- **Language**: All narrative text in Portuguese; code comments in English
- **File Naming**: Story scripts prefixed by character (e.g., `script_mia.rpy`); Unity scripts PascalCase (e.g., `DialogueManager.cs`); DialogueData assets named after labels (e.g., `start.asset`)
- **Audio**: Defined in Ren'Py as `define bg_music_room = "audio/music_room.mp3"`; in Unity loaded from `Assets/Resources/Audio/` via `Resources.Load<AudioClip>()`
- **Profiles**: Character profiles use traits for decision weighting (e.g., "impulsivo", "reflexivo", "evasivo") stored in persistent variables
- **JSON Structure**: Save file at `Application.persistentDataPath/savegame.json` with `SaveData` containing `miaStatus`/`fernandoStatus` (each with `progresso` int, `decisoes` List<string>), `ellysaHistory` List<string>

## Common Pitfalls
- Persistent assignments must be within python blocks or labels (now handled via `SaveSystem.cs` JSON persistence)
- Choice menus need consistent jump targets across perspectives (ensure `Choice.nextSceneName` links correctly in DialogueData)
- Unity `DialogueData` must match character definitions for proper color/speed display (create Character assets first)
- Test saves across restarts to verify Ellysa adaptation logic (check `ellysaHistory` in save JSON)
- Audio clips must be in `Resources/Audio/` subfolders (e.g., `Audio/Music/`, `Audio/UI/`) for `Resources.Load()` to work
- Typewriter effect skips on click/space only if not typing; ensure `Update()` handles input correctly

## Key Files
- `Assets/StoryData/script.rpy`: Main logic, character select, progress loading (369 lines)
- `Assets/StoryData/script_mia.rpy`/`script_fernando.rpy`: Perspective-specific narratives (157/116 lines)
- `Assets/Scripts/DialogueManager.cs`: Unity dialogue UI controller with typewriter effect, choice handling, audio management
- `Assets/Scripts/SaveSystem.cs`: Cross-platform save handling with JSON persistence, Ellysa history logging
- `Assets/Scripts/DialogueData.cs`: ScriptableObject for dialogue content, characters, choices
- `tools/convert_story.py`: Python script for Ren'Py to JSON conversion (parses labels, dialogues, menus)
- `tools/auto_setup_unity.py`: Automated Unity project setup script (generates assets, scenes, prefabs, meta files)
- `tools/build_linux.sh`: CLI build script using Unity batch mode</content>
<parameter name="filePath">/home/luann/Documentos/GitHub/invisiblescars/.github/copilot-instructions.md