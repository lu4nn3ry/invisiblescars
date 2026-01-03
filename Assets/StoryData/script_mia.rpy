# Definindo os personagens com sprites
  # Ellysa (Deusa do Amor e Destino)

# Ato 1: Amor e Mistério (Perspectiva de Mia)

label historia_mia:
    # Introdução
    scene bg schoolhall with fade
    play music "background_music.mp3"  # Música suave de violão
    
    "O som do violão ecoa pelos corredores vazios da escola enquanto o sol começa a se despedir."
    "Eu sei que é o Fernando — ele sempre está naquela sala de música abandonada quando quer pensar."
    "Carregando meus livros de biologia e o caderno onde rabisco ideias, empurro a porta com o ombro."
    play sound "door_creak.mp3"  # Som suave de porta rangendo ao abrir

    scene bg sunset_music_room with fade
    show fernando at right 
    "Lá está ele, iluminado pela luz suave que atravessa as janelas empoeiradas."
    "A poeira flutua no ar como se dançasse ao som da melodia, e eu sorrio."
    "Ele é tão... Fernando. Perdido nas cordas, nos pensamentos, em algo que eu não alcanço."

    show mia  # Exibindo o sprite de Mia à esquerda
    m "Oi, Fernando. Você está tocando aquela música de novo. Não cansa dela não?"    

    f "É pra você. Como eu poderia cansar?"
    "Eu rio, mas o som sai mais fraco do que eu gostaria."
    "Tem algo pesado no meu peito hoje, uma sombra que não explico."
    "Ele me olha de um jeito que me faz querer desviar — como se pudesse enxergar através de mim."
    
    menu:
        "Perguntar se ele está bem":
            m "Você está bem? Parece distante."
            f "Estou bem, só... pensando em algumas coisas. Não se preocupe."
            "Eu noto que a resposta dele não soa convincente. Algo não está certo."
            jump cena_2
            
        "Falar sobre o experimento de biologia":
            m "Estava pensando sobre um novo experimento de biologia. Você conhece algo sobre células-tronco?"
            f "Células-tronco? Isso é bem interessante. Você está fazendo isso para o laboratório?"
            jump cena_2

label cena_2:
    f "Vamos sair? Eu já terminei de ensaiar..."
    # Cena 2: O Primeiro 'Erro'
    scene bg schoolhall with fade
    play music "ambient_ambient.mp3"  # Música suave, mas com uma leve tensão
    play sound "wind_whistle.mp3"  # Som suave de vento ao fundo
    
 
    "A mão de Fernando segura a minha, quente e firme."
    "Mas, por algum motivo, sinto um frio que não explico."
    "Será que ele percebe?"
    
    "De repente, ele para."
    "O rosto dele fica tenso, os olhos procurando algo que eu não vejo."
    
    menu:
        "Perguntar o que está acontecendo":
            m "O que aconteceu? Você está vendo algo?"
            f "Eu... ouvi algo. Não sei explicar. Você não ouviu?"
            "Eu olho ao redor, mas não vejo nada."
            "O que ele está ouvindo?"
            jump cena_3
            
        "Tentar ignorar e continuar andando":
            m "Deve ser coisa da sua cabeça, Fernando. Vamos continuar?"
            f "Talvez... mas algo está errado."
            jump cena_3

label cena_3:
    # Cena 3: O Reflexo no Vidro
    scene bg courtyard with fade
    play music "suspense_music.mp3"  # Música tensa, com aumento gradual de intensidade
    play sound "faint_footsteps.mp3"  # Som baixo de passos distantes
    
    "Chegamos ao corredor principal."
    "As luzes piscando me dão um arrepio."
    "Odeio esse lugar à noite — parece que os corredores estão vivos, respirando."
    "Fernando para na frente de uma janela."
    "Eu continuo falando sobre o experimento de biologia que estou bolando."
    "É sobre células se regenerando, sobre vida que insiste em continuar."
    
    "Mas ele não responde."
    "Só fica encarando a janela."
    "O reflexo dele tá lá, o meu também, mas ele parece ver algo além."
    
    menu:
        "Perguntar o que ele está vendo":
            m "O que você está vendo, Fernando?"
            f "Eu vi... vi uma mulher no reflexo. Ela estava entre nós dois."
            "Meu coração dá um pulo."
            "Quem? Uma mulher? Entre nós dois?"
            "Eu tento esconder o medo com uma risada forçada."
            jump cena_4

        "Ficar em silêncio e observar o reflexo":
            "Eu permaneço em silêncio, observando o reflexo."
            "Mas a imagem não me parece certa."
            jump cena_4

        "Tentar mudar de assunto e voltar ao experimento":
            m "Você já leu sobre a teoria das células-tronco?"
            f "Hmm... não, mas tá ficando tarde, melhor irmos logo para casa"
            jump cena_4

label cena_4:
    # Cena do Quarto de Mia
    scene bg mia_room with fade
    play music "suspense_music.mp3"  # Música de suspense, mais intensa agora
    play sound "heartbeat.mp3"  # Som de batimento cardíaco para aumentar a tensão

    "Já é noite, e eu tô no meu quarto, cercada de livros e anotações bagunçadas. A foto minha e do Fernando na escola tá na minha escrivaninha, me encarando."
    "Eu deveria ligar pra ele, perguntar se ele tá bem depois de hoje, mas minhas mãos hesitam no celular. Tem algo errado, mas não sei o que é."
    
    "Olho pro relógio — 22:45. Então ele bipa e volta pra 22:40."
    "Fernando liga do nada e bastante nervoso, me sinto confusa."
    "O silêncio do quarto é quebrado por um som baixo, como se alguém tivesse dedilhado um violão."
    "Mas o Fernando não está aqui com o violão. Meu coração dispara, e por um segundo, sinto um arrepio gelado, como se alguém estivesse me observando."
    
    "Uma luz estranha surge no canto do quarto, e eu vejo... algo. Uma figura? Uma mulher, talvez, com cabelos longos e um sorriso que me faz querer chorar e correr ao mesmo tempo."
    "Ela some antes que eu consiga entender. Meu peito aperta."
    
    # Pensamento de Mia
    m "Isso não tá certo. Não é só um truque da luz. O que tá acontecendo comigo?"

    # Menu de escolha
    menu:
        "Tentar chamar essa figura de volta, falando em voz alta.":
            m "Ei! Você... está aí?"
            "O quarto fica em silêncio, exceto pelo som do meu coração batendo rápido."
            jump final_ato_1

        "Anotar tudo no meu caderno de biologia.":
            m "22:45. Relógio voltou. Som de violão? Uma mulher no quarto. Real?"
            "Circulo 'real' várias vezes. Como eu provarei isso?"
            jump final_ato_1

        "Ligar pro Fernando e contar o que vi.":
            m "Fernando, você não vai acreditar no que aconteceu!"
            "Mas ele não atende. Só o som de 'ocupado'. O que ele tá fazendo?"
            jump final_ato_1

label final_ato_1:
    # Final do Ato 1
    play sound "whisper_voice.mp3"  # Sussurro baixo no final
    "Olho pra foto minha e do Fernando. Meu coração tá pesado, como se eu estivesse carregando um segredo que nem conheço."
    "Murmuro pra mim mesma:"
    
    m "Tem algo errado. Não é só comigo... é com ele também."
    
    "A tela escurece, mas antes de tudo sumir, ouço um sussurro, claro demais:"
    e "Você já ganhou uma vez. Acha que vai ganhar de novo?"

    
    # Transição para o final do ato
    $ renpy.pause(2)
    return
