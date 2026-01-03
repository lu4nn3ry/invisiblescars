# InvisibleScars - AI Coding Agent Instructions

## Project Overview
InvisibleScars is a hybrid visual novel game combining Ren'Py (primary narrative engine) and Unity (dialogue/UI prototyping). The game features branching narratives with character perspectives (Mia/Fernando) and adaptive AI (Ellysa) that modifies story based on player history.

## Architecture
- **Ren'Py Core**: `game/` directory contains narrative scripts, GUI, images, and saves. Main entry: `script.rpy`
- **Unity Components**: `Assets/Scripts/` provides dialogue management system (DialogueManager.cs, DialogueData.cs) and save system (SaveSystem.cs)
- **Data Flow**: Player choices update `persistent` variables in Ren'Py; Unity handles UI rendering and JSON-based saves

## Key Patterns
- **Character Definition**: Use `define` for characters with colors and images (e.g., `define m = Character('Mia', color="#8A2BE2")`)
- **Persistent State**: Track progress/decisions in `persistent.mia_status`/`persistent.fernando_status` dictionaries with keys: "progresso", "decisoes", "perfil"
- **Navigation**: Use `jump` for scene transitions, `menu` for choices, `call` for subroutines
- **Ellysa Integration**: Log decisions to "ellysa_history.txt" via `log_ellysa_decision()`; read history with `get_ellysa_history()`
- **Unity Dialogue**: Create `DialogueData` assets with `DialogueLine` lists, `Choice` options, and media references

## Development Workflows
- **Run Ren'Py Game**: Execute `renpy /path/to/project` from terminal (assumes Ren'Py installed)
- **Build Game**: Use Ren'Py launcher with `project.json` settings; outputs to platform-specific builds
- **Fix Script Errors**: Ensure `persistent` assignments are within `python` blocks or labels (see `errors.txt` for examples)
- **Unity Integration**: Build Unity project to generate dialogue prefabs; import assets into Ren'Py `game/` folder
- **Save Testing**: Use `SaveSystem.SaveGame()` in Unity; verify JSON at `Application.persistentDataPath/savegame.json`

## Conventions
- **Language**: All narrative text in Portuguese; code comments in English
- **File Naming**: Scripts prefixed by character (e.g., `script_mia.rpy`); Unity scripts PascalCase
- **Audio**: Define in `script.rpy` (e.g., `define bg_music_room = "audio/music_room.mp3"`); play with `play music`
- **Profiles**: Character profiles use "impulsivo", "reflexivo", "evasivo" traits for decision weighting

## Common Pitfalls
- Avoid direct `persistent` assignments outside python contexts (causes syntax errors)
- Ensure choice menus have consistent jump targets across perspectives
- Unity `DialogueData` must match Ren'Py character definitions for proper integration
- Test saves across restarts to verify Ellysa adaptation logic

## Key Files
- `game/script.rpy`: Main logic, character select, progress loading
- `game/script_mia.rpy`/`game/script_fernando.rpy`: Perspective-specific narratives
- `Assets/Scripts/DialogueManager.cs`: Unity dialogue UI controller
- `Assets/Scripts/SaveSystem.cs`: Cross-platform save handling</content>
<parameter name="filePath">/home/luann/Documentos/GitHub/invisiblescars/.github/copilot-instructions.md