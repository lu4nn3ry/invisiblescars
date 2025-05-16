define m = Character('Mia', color="#8A2BE2", image="mia.png", what_slow_cps=25)  # Mia (Protagonista feminina)
define f = Character('Fernando', color="#00BFFF", image="fernando.png", what_slow_cps=25)  # Fernando (Protagonista masculino)
define e = Character('Ellysa', color="#FF1493", image="ellysa.png", what_slow_cps=10)  # Ellysa (Entidade metafísica)

define bg_music_room = "audio/music_room.mp3"
define bg_school_yard = "audio/school_yard.mp3"
define bg_night_room = "audio/night_room.mp3"
define sfx_whisper = "audio/whisper.ogg"
define sfx_guitar = "audio/guitar.ogg"

# Arquivos para salvar progresso e histórico\

# Funções para salvar e carregar progresso
init python:
    import os

    def save_progress():
        with open("progress.txt", "w") as f:
            f.write(f"mia_status={persistent.mia_status}\n")
            f.write(f"fernando_status={persistent.fernando_status}\n")

    def load_progress():
        try:
            with open("progress.txt", "r") as f:
                for line in f:
                    if line.startswith("mia_status="):
                        persistent.mia_status = eval(line.split("=", 1)[1].strip())
                    elif line.startswith("fernando_status="):
                        persistent.fernando_status = eval(line.split("=", 1)[1].strip())
        except FileNotFoundError:
            # Arquivo não encontrado, usa os valores padrão
            pass

    def log_ellysa_decision(decision):
        with open("ellysa_history.txt", "a") as f:
            f.write(f"{decision}\n")

    def get_ellysa_history():
        try:
            with open("ellysa_history.txt", "r") as f:
                return f.readlines()
        except FileNotFoundError:
            return []

    

# Persistent variables for tracking progress and decisions
default persistent.mia_status = {
    "progresso": 0,
    "decisoes": [],
    "perfil": {"impulsivo": 0, "reflexivo": 0, "evasivo": 0}
}

default persistent.fernando_status = {
    "progresso": 0,
    "decisoes": [],
    "perfil": {"impulsivo": 0, "reflexivo": 0, "evasivo": 0}
}

define config.default_text_cps = 25  # Controla a velocidade do texto (40 caracteres por segundo)

# Carrega o progresso ao iniciar o jogo
label start:
    $ load_progress()
    scene bg selectchar with fade
    e "O ciclo reinicia, mas você ainda lembra, não é?"

    menu:
        "Escolher Mia":
            $ persistent.pov = "mia"
            jump continuar_historia
        "Escolher Fernando":
            $ persistent.pov = "fernando"
            jump continuar_historia

    return


label continuar_historia:
    # Verifica o progresso do protagonista escolhido e continua de onde parou
    if persistent.pov == "mia":
        if persistent.mia_status["progresso"] == 0:
            jump historia_mia_inicio
        elif persistent.mia_status["progresso"] == 1:
            jump cena_2
        elif persistent.mia_status["progresso"] == 2:
            jump cena_3
        else:
            jump final_ato_1_unico
    else:
        if persistent.fernando_status["progresso"] == 0:
            jump historia_fernando_inicio
        elif persistent.fernando_status["progresso"] == 1:
            jump cena_2
        elif persistent.fernando_status["progresso"] == 2:
            jump cena_3
        else:
            jump final_ato_1_unico


label historia_mia_inicio:
    # Introdução da história de Mia
    scene bg sunset_music_room with fade
    m "Essa sensação de déjà-vu... Algo está errado."
    $ persistent.mia_status["progresso"] = 1
    $ save_progress()
    jump cena_1


label historia_fernando_inicio:
    # Introdução da história de Fernando
    scene bg sunset_music_room with fade
    f "Por que parece que já vivi isso antes? Algo não está certo."
    $ persistent.fernando_status["progresso"] = 1
    $ save_progress()
    jump cena_1


label cena_1:
    # Cena compartilhada entre os dois protagonistas
    scene bg sunset_music_room with fade
    play music bg_music_room fadein 2.0

    "O som de um violão ecoa pelos corredores vazios da escola ao entardecer."
    if persistent.pov == "fernando":
        "Fernando está sentado em uma sala de música abandonada, dedilhando uma melodia simples que ele compôs para Mia."
    else:
        "Mia está sentada em uma sala de música abandonada, dedilhando uma melodia simples que ela compôs para Fernando."

    "A luz alaranjada do sol poente atravessa as janelas empoeiradas, iluminando partículas de poeira que dançam no ar."
    "O protagonista parece perdido em pensamentos, mas seus dedos hesitam nas cordas, como se algo o incomodasse."

    if persistent.pov == "fernando":
        show mia at left
        "Mia entra na sala, carregando uma pilha de livros de biologia e um caderno cheio de anotações."
        m "Você tá tocando aquela música de novo. Não cansa dela não?"
        show fernando
        f "É pra você. Como eu poderia cansar?"
    else:
        show fernando at left
        "Fernando entra na sala, carregando uma pilha de livros de biologia e um caderno cheio de anotações."
        f "Você tá tocando aquela música de novo. Não cansa dela não?"
        show mia
        m "É pra você. Como eu poderia cansar?"

    "O outro ri, mas o som é cortado por um silêncio estranho. O protagonista sente um arrepio, como se já tivesse vivido essa cena antes."
    "Ele(a) olha para o outro, e por um instante, o rosto dele(a) parece tremeluzir — não é uma ilusão de luz, mas algo mais profundo, como uma memória que não encaixa."

    menu:
        "Perguntar se ele(a) tá bem.":
            if persistent.pov == "fernando":
                f "Você tá bem? Parece... distante."
                m "Eu? Tô ótima. Só cansada, acho. Esses livros não se leem sozinhos."
                "Ela desvia o olhar, e Fernando nota que suas mãos tremem ligeiramente ao ajustar os livros."
                $ persistent.fernando_status["decisoes"].append("perguntou_se_ela_ta_bem")
                $ persistent.fernando_status["perfil"]["reflexivo"] += 1
            else:
                m "Você tá bem? Parece... distante."
                f "Eu? Tô ótimo. Só cansado, acho. Esses livros não se leem sozinhos."
                "Ele desvia o olhar, e Mia nota que suas mãos tremem ligeiramente ao ajustar os livros."
                $ persistent.mia_status["decisoes"].append("perguntou_se_ele_ta_bem")
                $ persistent.mia_status["perfil"]["reflexivo"] += 1

        "Ignorar a sensação e continuar tocando.":
            if persistent.pov == "fernando":
                f "Só estou tentando aperfeiçoar a melodia."
                "Fernando foca no violão, mas a sensação incômoda continua."
                $ persistent.fernando_status["decisoes"].append("ignorou_sensacao")
                $ persistent.fernando_status["perfil"]["evasivo"] += 1
            else:
                m "Só estou tentando aperfeiçoar a melodia."
                "Mia foca no violão, mas a sensação incômoda continua."
                $ persistent.mia_status["decisoes"].append("ignorou_sensacao")
                $ persistent.mia_status["perfil"]["evasivo"] += 1

        "Dizer que sentiu algo estranho.":
            if persistent.pov == "fernando":
                f "É estranho... Parece que já vivemos isso antes."
                m "Ah, déjà-vu? Acontece. Deve ser o cansaço."
                $ persistent.fernando_status["decisoes"].append("sentiu_algo_estranho")
                $ persistent.fernando_status["perfil"]["impulsivo"] += 1
            else:
                m "É estranho... Parece que já vivemos isso antes."
                f "Ah, déjà-vu? Acontece. Deve ser o cansaço."
                $ persistent.mia_status["decisoes"].append("sentiu_algo_estranho")
                $ persistent.mia_status["perfil"]["impulsivo"] += 1

    if persistent.pov == "mia":
        $ persistent.mia_status["progresso"] = 2
    else:
        $ persistent.fernando_status["progresso"] = 2

    $ save_progress()
    jump cena_2


label cena_2:
    # Cena compartilhada entre os dois protagonistas
    scene bg school_yard_evening with fade
    play music bg_school_yard

    "Mais tarde, os dois caminham pelo pátio da escola. O céu está tingido de roxo e laranja, mas há uma quietude anormal — nenhum som de pássaros, nenhum vento."
    if persistent.pov == "fernando":
        "Fernando segura a mão de Mia, mas sente um vazio, como se ela estivesse ali fisicamente, mas não de verdade."
    else:
        "Mia segura a mão de Fernando, mas sente um vazio, como se ele estivesse ali fisicamente, mas não de verdade."

    play sound sfx_whisper
    e "Sempre ao seu lado... mas você me vê?"

    if persistent.pov == "fernando":
        f "Você... ouviu isso?"
        m "Ouviu o quê? Tá tudo silencioso aqui."
    else:
        m "Você... ouviu isso?"
        f "Ouviu o quê? Tá tudo silencioso aqui."

    menu:
        "Insistir que ouviu algo e pedir pra ele(a) prestar atenção.":
            if persistent.pov == "fernando":
                f "Tinha uma voz. Eu juro."
                m "Tá me assustando, Fernando. Vamos embora."
            else:
                m "Tinha uma voz. Eu juro."
                f "Tá me assustando, Mia. Vamos embora."

        "Anotar o momento no caderno.":
            if persistent.pov == "fernando":
                f "(Dia 17, 18:34. Sussurro. Sensação de repetição. Mia não ouviu.)"
                "Fernando anota rapidamente, sentindo um peso no peito, como se estivesse sendo observado."
            else:
                m "(Dia 17, 18:34. Sussurro. Sensação de repetição. Fernando não ouviu.)"
                "Mia anota rapidamente, sentindo um peso no peito, como se estivesse sendo observada."

        "Deixar pra lá e seguir andando.":
            if persistent.pov == "fernando":
                f "Nada... Deve ter sido minha imaginação."
            else:
                m "Nada... Deve ter sido minha imaginação."

    if persistent.pov == "mia":
        $ persistent.mia_status["progresso"] = 3
    else:
        $ persistent.fernando_status["progresso"] = 3

    $ save_progress()
    jump cena_3


label cena_3:
    # Cena 3: O Reflexo no Vidro
    scene bg courtyard with fade
    "Eles chegam ao corredor principal da escola. As luzes fluorescentes piscam ocasionalmente, criando um efeito inquietante."
    if persistent.pov == "fernando":
        "Fernando para diante de uma janela e vê seu reflexo ao lado de Mia. Mas, por um segundo, há uma terceira figura — uma mulher de cabelos longos, olhos brilhantes e um sorriso enigmático, flutuando entre eles."
    else:
        "Mia para diante de uma janela e vê seu reflexo ao lado de Fernando. Mas, por um segundo, há uma terceira figura — uma mulher de cabelos longos, olhos brilhantes e um sorriso enigmático, flutuando entre eles."

    menu:
        "Contar pra ele(a) sobre o reflexo.":
            if persistent.pov == "fernando":
                f "Mia, eu vi alguém no reflexo. Uma mulher."
                m "O quê? Tá brincando, né? Deve ser o cansaço. Você anda estudando demais."
                "Ela ri, mas o tom é forçado, e Fernando percebe que ela aperta o caderno com mais força."
            else:
                m "Fernando, eu vi alguém no reflexo. Uma mulher."
                f "O quê? Tá brincando, né? Deve ser o cansaço. Você anda estudando demais."
                "Ele ri, mas o tom é forçado, e Mia percebe que ele aperta o caderno com mais força."

        "Ficar em silêncio e observar mais atentamente depois.":
            if persistent.pov == "fernando":
                f "(Preciso prestar mais atenção nisso.)"
            else:
                m "(Preciso prestar mais atenção nisso.)"

        "Mudar de assunto e perguntar sobre o experimento dele(a).":
            if persistent.pov == "fernando":
                f "Ei, e aquele experimento de biologia?"
                m "Ah, sim! Eu tava pensando em testar..."
            else:
                m "Ei, e aquele experimento de biologia?"
                f "Ah, sim! Eu tava pensando em testar..."

    jump cena_4


label cena_4:
    # Cena do Quarto do Protagonista
    scene bg fernando_room_night with fade
    play music bg_night_room

    if persistent.pov == "fernando":
        "A noite cai, e Fernando está em seu quarto, revisando equações no laptop. O violão está encostado na parede, e uma foto dele com Mia na escola está sobre a mesa."
    else:
        "A noite cai, e Mia está em seu quarto, revisando equações no laptop. O violão está encostado na parede, e uma foto dela com Fernando na escola está sobre a mesa."

    "O protagonista tenta se concentrar, mas a sensação de 'algo errado' não sai da cabeça."

    "De repente, o relógio digital pisca e volta cinco minutos. Ele(a) pisca, confuso(a) — 22:45 vira 22:40."
    play sound sfx_whisper
    e "Sempre ao seu lado..."

    "Uma luz suave surge no canto do quarto, e a figura da mulher do reflexo aparece por um breve momento — etérea, quase translúcida, com um sorriso que é ao mesmo tempo gentil e perturbador. Ela desaparece antes que ele(a) possa reagir."

    menu:
        "Tentar tocar o violão pra ver se ela volta.":
            if persistent.pov == "fernando":
                f "(Se foi ela que apareceu na sala de música, talvez a melodia a traga de volta.)"
                play sound sfx_guitar
                "Fernando toca, mas nada acontece."
            else:
                m "(Se foi ela que apareceu na sala de música, talvez a melodia a traga de volta.)"
                play sound sfx_guitar
                "Mia toca, mas nada acontece."

        "Anotar tudo e pesquisar sobre loops temporais.":
            if persistent.pov == "fernando":
                f "(22:45. Relógio voltou. Voz. Mulher no quarto? Padrão?)"
                "Ele sublinha 'padrão' várias vezes, determinado a entender o que está acontecendo."
            else:
                m "(22:45. Relógio voltou. Voz. Mulher no quarto? Padrão?)"
                "Ela sublinha 'padrão' várias vezes, determinada a entender o que está acontecendo."

        "Ligar pra ele(a) e contar o que viu.":
            if persistent.pov == "fernando":
                f "(Preciso contar pra ela. Mas... será que ela vai acreditar?)"
                "Fernando pega o celular, mas hesita."
            else:
                m "(Preciso contar pra ele. Mas... será que ele vai acreditar?)"
                "Mia pega o celular, mas hesita."

    if persistent.pov == "fernando":
        "Ele olha para uma foto sua com Mia. Algo está errado. Não é só com ele... é com os dois."
    else:
        "Ela olha para uma foto sua com Fernando. Algo está errado. Não é só com ela... é com os dois."

    play sound sfx_whisper
    e "Você já me perdeu uma vez. Vai me perder de novo?"
    show ellysa with fade

    scene black with fade
    "O Ato 1 termina com essa pergunta pairando no ar..."

    return


label final_ato_1_unico:
    # Final do Ato 1
    play sound "whisper_voice.mp3"  # Sussurro baixo no final
    if persistent.pov == "fernando":
        "Olho pra foto minha e da Mia. Meu coração tá pesado, como se eu estivesse carregando um segredo que nem conheço."
        "Murmuro pra mim mesmo:"
        f "Tem algo errado. Não é só comigo... é com ela também."
    else:
        "Olho pra foto minha e do Fernando. Meu coração tá pesado, como se eu estivesse carregando um segredo que nem conheço."
        "Murmuro pra mim mesma:"
        m "Tem algo errado. Não é só comigo... é com ele também."

    "A tela escurece, mas antes de tudo sumir, ouço um sussurro, claro demais:"
    e "Você já ganhou uma vez. Acha que vai ganhar de novo?"

    # Transição para o final do ato
    $ log_ellysa_decision("Final do Ato 1: Ellysa observou algo importante.")
    $ save_progress()

    # Deleta o progresso ao final do jogo
    $ delete_progress()

    return
