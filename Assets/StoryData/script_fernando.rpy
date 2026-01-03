

label historia_fernando:
    # Cena 1: O Começo Silencioso
    scene bg sunset_music_room with fade
    play music bg_music_room fadein 2.0
    
    "O som de um violão ecoa pelos corredores vazios da escola ao entardecer."
    "Fernando está sentado em uma sala de música abandonada, dedilhando uma melodia simples que ele compôs para Mia."
    "A luz alaranjada do sol poente atravessa as janelas empoeiradas, iluminando partículas de poeira que dançam no ar."
    "Ele parece perdido em pensamentos, mas seus dedos hesitam nas cordas, como se algo o incomodasse."
    
    show mia  at left
    "Mia entra na sala, carregando uma pilha de livros de biologia e um caderno cheio de anotações."
    
    m "Você tá tocando aquela música de novo. Não cansa dela não?"
    show fernando 
    f "É pra você. Como eu poderia cansar?"
    
    "Ela ri, mas o som é cortado por um silêncio estranho. Fernando sente um arrepio, como se já tivesse vivido essa cena antes."
    "Ele olha para Mia, e por um instante, o rosto dela parece tremeluzir — não é uma ilusão de luz, mas algo mais profundo, como uma memória que não encaixa."
    
    menu:
        "Perguntar se ela tá bem.":
            f "Você tá bem? Parece... distante."
            m "Eu? Tô ótima. Só cansada, acho. Esses livros não se leem sozinhos."
            "Ela desvia o olhar, e Fernando nota que suas mãos tremem ligeiramente ao ajustar os livros."
        
        "Ignorar a sensação e continuar tocando.":
            f "Só estou tentando aperfeiçoar a melodia."
            "Fernando foca no violão, mas a sensação incômoda continua."
        
        "Dizer que sentiu algo estranho.":
            f "É estranho... Parece que já vivemos isso antes."
            m "Ah, déjà-vu? Acontece. Deve ser o cansaço."
    
    # Cena 2: O Primeiro "Erro"
    scene bg school_yard_evening with fade
    play music bg_school_yard
    
    "Mais tarde, os dois caminham pelo pátio da escola. O céu está tingido de roxo e laranja, mas há uma quietude anormal — nenhum som de pássaros, nenhum vento."
    "Fernando segura a mão de Mia, mas sente um vazio, como se ela estivesse ali fisicamente, mas não de verdade."
    
    play sound sfx_whisper
    e "Sempre ao seu lado... mas você me vê?"
    
    f "Você... ouviu isso?"
    m "Ouviu o quê? Tá tudo silencioso aqui."
    
    menu:
        "Insistir que ouviu algo e pedir pra Mia prestar atenção.":
            f "Tinha uma voz. Eu juro."
            m "Tá me assustando, Fernando. Vamos embora."
        
        "Anotar o momento no caderno.":
            f "(Dia 17, 18:34. Sussurro. Sensação de repetição. Mia não ouviu.)"
            "Fernando anota rapidamente, sentindo um peso no peito, como se estivesse sendo observado."
        
        "Deixar pra lá e seguir andando.":
            f "Nada... Deve ter sido minha imaginação."
    
    # Cena 3: O Reflexo no Vidro
    scene bg courtyard with fade
    "Eles chegam ao corredor principal da escola. As luzes fluorescentes piscam ocasionalmente, criando um efeito inquietante."
    "Fernando para diante de uma janela e vê seu reflexo ao lado de Mia. Mas, por um segundo, há uma terceira figura — uma mulher de cabelos longos, olhos brilhantes e um sorriso enigmático, flutuando entre eles."
    
    menu:
        "Contar pra Mia sobre o reflexo.":
            f "Mia, eu vi alguém no reflexo. Uma mulher."
            m "O quê? Tá brincando, né? Deve ser o cansaço. Você anda estudando demais."
            "Ela ri, mas o tom é forçado, e Fernando percebe que ela aperta o caderno com mais força."
        
        "Ficar em silêncio e observar mais atentamente depois.":
            f "(Preciso prestar mais atenção nisso.)"
        
        "Mudar de assunto e perguntar sobre o experimento dela.":
            f "Ei, e aquele experimento de biologia?"
            m "Ah, sim! Eu tava pensando em testar..."
    
    # Cena 4: O Primeiro Loop
    scene bg fernando_room_night with fade
    play music bg_night_room
    
    "A noite cai, e Fernando está em seu quarto, revisando equações no laptop. O violão está encostado na parede, e uma foto dele com Mia na escola está sobre a mesa."
    "Ele tenta se concentrar, mas a sensação de 'algo errado' não sai da cabeça."
    
    "De repente, o relógio digital pisca e volta cinco minutos. Ele pisca, confuso — 22:45 vira 22:40."
    play sound sfx_whisper
    e "Sempre ao seu lado..."
    
    "Uma luz suave surge no canto do quarto, e a figura da mulher do reflexo aparece por um breve momento — etérea, quase translúcida, com um sorriso que é ao mesmo tempo gentil e perturbador. Ela desaparece antes que ele possa reagir."
    
    menu:
        "Tentar tocar o violão pra ver se ela volta.":
            f "(Se foi ela que apareceu na sala de música, talvez a melodia a traga de volta.)"
            play sound sfx_guitar
            "Fernando toca, mas nada acontece."
        
        "Anotar tudo e pesquisar sobre loops temporais.":
            f "(22:45. Relógio voltou. Voz. Mulher no quarto? Padrão?)"
            "Ele sublinha 'padrão' várias vezes, determinado a entender o que está acontecendo."
        
        "Ligar pra Mia e contar o que viu.":
            f "(Preciso contar pra ela. Mas... será que ela vai acreditar?)"
            "Fernando pega o celular, mas hesita."
    
    "Ele olha para uma foto sua com Mia. Algo está errado. Não é só com ele... é com os dois."
    
    play sound sfx_whisper
    e "Você já me perdeu uma vez. Vai me perder de novo?"
    show ellysa with fade
    
    scene black with fade
    "O Ato 1 termina com essa pergunta pairando no ar..."
    
    return
