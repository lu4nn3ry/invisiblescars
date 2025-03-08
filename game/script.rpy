define m = Character('Mia', color="#8A2BE2", image="mia.png", what_slow_cps=25)  # Mia (Protagonista feminina)
define f = Character('Fernando', color="#00BFFF", image="fernando.png", what_slow_cps=25)  # Fernando (Protagonista masculino)
define e = Character('...', color="#FF1493", image="ellysa.png",  what_slow_cps=10)

define bg_music_room = "audio/music_room.mp3"
define bg_school_yard = "audio/school_yard.mp3"
define bg_night_room = "audio/night_room.mp3"
define sfx_whisper = "audio/whisper.ogg"
define sfx_guitar = "audio/guitar.ogg"
define persistent.pov = ""
define config.default_text_cps = 25  # Controla a velocidade do texto (40 caracteres por segundo)



label start:
    scene bg selectchar with fade
    menu:
        "Escolher Mia":
            $ persistent.pov = "mia"
            jump historia_mia
        "Escolher Fernando":
            $ persistent.pov = "fernando"
            jump historia_fernando
    return

