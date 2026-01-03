# InvisibleScars - AI Coding Agent Instructions

## Project Overview
InvisibleScars is a visual novel game converted from Ren'Py to Unity 2022.3, featuring branching narratives with character perspectives (Mia/Fernando) and adaptive AI (Ellysa) that modifies story based on player history.

## Architecture
- **Unity Core**: `Assets/` directory contains scripts, scenes, and story data. Main gameplay in `GameScene.unity`
- **Story Data**: `Assets/StoryData/` contains original Ren'Py scripts and converted JSON. Converted to `DialogueData` ScriptableObjects
- **Data Flow**: Player choices update persistent variables (stored in JSON saves); Unity handles UI rendering and save system

## Key Patterns
- **Character Definition**: In Ren'Py: `define m = Character('Mia', color="#8A2BE2")`; In Unity: `DialogueData` with character colors and speeds (Mia: purple #8A2BE2, Fernando: blue #00BFFF, Ellysa: pink #FF1493)
- **Persistent State**: Track progress/decisions in save JSON with keys: "progresso", "decisoes", "perfil"
- **Navigation**: In Ren'Py: `jump` for scene transitions, `menu` for choices; In Unity: `DialogueManager` handles dialogue progression and choices
- **Ellysa Integration**: Decisions logged to "ellysa_history.txt" via `log_ellysa_decision()`; history read with `get_ellysa_history()`
- **Unity Dialogue**: Create `DialogueData` assets with `DialogueLine` lists, `Choice` options, and media references (backgrounds, portraits, audio)

## Development Workflows
- **Setup Project**: Execute `python3 tools/auto_setup_unity.py` to automatically convert Ren'Py story to JSON and generate Unity assets (scenes, prefabs, DialogueData)
- **Convert Story**: Run `python3 tools/convert_story.py` to parse .rpy files to JSON; use `JSONStoryImporter.cs` in Unity Editor (Tools → Import Story from JSON) to create DialogueData assets
- **Run Game**: Open project in Unity 2022.3+, build to target platform using Unity's build settings
- **Fix Script Errors**: Check `logs/errors.txt`, `logs/log.txt`, `logs/traceback.txt` for issues; ensure JSON structure matches expected DialogueData format

## Conventions
- **Language**: All narrative text in Portuguese; code comments in English
- **File Naming**: Story scripts prefixed by character (e.g., `script_mia.rpy`); Unity scripts PascalCase (e.g., `DialogueManager.cs`)
- **Audio**: Defined in Ren'Py as `define bg_music_room = "audio/music_room.mp3"`; in Unity loaded from `Assets/Resources/Audio/`
- **Profiles**: Character profiles use "impulsivo", "reflexivo", "evasivo" traits for decision weighting

## Common Pitfalls
- Persistent assignments must be within python blocks or labels (now handled via `SaveSystem.cs` and JSON)
- Choice menus need consistent jump targets across perspectives (now Choice options in DialogueData must link correctly)
- Unity `DialogueData` must match character definitions for proper color and speed display
- Test saves across restarts to verify Ellysa adaptation logic (check `ellysa_history.txt`)

## Key Files
- `Assets/StoryData/script.rpy`: Main logic, character select, progress loading
- `Assets/StoryData/script_mia.rpy`/`script_fernando.rpy`: Perspective-specific narratives
- `Assets/Scripts/DialogueManager.cs`: Unity dialogue UI controller with typewriter effect
- `Assets/Scripts/SaveSystem.cs`: Cross-platform save handling with JSON persistence
- `tools/convert_story.py`: Python script for Ren'Py to JSON conversion
- `tools/auto_setup_unity.py`: Automated Unity project setup script</content>
<parameter name="filePath">/home/luann/Documentos/GitHub/invisiblescars/.github/copilot-instructions.md