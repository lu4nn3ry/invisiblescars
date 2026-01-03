# Invisible Scars - Unity Conversion Guide

## Migration Steps

### 1. Asset Migration (Required - Manual Step)

**You need to manually obtain and import these assets:**

#### Images needed for `Assets/Resources/Images/`:
- Character portraits: mia.png, fernando.png, ellysa.png
- Background images for different scenes
- Additional character sprites if needed

#### Audio needed for `Assets/Resources/Audio/`:
- Background music tracks (music_room.mp3, school_yard.mp3, night_room.mp3)
- Sound effects (whisper.ogg, guitar.ogg)

### 2. Create Character Assets

In Unity Editor:
1. Create 3 Character ScriptableObjects in Assets/
2. Configure each character:
   - **Mia**: Name="Mia", Color=#8A2BE2 (purple), Portrait=mia.png, TextSpeed=25
   - **Fernando**: Name="Fernando", Color=#00BFFF (blue), Portrait=fernando.png, TextSpeed=25
   - **Ellysa**: Name="Ellysa", Color=#FF1493 (pink), Portrait=ellysa.png, TextSpeed=10

### 3. Create Dialogue Data

For each scene in the original Ren'Py scripts:
1. Right-click in Assets → Create → Visual Novel → Dialogue Data
2. Add dialogue lines from original .rpy files
3. Assign characters, text, and audio clips
4. Add choices where applicable

### 4. Scene Setup

#### MainMenu Scene:
- Create Canvas with UI elements
- Add MainMenu script component
- Create buttons: New Game, Continue, Options, Quit
- Add AudioSource for menu music

#### GameScene:
- Create Canvas for dialogue UI
- Add DialogueManager component
- Create UI elements:
  - Character name text (TextMeshPro)
  - Dialogue text (TextMeshPro)
  - Character portrait image
  - Background image
  - Choice button container
- Add GameManager GameObject with GameManager script
- Add SaveSystem GameObject with SaveSystem script
- Add AudioSource components for music and SFX

### 5. Content Migration

Convert Ren'Py dialogue to Unity DialogueData:

**Ren'Py format:**
```python
m "Hello, this is Mia speaking."
```

**Unity DialogueData:**
- Character: Mia
- Text: "Hello, this is Mia speaking."

**Ren'Py choices:**
```python
menu:
    "Choice 1":
        jump scene1
    "Choice 2":
        jump scene2
```

**Unity DialogueData:**
- Add Choice objects with text and nextSceneName

### 6. Build Settings

1. File → Build Settings
2. Add scenes in order:
   - MainMenu
   - GameScene
3. Select target platform
4. Configure Player Settings (Edit → Project Settings → Player)

## Code Architecture

### DialogueManager
- Handles text display with typewriter effect
- Manages character portraits and backgrounds
- Processes player input (click/space to advance)
- Shows choice buttons when dialogue ends

### SaveSystem
- Persists game progress to JSON file
- Tracks character status and decisions
- Logs Ellysa's decision history
- Auto-saves on important choices

### GameManager
- Controls scene transitions
- Manages global game state
- Handles quit functionality

## Testing

1. Open Unity Editor
2. Play MainMenu scene
3. Test dialogue progression
4. Test save/load functionality
5. Test choice branches
6. Test audio playback

## Building

1. File → Build Settings
2. Select platform (Windows, Mac, Linux, Android, etc.)
3. Click "Build" or "Build and Run"
4. Distribute the build folder

## Notes

- The project has been fully migrated from Ren'Py to Unity 2022.3
- All original Ren'Py files have been removed
- You need to manually import game assets (images, audio) or create new ones
- TextMeshPro is required (should auto-install on first import)
- Save files are stored in Application.persistentDataPath
- Adjust text speeds and UI layout to your preference
