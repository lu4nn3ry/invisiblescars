# Invisible Scars - Story Content Reference

This folder contains the original Ren'Py story scripts for reference during Unity content creation.

## Story Files

### script.rpy (16KB, 369 lines)
Main story flow with character selection and progression system
- Character definitions (Mia, Fernando, Ellysa)
- Save/load system logic
- Story branching based on chosen protagonist
- Progress tracking

### script_mia.rpy (7.1KB, 157 lines)
Mia's story arc from her perspective
- Ato 1: Amor e Mistério
- Multiple decision points
- Interaction scenes with Fernando
- Mystery and supernatural elements

### script_fernando.rpy (5.7KB, 116 lines)
Fernando's story arc from his perspective
- Musical themes and violin playing
- Time loop mechanics
- Supernatural encounters with Ellysa
- Observation and investigation focus

## Converting to Unity

These files need to be converted into Unity's DialogueData ScriptableObjects.

### Key Story Elements to Migrate:

1. **Character Dialogues**
   - Mia's lines (color: #8A2BE2 purple, speed: 25 cps)
   - Fernando's lines (color: #00BFFF blue, speed: 25 cps)
   - Ellysa's lines (color: #FF1493 pink, speed: 10 cps)

2. **Scenes/Backgrounds**
   - bg_selectchar - Character selection
   - bg_schoolhall - School corridors
   - bg_sunset_music_room - Music room at sunset
   - bg_school_yard_evening - Evening courtyard
   - bg_courtyard - Main courtyard
   - bg_fernando_room_night - Fernando's room at night

3. **Audio Cues**
   - bg_music_room - Music room background
   - bg_school_yard - School yard ambience
   - bg_night_room - Night room ambience
   - sfx_whisper - Ellysa's whispers
   - sfx_guitar - Guitar/violin sounds

4. **Story Branches**
   - Character choice (Mia vs Fernando)
   - Multiple decision points in each arc
   - Progress tracking system
   - Loop mechanics (time repetition)

5. **Key Story Beats**
   - Initial character selection with Ellysa
   - Music room encounter
   - Supernatural reflections
   - Time anomalies
   - Building mystery around Ellysa

## Next Steps

1. Create StoryScene assets for each major scene
2. Add DialogueLine entries for each character line
3. Set up choices with proper branching
4. Assign background images and music
5. Implement progress tracking in SaveSystem

## Total Content
- **642 lines** of story content
- **~20 unique scenes**
- **Multiple branching paths**
- **2 protagonist perspectives**
