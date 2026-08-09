# Invisible Scars - Visual Novel
# Personagens principais

# Protagonistas
define mia = Character("Mia", color="#4a9d4a", who_color="#2e7d2e")
define fernando = Character("Fernando", color="#4169e1", who_color="#1e3ba3")

# Antagonista/Entidade
define ellysa = Character("Ellysa", color="#8a2be2", who_color="#6a1b9a")
define rc = Character("RC", color="#ff1493", who_color="#b8006b")

# Narração por perspectiva
define mia_thoughts = Character("Mia", color="#4a9d4a", who_color="#2e7d2e", kind=nvl)
define fernando_thoughts = Character("Fernando", color="#4169e1", who_color="#1e3ba3", kind=nvl)

# Variáveis do jogo

label start:
    # Menu de seleção de perspectiva
    scene black
    with fade
    
    centered "{size=+15}{color=#8a2be2}Invisible Scars{/color}{/size}"
    centered "{size=+5}Escolha sua perspectiva{/size}"
    
    menu:
        "Começar pela perspectiva de Mia":
            $ current_perspective = "mia"
            jump prólogo
            
        "Começar pela perspectiva de Fernando":
            $ current_perspective = "fernando"
            jump prólogo
            
        "Perspectiva aleatória":
            $ current_perspective = renpy.random.choice(["mia", "fernando"])
            "Perspectiva escolhida: [current_perspective.title()]"
            jump prólogo

label prólogo:
    # Prólogo - Primeira perspectiva
    scene bg school_hallway
    with fade
    
    if current_perspective == "mia":
        jump mia_intro
    else:
        jump fernando_intro

label mia_intro:
    mia_thoughts "O som do violão me guia pelos corredores vazios da escola enquanto o sol começa a se despedir."
    mia_thoughts "Eu sei que é o Fernando — ele sempre está naquela sala de música abandonada quando quer pensar."
    
    scene bg music_room
    with dissolve
    
    "Carregando meus livros de biologia e o caderno onde rabisco ideias, empurro a porta com o ombro."
    
    show fernando neutral at center
    "O vejo ali, iluminado pelo tom alaranjado que atravessa as janelas empoeiradas."
    
    mia_thoughts "A poeira flutua no ar como se dançasse com a melodia, e eu sorrio."
    mia_thoughts "Ele é tão... Fernando. Perdido nas cordas, nos pensamentos, em algo que eu não alcanço."
    
    show mia happy at left
    with dissolve
    
    mia "Você tá tocando aquela música de novo. Não cansa dela não?"
    
    show fernando thinking
    fernando "É pra você. Como eu poderia cansar?"
    
    mia_thoughts "Eu rio, mas o som sai mais fraco do que eu gostaria."
    mia_thoughts "Tem algo pesado no meu peito hoje, uma sombra que não explico."
    
    show mia curious
    mia_thoughts "Ele me olha de um jeito que me faz querer desviar — como se pudesse enxergar através de mim."
    mia_thoughts "Minhas mãos apertam os livros com mais força, tentando esconder o tremor."
    
    # Primeira intervenção de Ellysa
    "{color=#ff1493}Algo sussurra no vento...{/color}"
    
    menu:
        "Sentir o peso do olhar dele":
            $ relationship_level += 2
            mia_thoughts "Não quero que ele pergunte. Não sei nem o que eu responderia."
            "Uma sensação estranha te invade, como se você estivesse sendo observada por mais de uma pessoa."
            
        "Fingir que está tudo normal":
            $ freedom_meter += 3
            mia "Eii Fê... me sinto cansada, acho. Esses livros não se leem sozinhos."
            "Você desvia o olhar para os livros, tentando esconder sua inquietação."
            
        "Perguntar se ele também sente algo estranho":
            $ ellysa_intervention += 2
            mia "Fernando... você não acha que tem algo diferente hoje?"
            fernando "Diferente como?"
            mia "Não sei... como se alguém estivesse nos observando."
    
    jump primeiro_encontro

label fernando_intro:
    fernando_thoughts "Fernando Santos, 17 anos. Matemática é lógica, música é padrão, vida é... caos controlado."
    fernando_thoughts "Mas últimamente os padrões não fazem sentido. Como se alguém estivesse alterando as equações."
    
    scene bg music_room
    with dissolve
    
    show fernando neutral at center
    "Você dedilha seu violão, tentando encontrar uma melodia que faça sentido."
    
    show mia happy at left
    mia "Oi Fernando! Posso sentar aqui?"
    
    fernando "Claro... estava só pensando sobre nosso projeto."
    
    mia "Sobre os números estranhos?"
    
    fernando "Exato. É como se seguissem uma lógica... artificial."
    
    "{color=#8a2be2}Uma risada ecoa suavemente pelo ar...{/color}"
    
    menu:
        "Questionar a origem da risada":
            $ ellysa_intervention += 1
            fernando "Mia, você riu?"
            mia "Não... achei que tinha sido você."
            "Uma sensação de déjà vu os invade."
            
        "Continuar a conversa normalmente":
            $ freedom_meter += 5
            fernando "Enfim, vamos resolver isso juntos."
            "Você decide focar no presente, ignorando a estranheza."
    
    jump primeiro_encontro

label primeiro_encontro:
    scene bg library
    with fade
    
    show mia curious at left
    show fernando serious at right
    
    mia "Fernando, você já teve a sensação de que nossas escolhas não são... nossas?"
    
    fernando "Constantemente. Como se estivéssemos seguindo um script."
    
    # Primeira aparição de Ellysa
    "{color=#8a2be2}Interessante...{/color}"
    
    show ellysa mysterious at center
    with dissolve
    
    ellysa "Olá, queridos mortais."
    
    mia "Quem é você? Como entrou aqui?"
    
    ellysa "Eu sou... digamos, uma observadora interessada em seus destinos."
    
    fernando "Observadora? Você é responsável pelas anomalias nos padrões?"
    
    ellysa "Inteligente, Fernando. Sim, eu... guio certas escolhas."
    ellysa "Afinal, o amor precisa de... direcionamento."
    
    menu:
        "Por que está fazendo isso?":
            $ relationship_level += 1
            mia "Por que interferir em nossas vidas?"
            ellysa "Porque vocês dois são especiais. Seu amor pode transcender o destino..."
            ellysa "Ou destruí-lo completamente."
            
        "Como podemos parar você?":
            $ freedom_meter += 10
            fernando "Existe uma forma de recuperar nosso livre arbítrio?"
            ellysa "Livre arbítrio? Que conceito adorável."
            ellysa "Mas se insistem... provem que merecem suas escolhas."
    
    hide ellysa
    with dissolve
    
    mia "Isso foi..."
    fernando "Real. Muito real."
    
    "E assim começou a jornada de Mia e Fernando para descobrir o que significa ter controle sobre seus próprios destinos."
    
    # Continua para o Ato 1
    jump ato1_inicio

label ato1_inicio:
    # Ativar medidores visuais
    show screen status_meters
    
    scene black
    with fade
    
    centered "{size=+10}Ato 1: Amor e Mistério{/size}"
    
    scene bg music_room
    with fade
    
    # Cena 1: O Começo Silencioso
    "O som de um violão ecoa pelos corredores vazios da escola ao entardecer."
    
    show fernando neutral at center
    "Fernando está sentado em uma sala de música abandonada, dedilhando uma melodia simples que ele compôs para Mia."
    
    "A luz alaranjada do sol poente atravessa as janelas empoeiradas. Ele parece perdido em pensamentos."
    
    show mia happy at left
    with dissolve
    
    "Mia entra na sala, carregando uma pilha de livros de biologia e um caderno cheio de anotações."
    
    mia "Você tá tocando aquela música de novo. Não cansa dela não?"
    
    show fernando thinking
    fernando "É pra você. Como eu poderia cansar?"
    
    "Ela ri, mas o som é cortado por um silêncio estranho."
    "Fernando sente um arrepio, como se já tivesse vivido essa cena antes."
    
    fernando "..."
    "Ele olha para Mia, e por um instante, o rosto dela parece tremeluzir."
    
    menu:
        "Perguntar se ela tá bem":
            $ relationship_level += 2
            $ add_choice_to_history("perguntar bem-estar")
            fernando "Você tá bem? Parece... distante."
            show mia curious
            mia "Eu? Tô ótima. Só cansada, acho. Esses livros não se leem sozinhos."
            "Ela desvia o olhar, e Fernando nota que suas mãos tremem ligeiramente."
            $ ellysa_intervention += 1
            
        "Ignorar a sensação e continuar tocando":
            $ freedom_meter += 3
            $ add_choice_to_history("ignorar sensação")
            fernando "Deixa eu terminar essa parte..."
            "Você tenta ignorar a estranha sensação de déjà vu."
            "Mas a sensação persiste, como uma sombra na periferia da consciência."
            
        "Dizer que sentiu algo estranho":
            $ ellysa_intervention += 2
            $ add_choice_to_history("questionar experiência")
            fernando "Eu... senti algo estranho agora."
            show mia curious
            mia "Estranho como?"
            fernando "Como se já tivéssemos vivido esse momento antes."
            mia "Déjà vu? Todo mundo tem isso às vezes."
    
    # Verificar se Ellysa deve intervir
    if ellysa_intervention_check():
        call ellysa_random_intervention from _call_ellysa_random_intervention
    
    jump cena2_primeiro_erro

label cena2_primeiro_erro:
    scene bg school_hallway
    with dissolve
    
    # Cena 2: O Primeiro "Erro"
    "Mais tarde, os dois caminham pelo pátio da escola."
    
    show mia neutral at left
    show fernando serious at right
    
    "O céu está tingido de roxo e laranja, mas há uma quietude anormal."
    "Nenhum som de pássaros, nenhum vento."
    
    "Fernando segura a mão de Mia, mas sente um vazio estranho."
    
    # Primeiro sussurro de Ellysa
    "{color=#8a2be2}{i}Sempre ao seu lado... mas você me vê?{/i}{/color}"
    
    show fernando thinking
    "Fernando para, olhando ao redor."
    
    mia "O que foi?"
    fernando "Você... ouviu isso?"
    
    show mia curious
    mia "Ouviu o quê? Tá tudo silencioso aqui."
    
    fernando_thoughts "Ele franze a testa. O sussurro some, mas a sensação de déjà-vu aumenta."
    fernando_thoughts "Como um matemático, ele é acostumado a padrões, e isso o incomoda profundamente."
    
    menu:
        "Insistir que ouviu algo":
            $ ellysa_intervention += 2
            fernando "Mia, eu ouvi uma voz. Uma mulher sussurrando."
            mia "Fernando... você anda muito estressado. Talvez precise descansar."
            "Mas você nota que ela olha nervosa para os lados."
            
        "Anotar o momento no caderno":
            $ freedom_meter += 5
            "Fernando pega seu caderno e rabisca rapidamente:"
            "{i}'Dia 17, 18:34. Sussurro. Sensação de repetição. Mia não ouviu.'{/i}"
            "Ele guarda o caderno, mas sente um peso no peito, como se estivesse sendo observado."
            
        "Deixar pra lá e seguir andando":
            $ relationship_level += 1
            fernando "Deve ter sido o vento..."
            "Vocês continuam caminhando, mas a tensão permanece no ar."
    
    jump cena3_reflexo

label cena3_reflexo:
    scene bg classroom
    with dissolve
    
    # Cena 3: O Reflexo no Vidro
    "Os dois chegam ao corredor principal da escola."
    "As luzes fluorescentes piscam ocasionalmente, criando um efeito inquietante."
    
    show fernando neutral at right
    show mia neutral at left
    
    "Fernando para diante de uma janela e vê seu reflexo ao lado de Mia."
    
    show effect_mysterious
    "Mas, por um segundo, há uma terceira figura..."
    "Uma mulher de cabelos longos, olhos brilhantes e um sorriso enigmático."
    
    hide effect_mysterious
    "Ele pisca, e ela desaparece."
    
    mia "...então eu pensei em usar essas bactérias no experimento..."
    "Mia continua falando, mas Fernando não consegue se concentrar."
    
    fernando_thoughts "Isso não faz sentido. Reflexos não mentem... ou mentem?"
    
    menu:
        "Contar pra Mia sobre o reflexo":
            $ relationship_level += 2
            $ ellysa_intervention += 1
            fernando "Mia, eu vi alguém no reflexo. Uma mulher. Entre nós dois."
            show mia curious
            mia "O quê? Tá brincando, né? Deve ser o cansaço. Você anda estudando demais."
            "Ela ri, mas o tom é forçado."
            "Fernando percebe que ela aperta o caderno com mais força."
            
        "Ficar em silêncio e observar":
            $ freedom_meter += 3
            "Você decide observar mais atentamente a partir de agora."
            "Talvez haja um padrão em tudo isso."
            
        "Mudar de assunto":
            $ relationship_level += 1
            fernando "Me conta mais sobre esse experimento."
            "Você tenta se distrair, mas a imagem da mulher persiste em sua mente."
    
    jump cena4_primeiro_loop

label cena4_primeiro_loop:
    scene black
    with fade
    
    # Cena 4: O Primeiro Loop
    "A noite cai..."
    
    scene bg classroom  # Representando o quarto de Fernando
    with dissolve
    
    "Fernando está em seu quarto, revisando equações no laptop."
    show fernando thinking at center
    
    "O violão está encostado na parede, e uma foto dele com Mia está sobre a mesa."
    
    fernando_thoughts "Ele tenta se concentrar, mas a sensação de 'algo errado' não sai da cabeça."
    
    "De repente, algo estranho acontece..."
    
    show effect_mysterious
    "{color=#ff1493}O relógio digital pisca e volta cinco minutos.{/color}"
    
    "22:45 vira 22:40."
    
    "O som do violão ressoa sozinho por um instante."
    
    show fernando serious
    fernando "O que..."
    
    # Primeira aparição clara de Ellysa
    "{color=#8a2be2}{i}Sempre ao seu lado...{/i}{/color}"
    
    show ellysa mysterious at right
    with dissolve
    
    "Uma luz suave surge no canto do quarto."
    "A figura da mulher do reflexo aparece - etérea, quase translúcida."
    "Seu sorriso é ao mesmo tempo gentil e perturbador."
    
    hide ellysa
    with dissolve
    hide effect_mysterious
    
    fernando_thoughts "Isso não é uma alucinação. É real. Mas o que tá acontecendo?"
    
    menu:
        "Tentar tocar o violão pra ver se ela volta":
            $ ellysa_intervention += 3
            $ add_choice_to_history("tocar violão")
            "Fernando pega o violão e toca a melodia de Mia."
            show ellysa divine at center
            with dissolve
            ellysa "Música... como eu adorava música..."
            hide ellysa
            with dissolve
            "Ela desaparece novamente, deixando apenas um eco."
            
        "Anotar tudo e pesquisar":
            $ freedom_meter += 5
            $ resistance_level += 2
            $ add_choice_to_history("anotar padrões")
            "Fernando abre seu caderno e escreve freneticamente:"
            "{i}'22:45. Relógio voltou. Voz. Mulher no quarto? Padrão?'{/i}"
            "Ele sublinha 'padrão' várias vezes."
            "Determinado a entender o que está enfrentando."
            
        "Ligar pra Mia":
            $ relationship_level += 3
            $ add_choice_to_history("contatar Mia")
            fernando "Preciso falar com a Mia sobre isso..."
            "Mas quando pega o telefone, a linha está muda."
            "Como se o tempo tivesse parado."
    
    # Verificar conquistas após escolhas importantes
    $ check_achievements()
    
    jump final_ato1

# Sistema de alternância de perspectiva
label alternar_perspectiva:
    menu:
        "Continuar com perspectiva atual":
            return
            
        "Alternar para perspectiva de Mia" if current_perspective == "fernando":
            $ current_perspective = "mia"
            "Agora vendo pela perspectiva de Mia..."
            jump ato1_mia_alternativo
            
        "Alternar para perspectiva de Fernando" if current_perspective == "mia":
            $ current_perspective = "fernando"
            "Agora vendo pela perspectiva de Fernando..."
            return

# Versão alternativa do Ato 1 pela perspectiva da Mia
label ato1_mia_alternativo:
    scene black
    with fade
    
    centered "{size=+10}Ato 1: Amor e Mistério{/size}"
    centered "{color=#4a9d4a}Perspectiva de Mia{/color}"
    
    # Cena da Mia em seu quarto durante o loop temporal
    scene bg classroom  # Representando quarto da Mia
    with fade
    
    "Já é noite, e eu tô no meu quarto, cercada de livros e anotações bagunçadas."
    
    show mia curious at center
    
    mia_thoughts "A foto minha e do Fernando na escola tá na minha escrivaninha, me encarando."
    mia_thoughts "Eu deveria ligar pra ele, perguntar se ele tá bem depois de hoje."
    
    "Suas mãos hesitam no celular."
    
    mia_thoughts "Tem algo errado, mas não sei o que é."
    
    "Olho pro relógio — 22:45."
    
    show effect_mysterious
    "{color=#ff1493}O relógio bipa e volta pra 22:40.{/color}"
    
    show mia serious
    mia "O que...?"
    
    "O silêncio do quarto é quebrado por um som baixo, como se alguém tivesse dedilhado um violão."
    
    mia_thoughts "Mas o Fernando não está com o violão aqui."
    mia_thoughts "Meu coração dispara, e por um segundo, sinto um arrepio gelado."
    
    show ellysa mysterious at right
    with dissolve
    
    "Uma luz estranha surge no canto do quarto."
    "Uma figura... Uma mulher, talvez, com cabelos longos e um sorriso que te faz querer chorar e correr ao mesmo tempo."
    
    hide ellysa
    with dissolve
    hide effect_mysterious
    
    mia_thoughts "Isso não tá certo. Não é só um truque da luz. O que tá acontecendo comigo?"
    
    menu:
        "Tentar chamar essa figura de volta":
            $ ellysa_intervention += 3
            mia "Ei! Quem está aí? Volte!"
            show ellysa divine at center
            with dissolve
            ellysa "Finalmente... você pode me ver claramente."
            mia "Quem é você? O que quer comigo?"
            ellysa "Eu sou... uma amiga. Alguém que se importa com seu futuro."
            hide ellysa
            with dissolve
            
        "Anotar tudo no caderno de biologia":
            $ freedom_meter += 5
            mia "Preciso documentar isso..."
            "Pego meu caderno e escrevo com as mãos trêmulas:"
            "{i}'22:45. Relógio voltou. Som de violão? Uma mulher no quarto. Real?'{/i}"
            "Circulo 'real' várias vezes."
            mia_thoughts "Sou cética, eu acredito no que vejo, no que posso provar. Mas como provo isso?"
            
        "Ligar pro Fernando":
            $ relationship_level += 3
            "Você disca o número do Fernando com mãos trêmulas."
            "Mas a linha está muda, como se o tempo tivesse parado."
            mia "Fernando? Fernando, você está aí?"
            "Silêncio total."
    
    jump final_ato1_mia

label final_ato1_mia:
    scene bg classroom
    show mia serious at center
    
    "Olho pra foto minha e do Fernando."
    mia_thoughts "Meu coração tá pesado, como se eu estivesse carregando um segredo que nem conheço."
    
    mia "Tem algo errado. Não é só comigo... é com ele também."
    
    scene black
    with fade
    
    "A tela escurece, mas antes de tudo sumir..."
    
    "{color=#8a2be2}{i}Você já me perdeu uma vez. Vai me perder de novo?{/i}{/color}"
    
    mia_thoughts "A voz é familiar, como um eco de algo que eu deveria lembrar. Mas o quê? Quem?"
    
    jump final_ato1

label final_ato1:
    scene bg classroom
    show fernando serious at center
    
    # Final do Ato 1
    "Fernando olha para a foto dele e Mia."
    
    fernando "Tem algo errado. Não é só comigo... é com a gente."
    
    scene black
    with fade
    
    "A tela escurece, mas antes do fade-out..."
    
    "{color=#8a2be2}{i}Você já me perdeu uma vez. Vai me perder de novo?{/i}{/color}"
    
    "A voz tem um tom familiar, mas Fernando não consegue identificar de onde."
    
    centered "{size=+8}Fim do Ato 1{/size}"
    
    # Mostrar estatísticas
    centered "{size=+5}Estatísticas do Ato 1{/size}"
    "Relacionamento: [relationship_level]"
    "Intervenções de Ellysa: [ellysa_intervention]" 
    "Medidor de Liberdade: [freedom_meter]"
    "Perspectiva jogada: [current_perspective.title()]"
    
    # Mostrar conquistas desbloqueadas
    if any(achievements.values()):
        centered "{size=+5}Conquistas Desbloqueadas:{/size}"
        if achievements["primeira_resistencia"]:
            "🏆 Primeira Resistência"
        if achievements["loop_master"]:
            "🏆 Mestre dos Loops"
        if achievements["ellysa_aware"]:
            "🏆 Consciência Divina"
    
    menu:
        "Ver pela perspectiva da Mia" if current_perspective == "fernando":
            "Revivendo os eventos pela perspectiva de Mia..."
            jump ato1_mia_alternativo
            
        "Ver pela perspectiva do Fernando" if current_perspective == "mia":
            "Revivendo os eventos pela perspectiva de Fernando..."
            $ current_perspective = "fernando"
            jump ato1_inicio
            
        "Explorar finais alternativos":
            hide screen status_meters
            call determine_ending from _call_determine_ending
            
        "Continuar para o Ato 2":
            hide screen status_meters
            jump ato2_inicio
            
        "Recomeçar com perspectiva diferente":
            $ relationship_level = 0
            $ ellysa_intervention = 0  
            $ freedom_meter = 100
            $ loop_count = 0
            $ resistance_level = 0
            $ choice_history = []
            hide screen status_meters
            jump start
            
        "Sair":
            hide screen status_meters
            return

# ===========================================
# ATO 2: REVELAÇÕES
# ===========================================

# Novas variáveis para o Ato 2

label ato2_inicio:
    scene black
    with fade
    
    # Ativar medidores atualizados
    show screen status_meters_ato2
    
    centered "{size=+10}Ato 2: Revelações{/size}"
    centered "{size=+5}Descoberta e Colaboração{/size}"
    
    "Com o fim do Ato 1, Mia e Fernando não podem mais ignorar que algo sobrenatural está acontecendo."
    "É hora de unirem forças para descobrir a verdade."
    
    # Verificar estatísticas do Ato 1 para ajustar início do Ato 2
    if relationship_level >= 10:
        "Seu relacionamento forte os ajudará a enfrentar os desafios à frente."
        $ collaboration_level += 3
    
    if ellysa_intervention >= 8:
        "As intervenções frequentes de Ellysa tornaram sua presença mais evidente."
        $ ellysa_visibility += 4
    
    if freedom_meter >= 70:
        "Sua busca por liberdade os preparou para resistir."
        $ resistance_level += 2
    
    jump ato2_cena1_biblioteca

label ato2_cena1_biblioteca:
    # Cena 1: Lágrimas Gentis - Investigação na Biblioteca
    scene bg library
    with fade
    
    "A biblioteca da escola no fim da tarde."
    "Fernando está cercado por livros de matemática e seu caderno cheio de diagramas estranhos."
    
    show fernando serious at center
    with dissolve
    
    "Ele desenhou mapas complexos tentando entender os 'eventos impossíveis' que tem observado."
    
    fernando_thoughts "Padrões... sempre há padrões. Mesmo no impossível."
    
    show mia curious at left
    with dissolve
    
    "Mia se aproxima, carregando seu próprio diário de observações científicas."
    
    mia "Fernando... posso ver o que você está fazendo?"
    
    show fernando thinking
    fernando "Mia, você vai achar que eu enlouqueci, mas..."
    
    mia "Depois do que tenho sentido ultimamente, nada me surpreenderia."
    
    "Fernando mostra seus cálculos: horários que se repetem, coincidências estatisticamente impossíveis."
    
    fernando "Olha esses dados. A probabilidade de todos esses eventos acontecerem naturalmente é menor que 0,001%%."
    
    show mia serious
    mia "Como se alguém estivesse... experimentando conosco?"
    
    "Mia abre seu próprio diário, revelando anotações sobre anomalias biológicas."
    
    mia "Meu corpo reage a coisas que não deveriam existir. É como se minha química cerebral estivesse sendo alterada externamente."
    
    $ collaboration_level += 2
    
    menu:
        "Mostrar as marcas no braço":
            $ resistance_pain += 1
            $ ellysa_visibility += 2
            fernando "Mia... eu preciso te mostrar algo."
            "Fernando revela marcas estranhas que apareceram em seu braço - padrões geométricos que não deveriam existir."
            show mia shocked
            mia "Fernando... essas marcas... elas se movem?"
            "As marcas parecem pulsar com vida própria."
            
        "Pedir para Mia contar suas experiências":
            $ collaboration_level += 3
            $ relationship_level += 2
            fernando "Me conta tudo que você tem sentido. Cada detalhe."
            "Mia respira fundo e começa a relatar seus pesadelos, as memórias confusas, as sensações de estar sendo observada."
            mia "É como se houvesse duas versões da minha vida na minha cabeça, e eu não sei qual é real."
            
        "Propor investigar juntos":
            $ collaboration_level += 4
            $ freedom_meter += 3
            fernando "Sozinhos, estamos perdidos. Mas juntos... talvez possamos entender isso."
            show mia happy
            mia "Você está certo. Duas mentes científicas são melhores que uma."
            "Eles decidem combinar suas anotações e criar um método conjunto de investigação."
    
    jump ato2_cena2_primeira_aparicao

label ato2_cena2_primeira_aparicao:
    # Cena 2: Primeira Aparição Direta de Ellysa
    scene bg school_courtyard
    with dissolve
    
    "Os dois decidem sair da biblioteca para conversar no pátio, longe de olhares curiosos."
    
    show fernando serious at right
    show mia curious at left
    with dissolve
    
    "O entardecer pinta o céu de tons alaranjados, mas há uma tensão no ar."
    
    mia "Fernando, você sente isso? Como se alguém estivesse..."
    
    fernando "Nos observando. Sim, sinto."
    
    # Primeira aparição direta de Ellysa
    show effect_mysterious
    with dissolve
    
    "O ar ao redor deles começa a brilhar suavemente."
    
    show ellysa divine at center
    with dissolve
    
    "Uma figura feminina materializa-se diante deles - etérea, mas inequivocamente real."
    
    ellysa "Finalmente... vocês pararam de fingir que não me veem."
    
    show mia shocked
    show fernando surprised
    
    mia "Quem é você? O que quer conosco?"
    
    ellysa "Eu sou alguém que entende de amor. E vocês dois... são meu experimento mais interessante."
    
    fernando "Experimento? Que tipo de experimento?"
    
    ellysa "O tipo que responde à pergunta: o amor verdadeiro pode resistir à manipulação do destino?"
    
    $ ellysa_visibility += 5
    
    menu:
        "Desafiar Ellysa diretamente":
            $ resistance_level += 5
            $ ellysa_intervention += 3
            $ resistance_pain += 2
            fernando "Pare com isso! Não somos cobaias para seus jogos!"
            show ellysa mysterious
            ellysa "Jogos? Oh, querido Fernando... isso é muito mais sério que um jogo."
            "Ellysa estende a mão, e uma onda de dor percorre o corpo de ambos."
            ellysa "Resistência tem consequências."
            
        "Tentar entender suas motivações":
            $ collaboration_level += 2
            $ other_couples_knowledge += 3
            mia "Por que faz isso? O que ganha manipulando pessoas?"
            show ellysa sad
            ellysa "Ganho? Eu perco... sempre perco. Mas talvez, com vocês, eu possa finalmente encontrar uma resposta."
            ellysa "Já amei como vocês amam. E preciso saber se vale a pena."
            
        "Focar em proteger um ao outro":
            $ relationship_level += 6
            $ ellysa_intervention += 2
            "Instintivamente, Fernando e Mia se movem para ficar mais próximos, prontos para proteger um ao outro."
            fernando "Não vamos deixar você nos separar."
            mia "O que temos é nosso, não seu."
            show ellysa jealous
            ellysa "Que... tocante. Veremos quanto tempo isso dura."
    
    jump ato2_cena3_regras_do_jogo

label ato2_cena3_regras_do_jogo:
    # Cena 3: As Regras do Jogo
    scene bg library
    with dissolve
    
    "Ellysa gesticula, e de repente todos se encontram de volta na biblioteca - mas agora ela parece diferente, mais etérea."
    
    show ellysa divine at center
    show fernando serious at right
    show mia curious at left
    
    ellysa "Deixem-me explicar as regras, já que insistem em resistir."
    
    ellysa "Vocês têm livre arbítrio... dentro dos limites que eu estabeleço."
    
    ellysa "Cada escolha que fazem cria uma nova realidade. Algumas eu permito, outras... não."
    
    fernando "Por que está fazendo isso?"
    
    show ellysa sad
    ellysa "Porque eu já amei como vocês amam. E preciso saber se vale a pena."
    
    "Ela caminha entre eles, sua forma flutuando ligeiramente acima do chão."
    
    ellysa "Vocês não são os primeiros. Mas são os únicos que conseguiram me questionar de volta."
    
    show mia shocked
    mia "Outros? Quantos outros?"
    
    ellysa "Muitos. Alguns encontraram a felicidade dentro de minhas limitações. Outros..."
    
    "Ellysa hesita, e por um momento, sua forma parece mais humana, mais vulnerável."
    
    ellysa "Outros não tiveram tanta sorte."
    
    $ other_couples_knowledge += 4
    
    menu:
        "Perguntar sobre os outros casais":
            $ other_couples_knowledge += 6
            $ resistance_pain += 1
            mia "O que aconteceu com eles? Mostre-nos."
            "Ellysa fecha os olhos, e visões começam a aparecer no ar ao redor deles."
            "Casais se afastando, brigas devastadoras, até mesmo..."
            fernando "Eles... morreram por causa de você?"
            ellysa "Morreram por causa do amor. Eu apenas... observei."
            
        "Exigir que ela pare":
            $ resistance_level += 8
            $ ellysa_intervention += 4
            $ resistance_pain += 3
            fernando "Chega! Deixe-nos em paz!"
            "O grito de Fernando ecoa pela biblioteca, e livros voam das prateleiras."
            show ellysa angry
            ellysa "Vocês não entendem! Estou tentando salvá-los!"
            "Uma dor intensa surge nas marcas do braço de Fernando."
            
        "Propor um acordo":
            $ collaboration_level += 5
            $ freedom_meter += 2
            mia "E se fizéssemos um acordo? Você nos deixa ter algum controle, e nós... cooperamos."
            show ellysa thinking
            ellysa "Um acordo... interessante. Que tipo de acordo vocês propõem?"
            fernando "Transparência. Nos diga o que quer, e talvez possamos trabalhar juntos."
    
    jump ato2_cena4_primeira_resistencia

label ato2_cena4_primeira_resistencia:
    # Cena 4: Primeira Resistência Real
    scene bg music_room
    with dissolve
    
    "Determinados a testar os limites de Ellysa, Fernando e Mia voltam à sala de música onde tudo começou."
    
    show fernando determined at right
    show mia determined at left
    
    fernando "Vamos fazer algo que ela não espera."
    
    mia "Algo que seja completamente nosso."
    
    "Fernando pega o violão, mas em vez de tocar a melodia habitual..."
    
    play sound "guitar_experimental.ogg"
    
    "Ele compõe algo completamente novo - uma melodia caótica, mas cheia de emoção."
    
    "Ao mesmo tempo, Mia pega seus cadernos de biologia e..."
    
    "Rasga as páginas, libertando-se de suas próprias expectativas acadêmicas."
    
    show effect_mysterious
    "A reação é imediata e violenta."
    
    "O tempo tenta voltar atrás, mas funciona aos solavancos."
    "Objetos ao redor começam a distorcer."
    "Uma dor física intensa surge em ambos."
    
    show ellysa angry at center
    with dissolve
    
    ellysa "Vocês não entendem o que estão fazendo!"
    
    show fernando thinking
    fernando "Entendemos perfeitamente. Estamos escolhendo."
    
    ellysa "Escolher errado tem consequências."
    
    "As marcas no braço de Fernando começam a sangrar."
    "Mia sente como se agulhas estivessem perfurando sua mente."
    
    $ resistance_pain += 5
    $ resistance_level += 6
    
    menu:
        "Continuar resistindo apesar da dor":
            $ freedom_meter += 8
            $ resistance_pain += 3
            $ collaboration_level += 4
            "Apesar da dor intensa, eles continuam."
            "Fernando toca mais alto, Mia grita de desafio."
            "Por um momento, sentem uma liberdade verdadeira."
            show ellysa surprised
            ellysa "Impossível... vocês são mais fortes do que eu pensava."
            
        "Parar e voltar ao normal":
            $ freedom_meter -= 5
            $ ellysa_intervention += 2
            $ resistance_pain -= 2
            "A dor se torna insuportável. Eles param."
            "Fernando volta a tocar a melodia familiar."
            "Mia recolhe os papéis rasgados."
            show ellysa satisfied
            ellysa "Muito melhor. Vocês aprendem rápido."
            
        "Tentar negociar novamente":
            $ collaboration_level += 3
            $ other_couples_knowledge += 2
            mia "Pare! Podemos conversar sobre isso!"
            "A dor diminui ligeiramente quando Ellysa percebe que eles estão dispostos a dialogar."
            ellysa "Conversas são... aceitáveis. Desde que entendam suas limitações."
    
    hide effect_mysterious
    hide ellysa
    with dissolve
    
    jump ato2_final

label ato2_final:
    # Final do Ato 2
    scene bg classroom
    with fade
    
    show fernando serious at right
    show mia serious at left
    
    "Após o confronto, Fernando e Mia se encontram sozinhos novamente."
    
    "Mas agora eles sabem a verdade: não estão loucos, e não estão sozinhos nessa experiência."
    
    fernando "Ela disse que houve outros..."
    
    mia "E que alguns não sobreviveram."
    
    "Uma presença familiar se manifesta ao redor deles."
    
    show ellysa mysterious at center
    with dissolve
    
    ellysa "Vocês provaram que são... únicos. Mais resistentes que os outros."
    
    "Ellysa gesticula, e visões começam a aparecer no ar - fragmentos de outras histórias de amor que ela manipulou."
    
    ellysa "Alguns conseguiram ser felizes dentro de suas limitações..."
    
    "Imagens de casais sorrindo, mas com olhares vazios."
    
    ellysa "Outros... não tiveram tanta sorte."
    
    "Visões mais sombrias: brigas, separações, tragédias."
    
    ellysa "Vocês podem ter sua liberdade... mas ela vem com um preço que talvez não estejam dispostos a pagar."
    
    show mia determined
    mia "Que preço?"
    
    ellysa "A possibilidade de perder um ao outro para sempre."
    
    "A tensão no ar é palpável. Esta é uma escolha que definirá tudo."
    
    centered "{size=+8}Escolha Final do Ato 2{/size}"
    
    # Escolha crucial que afeta todo o desenvolvimento futuro
    menu:
        "Aceitar as condições de Ellysa para proteger o relacionamento":
            $ relationship_level += 10
            $ freedom_meter -= 10
            $ ellysa_intervention += 5
            $ collaboration_level += 2
            fernando "Se é isso que garante que ficaremos juntos..."
            mia "Então aceitamos suas condições."
            show ellysa satisfied
            ellysa "Uma escolha sábia. Vocês não se arrependerão."
            $ ato2_ending = "submissao"
            
        "Rejeitar completamente seu controle, independente das consequências":
            $ freedom_meter += 15
            $ resistance_level += 10
            $ resistance_pain += 5
            $ ellysa_intervention += 8
            mia "Preferimos arriscar tudo a viver uma mentira."
            fernando "Nossa liberdade vale qualquer preço."
            show ellysa angry
            ellysa "Então que assim seja. Mas lembrem-se: eu avisei."
            $ ato2_ending = "rebeliao"
            
        "Tentar encontrar uma terceira opção":
            $ collaboration_level += 8
            $ other_couples_knowledge += 5
            $ relationship_level += 5
            fernando "Tem que haver outro caminho."
            mia "Você disse que somos únicos. Talvez possamos encontrar algo que os outros não conseguiram."
            show ellysa thinking
            ellysa "Uma terceira opção... talvez. Mas será a mais perigosa de todas."
            $ ato2_ending = "terceira_via"
    
    hide ellysa
    with dissolve
    
    scene black
    with fade
    
    centered "{size=+8}Fim do Ato 2: Revelações{/size}"
    
    # Mostrar estatísticas do Ato 2
    centered "{size=+5}Estatísticas do Ato 2{/size}"
    "Colaboração: [collaboration_level]"
    "Resistência: [resistance_level]"  
    "Relacionamento: [relationship_level]"
    "Conhecimento sobre Outros: [other_couples_knowledge]"
    "Dor da Resistência: [resistance_pain]"
    "Liberdade: [freedom_meter]"
    "Final Escolhido: [ato2_ending]"
    
    # Conquistas do Ato 2
    if collaboration_level >= 10:
        "🏆 Parceria Verdadeira - Colaboração máxima alcançada"
    
    if resistance_level >= 8:
        "🏆 Resistência Heroica - Mantiveram-se firmes contra Ellysa"
    
    if other_couples_knowledge >= 8:
        "🏆 Conhecedor dos Antecessores - Descobriu histórias de outros casais"
    
    if resistance_pain >= 8 and resistance_level >= 6:
        "🏆 Através da Dor - Resistiu apesar do sofrimento"
    
    menu:
        "Continuar para o Ato 3":
            hide screen status_meters_ato2
            jump ato3_inicio
            
        "Replay do Ato 2 com escolhas diferentes":
            $ collaboration_level = 0
            $ ellysa_visibility = 0
            $ resistance_pain = 0
            $ other_couples_knowledge = 0
            jump ato2_inicio
            
        "Voltar ao início do jogo":
            jump start
            
        "Sair":
            hide screen status_meters_ato2
            return

# ===========================================
# ATO 3: CONFRONTAÇÃO E CONSEQUÊNCIAS
# ===========================================

label ato3_inicio:
    scene black
    with fade
    
    # Determinar rota baseada no final do Ato 2
    python:
        ato3_route = determine_ato3_route()
    
    # Mostrar interface atualizada para o Ato 3
    show screen status_meters_ato3
    
    centered "{size=+10}Ato 3: Confrontação e Consequências{/size}"
    centered "{size=+5}As escolhas do passado moldam o presente{/size}"
    
    "O mundo mudou desde o confronto com Ellysa no Ato 2."
    "As consequências de suas escolhas agora se manifestam de forma tangível."
    
    # Verificar estatísticas do Ato 2 para setup inicial
    python:
        # Transferir algumas estatísticas para o Ato 3
        if collaboration_level >= 80:
            alliance_strength += 20
            empathy_level += 15
        
        if other_couples_knowledge >= 60:
            ellysa_memory_fragments += 3
            global_impact += 10
        
        if resistance_pain >= 60:
            sacrifice_willingness += 25
        
        if relationship_level >= 80:
            moral_weight += 30
    
    if ato3_route == "vida_perfeita":
        "Vocês aceitaram as condições de Ellysa..."
        "Mas será que fizeram a escolha certa?"
        jump ato3_rota_submissao
        
    elif ato3_route == "guerra_declarada":
        "Vocês rejeitaram completamente o controle de Ellysa..."
        "Agora enfrentam as consequências de sua rebelião."
        jump ato3_rota_rebeliao
        
    elif ato3_route == "investigacao_profunda":
        "Vocês escolheram buscar uma terceira opção..."
        "A jornada para entender a verdade completa começa agora."
        jump ato3_rota_terceira_via

# ===========================================
# ROTA A: SUBMISSÃO - VIDA PERFEITA
# ===========================================

label ato3_rota_submissao:
    # Cena 1: Vida Perfeita
    scene bg ellysa_apartment
    with fade
    
    "Três meses se passaram desde que aceitaram as condições de Ellysa."
    
    show mia neutral at left
    show fernando neutral at right
    with dissolve
    
    "Vocês vivem em um apartamento que Ellysa criou especificamente para vocês."
    "Tudo é perfeito: sem preocupações financeiras, sem brigas, sem problemas externos."
    
    mia "Fernando... você está feliz?"
    
    show fernando thinking
    fernando "Deveria estar, não é? Temos tudo que sempre quisemos."
    
    show mia worried
    mia "Mas por que sinto que algo está faltando?"
    
    "O apartamento é impecável, a vista é deslumbrante, mas há uma qualidade artificial em tudo."
    
    "Os vizinhos acenam sempre na mesma hora, com os mesmos sorrisos."
    "O clima é sempre agradável."
    "Nunca há trânsito no caminho para lugar algum."
    
    fernando "Mia... quando foi a última vez que você se lembra de estar realmente preocupada com alguma coisa?"
    
    show mia serious
    mia "Eu... não consigo me lembrar."
    
    menu:
        "Aceitar a vida perfeita e tentar ser feliz":
            $ moral_weight -= 10
            $ empathy_level -= 5
            mia "Talvez devêssemos apenas... aceitar. Somos felizes aqui."
            fernando "Você tem razão. Por que questionar a felicidade?"
            "Vocês decidem parar de questionar sua realidade."
            "Mas no fundo, uma pequena voz sussurra que algo não está certo."
            
        "Questionar sutilmente a realidade":
            $ empathy_level += 10
            $ ellysa_memory_fragments += 1
            $ add_memory_fragment("Suspeitas sobre a perfeição")
            fernando "Vamos fazer um teste. Tente se lembrar do que você comeu ontem."
            show mia curious
            mia "Eu... não consigo. Mas não sinto fome nunca."
            "Vocês começam a notar pequenas inconsistências na realidade perfeita."
            
        "Tentar sair à força do apartamento":
            $ resistance_level += 15
            $ reality_stability -= 10
            $ affect_reality_stability(-10)
            fernando "Chega! Vamos sair daqui agora!"
            "Vocês correm para a porta, mas ela parece se mover para longe."
            "O apartamento se distorce ligeiramente, revelando sua natureza artificial."
            show ellysa mysterious at center
            with dissolve
            ellysa "Por que estão tentando estragar sua própria felicidade?"
    
    jump ato3_cena2_outros_casais

# ===========================================
# ROTA B: REBELIÃO - GUERRA DECLARADA  
# ===========================================

label ato3_rota_rebeliao:
    # Cena 1: Guerra Declarada
    scene bg school_destroyed
    with fade
    
    "Três meses de guerra constante contra Ellysa."
    
    show fernando serious at right
    show mia determined at left
    with dissolve
    
    "A escola está fisicamente deteriorada. Vidros quebrados, paredes rachadas."
    "Outros estudantes desapareceram ou agem como autômatos vazios."
    
    show fernando serious
    "As marcas no braço de Fernando agora cobrem quase todo o braço esquerdo."
    "Elas pulsam constantemente, causando dor, mas também conferindo uma estranha resistência."
    
    show mia determined  
    "Mia desenvolveu a habilidade de 'ver' as manipulações de Ellysa."
    "Seus olhos às vezes brilham com uma luz estranha quando ela detecta interferência."
    
    fernando "Quantos loops hoje?"
    
    mia "Sete. Ela está ficando mais desesperada."
    
    "Objetos ao redor voam sem razão aparente."
    "O tempo se distorce violentamente a cada poucos minutos."
    "A realidade se fragmenta nos cantos da visão."
    
    show ellysa angry at center
    with dissolve
    
    ellysa "Por que vocês insistem em me desafiar? Eu só quero protegê-los!"
    
    fernando "Proteção que não pedimos!"
    
    ellysa "Vocês não entendem! Sem mim, vocês vão se destruir!"
    
    menu:
        "Atacar Ellysa diretamente":
            $ resistance_level += 20
            $ resistance_pain += 15
            $ reality_stability -= 20
            $ affect_reality_stability(-20)
            fernando "Chega de conversas! Vamos acabar com isso!"
            "Fernando avança, as marcas em seu braço brilhando intensamente."
            "A dor é excruciante, mas também liberta energia pura."
            ellysa "Se é assim que querem... que assim seja!"
            "A realidade ao redor explode em fragmentos."
            
        "Focar em proteger um ao outro":
            $ relationship_level += 15
            $ collaboration_level += 10
            $ sacrifice_willingness += 20
            mia "Fernando, não importa o que ela faça, nós vamos ficar juntos!"
            "Vocês se abraçam enquanto o caos acontece ao redor."
            "Sua conexão parece criar uma bolha de estabilidade."
            ellysa "Seu amor... é mais forte do que eu imaginava."
            
        "Tentar entender por que ela está tão desesperada":
            $ empathy_level += 25
            $ ellysa_memory_fragments += 2
            $ add_memory_fragment("Desespero de Ellysa")
            $ add_memory_fragment("Medo do abandono")
            mia "Ellysa... por que você tem tanto medo de nos perder?"
            show ellysa sad
            ellysa "Porque... porque eu já perdi tudo uma vez."
            "Por um momento, sua forma divina vacila, revelando uma jovem humana assustada."
    
    hide ellysa
    with dissolve
    
    jump ato3_cena2_outros_casais

# ===========================================
# ROTA C: TERCEIRA VIA - INVESTIGAÇÃO PROFUNDA
# ===========================================

label ato3_rota_terceira_via:
    # Cena 1: Investigação Profunda
    scene bg library_expanded
    with fade
    
    "A biblioteca se transformou em algo impossível."
    "Prateleiras se estendem infinitamente para cima, livros flutuam pelo ar."
    
    show mia curious at left
    show fernando thinking at right
    with dissolve
    
    "Cada livro contém a história de um casal diferente que Ellysa manipulou."
    
    fernando "Olhe isso... há centenas deles."
    
    show mia serious
    mia "Alguns têm finais felizes, outros..."
    
    "Ela abre um livro ao acaso. As páginas mostram imagens em movimento:"
    "Um casal brigando violentamente, se separando, um deles partindo o coração do outro."
    
    fernando "E este aqui..."
    
    "Fernando pega outro livro. Mostra um casal sorrindo, mas seus olhos estão completamente vazios."
    
    mia "Precisamos encontrar um padrão. Algo que explique quando ela falha e quando consegue."
    
    "Vocês passam horas estudando os livros, fazendo anotações."
    
    $ collaboration_level += 15
    $ other_couples_knowledge += 20
    
    "Padrões emergem:"
    "- Casais que resistem juntos têm mais chances de sucesso"
    "- Ellysa falha quando os casais a entendem em vez de apenas lutar"
    "- Há menções a 'outras entidades' em muitas histórias"
    
    fernando "Mia, olhe este."
    
    "Fernando encontra um livro diferente. As páginas estão em branco, exceto por uma única linha:"
    
    centered "{i}'A história de Elisa e Ricardo - Nunca Concluída'{/i}"
    
    menu:
        "Focar nas histórias de sucesso":
            $ moral_weight += 15
            $ empathy_level += 10
            mia "Vamos estudar o que funcionou. Podemos aprender com eles."
            "Vocês se concentram nos casais que conseguiram encontrar equilíbrio."
            "Descobrem que a chave é a compreensão mútua e empática."
            
        "Investigar as tragédias para entender os erros":
            $ global_impact += 20
            $ sacrifice_willingness += 15
            fernando "Precisamos entender o que deu errado para não repetir."
            "Vocês se debruçam sobre as histórias mais dolorosas."
            "Descobrem que o egoísmo e a falta de comunicação levaram às tragédias."
            
        "Procurar especificamente pela história de Ellysa":
            $ ellysa_memory_fragments += 5
            $ add_memory_fragment("Nome verdadeiro: Elisa")
            $ add_memory_fragment("Ricardo - o grande amor")
            $ add_memory_fragment("Traição que mudou tudo")
            $ add_memory_fragment("Transformação forçada")
            $ add_memory_fragment("Primeira manipulação")
            $ empathy_level += 20
            mia "Este livro em branco... é a história dela, não é?"
            "Quando vocês tocam o livro juntos, imagens começam a aparecer."
            "A verdadeira história de Ellysa se revela."
    
    jump ato3_cena2_outros_casais

# ===========================================
# CENA 2: ENCONTRO COM OUTROS CASAIS (Universal)
# ===========================================

label ato3_cena2_outros_casais:
    scene bg abandoned_cafeteria
    with fade
    
    "Independente de como chegaram aqui, vocês se encontram em uma cafeteria abandonada."
    "Mas vocês não estão sozinhos."
    
    # Ana e Carlos - Os Submissos Felizes
    show ana_happy at centerright
    show carlos_content at farright
    with dissolve
    
    ana "Olá! Vocês devem ser Mia e Fernando!"
    
    carlos "Ellysa nos falou sobre vocês. Que sorte nos encontrarmos!"
    
    show mia curious at left
    show fernando serious at centerleft
    with dissolve
    
    "Ana e Carlos parecem genuinamente felizes, mas há algo perturbador em seus olhares."
    "Eles se movem de forma ligeiramente sincronizada, como se fossem marionetes."
    
    ana "Vocês vão amar a vida que Ellysa pode oferecer! Nós estamos juntos há 10 anos!"
    
    fernando "Dez anos... e vocês nunca questionaram nada?"
    
    carlos "Por que questionaríamos a perfeição?"
    
    # Sarah e Miguel - Os Resistentes Antigos
    show sarah_determined at farleft
    show miguel_scarred at center  
    with dissolve
    
    sarah "Não escutem eles. Eles não são mais eles mesmos."
    
    miguel "Cinco anos resistindo. Cinco anos de dor, mas cinco anos de liberdade real."
    
    "Sarah e Miguel parecem feridos, cansados, mas seus olhos brilham com determinação genuína."
    "Miguel tem cicatrizes visíveis, e Sarah manca ligeiramente."
    
    sarah "Ellysa os quebrou lentamente. Ana e Carlos eram como vocês uma vez."
    
    # Elena - A Perdida
    show elena_desperate at farright
    with dissolve
    
    elena "João... João, você me reconhece? Sou eu, Elena!"
    
    "Ela fala com o ar, como se houvesse alguém lá."
    "Seus olhos estão vermelhos de tanto chorar."
    
    elena "Nós éramos como vocês... mas eu fiz a escolha errada. Disse para ele me esquecer para protegê-lo."
    
    mia "O que aconteceu com João?"
    
    elena "Ellysa... ela apagou as memórias dele sobre mim. Ele não sabe mais que eu existo."
    
    $ couple_relationships["ana_carlos"] = 30  # Relationship com os submissos
    $ couple_relationships["sarah_miguel"] = 60  # Relationship com os resistentes
    $ couple_relationships["elena_joao"] = 80   # Empatia com Elena
    $ update_alliance("ana_carlos", 30)
    $ update_alliance("sarah_miguel", 60)
    $ update_alliance("elena_joao", 80)
    
    menu:
        "Tentar libertar todos os casais":
            $ global_impact += 30
            $ sacrifice_willingness += 20
            $ moral_weight += 25
            $ calculate_moral_impact("help_others", 2)
            mia "Não podemos deixar ninguém para trás!"
            fernando "Vamos encontrar um jeito de libertar todos!"
            sarah "Isso é perigoso... mas admiro a coragem de vocês."
            elena "Vocês... fariam isso por nós?"
            ana "Por que vocês querem estragar nossa felicidade?"
            "Vocês se comprometem a salvar todos, mesmo sabendo dos riscos."
            
        "Focar apenas em sua própria situação":
            $ relationship_level += 10
            $ moral_weight -= 15
            $ calculate_moral_impact("prioritize_self", 1)
            fernando "Nós temos que pensar em nós primeiro."
            mia "Desculpem, mas não podemos arriscar nosso relacionamento."
            miguel "Entendo... todos fazem essa escolha eventualmente."
            elena "Por favor... não me abandonem também..."
            "Vocês decidem que sua prioridade é proteger um ao outro."
            
        "Formar aliança com outros resistentes":
            $ alliance_strength += 40
            $ collaboration_level += 20
            $ global_impact += 15
            fernando "Sarah, Miguel... vocês têm experiência. Podemos trabalhar juntos?"
            sarah "Finalmente... alguém que entende que juntos somos mais fortes."
            miguel "Cinco anos de conhecimento ao dispor de vocês."
            elena "Posso... posso ajudar também? Sei coisas sobre como Ellysa funciona."
            "Vocês formam uma aliança estratégica com os outros resistentes."
    
    jump ato3_cena3_historia_ellysa

# ===========================================  
# CENA 3: A HISTÓRIA DE ELLYSA - PRIMEIRA PARTE
# ===========================================

label ato3_cena3_historia_ellysa:
    scene bg memory_space
    with fade
    
    "Seja através dos outros casais ou de sua própria investigação, a verdade sobre Ellysa começa a se revelar."
    
    show memory_fragment at center
    with dissolve
    
    "As imagens flutuam no ar como hologramas fragmentados."
    
    centered "{size=+5}1994 - Universidade de São Paulo{/size}"
    
    show young_elisa happy at left
    show young_ricardo happy at right
    with dissolve
    
    "Elisa Cardoso, 22 anos, estudante de psicologia."
    "Brilhante, curiosa sobre a mente humana, especialmente sobre o amor."
    
    young_elisa "Ricardo, você acha que o amor verdadeiro existe?"
    
    young_ricardo "Se existe, é o que eu sinto por você."
    
    "Eles parecem perfeitamente felizes. Um casal comum de universitários."
    
    show mia sad at farleft
    show fernando thoughtful at farright
    with dissolve
    
    mia "Ela era... normal. Humana."
    
    fernando "O que a transformou nisso?"
    
    # Fragmento 2
    hide young_elisa
    hide young_ricardo
    with dissolve
    
    centered "{size=+5}1995 - A Descoberta{/size}"
    
    show young_elisa shocked at center
    with dissolve
    
    "Elisa encontra Ricardo com sua melhor amiga, Camila."
    "Não apenas um beijo - eles estão planejando fugir juntos."
    
    young_elisa "Tudo... tudo era mentira?"
    
    "A voz ecoa com uma dor tão profunda que faz Mia e Fernando sentirem fisicamente."
    
    # Fragmento 3
    hide young_elisa
    with dissolve
    
    centered "{size=+5}1995 - A Queda{/size}"
    
    show young_elisa desperate at center
    with dissolve
    
    "Elisa passou meses em depressão profunda."
    "Seus estudos sobre psicologia do amor se tornaram obsessão."
    "Ela começou a acreditar que o amor era apenas química, manipulação, ilusão."
    
    young_elisa "Se o amor é só biologia... então pode ser controlado."
    
    "Ela tentou suicídio numa ponte. Mas no momento da queda..."
    
    show mysterious_entities at farright
    with dissolve
    
    mysterious_voice "Nós podemos dar o que você busca... controle sobre o amor."
    
    # Fragmento 4
    hide young_elisa
    hide mysterious_entities
    with dissolve
    
    centered "{size=+5}1996 - A Transformação{/size}"
    
    show ellysa_human at center
    with dissolve
    
    "Elisa não morreu. Foi 'salva' pelas outras entidades."
    "Mas o preço foi sua humanidade."
    
    ellysa_human "Eu queria entender o amor... agora sou condenada a controlá-lo eternamente."
    
    "A revelação é chocante:"
    "Ellysa não escolheu se tornar o que é. Foi forçada pelas outras entidades como 'punição' por amar demais."
    
    hide memory_fragment
    hide ellysa_human
    with dissolve
    
    show mia empathetic at left
    show fernando conflicted at right
    with dissolve
    
    $ ellysa_memory_fragments += 3
    $ add_memory_fragment("Origem humana de Ellysa")
    $ add_memory_fragment("Traição de Ricardo")
    $ add_memory_fragment("Transformação forçada")
    
    menu:
        "Desenvolver empatia profunda por Ellysa":
            $ empathy_level += 30
            $ moral_weight += 20
            $ sacrifice_willingness += 15
            mia "Ela... ela não escolheu isso. Foi uma vítima também."
            fernando "Não justifica o que ela fez, mas... explica."
            "Vocês começam a ver Ellysa não como uma vilã, mas como uma prisioneira."
            "Sua dor se torna palpável para vocês."
            
        "Manter distância emocional e focar nos fatos":
            $ collaboration_level += 15
            $ global_impact += 10
            fernando "É trágico, mas isso não muda o que ela fez conosco."
            mia "Precisamos usar esse conhecimento estrategicamente."
            "Vocês mantêm foco em encontrar uma solução prática."
            "A empatia está lá, mas controlada pela razão."
            
        "Questionar se vocês podem salvá-la também":
            $ empathy_level += 40
            $ sacrifice_willingness += 25
            $ global_impact += 20
            mia "E se... e se pudéssemos libertá-la também?"
            fernando "Libertar uma deusa? Isso é possível?"
            "Vocês começam a considerar uma solução que salve não apenas vocês, mas também Ellysa."
            "É arriscado, mas poderia quebrar todo o ciclo."
    
    # Verificar conquistas
    python:
        check_achievements()
    
    jump ato3_cena4_teste_supremo

label ato3_cena4_teste_supremo:
    # Cena 4: O Teste Supremo
    scene black
    with fade
    
    "De repente, o mundo ao redor de vocês se transforma."
    
    show ellysa divine at center
    with dissolve
    
    ellysa "Chegou a hora do teste final."
    
    "A voz de Ellysa ressoa com poder e tristeza."
    
    ellysa "Vocês dizem que entendem amor, que valorizam liberdade..."
    ellysa "Mas estão dispostos a provar isso?"
    
    scene bg reality_fracture
    with dissolve
    
    "A realidade se fragmenta, mostrando cinco locais diferentes simultaneamente."
    
    show screen test_scenario_display
    
    ellysa "Um incêndio sobrenatural ameaça todos esses lugares."
    ellysa "Vocês só podem salvar um. Os outros... serão perdidos para sempre."
    
    centered "{size=+8}ESCOLHA IMPOSSÍVEL{/size}"
    
    menu:
        "Salvar Ana e Carlos (preservar a felicidade artificial)":
            $ moral_weight -= 20
            $ global_impact -= 10
            $ alliance_strength -= 30
            $ calculate_moral_impact("prioritize_self", 2)
            jump ato3_salvar_submissos
            
        "Salvar Sarah e Miguel (apoiar a resistência)":
            $ alliance_strength += 30
            $ resistance_level += 20
            $ global_impact += 15
            $ calculate_moral_impact("help_others", 2)
            jump ato3_salvar_resistentes
            
        "Salvar o orfanato (priorizar inocentes)":
            $ moral_weight += 40
            $ sacrifice_willingness += 30
            $ global_impact += 25
            $ calculate_moral_impact("save_innocent", 3)
            jump ato3_salvar_criancas
            
        "Salvar Ellysa (tentar quebrar o ciclo)":
            $ empathy_level += 50
            $ ellysa_memory_fragments += 5
            $ entities_awareness += 2
            $ increase_entities_awareness()
            $ increase_entities_awareness()
            jump ato3_salvar_ellysa
            
        "Tentar salvar todos (risco máximo)":
            $ sacrifice_willingness += 50
            $ reality_stability -= 50
            $ affect_reality_stability(-50)
            $ global_impact += 40
            jump ato3_salvar_todos

label ato3_salvar_submissos:
    "Vocês correm para salvar Ana e Carlos."
    "Eles olham para vocês com gratidão vazia enquanto os outros lugares queimam."
    ana "Obrigada... vocês escolheram a felicidade."
    "Mas os gritos distantes dos outros ecoam em suas mentes."
    $ ato3_choice = "submissos"
    jump ato3_cena5_mundo_amplo

label ato3_salvar_resistentes:
    "Vocês escolhem salvar aqueles que lutam pela liberdade."
    sarah "Vocês... fizeram a escolha certa. Juntos, continuaremos a luta."
    miguel "Os outros... pelo menos morreram sendo eles mesmos."
    "A perda pesa, mas a determinação cresce."
    $ ato3_choice = "resistentes"
    jump ato3_cena5_mundo_amplo

label ato3_salvar_criancas:
    "Vocês correm para o orfanato."
    "Dezenas de crianças inocentes são salvas, mas o peso das outras perdas é imenso."
    "Vocês fizeram a escolha moralmente correta, mas a um custo terrível."
    $ ato3_choice = "criancas"
    jump ato3_cena5_mundo_amplo

label ato3_salvar_ellysa:
    "Vocês correm em direção ao local onde Ellysa está presa."
    "A decisão choca até mesmo ela."
    ellysa "Por que... por que salvaram alguém que os feriu?"
    mia "Porque entendemos sua dor."
    fernando "E porque o ciclo precisa ser quebrado."
    "Outras entidades começam a aparecer, furiosas."
    $ ato3_choice = "ellysa"
    jump ato3_cena5_mundo_amplo

label ato3_salvar_todos:
    "Vocês se recusam a escolher."
    fernando "Não! Vamos salvar todos!"
    mia "Juntos, somos mais fortes!"
    "Vocês correm de local em local, tentando impossível."
    if alliance_strength >= 60 and empathy_level >= 70:
        "Milagrosamente, sua determinação combinada funciona."
        "Todos são salvos, mas a realidade fica severamente instável."
        $ ato3_choice = "todos_sucesso"
    else:
        "Apesar de seus esforços, vocês não conseguem salvar todos."
        "Alguns são perdidos, e vocês carregam o peso do fracasso."
        $ ato3_choice = "todos_falha"
    jump ato3_cena5_mundo_amplo

label ato3_cena5_mundo_amplo:
    # Cena 5: Revelação do Mundo Mais Amplo
    scene bg cosmic_space
    with fade
    
    "Com as consequências do teste ainda ecoando, uma verdade maior se revela."
    
    show entity_fortuna at left
    show entity_harmony at centerleft
    show entity_destiny at centerright
    show entity_serenity at right
    with dissolve
    
    entity_fortuna "Ellysa causou problemas suficientes."
    entity_harmony "Ela sempre foi a mais... emocional de nós."
    entity_destiny "Humanos não devem questionar o sistema."
    entity_serenity "A ordem deve ser mantida."
    
    show mia shocked at farleft
    show fernando serious at farright
    with dissolve
    
    "A verdade é revelada: existem outras entidades como Ellysa."
    "Cada uma controla aspectos diferentes da vida humana."
    
    if ato3_choice == "ellysa":
        show ellysa grateful at center
        with dissolve
        ellysa "Elas me forçaram a ser o que sou. Vocês me deram esperança de mudança."
        entity_destiny "Ellysa sempre foi nossa... falha. Muito apegada à humanidade."
    else:
        show ellysa mysterious at center
        with dissolve
        ellysa "Agora vocês veem... eu não sou a única. Nem a pior."
    
    entity_fortuna "O sistema funciona há milênios. Humanos precisam de orientação."
    
    fernando "Orientação? Vocês querem dizer controle!"
    
    entity_serenity "Sem nós, vocês se autodestruiriam. Vejam sua própria história."
    
    menu:
        "Desafiar todo o sistema das entidades":
            $ entities_awareness = 4
            $ global_impact += 50
            $ resistance_level += 30
            $ reality_stability -= 30
            $ affect_reality_stability(-30)
            mia "Vocês não têm o direito de controlar a humanidade!"
            fernando "Preferimos nossa liberdade imperfeita!"
            entity_destiny "Então que provem que merecem."
            "Todas as entidades agora os veem como ameaça."
            $ ato3_stance = "guerra_total"
            
        "Propor coexistência com limites claros":
            $ empathy_level += 20
            $ collaboration_level += 25
            $ moral_weight += 15
            mia "E se pudéssemos encontrar um meio termo?"
            fernando "Orientação sem controle total?"
            entity_harmony "Interessante... mas como garantiriam que funcionaria?"
            "As entidades parecem intrigadas, mas céticas."
            $ ato3_stance = "negociacao"
            
        "Focar em libertar apenas Ellysa":
            $ empathy_level += 40
            $ sacrifice_willingness += 20
            $ ellysa_memory_fragments += 3
            mia "Ellysa merece sua humanidade de volta."
            fernando "Ela pode escolher seu próprio caminho."
            entity_fortuna "Se ela for libertada, o desequilíbrio será imenso."
            "Vocês se arriscam pela redenção de uma entidade."
            $ ato3_stance = "redentor"
    
    jump ato3_final_confronto

label ato3_final_confronto:
    # Cena Final: Preparação para o Ato 4
    scene bg reality_nexus
    with fade
    
    "Com todas as cartas na mesa, o confronto final se aproxima."
    
    if ato3_stance == "guerra_total":
        "Vocês declararam guerra contra o sistema inteiro."
        "A liberdade da humanidade está em jogo."
        "Mas vocês estão dispostos a pagar qualquer preço?"
        
    elif ato3_stance == "negociacao":
        "Vocês propuseram uma nova ordem."
        "Será possível encontrar equilíbrio entre liberdade e orientação?"
        "O futuro depende de sua capacidade de negociar."
        
    elif ato3_stance == "redentor":
        "Vocês escolheram salvar uma alma perdida."
        "Ellysa pode ser a chave para mudar tudo."
        "Mas primeiro, ela precisa se encontrar."
    
    # Calcular estado final para o Ato 4
    python:
        ato3_ending = determine_ato3_final_state()
        save_statistics()
        check_achievements()
    
    scene black
    with fade
    
    centered "{size=+8}Fim do Ato 3: Confrontação e Consequências{/size}"
    
    # Mostrar estatísticas finais
    centered "{size=+5}Estatísticas Finais do Ato 3{/size}"
    "Alianças: [alliance_strength]"
    "Empatia: [empathy_level]"
    "Fragmentos de Ellysa: [ellysa_memory_fragments]/20"
    "Impacto Global: [global_impact]"
    "Disposição ao Sacrifício: [sacrifice_willingness]"
    "Peso Moral: [moral_weight]"
    "Estabilidade da Realidade: [reality_stability]%"
    "Entidades Alertas: [entities_awareness]/4"
    "Posição Final: [ato3_stance]"
    
    # Conquistas finais
    if alliance_strength >= 80:
        "🏆 Mestre das Alianças"
    if empathy_level >= 90:
        "🏆 Coração Compreensivo"
    if global_impact >= 80:
        "🏆 Mudança Global"
    if ellysa_memory_fragments >= 15:
        "🏆 Guardião de Memórias"
    
    menu:
        "Continuar para o Ato 4":
            hide screen status_meters_ato3
            jump ato4_inicio
            
        "Replay do Ato 3 com escolhas diferentes":
            # Reset variáveis do Ato 3
            $ alliance_strength = 0
            $ ellysa_memory_fragments = max(0, ellysa_memory_fragments - 10)
            $ empathy_level = max(0, empathy_level - 30)
            $ global_impact = 0
            $ sacrifice_willingness = max(0, sacrifice_willingness - 25)
            $ moral_weight = 0
            $ reality_stability = 100
            $ entities_awareness = 0
            hide screen status_meters_ato3
            jump ato3_inicio
            
        "Voltar ao início do jogo":
            hide screen status_meters_ato3
            jump start
            
        "Sair":
            hide screen status_meters_ato3
            return

# ===========================================
# FUNÇÃO AUXILIAR PARA DETERMINAR ESTADO FINAL
# ===========================================

init python:
    def determine_ato3_final_state():
        """Determina o estado final do Ato 3 baseado nas escolhas"""
        if entities_awareness >= 4 and resistance_level >= 50:
            return "rebel_leader"
        elif empathy_level >= 80 and ellysa_memory_fragments >= 15:
            return "ellysa_savior"
        elif alliance_strength >= 80 and global_impact >= 60:
            return "alliance_commander"
        elif sacrifice_willingness >= 80 and moral_weight >= 60:
            return "moral_hero"
        elif collaboration_level >= 80 and relationship_level >= 80:
            return "love_focused"
        else:
            return "balanced_survivor"

# Sistema de tela para o teste supremo
screen test_scenario_display():
    frame:
        xalign 0.5
        yalign 0.3
        has vbox
        
        text "CENÁRIOS EM PERIGO:" size 20 color "#ff0000"
        text "• Ana e Carlos - Apartamento em chamas"
        text "• Sarah e Miguel - Esconderijo sob ataque"  
        text "• Orfanato - 30 crianças presas"
        text "• Local onde Ellysa está aprisionada"
        text "• Você só pode salvar UM lugar"

# ===========================================
# ATO 4: RESOLUÇÃO E MÚLTIPLOS FINAIS
# ===========================================

label ato4_inicio:
    scene black
    with fade
    
    centered "{size=+10}Ato 4: Resolução{/size}"
    centered "{size=+5}Múltiplas Verdades, Múltiplas Consequências{/size}"
    
    python:
        # Calcular final baseado em todas as estatísticas
        determined_ending = determine_ending()
        
        # Verificar se é elegível para o epílogo de 100%
        is_100_percent = check_100_percent_completion()
        
        # Salvar progresso
        save_statistics()
    
    "Chegou o momento da resolução final."
    "Todas as escolhas que vocês fizeram ao longo desta jornada levaram a este momento."
    
    "As consequências de suas ações ecoam através da realidade..."
    
    # Mostrar breve recap das escolhas principais
    if ato2_ending == "submissao":
        "Vocês escolheram aceitar as condições de Ellysa no passado..."
    elif ato2_ending == "rebeliao":
        "Vocês rejeitaram completamente o controle de Ellysa..."
    elif ato2_ending == "terceira_via":
        "Vocês buscaram uma terceira opção, tentando entender a verdade..."
    
    if ato3_stance == "guerra_total":
        "E declararam guerra contra todo o sistema de entidades..."
    elif ato3_stance == "negociacao":
        "E propuseram uma nova ordem baseada em negociação..."
    elif ato3_stance == "redentor":
        "E escolheram tentar salvar até mesmo Ellysa..."
    
    "Agora, vejam as consequências finais de suas escolhas."
    
    # Redirecionar para o final determinado
    if determined_ending == "ending_freedom_total":
        jump final_liberdade_total
    elif determined_ending == "ending_love_transcendent":
        jump final_amor_transcendente
    elif determined_ending == "ending_cosmic_diplomacy":
        jump final_diplomacia_cosmica
    elif determined_ending == "ending_heroic_sacrifice":
        jump final_sacrificio_heroico
    elif determined_ending == "ending_renewed_cycle":
        jump final_ciclo_renovado
    elif determined_ending == "ending_cosmic_revelation":
        jump final_revelacao_cosmica
    elif determined_ending == "ending_impossible_love":
        jump final_amor_impossivel
    else:
        jump final_resolucao_equilibrada

# ===========================================
# FINAL 1: LIBERDADE TOTAL
# ===========================================

label final_liberdade_total:
    scene bg battlefield_cosmic
    with fade
    
    play music "epic_battle.ogg" loop
    
    "A batalha final contra as entidades controladoras."
    
    show mia determined at left
    show fernando serious at right
    with dissolve
    
    "Através de resistência incansável e determinação absoluta, vocês lideram uma revolução que abala os próprios fundamentos da realidade."
    
    fernando "Não importa o custo. A humanidade merece ser livre!"
    
    mia "Vamos acabar com isso de uma vez por todas!"
    
    "O poder de sua resistência combinada cria ondas de choque que fragmentam o controle das entidades."
    
    show entity_fortuna angry at farleft
    show entity_destiny angry at farright
    with dissolve
    
    entity_fortuna "Vocês não sabem o que estão fazendo! Sem orientação, os humanos se autodestruirão!"
    
    entity_destiny "O caos que vocês trarão será pior que nossa ordem!"
    
    show ellysa desperate at center
    with dissolve
    
    ellysa "Por favor... parem... se vocês me destruírem, nunca saberão se eu poderia ter mudado..."
    
    "Mas sua determinação é absoluta. A liberdade vale qualquer preço."
    
    scene black
    with fade
    
    "A energia da resistência cresce até atingir um ponto crítico..."
    
    scene bg reality_shattered
    with dissolve
    
    "CRACK!"
    
    "O sistema de controle é completamente destruído."
    
    # Consequências
    scene bg world_liberated
    with fade
    
    "Cinco anos depois..."
    
    show mia mature at left
    show fernando mature at right
    with dissolve
    
    "O mundo é diferente agora. Mais caótico, mais imprevisível, mas genuinamente livre."
    
    mia "Às vezes eu me pergunto se fizemos a escolha certa."
    
    fernando "Olhe ao redor, Mia. As pessoas estão vivendo vidas reais. Cometendo erros reais, mas também encontrando alegria real."
    
    "Vocês observam uma nova geração crescendo sem manipulação divina."
    "É mais difícil, mas é autêntico."
    
    # Unlock ending
    python:
        unlock_ending("ending_freedom_total")
    
    centered "{size=+8}Final: Liberdade Total{/size}"
    centered "{color=#00ff00}A humanidade está livre, para o bem e para o mal{/color}"
    
    jump ato4_ending_common

# ===========================================
# FINAL 2: AMOR TRANSCENDENTE
# ===========================================

label final_amor_transcendente:
    scene bg heaven_like_space
    with fade
    
    play music "love_theme_transcendent.ogg" loop
    
    "O poder do amor verdadeiro."
    
    show mia happy at left
    show fernando happy at right
    with dissolve
    
    "O amor entre vocês se tornou algo além da compreensão humana comum."
    "Sua conexão genuína transcende a manipulação e toca o coração perdido de Ellysa."
    
    show ellysa human at center
    with dissolve
    
    "Pela primeira vez em décadas, Ellysa aparece completamente humana."
    
    ellysa "Eu... eu tinha esquecido como era sentir amor verdadeiro."
    
    "Lágrimas correm por seu rosto - as primeiras lágrimas humanas em 30 anos."
    
    ellysa "Vocês me lembraram que o amor não pode ser controlado... apenas vivenciado."
    
    fernando "Você pode escolher ser humana novamente, Ellysa."
    
    mia "Todos podem escolher. Mas desta vez, será uma escolha genuína."
    
    # Transformação
    scene bg world_renewed
    with fade
    
    "O sistema não é destruído, mas transformado."
    "As entidades aprendem a orientar sem controlar."
    "O amor autêntico se espalha como ondas através da humanidade."
    
    "Dois anos depois..."
    
    show mia content at left
    show fernando content at right
    show ellysa grateful at center
    with dissolve
    
    ellysa "Obrigada... por me salvarem de mim mesma."
    
    "Ellysa agora trabalha para desfazer os danos que causou."
    "Vocês se tornaram exemplos de como o amor verdadeiro pode redimir qualquer um."
    
    python:
        unlock_ending("ending_love_transcendent")
    
    centered "{size=+8}Final: Amor Transcendente{/size}"
    centered "{color=#ff69b4}O amor verdadeiro redime e transforma{/color}"
    
    jump ato4_ending_common

# ===========================================
# FINAL 3: DIPLOMACIA CÓSMICA
# ===========================================

label final_diplomacia_cosmica:
    scene bg council_chamber
    with fade
    
    play music "diplomatic_theme.ogg" loop
    
    "A negociação que mudou o cosmos."
    
    show mia serious at left
    show fernando thoughtful at right
    with dissolve
    
    "Através de diplomacia cuidadosa e compromisso inteligente, vocês estabelecem uma nova ordem."
    
    show entity_fortuna neutral at farleft
    show entity_harmony thoughtful at centerleft
    show ellysa hopeful at center
    show entity_destiny considering at centerright
    show entity_serenity calm at farright
    with dissolve
    
    "Um conselho é formado - humanos e entidades trabalhando juntos."
    
    fernando "O sistema híbrido que propomos oferece liberdade com orientação consensual."
    
    mia "Transparência total. Nenhuma manipulação oculta."
    
    entity_harmony "É... aceitável. Mas como garantir que funcionaria?"
    
    ellysa "Eu me oferecerço como mediadora. Conheço ambos os lados."
    
    "É um compromisso que ninguém ama completamente, mas que todos podem aceitar."
    
    # Implementação
    scene bg new_world_order
    with fade
    
    "Três anos depois..."
    
    show mia scientist at left
    show fernando programmer at right
    with dissolve
    
    "O novo sistema está funcionando."
    "Mia estuda biologia supernatural, Fernando desenvolve algoritmos para detecção de manipulação."
    
    mia "Não é perfeito, mas é justo."
    
    fernando "E é transparente. As pessoas sabem quando estão sendo orientadas."
    
    "A humanidade tem mais autonomia, mas ainda recebe orientação em momentos cruciais."
    "É pragmático e funcional."
    
    python:
        unlock_ending("ending_cosmic_diplomacy")
    
    centered "{size=+8}Final: Diplomacia Cósmica{/size}"
    centered "{color=#4169e1}Compromisso inteligente para um futuro melhor{/color}"
    
    jump ato4_ending_common

# ===========================================
# FINAL 4: SACRIFÍCIO HEROICO
# ===========================================

label final_sacrificio_heroico:
    scene bg sacrifice_chamber
    with fade
    
    play music "heroic_sacrifice.ogg" loop
    
    "O preço supremo da salvação."
    
    show mia sad at left
    show fernando determined at right
    with dissolve
    
    "Para proteger toda a humanidade, um sacrifício supremo deve ser feito."
    
    # Determinar quem se sacrifica baseado em escolhas específicas
    if sacrifice_willingness >= 90 and moral_weight >= 80:
        "Fernando se oferece para se tornar uma nova entidade protetora."
        
        fernando "Mia... eu tenho que fazer isso. É a única forma de proteger todos."
        
        show mia crying
        mia "Não... tem que haver outro jeito!"
        
        fernando "Você sabe que não há. Mas lembre-se... nosso amor será eterno."
        
        # Transformação
        scene bg transformation_light
        with fade
        
        "Fernando aceita a transformação, perdendo sua humanidade mas ganhando poder para proteger outros casais."
        
        scene bg new_guardian_world
        with fade
        
        "Um ano depois..."
        
        show mia mourning at center
        with dissolve
        
        "Mia continua sua vida, carregando a memória e o amor."
        "Ela sabe que Fernando a observa, agora um guardião invisível de todos os amantes."
        
        mia "Eu te amo, onde quer que você esteja."
        
        "Uma brisa suave responde - Fernando ainda está lá, de alguma forma."
        
    else:
        "Mia se oferece para se tornar uma nova entidade protetora."
        
        mia "Fernando... eu preciso fazer isso. Para salvar todos os outros."
        
        show fernando crying
        fernando "Mia, não!"
        
        mia "Nossa música continuará tocando... em todos os corações que protegeremos."
        
        scene bg transformation_light
        with fade
        
        "Mia aceita a transformação."
        
        scene bg new_guardian_world
        with fade
        
        "Um ano depois..."
        
        show fernando mourning at center
        with dissolve
        
        fernando "Sua melodia ainda ecoa em meu coração."
        
        "Ele toca violão, sabendo que Mia o escuta de algum lugar além."
    
    "Todos os outros casais são libertados. O sistema de proteção é estabelecido."
    "Foi um sacrifício nobre, mas doloroso."
    
    python:
        unlock_ending("ending_heroic_sacrifice")
    
    centered "{size=+8}Final: Sacrifício Heroico{/size}"
    centered "{color=#dc143c}Alguns sacrifícios ecoam pela eternidade{/color}"
    
    jump ato4_ending_common

# ===========================================
# FINAL 5: CICLO RENOVADO
# ===========================================

label final_ciclo_renovado:
    scene bg suburban_perfect
    with fade
    
    play music "peaceful_life.ogg" loop
    
    "A escolha da felicidade imperfeita."
    
    show mia content at left
    show fernando content at right
    with dissolve
    
    "Vocês escolheram aceitar uma vida com limitações suaves, mas negociaram termos mais justos."
    
    show ellysa gentle at center
    with dissolve
    
    ellysa "Vocês escolheram sabiamente. Nem toda liberdade vale o caos que pode trazer."
    
    mia "Mas queremos honestidade. Sem manipulações ocultas."
    
    fernando "E outros casais devem ter a mesma opção de escolher."
    
    ellysa "Concedido. Transparência será a nova regra."
    
    # Vida renovada
    scene bg happy_life
    with fade
    
    "Cinco anos depois..."
    
    show mia older_happy at left
    show fernando older_happy at right
    with dissolve
    
    "Vocês vivem uma vida aparentemente normal, mas sabem que tem elementos artificiais."
    "Escolheram a felicidade sobre a verdade absoluta."
    
    "Há momentos de magia sutil - coincidências agradáveis, problemas que se resolvem suavemente."
    "Vocês sabem que Ellysa ainda observa, mas agora como uma guardiã benevolente."
    
    mia "Você se arrepende?"
    
    fernando "Nunca. Temos amor real, mesmo que o cenário seja... assistido."
    
    "É uma vida agridoce, mas pacífica e satisfatória."
    
    python:
        unlock_ending("ending_renewed_cycle")
    
    centered "{size=+8}Final: Ciclo Renovado{/size}"
    centered "{color=#9370db}Às vezes a felicidade vale mais que a verdade absoluta{/color}"
    
    jump ato4_ending_common

# ===========================================
# FINAL 6: REVELAÇÃO CÓSMICA
# ===========================================

label final_revelacao_cosmica:
    scene bg cosmic_truth
    with fade
    
    play music "transcendent_revelation.ogg" loop
    
    "A verdade por trás de toda a realidade."
    
    show mia enlightened at left
    show fernando enlightened at right
    with dissolve
    
    "Com todos os fragmentos de memória coletados e profundo conhecimento sobre as entidades, vocês descobrem a verdade fundamental."
    
    "As entidades são apenas parte de um sistema ainda maior."
    "A própria realidade é uma construção em camadas."
    
    show cosmic_entity at center
    with dissolve
    
    cosmic_entity "Impressionante. Poucos humanos chegam tão longe na compreensão."
    
    fernando "Então... nada do que vivemos foi real?"
    
    cosmic_entity "Tudo foi real. Mas há níveis de realidade que vocês ainda não compreendiam."
    
    mia "E agora? O que acontece conosco?"
    
    cosmic_entity "Vocês transcenderam. Podem escolher seu próprio nível de existência."
    
    # Transcendência
    scene bg higher_dimension
    with fade
    
    "Vocês escolhem transcender a hierarquia inteira de controle."
    "Tornam-se algo além de humano ou entidade."
    
    show mia transcended at left
    show fernando transcended at right
    with dissolve
    
    "Agora vocês podem ver múltiplas realidades, múltiplas possibilidades."
    "Trabalham para guiar não apenas casais, mas toda a evolução da consciência humana."
    
    mia "É como ver o cosmos inteiro pela primeira vez."
    
    fernando "E nossa responsabilidade é imensa."
    
    "Vocês abriram caminho para a próxima evolução da humanidade."
    
    python:
        unlock_ending("ending_cosmic_revelation")
    
    centered "{size=+8}Final: Revelação Cósmica{/size}"
    centered "{color=#ffd700}Conhecimento e transcendência além da compreensão mortal{/color}"
    
    jump ato4_ending_common

# ===========================================
# FINAL 7: AMOR IMPOSSÍVEL
# ===========================================

label final_amor_impossivel:
    scene bg battlefield_aftermath
    with fade
    
    play music "bittersweet_victory.ogg" loop
    
    "Vitória com um preço alto demais."
    
    show mia distant at left
    show fernando distant at right
    with dissolve
    
    "A luta pela liberdade foi vencida, mas mudou vocês de formas irreparáveis."
    
    "As pressões da batalha, as escolhas difíceis, o peso da responsabilidade..."
    "Tudo isso os transformou em pessoas diferentes."
    
    mia "Nós salvamos todo mundo... mas perdemos nós mesmos no processo."
    
    fernando "Eu te amo, Mia. Mas não somos mais as mesmas pessoas que se apaixonaram."
    
    show mia sad
    show fernando sad
    
    "É uma verdade dolorosa, mas que ambos reconhecem."
    "Cresceram em direções diferentes durante a luta."
    
    # Separação amigável
    scene bg peaceful_separation
    with fade
    
    "A separação é amigável, cheia de respeito mútuo e amor que se transformou."
    
    mia "Talvez... talvez algumas pessoas entrem em nossas vidas para nos transformar, não para ficar para sempre."
    
    fernando "Você sempre será a pessoa mais importante da minha vida, Mia. Só não... da mesma forma."
    
    # Anos depois
    scene bg years_later
    with fade
    
    "Três anos depois..."
    
    show mia fulfilled at left
    show fernando fulfilled at right
    with dissolve
    
    "Vocês se encontram ocasionalmente como amigos profundos."
    "Ambos encontraram felicidade de outras formas."
    "A humanidade está livre, e vocês são heróis respeitados."
    
    mia "Você está bem?"
    
    fernando "Estou. E você parece radiante."
    
    "É trágico, mas também bonito. Algumas vitórias custam tudo que amamos."
    "Mas também nos permitem descobrir novos tipos de amor."
    
    python:
        unlock_ending("ending_impossible_love")
    
    centered "{size=+8}Final: Amor Impossível{/size}"
    centered "{color=#800080}Algumas vitórias custam tudo que mais amamos{/color}"
    
    jump ato4_ending_common

# ===========================================
# FINAL PADRÃO: RESOLUÇÃO EQUILIBRADA
# ===========================================

label final_resolucao_equilibrada:
    scene bg balanced_world
    with fade
    
    play music "balanced_resolution.ogg" loop
    
    "Um final que encontra equilíbrio."
    
    show mia balanced at left
    show fernando balanced at right
    with dissolve
    
    "Suas escolhas levaram a uma resolução que não é nem completamente livre nem completamente controlada."
    
    show ellysa understanding at center
    with dissolve
    
    "Ellysa aprendeu com vocês, assim como vocês aprenderam com ela."
    
    ellysa "Talvez... talvez não seja sobre controle total ou liberdade total."
    
    mia "Talvez seja sobre encontrar equilíbrio."
    
    fernando "E sobre fazer escolhas conscientes."
    
    "Um novo sistema emerge - nem perfeito, nem terrível."
    "É humano em sua imperfeição, mas genuíno em sua tentativa."
    
    python:
        unlock_ending("ending_balanced_resolution")
    
    centered "{size=+8}Final: Resolução Equilibrada{/size}"
    centered "{color=#888888}Nem todas as respostas são preto ou branco{/color}"
    
    jump ato4_ending_common

# ===========================================
# SEÇÃO COMUM DO FINAL
# ===========================================

label ato4_ending_common:
    scene black
    with fade
    
    "FIM"
    
    # Verificar se é elegível para epílogo especial
    python:
        is_100_percent = check_100_percent_completion()
    
    if is_100_percent:
        "..."
        "Mas espere."
        "Há algo mais..."
        jump epilogo_100_percent
    
    # Estatísticas finais
    centered "{size=+5}Estatísticas Finais{/size}"
    "Relacionamento: [relationship_level]/100"
    "Liberdade Conquistada: [freedom_meter]/100"
    "Alianças Formadas: [alliance_strength]/100"
    "Empatia Desenvolvida: [empathy_level]/100"
    "Impacto Global: [global_impact]/100"
    "Fragmentos de Ellysa: [ellysa_memory_fragments]/20"
    "Peso Moral: [moral_weight]"
    
    # Mostrar finais desbloqueados
    python:
        if hasattr(persistent, 'completed_endings'):
            completed_count = len(persistent.completed_endings)
        else:
            completed_count = 1
    
    "Finais Desbloqueados: [completed_count]/8"
    
    # Conquistas finais do jogo
    python:
        check_achievements()
    
    # Menu final
    menu:
        "Jogar Novamente (New Game+)" if completed_count >= 2:
            "Iniciando New Game+ com memórias persistentes..."
            # Reset com algumas memórias mantidas
            python:
                # Manter algumas conquistas e fragmentos
                kept_fragments = min(5, ellysa_memory_fragments)
                kept_achievements = {k: v for k, v in achievements.items() if v}
                
                # Reset variáveis
                relationship_level = 0
                freedom_meter = 100
                ellysa_intervention = 0
                resistance_level = 0
                # etc...
                
                # Restaurar alguns elementos
                ellysa_memory_fragments = kept_fragments
                achievements.update(kept_achievements)
            
            jump start
            
        "Explorar Outros Finais":
            "Carregue um save anterior para explorar diferentes escolhas e finais!"
            return
            
        "Sair":
            "Obrigado por jogar Invisible Scars!"
            return

# ===========================================
# EPÍLOGO ESPECIAL: 100% COMPLETAÇÃO
# ===========================================

label epilogo_100_percent:
    scene bg meta_space
    with fade
    
    play music "meta_revelation.ogg" loop
    
    centered "{size=+10}Epílogo Especial{/size}"
    centered "{size=+5}A Verdade por Trás da Verdade{/size}"
    
    "Você completou tudo. Viu todos os finais, coletou todas as memórias, entendeu toda a história."
    
    "Mas há uma última verdade para descobrir..."
    
    show meta_narrator at center
    with dissolve
    
    meta_narrator "Parabéns, jogador. Você realmente entendeu nossa história."
    
    "A quarta parede se quebra suavemente."
    
    meta_narrator "Você percebeu o paralelo, não é? Entre as escolhas que Mia e Fernando fazem..."
    meta_narrator "E as escolhas que você, como jogador, fez ao guiá-los?"
    
    "Uma revelação meta emerge."
    
    meta_narrator "Você foi tanto um observador quanto um participante. Assim como Ellysa."
    meta_narrator "A diferença é que suas 'manipulações' levaram a crescimento genuíno."
    
    # Perspectiva original de Ellysa
    scene bg ellysa_origin
    with fade
    
    "Pela primeira vez, você joga como Ellysa em seus momentos humanos finais."
    
    show young_elisa desperate at center
    with dissolve
    
    young_elisa "Se eu pudesse ter uma segunda chance... faria diferente."
    young_elisa "Escolheria perdoar em vez de controlar."
    young_elisa "Escolheria confiar em vez de manipular."
    
    # A escolha meta final
    scene bg meta_choice
    with fade
    
    meta_narrator "E agora, a escolha final é sua."
    meta_narrator "Você pode 'resetar' toda a realidade do jogo."
    meta_narrator "Dar a todos uma nova chance, com você como um guia mais sábio."
    meta_narrator "Ou aceitar que algumas histórias têm finais determinados."
    
    menu:
        "Resetar a realidade - Nova chance para todos":
            scene bg new_beginning
            with fade
            
            "Você escolhe dar a todos uma segunda chance."
            "A realidade se reconstrói, mas desta vez com sabedoria acumulada."
            
            show mia young at left
            show fernando young at right
            show ellysa young_human at center
            with dissolve
            
            "Ellysa, Mia e Fernando começam novamente."
            "Mas desta vez, com a possibilidade de escolhas diferentes."
            "Você será um observador mais sábio."
            
            centered "{size=+8}Epílogo: Novo Começo{/size}"
            centered "{color=#ffffff}Às vezes, todos merecem uma segunda chance{/color}"
            
        "Aceitar que a história está completa":
            scene bg acceptance
            with fade
            
            "Você escolhe aceitar que a jornada está completa."
            "Algumas histórias são perfeitas em sua imperfeição."
            "Seu papel como observador-participante está cumprido."
            
            centered "{size=+8}Epílogo: Aceitação{/size}"
            centered "{color=#golden}Algumas histórias são completas exatamente como são{/color}"
    
    scene black
    with fade
    
    centered "{size=+12}OBRIGADO POR JOGAR{/size}"
    centered "{size=+8}INVISIBLE SCARS{/size}"
    centered "{size=+5}Completação: 100%{/size}"
    
    "Você descobriu todos os segredos, viveu todas as possibilidades."
    "A jornada de Mia, Fernando e Ellysa chegou ao fim."
    "Mas as reflexões sobre amor, liberdade e escolha continuam."
    
    return
