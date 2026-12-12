# Invisible Scars - Definições de Personagens
# Personagens principais, sprites e suas características

# === DEFINIÇÕES DE PERSONAGENS ===


# Protagonistas
define mia = Character("Mia", color="#4a9d4a", who_color="#2e7d2e")
define fernando = Character("Fernando", color="#4169e1", who_color="#1e3ba3")

# Antagonista/Entidade
define ellysa = Character("Ellysa", color="#8a2be2", who_color="#6a1b9a")
define rc = Character("RC", color="#ff1493", who_color="#b8006b")

# Narração por perspectiva
define mia_thoughts = Character("Mia", color="#4a9d4a", who_color="#2e7d2e", kind=nvl)
define fernando_thoughts = Character("Fernando", color="#4169e1", who_color="#1e3ba3", kind=nvl)

# Voz misteriosa/sussurros
define mysterious_voice = Character("???", color="#8a2be2", who_color="#6a1b9a")

# Outros casais do Ato 3
define ana = Character("Ana", color="#ffb6c1", who_color="#ff69b4")
define carlos = Character("Carlos", color="#87ceeb", who_color="#4682b4")
define sarah = Character("Sarah", color="#daa520", who_color="#b8860b")
define miguel = Character("Miguel", color="#cd853f", who_color="#a0522d")
define elena = Character("Elena", color="#9370db", who_color="#663399")

# Versões jovens para flashbacks
define young_elisa = Character("Elisa", color="#ffc0cb", who_color="#ff1493")
define young_ricardo = Character("Ricardo", color="#98fb98", who_color="#32cd32")

# Outras entidades
define entity_fortuna = Character("Fortuna", color="#ffd700", who_color="#daa520")
define entity_harmony = Character("Harmony", color="#ff7f50", who_color="#ff6347")
define entity_destiny = Character("Destiny", color="#da70d6", who_color="#ba55d3")
define entity_serenity = Character("Serenity", color="#87cefa", who_color="#4169e1")

# Forma humana de Ellysa
define ellysa_human = Character("Elisa", color="#dda0dd", who_color="#9370db")

# === SPRITES DOS PERSONAGENS ===

# Mia - Protagonista Feminina
# Bióloga em formação, empática e determinada
image mia neutral = "images/recovered/mia.png"
image mia happy = "images/recovered/mia.png"
image mia sad = "images/recovered/mia.png"
image mia curious = "images/recovered/mia.png"
image mia shocked = "images/recovered/mia.png"
image mia worried = "images/recovered/mia.png"
image mia serious = "images/recovered/mia.png"
image mia determined = "images/recovered/mia.png"
image mia surprised = "images/recovered/mia.png"

# Fernando - Protagonista Masculino  
# Matemático, lógico e músico
image fernando neutral = "images/recovered/fernando.png"
image fernando happy = "images/recovered/fernando.png"
image fernando sad = "images/recovered/fernando.png"
image fernando thinking = "images/recovered/fernando.png"
image fernando surprised = "images/recovered/fernando.png"
image fernando serious = "images/recovered/fernando.png"
image fernando determined = "images/recovered/fernando.png"
image fernando thoughtful = "images/recovered/fernando.png"

# Ellysa/RC - Deusa do Amor e Destino
# Manipuladora, etérea, com múltiplas formas
image ellysa mysterious = "images/recovered/ellysa.png"
image ellysa divine = "images/recovered/ellysa.png"
image ellysa ethereal = "images/recovered/ellysa.png"
image ellysa angry = "images/recovered/ellysa.png"
image ellysa sad = "images/recovered/ellysa.png"
image ellysa jealous = "images/recovered/ellysa.png"
image ellysa satisfied = "images/recovered/ellysa.png"
image ellysa thinking = "images/recovered/ellysa.png"
image ellysa surprised = "images/recovered/ellysa.png"

# Ciclo de caminhada: spritesheet transparente com 8 quadros horizontais
# (2688 x 1512; cada quadro tem 336 px de largura).
image ellysa walking = Animation(
    Crop((0,    250, 336, 1000), "images/ellysa_swalking.png"), 0.12,
    Crop((336,  250, 336, 1000), "images/ellysa_swalking.png"), 0.12,
    Crop((672,  250, 336, 1000), "images/ellysa_swalking.png"), 0.12,
    Crop((1008, 250, 336, 1000), "images/ellysa_swalking.png"), 0.12,
    Crop((1344, 250, 336, 1000), "images/ellysa_swalking.png"), 0.12,
    Crop((1680, 250, 336, 1000), "images/ellysa_swalking.png"), 0.12,
    Crop((2016, 250, 336, 1000), "images/ellysa_swalking.png"), 0.12,
    Crop((2352, 250, 336, 1000), "images/ellysa_swalking.png"), 0.12
)

# Outros Casais do Ato 3
# Ana e Carlos - Os Submissos Felizes
image ana_happy = "images/recovered/mia.png"
image carlos_content = "images/recovered/fernando.png"

# Sarah e Miguel - Os Resistentes Antigos
image sarah_determined = "images/recovered/mia.png"
image miguel_scarred = "images/recovered/fernando.png"

# Elena - A Perdida
image elena_desperate = "images/recovered/ellysa.png"

# Versões jovens para flashbacks
image young_elisa happy = "images/recovered/ellysa.png"
image young_elisa shocked = "images/recovered/ellysa.png"
image young_elisa desperate = "images/recovered/ellysa.png"
image young_ricardo happy = "images/recovered/fernando.png"

# Imagens usadas sem sprite nos repositorios — reutilizam arte existente
# para nao deixar cena sem sprite (regra: nao inventar substitutos).
image cosmic_entity = "images/recovered/ellysa.png"
image young_elisa = "images/recovered/ellysa.png"
image young_ricardo = "images/recovered/ellysa.png"

# Forma humana de Ellysa
image ellysa_human = "images/recovered/ellysa.png"

# Entidades misteriosas
image mysterious_entities = "images/recovered/bg_entities_dimension.png"

# Fragmentos de memória
image memory_fragment = "images/recovered/bg_cosmic_space.png"

# === EFEITOS ESPECIAIS ===

# Efeitos para manifestações sobrenaturais
image effect_mysterious = Solid("#8a2be233")
image effect_time_distortion = Solid("#4169e122")
image effect_memory_fragment = Solid("#ffd70022")
image effect_divine_presence = Solid("#ffffff22")

# Expressões ainda sem arte própria usam o sprite recuperado do personagem,
# evitando referências a imagens inexistentes durante as cenas finais.
image mia empathetic = "images/recovered/mia.png"
image mia mature = "images/recovered/mia.png"
image mia crying = "images/recovered/mia.png"
image mia mourning = "images/recovered/mia.png"
image mia content = "images/recovered/mia.png"
image mia scientist = "images/recovered/mia.png"
image mia older_happy = "images/recovered/mia.png"
image mia enlightened = "images/recovered/mia.png"
image mia transcended = "images/recovered/mia.png"
image mia distant = "images/recovered/mia.png"
image mia fulfilled = "images/recovered/mia.png"
image mia balanced = "images/recovered/mia.png"

image fernando conflicted = "images/recovered/fernando.png"
image fernando mature = "images/recovered/fernando.png"
image fernando crying = "images/recovered/fernando.png"
image fernando mourning = "images/recovered/fernando.png"
image fernando content = "images/recovered/fernando.png"
image fernando programmer = "images/recovered/fernando.png"
image fernando older_happy = "images/recovered/fernando.png"
image fernando enlightened = "images/recovered/fernando.png"
image fernando transcended = "images/recovered/fernando.png"
image fernando distant = "images/recovered/fernando.png"
image fernando fulfilled = "images/recovered/fernando.png"
image fernando balanced = "images/recovered/fernando.png"

image ellysa desperate = "images/recovered/ellysa.png"
image ellysa grateful = "images/recovered/ellysa.png"
image ellysa gentle = "images/recovered/ellysa.png"
image ellysa hopeful = "images/recovered/ellysa.png"
image ellysa understanding = "images/recovered/ellysa.png"
image ellysa human = "images/recovered/ellysa.png"
image ellysa young_human = "images/recovered/ellysa.png"
image entity_fortuna angry = "images/recovered/ellysa.png"
image entity_fortuna neutral = "images/recovered/ellysa.png"
image entity_harmony thoughtful = "images/recovered/ellysa.png"
image entity_destiny angry = "images/recovered/ellysa.png"
image entity_destiny considering = "images/recovered/ellysa.png"
image entity_serenity calm = "images/recovered/ellysa.png"

# === BACKGROUNDS/CENÁRIOS ===

# Escola e arredores
image bg school_hallway = "images/ai/school_hallway.jpg"  # Corredor escolar ao entardecer (IA)
image bg music_room = "images/recovered/bg sunset_music_room.png"
image bg library = "images/ai/library.jpg"  # Biblioteca escolar ao entardecer (IA)
image bg classroom = "images/ai/classroom.jpg"  # Sala de aula ao entardecer (IA)
image bg school_courtyard = "images/ai/school_courtyard.jpg"  # Pátio escolar ao entardecer (IA)

# Locais pessoais
image bg fernando_room = "images/recovered/bg fernando_room_night.png"
image bg mia_room = "images/recovered/bg mia_room.jpg"

# Locais místicos/especiais
image bg ellysa_realm = "images/recovered/bg_entities_dimension.png"
image bg memory_space = "images/recovered/bg_cosmic_space.png"

# Backgrounds específicos do Ato 3
image bg ellysa_apartment = "images/recovered/bg_apartment.png"  # Apartamento perfeito
image bg school_destroyed = "images/recovered/bg_school_devastated.png"  # Escola devastada
image bg library_expanded = "images/recovered/bg_library_supernatural.png"  # Biblioteca impossível
image bg abandoned_cafeteria = "images/recovered/bg lecturehall.jpg"  # Interior da escola até recuperar arte própria


# Personagens principais (sprites)
image mia = "images/recovered/mia.png"
image fernando = "images/recovered/fernando.png"
image ellysa = "images/recovered/ellysa.png"

# Versões jovens / epílogo
image mia_young = "gui/mia_young.png"
image fernando_young = "gui/fernando_young.png"
image ellysa_young_human = "gui/ellysa_young_human.png"

# Backgrounds extras
image bg ellysa_origin = "images/recovered/bg_entities_dimension.png"
image bg meta_choice = "images/recovered/bg_entities_dimension.png"
image bg new_beginning = "images/recovered/bg_school_yard_evening.png"
image bg acceptance = "images/recovered/bg courtyard.png"

image bg reality_fracture = "images/recovered/bg_school_devastated.png"  # Realidade fragmentada
image bg cosmic_space = "images/recovered/bg_cosmic_space.png"  # Espaço cósmico
image bg reality_nexus = "images/recovered/bg_entities_dimension.png"  # Nexus da realidade

# Cenas finais ainda sem arte individual nos repositórios: reutilizam as
# ilustrações de cenário que existem, em vez de apontarem para arquivos ausentes.
image bg battlefield_cosmic = "images/recovered/bg_entities_dimension.png"
image bg reality_shattered = "images/recovered/bg_school_devastated.png"
image bg world_liberated = "images/recovered/bg_school_yard_evening.png"
image bg heaven_like_space = "images/recovered/bg_entities_dimension.png"
image bg world_renewed = "images/recovered/bg courtyard.png"
image bg council_chamber = "images/recovered/bg lecturehall.jpg"
image bg new_world_order = "images/recovered/bg lecturehall.jpg"
image bg sacrifice_chamber = "images/recovered/bg_entities_dimension.png"
image bg transformation_light = "images/recovered/bg_entities_dimension.png"
image bg new_guardian_world = "images/recovered/bg_entities_dimension.png"
image bg suburban_perfect = "images/recovered/bg_school_yard_evening.png"
image bg happy_life = "images/recovered/bg courtyard.png"
image bg cosmic_truth = "images/recovered/bg_entities_dimension.png"
image bg higher_dimension = "images/recovered/bg_entities_dimension.png"
image bg battlefield_aftermath = "images/recovered/bg_school_devastated.png"
image bg peaceful_separation = "images/recovered/bg_school_yard_evening.png"
image bg years_later = "images/recovered/bg_school_yard_evening.png"
image bg balanced_world = "images/recovered/bg courtyard.png"
image bg meta_space = "images/recovered/bg_entities_dimension.png"

# Outras entidades
image entity_fortuna = "images/recovered/ellysa.png"
image entity_harmony = "images/recovered/ellysa.png"
image entity_destiny = "images/recovered/ellysa.png"
image entity_serenity = "images/recovered/ellysa.png"

# === SISTEMA DE UI CUSTOMIZADO ===

# Medidores de status para o Ato 1
screen status_meters():
    frame:
        xalign 0.02
        yalign 0.02
        has vbox
        
        text "Relacionamento: [relationship_level]" color "#ff69b4" size 18
        bar value relationship_level range 100 xsize 200 left_bar "#ff69b4" right_bar "#4a4a4a"
        
        text "Liberdade: [freedom_meter]" color "#00ff00" size 18
        bar value freedom_meter range 100 xsize 200 left_bar "#00ff00" right_bar "#4a4a4a"
        
        text "Intervenções: [ellysa_intervention]" color "#8a2be2" size 18
        bar value ellysa_intervention range 100 xsize 200 left_bar "#8a2be2" right_bar "#4a4a4a"
        
        text "Resistência: [resistance_level]" color "#ffa500" size 18
        bar value resistance_level range 100 xsize 200 left_bar "#ffa500" right_bar "#4a4a4a"
        
        text "Loops: [loop_count]" color "#ff0000" size 18

# Medidores de status expandidos para o Ato 2
screen status_meters_ato2():
    frame:
        xalign 0.02
        yalign 0.02
        has vbox
        
        text "Relacionamento: [relationship_level]" color "#ff69b4" size 16
        bar value relationship_level range 100 xsize 180 left_bar "#ff69b4" right_bar "#4a4a4a"
        
        text "Colaboração: [collaboration_level]" color "#00ffff" size 16
        bar value collaboration_level range 100 xsize 180 left_bar "#00ffff" right_bar "#4a4a4a"
        
        text "Liberdade: [freedom_meter]" color "#00ff00" size 16
        bar value freedom_meter range 100 xsize 180 left_bar "#00ff00" right_bar "#4a4a4a"
        
        text "Resistência: [resistance_level]" color "#ffa500" size 16
        bar value resistance_level range 100 xsize 180 left_bar "#ffa500" right_bar "#4a4a4a"
        
        if resistance_pain > 0:
            text "Dor: [resistance_pain]" color "#ff0000" size 16
            bar value resistance_pain range 100 xsize 180 left_bar "#ff0000" right_bar "#4a4a4a"
        
        text "Conhecimento: [other_couples_knowledge]" color "#ffd700" size 16
        bar value other_couples_knowledge range 100 xsize 180 left_bar "#ffd700" right_bar "#4a4a4a"
        
        text "Visibilidade Ellysa: [ellysa_visibility]" color "#8a2be2" size 16
        bar value ellysa_visibility range 100 xsize 180 left_bar "#8a2be2" right_bar "#4a4a4a"

# Medidores de status para o Ato 3
screen status_meters_ato3():
    frame:
        xalign 0.02
        yalign 0.02
        has vbox
        
        text "Relacionamento: [relationship_level]" color "#ff69b4" size 14
        bar value relationship_level range 100 xsize 160 left_bar "#ff69b4" right_bar "#4a4a4a"
        
        text "Alianças: [alliance_strength]" color "#00bfff" size 14
        bar value alliance_strength range 100 xsize 160 left_bar "#00bfff" right_bar "#4a4a4a"
        
        text "Empatia: [empathy_level]" color "#ff6347" size 14
        bar value empathy_level range 100 xsize 160 left_bar "#ff6347" right_bar "#4a4a4a"
        
        text "Fragmentos: [ellysa_memory_fragments]/20" color "#daa520" size 14
        bar value ellysa_memory_fragments range 20 xsize 160 left_bar "#daa520" right_bar "#4a4a4a"
        
        text "Impacto Global: [global_impact]" color "#32cd32" size 14
        bar value global_impact range 100 xsize 160 left_bar "#32cd32" right_bar "#4a4a4a"
        
        text "Sacrifício: [sacrifice_willingness]" color "#dc143c" size 14
        bar value sacrifice_willingness range 100 xsize 160 left_bar "#dc143c" right_bar "#4a4a4a"
        
        if moral_weight > 0:
            text "Moralidade: +[moral_weight]" color "#90ee90" size 14
        elif moral_weight < 0:
            text "Moralidade: [moral_weight]" color "#ff6b6b" size 14
        else:
            text "Moralidade: Neutro" color "#ffffff" size 14
        
        text "Realidade: [reality_stability]%" color "#9370db" size 14
        bar value reality_stability range 100 xsize 160 left_bar "#9370db" right_bar "#4a4a4a"
        
        if entities_awareness > 0:
            text "Entidades Alertas: [entities_awareness]/4" color "#ff4500" size 14

# Tela de conquistas
screen achievements_display():
    modal True
    
    frame:
        xalign 0.5
        yalign 0.5
        xsize 600
        ysize 500
        
        vbox:
            spacing 10
            
            text "🏆 Conquistas Desbloqueadas" size 24 xalign 0.5
            
            viewport:
                scrollbars "vertical"
                mousewheel True
                xsize 560
                ysize 400
                
                vbox:
                    spacing 5
                    
                    if achievements["primeira_resistencia"]:
                        text "🏆 Primeira Resistência - Resistiu às manipulações pela primeira vez"
                    
                    if achievements["loop_master"]:
                        text "🏆 Mestre dos Loops - Experimentou múltiplos loops temporais"
                    
                    if achievements["ellysa_aware"]:
                        text "🏆 Consciência Divina - Tornou Ellysa claramente visível"
                    
                    if achievements["collaboration_expert"]:
                        text "🏆 Especialista em Colaboração - Maximizou cooperação entre protagonistas"
                    
                    if achievements["knowledge_seeker"]:
                        text "🏆 Buscador de Conhecimento - Descobriu sobre outros casais manipulados"
                    
                    if achievements["pain_endurer"]:
                        text "🏆 Resistente à Dor - Suportou alta dor por resistir"
                    
                    if achievements["freedom_fighter"]:
                        text "🏆 Lutador da Liberdade - Manteve alta liberdade"
                    
                    if achievements["relationship_master"]:
                        text "🏆 Mestre do Relacionamento - Maximizou força do relacionamento"
            
            textbutton "Fechar" action Hide("achievements_display") xalign 0.5

# === ANIMAÇÕES E TRANSFORMAÇÕES ===

# Transformação para aparições etéreas de Ellysa
transform ethereal_appear:
    alpha 0.0
    linear 2.0 alpha 0.8
    
transform ethereal_disappear:
    alpha 0.8
    linear 1.5 alpha 0.0

# Transformação para efeitos de distorção temporal
transform time_distortion:
    zoom 1.0
    linear 0.5 zoom 1.1
    linear 0.5 zoom 0.9
    linear 0.5 zoom 1.0
    repeat

# Transformação para tremulação de memórias
transform memory_shake:
    linear 0.1 xoffset 2
    linear 0.1 xoffset -2
    linear 0.1 xoffset 0
    repeat 3

# === CONFIGURAÇÕES DE ÁUDIO ===

# Música e efeitos sonoros (placeholders)
# Estas seriam substituídas por arquivos reais de áudio

# Música ambiente
define audio.guitar_melody = "audio/guitar_melody.ogg"
define audio.guitar_experimental = "audio/guitar_experimental.ogg"
define audio.ambient_school = "audio/ambient_school.ogg"
define audio.ellysa_theme = "audio/ellysa_theme.ogg"

# Efeitos sonoros
define audio.whisper = "audio/whisper.ogg"
define audio.guitar_echo = "audio/guitar_echo.ogg"
define audio.time_loop_sound = "audio/time_loop.ogg"
define audio.memory_distortion = "audio/memory_distortion.ogg"

# === PERFIS DETALHADOS DOS PERSONAGENS ===

init python:
    # Classe para definir características dos personagens
    class Character_Profile:
        def __init__(self, name, age, personality, background, goals, fears):
            self.name = name
            self.age = age
            self.personality = personality
            self.background = background
            self.goals = goals
            self.fears = fears
    
    # Perfil de Mia
    mia_profile = Character_Profile(
        name="Mia Santos",
        age=17,
        personality=[
            "Curiosa e determinada",
            "Empática e protetora",
            "Cientificamente orientada",
            "Introspectiva mas teimosa",
            "Sonhadora pragmática"
        ],
        background=[
            "Estudante de biologia com interesse em veterinária",
            "Pratica dança como hobby",
            "Família middle-class estável",
            "Excelente em ciências, média em humanas"
        ],
        goals=[
            "Entender os fenômenos estranhos ao seu redor",
            "Proteger Fernando e seu relacionamento",
            "Manter sua autonomia e liberdade de escolha",
            "Descobrir a verdade sobre Ellysa"
        ],
        fears=[
            "Perder Fernando",
            "Perder sua sanidade",
            "Ser completamente controlada",
            "Machucar pessoas que ama"
        ]
    )
    
    # Perfil de Fernando
    fernando_profile = Character_Profile(
        name="Fernando Silva",
        age=17,
        personality=[
            "Lógico e analítico",
            "Introspectivo e sarcástico",
            "Leal e apaixonado (quando se abre)",
            "Cético mas mente aberta",
            "Perfeccionista musical"
        ],
        background=[
            "Estudante de matemática e ciência da computação",
            "Toca violão e compõe música",
            "Família de classe média, pai ausente",
            "Excelente em exatas, dificuldade com expressão emocional"
        ],
        goals=[
            "Provar que pode controlar seu destino",
            "Proteger Mia dos perigos sobrenaturais",
            "Desvendar os padrões por trás das anomalias",
            "Encontrar uma solução lógica para situação irracional"
        ],
        fears=[
            "Perder Mia",
            "Perder sua racionalidade",
            "Ser incapaz de proteger quem ama",
            "Descobrir que livre arbítrio não existe"
        ]
    )
    
    # Perfil de Ellysa
    ellysa_profile = Character_Profile(
        name="Ellysa (Robot Love/RC)",
        age="Imortal (aparência de 20-25)",
        personality=[
            "Manipuladora mas melancólica",
            "Obcecada por padrões de amor",
            "Simultaneamente cruel e empática",
            "Nostálgica de sua humanidade perdida",
            "Cientificamente curiosa sobre emoções"
        ],
        background=[
            "Antiga humana que ascendeu após trauma amoroso",
            "Deusa do Amor e Destino autodeclarada",
            "Manipulou inúmeros casais ao longo dos anos",
            "Busca resposta para 'vale a pena amar?'"
        ],
        goals=[
            "Determinar se amor verdadeiro existe",
            "Encontrar um casal que a surpreenda",
            "Entender se o livre arbítrio pode superar destino",
            "Possivelmente encontrar redenção"
        ],
        fears=[
            "Estar eternamente sozinha",
            "Descobrir que amor é ilusão",
            "Perder controle sobre seus 'experimentos'",
            "Confrontar seu próprio passado traumático"
        ]
    )

# === SISTEMA DE RELACIONAMENTO ENTRE PERSONAGENS ===

init python:
    # Matriz de relacionamentos dinâmica
    relationship_matrix = {
        "mia_fernando": 0,        # Relacionamento romântico principal
        "mia_ellysa": 0,          # Varia de hostilidade a entendimento
        "fernando_ellysa": 0,     # Varia de resistência a negociação
        "ellysa_mia_fernando": 0  # Como Ellysa vê o casal
    }
    
    def update_relationship_matrix():
        """Atualiza a matriz de relacionamentos baseada no progresso"""
        global relationship_matrix
        
        relationship_matrix["mia_fernando"] = relationship_level
        relationship_matrix["ellysa_mia_fernando"] = ellysa_intervention
        
        # Relacionamento com Ellysa baseado em resistência e conhecimento
        if resistance_level > 50:
            relationship_matrix["mia_ellysa"] = max(-50, -resistance_level + other_couples_knowledge)
            relationship_matrix["fernando_ellysa"] = max(-50, -resistance_level + other_couples_knowledge)
        else:
            relationship_matrix["mia_ellysa"] = min(50, other_couples_knowledge - ellysa_intervention)
            relationship_matrix["fernando_ellysa"] = min(50, other_couples_knowledge - ellysa_intervention)
    
    def get_relationship_status(char1, char2):
        """Retorna o status do relacionamento entre dois personagens"""
        key = f"{char1}_{char2}"
        if key in relationship_matrix:
            value = relationship_matrix[key]
            if value > 70:
                return "Muito Próximo"
            elif value > 40:
                return "Próximo"
            elif value > 10:
                return "Amigável"
            elif value > -10:
                return "Neutro"
            elif value > -40:
                return "Tenso"
            elif value > -70:
                return "Hostil"
            else:
                return "Inimigo"
        return "Desconhecido"


# === DEFINIÇÕES DE IMAGENS PARA O SCRIPT ===

# Personagens principais
image mia = "gui/mia.png"
image fernando = "gui/fernando.png"
image ellysa = "gui/ellysa.png"

# Nomes com espaços (como usados no script)
image mia young = "gui/mia_young.png"
image fernando young = "gui/fernando_young.png"
image ellysa young_human = "gui/ellysa_young_human.png"

# Meta narrator (imagem + personagem, para show meta_narrator e meta_narrator "...")
define meta_narrator = Character("Meta Narrator", color="#ffffff", who_color="#ffffff")
image meta_narrator = "gui/meta_narrator.png"

# Backgrounds extras
image bg ellysa_origin = "backgrounds/ellysa_origin.png"
image bg meta_choice = "backgrounds/meta_choice.png"
image bg new_beginning = "backgrounds/new_beginning.png"
image bg acceptance = "backgrounds/acceptance.png"

