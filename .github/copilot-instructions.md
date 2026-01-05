# InvisibleScars - AI Coding Agent Instructions

## Project Overview
Unity 2022.3 visual novel + procedural 3D world. Two systems: **Visual Novel** (Ren'Py converted) with Mia/Fernando perspectives and adaptive AI (Ellysa), and **Procedural Terrain** (Genshin Impact-style) with biomes, climate, cities, and buildings.

## Architecture

### Core Singletons (DontDestroyOnLoad)
- `SaveSystem.Instance` - JSON persistence at `Application.persistentDataPath/savegame.json`
- `GameStats.Instance` - Runtime stats (relationshipLevel, freedomMeter, loopCount, 20+ tracked vars)
- `DialogueManager.Instance` - Dialogue UI with typewriter effect
- `BiomeManager.Instance`, `ClimateManager.Instance`, `CityManager.Instance` - Procedural world systems
- `PlayerInventory.Instance` - Player items, equipment, gold
- `MinecraftInventoryUI.Instance` - Minecraft-style inventory grid UI
- `GTAMinimapUI.Instance` - GTA SA-style circular minimap

### Data Flow
```
SaveData ←→ SaveSystem ←→ GameStats (runtime sync)
                ↓
        DialogueManager → SceneManager.LoadScene(choice.nextSceneName)
```

### Directory Structure
```
Assets/Scripts/
├── DialogueManager.cs, SaveSystem.cs, GameStats.cs  # Core systems
├── DialogueData.cs                                   # ScriptableObject: dialogueLines, choices
├── AI/                                              # LLM Integration
│   └── OllamaClient.cs                              # Ollama gemma3:1b for NPC dialogues
├── Inventory/                                       # Item/inventory system
│   ├── InventorySystem.cs                           # Player inventory + equipment
│   └── ItemDatabase.cs                              # All items (weapons, armor, potions, clues)
├── NPCs/                                            # NPC Shopkeepers
│   ├── NPCShopkeeper.cs                             # Base shopkeeper with LLM dialogues
│   ├── SpecializedShopkeepers.cs                    # Blacksmith, Armorer, Tailor, Alchemist, Informant
│   └── NPCShopSpawner.cs                            # Spawns NPCs in settlements
├── Player/
│   └── PlayerNPCInteraction.cs                      # Player-NPC interaction system
├── UI/
│   ├── ShopUI.cs                                    # Shop interface with buy/sell
│   ├── MinecraftInventoryUI.cs                      # Minecraft-style grid inventory (9x4)
│   ├── GTAMinimapUI.cs                              # GTA SA-style circular minimap
│   ├── MobileTouchControls.cs                       # Virtual joystick + action buttons
│   └── GameUISetup.cs                               # Auto-setup for inventory + minimap
├── ProceduralTerrain/                               # 3D world generation
│   ├── Biomes/ (BiomeManager, BiomeTypes - 20+ biomes)
│   ├── Climate/ (ClimateManager - weather, day/night, seasons)
│   ├── Cities/ (CityManager - settlements, roads)
│   ├── Buildings/ (BuildingGenerator - 40+ types)
│   ├── Structures/ (StructureGenerator - trees, rocks, 25+ types)
│   └── ColossusEnemy.cs                             # Giant enemy boss
└── ProceduralTerrainGenerator.cs                    # Chunk-based terrain with noise
```

### Scenes
- `MainMenu.unity` → `CharacterSelect.unity` → `GameScene.unity` (visual novel)
- `start3d.unity` (procedural 3D world with `Start3DProceduralSetup.cs`)

## Key Patterns

### Dialogue System
```csharp
// DialogueData.cs - Create via Assets → Create → Visual Novel → Dialogue Data
dialogueLines: [{character: {name, textColor, textSpeed}, text}]
choices: [{text, nextSceneName}]
backgroundMusic, backgroundImage  // from Resources/
```

### Save System Integration
```csharp
SaveSystem.Instance.LogDecision(choice.text);  // Logs to ellysaHistory + choiceHistory
GameStats.Instance.ModifyStat("freedom", +10); // Auto-syncs on save
```

### Procedural World Usage
```csharp
BiomeData biome = BiomeManager.Instance.GetBiome(x, z, height);
WeatherType weather = ClimateManager.Instance.currentWeather;
CityManager.Instance.GenerateWorld();  // Generates all settlements + roads
```

### NPC Shop System (LLM Dialogues)
```csharp
// Requires: ollama pull gemma3:1b && ollama serve
// NPCs auto-spawn in settlements with LLM-generated dialogues

// Manual NPC interaction
NPCShopkeeper npc = NPCShopSpawner.Instance.GetNearestNPC(position, 5f);
npc.Interact();  // Opens shop UI

// Buy/Sell items
npc.TryBuyItem(itemData);  // Checks gold, generates dialogue
npc.TrySellItem(itemData);

// Ask for gossip/quests
npc.AskForGossip();  // LLM generates rumors/clues
npc.AskForQuest();

// Inventory management
PlayerInventory.Instance.AddItem(item, 1);
PlayerInventory.Instance.SpendGold(100);
PlayerInventory.Instance.EquipItem(weapon);
```

### UI Systems (Inventory & Minimap)
```csharp
// Minecraft-style Inventory (Press I to toggle)
MinecraftInventoryUI.Instance.OpenInventory();
MinecraftInventoryUI.Instance.RefreshInventory();
MinecraftInventoryUI.Instance.SelectHotbarSlot(0);  // 1-9 keys
InventoryItem item = MinecraftInventoryUI.Instance.GetSelectedHotbarItem();

// GTA SA-style Minimap (always visible)
GTAMinimapUI.Instance.SetPlayer(playerTransform);
GTAMinimapUI.Instance.SetColossusTarget(colossusTransform);
GTAMinimapUI.Instance.TrackObject(npc.transform, Color.green, IconShape.Circle);
GTAMinimapUI.Instance.SetLocationName("DARK FOREST");
GTAMinimapUI.Instance.UpdateHealthBar(0.75f);  // 75% health
GTAMinimapUI.Instance.ZoomIn();  // +/- keys

// Quick setup (add GameUISetup to scene)
// Automatically creates inventory + minimap and finds player/colossus
```

## Development Workflows

### CLI Commands (No Unity Editor Required)
```bash
python3 tools/auto_setup_unity.py    # Full setup: converts story, creates assets/scenes
python3 tools/convert_story.py       # Ren'Py .rpy → JSON in StoryData/Converted/
./tools/build_linux.sh               # Linux build via Unity batch mode
./tools/build_android.sh             # Android APK/AAB build (menu interativo)
./tools/build_android.sh --dev       # Build APK desenvolvimento
./tools/build_android.sh --release   # Build APK release
./tools/build_android.sh --aab       # Build AAB (Google Play)
./tools/build_android.sh --install   # Instalar APK no dispositivo
```

### Unity Editor
- **Import Story**: Tools → Import Ren'Py Story (uses `RenpyStoryImporter.cs`)
- **Create Dialogue**: Assets → Create → Visual Novel → Dialogue Data

## Conventions
- **Language**: Narrative in Portuguese, code comments in English
- **Character Colors**: Mia=#8A2BE2 (purple), Fernando=#00BFFF (blue), Ellysa=#FF1493 (pink)
- **Audio Paths**: `Resources/Audio/Music/`, `Resources/Audio/UI/` for `Resources.Load<AudioClip>()`
- **Namespaces**: `ProceduralWorld.Biomes`, `ProceduralWorld.Cities`, `ProceduralWorld.Buildings`, `InvisibleScars.AI`, `InvisibleScars.NPCs`, `InvisibleScars.Inventory`, `InvisibleScars.UI`
- **NPC Shop Types**: `Weapons`, `Armor`, `Clothing`, `Potions`, `Clues`, `General`, `Magic`, `Food`
- **Item Rarities**: `Common` (white), `Uncommon` (green), `Rare` (blue), `Epic` (purple), `Legendary` (gold)

## Common Pitfalls
- **Meta files**: Always create `.meta` for new scripts (use GUID generator or let Unity create)
- **Resources.Load**: Paths relative to `Resources/` folder, no extension (e.g., `"Audio/Music/main_theme"`)
- **Singleton access**: Check `Instance != null` before accessing (may not exist in all scenes)
- **SaveData sync**: Call `SaveSystem.Instance.SaveGame()` after stat changes to persist
- **Chunk coordinates**: Use `Vector2Int` for chunk grid, `Vector3` for world positions

## Key Files Reference
| File | Purpose |
|------|---------|
| [SaveSystem.cs](Assets/Scripts/SaveSystem.cs) | JSON save/load, Ellysa history, GameStats sync |
| [GameStats.cs](Assets/Scripts/GameStats.cs) | 20+ tracked stats, ModifyStat() API |
| [DialogueManager.cs](Assets/Scripts/DialogueManager.cs) | UI, typewriter, choice handling |
| [ProceduralTerrainGenerator.cs](Assets/Scripts/ProceduralTerrain/ProceduralTerrainGenerator.cs) | Chunk-based terrain, noise generation |
| [CityManager.cs](Assets/Scripts/ProceduralTerrain/Cities/CityManager.cs) | Settlement generation, road networks |
| [tools/auto_setup_unity.py](tools/auto_setup_unity.py) | CLI project setup without Unity Editor |</content>
<parameter name="filePath">/home/luann/Documentos/GitHub/invisiblescars/.github/copilot-instructions.md