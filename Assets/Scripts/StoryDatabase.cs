using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class StoryDataEntry
{
    public string label;
    public string background;
    public string music;
    public List<StoryDialogue> dialogues = new List<StoryDialogue>();
    public List<StoryChoiceEntry> choices = new List<StoryChoiceEntry>();
    public string nextLabel;
}

[System.Serializable]
public class StoryDialogue
{
    public string speaker;
    public string text;
    public string color;
    public string sprite;
    public bool isNarrator;
}

[System.Serializable]
public class StoryChoiceEntry
{
    public string text;
    public string nextLabel;
    public string statEffect; // relationship, freedom, resistance, etc.
    public int statChange;
}

public class StoryDatabase : MonoBehaviour
{
    private static StoryDatabase instance;
    public static StoryDatabase Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject go = new GameObject("StoryDatabase");
                instance = go.AddComponent<StoryDatabase>();
                DontDestroyOnLoad(go);
            }
            return instance;
        }
    }

    private Dictionary<string, StoryDataEntry> storyScenes = new Dictionary<string, StoryDataEntry>();

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeStory();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeStory()
    {
        // CENA 1 - O Começo Silencioso (Perspectiva Mia)
        storyScenes["cena1_mia"] = new StoryDataEntry
        {
            label = "cena1_mia",
            background = "bg sunset_music_room",
            music = "bg_music_room",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"O som de um violão ecoa pelos corredores vazios da escola ao entardecer.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mia está sentada em uma sala de música abandonada, dedilhando uma melodia simples que ela compôs para Fernando.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"A luz alaranjada do sol poente atravessa as janelas empoeiradas, iluminando partículas de poeira que dançam no ar.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Fernando entra na sala, carregando uma pilha de livros de biologia e um caderno cheio de anotações.", isNarrator = true, sprite = "fernando normal" },
                new StoryDialogue { speaker = "Fernando", text = @"Você tá tocando aquela música de novo. Não cansa dela não?", color = "#00BFFF", sprite = "fernando normal" },
                new StoryDialogue { speaker = "Mia", text = @"É pra você. Como eu poderia cansar?", color = "#8A2BE2", sprite = "mia normal" },
                new StoryDialogue { speaker = "Narrador", text = @"Ele ri, mas o som é cortado por um silêncio estranho. Mia sente um arrepio, como se já tivesse vivido essa cena antes.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Ela olha para Fernando, e por um instante, o rosto dele parece tremeluzir — não é uma ilusão de luz, mas algo mais profundo, como uma memória que não encaixa.", isNarrator = true },
            },
            choices = new List<StoryChoiceEntry>
            {
                new StoryChoiceEntry { text = @"Perguntar se ele tá bem.", nextLabel = "cena1_mia_choice1", statEffect = "relationship", statChange = 1 },
                new StoryChoiceEntry { text = @"Ignorar a sensação e continuar tocando.", nextLabel = "cena1_mia_choice2", statEffect = "freedom", statChange = -1 },
                new StoryChoiceEntry { text = @"Dizer que sentiu algo estranho.", nextLabel = "cena1_mia_choice3", statEffect = "resistance", statChange = 1 }
            }
        };

        // Resposta Choice 1 - Mia
        storyScenes["cena1_mia_choice1"] = new StoryDataEntry
        {
            label = "cena1_mia_choice1",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Mia", text = @"Você tá bem? Parece... distante.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Fernando", text = @"Eu? Tô ótimo. Só cansado, acho. Esses livros não se leem sozinhos.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Narrador", text = @"Ele desvia o olhar, e Mia nota que suas mãos tremem ligeiramente ao ajustar os livros.", isNarrator = true }
            },
            nextLabel = "cena2"
        };

        // Resposta Choice 2 - Mia
        storyScenes["cena1_mia_choice2"] = new StoryDataEntry
        {
            label = "cena1_mia_choice2",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Mia", text = @"Só estou tentando aperfeiçoar a melodia.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"Mia foca no violão, mas a sensação incômoda continua. Algo não está certo.", isNarrator = true }
            },
            nextLabel = "cena2"
        };

        // Resposta Choice 3 - Mia
        storyScenes["cena1_mia_choice3"] = new StoryDataEntry
        {
            label = "cena1_mia_choice3",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Mia", text = @"É estranho... Parece que já vivemos isso antes.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Fernando", text = @"Ah, déjà-vu? Acontece. Deve ser o cansaço.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Narrador", text = @"Mas Mia sente que é mais do que isso. Muito mais.", isNarrator = true }
            },
            nextLabel = "cena2"
        };

        // CENA 1 - O Começo Silencioso (Perspectiva Fernando)
        storyScenes["cena1_fernando"] = new StoryDataEntry
        {
            label = "cena1_fernando",
            background = "bg sunset_music_room",
            music = "bg_music_room",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"O som de um violão ecoa pelos corredores vazios da escola ao entardecer.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Fernando está sentado em uma sala de música abandonada, dedilhando uma melodia simples que ele compôs para Mia.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"A luz alaranjada do sol poente atravessa as janelas empoeiradas, iluminando partículas de poeira que dançam no ar.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mia entra na sala, carregando uma pilha de livros de biologia e um caderno cheio de anotações.", isNarrator = true, sprite = "mia normal" },
                new StoryDialogue { speaker = "Mia", text = @"Você tá tocando aquela música de novo. Não cansa dela não?", color = "#8A2BE2", sprite = "mia normal" },
                new StoryDialogue { speaker = "Fernando", text = @"É pra você. Como eu poderia cansar?", color = "#00BFFF", sprite = "fernando normal" },
                new StoryDialogue { speaker = "Narrador", text = @"Ela ri, mas o som é cortado por um silêncio estranho. Fernando sente um arrepio, como se já tivesse vivido essa cena antes.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Ele olha para Mia, e por um instante, o rosto dela parece tremeluzir — não é uma ilusão de luz, mas algo mais profundo, como uma memória que não encaixa.", isNarrator = true },
            },
            choices = new List<StoryChoiceEntry>
            {
                new StoryChoiceEntry { text = @"Perguntar se ela tá bem.", nextLabel = "cena1_fernando_choice1", statEffect = "relationship", statChange = 1 },
                new StoryChoiceEntry { text = @"Ignorar a sensação e continuar tocando.", nextLabel = "cena1_fernando_choice2", statEffect = "freedom", statChange = -1 },
                new StoryChoiceEntry { text = @"Dizer que sentiu algo estranho.", nextLabel = "cena1_fernando_choice3", statEffect = "resistance", statChange = 1 }
            }
        };

        // Respostas Fernando
        storyScenes["cena1_fernando_choice1"] = new StoryDataEntry
        {
            label = "cena1_fernando_choice1",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Fernando", text = @"Você tá bem? Parece... distante.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Mia", text = @"Eu? Tô ótima. Só cansada, acho. Esses livros não se leem sozinhos.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"Ela desvia o olhar, e Fernando nota que suas mãos tremem ligeiramente ao ajustar os livros.", isNarrator = true }
            },
            nextLabel = "cena2"
        };

        storyScenes["cena1_fernando_choice2"] = new StoryDataEntry
        {
            label = "cena1_fernando_choice2",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Fernando", text = @"Só estou tentando aperfeiçoar a melodia.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Narrador", text = @"Fernando foca no violão, mas a sensação incômoda continua. Ele é matemático, acostumado a padrões, e isso o incomoda profundamente.", isNarrator = true }
            },
            nextLabel = "cena2"
        };

        storyScenes["cena1_fernando_choice3"] = new StoryDataEntry
        {
            label = "cena1_fernando_choice3",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Fernando", text = @"É estranho... Parece que já vivemos isso antes.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Mia", text = @"Ah, déjà-vu? Acontece. Deve ser o cansaço.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"Fernando sabe que não é só déjà-vu. Há um padrão aqui. Ele só precisa descobrir qual.", isNarrator = true }
            },
            nextLabel = "cena2"
        };

        // CENA 2 - O Primeiro "Erro"
        storyScenes["cena2"] = new StoryDataEntry
        {
            label = "cena2",
            background = "bg school_yard_evening",
            music = "bg_school_yard",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Mais tarde, os dois caminham pelo pátio da escola.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"O céu está tingido de roxo e laranja, mas há uma quietude anormal — nenhum som de pássaros, nenhum vento.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Há um vazio no ar, como se ela estivesse ali fisicamente, mas não de verdade.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"De repente, um sussurro — baixo, quase inaudível, como uma voz feminina distante:", isNarrator = true },
                new StoryDialogue { speaker = "???", text = @"Sempre ao seu lado... mas você me vê?", color = "#FF1493" },
            },
            choices = new List<StoryChoiceEntry>
            {
                new StoryChoiceEntry { text = @"Insistir que ouviu algo e pedir atenção.", nextLabel = "cena2_choice1", statEffect = "resistance", statChange = 1 },
                new StoryChoiceEntry { text = @"Anotar o momento mentalmente.", nextLabel = "cena2_choice2", statEffect = "resistance", statChange = 2 },
                new StoryChoiceEntry { text = @"Deixar pra lá e seguir andando.", nextLabel = "cena2_choice3", statEffect = "freedom", statChange = -2 }
            }
        };

        storyScenes["cena2_choice1"] = new StoryDataEntry
        {
            label = "cena2_choice1",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Você insiste que há algo errado. Seu parceiro olha ao redor, preocupado.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Por um momento, ambos sentem a mesma coisa: estão sendo observados.", isNarrator = true }
            },
            nextLabel = "cena3"
        };

        storyScenes["cena2_choice2"] = new StoryDataEntry
        {
            label = "cena2_choice2",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Você grava cada detalhe na memória. Hora, local, sensação. Está construindo um padrão.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Isso será útil. Você sente isso no fundo da alma.", isNarrator = true }
            },
            nextLabel = "cena3"
        };

        storyScenes["cena2_choice3"] = new StoryDataEntry
        {
            label = "cena2_choice3",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Você decide ignorar. Talvez seja só cansaço mesmo.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mas a sensação de vazio não desaparece. Algo observa vocês das sombras.", isNarrator = true }
            },
            nextLabel = "cena3"
        };

        // CENA 3 - O Reflexo no Vidro
        storyScenes["cena3"] = new StoryDataEntry
        {
            label = "cena3",
            background = "bg courtyard",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Os dois chegam ao corredor principal da escola. As luzes fluorescentes piscam ocasionalmente.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Você para diante de uma janela e vê seu reflexo ao lado do seu parceiro.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mas, por um segundo, há uma terceira figura — uma mulher de cabelos longos, olhos brilhantes e um sorriso enigmático.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Ela está flutuando entre vocês dois. Você pisca, e ela desaparece.", isNarrator = true, sprite = "ellysa" }
            },
            choices = new List<StoryChoiceEntry>
            {
                new StoryChoiceEntry { text = @"Contar sobre o reflexo.", nextLabel = "cena3_choice1", statEffect = "relationship", statChange = 2 },
                new StoryChoiceEntry { text = @"Ficar em silêncio e observar.", nextLabel = "cena3_choice2", statEffect = "resistance", statChange = 1 },
                new StoryChoiceEntry { text = @"Mudar de assunto rapidamente.", nextLabel = "cena3_choice3", statEffect = "freedom", statChange = -1 }
            }
        };

        storyScenes["cena3_choice1"] = new StoryDataEntry
        {
            label = "cena3_choice1",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Você conta sobre o reflexo. Seu parceiro te olha com preocupação.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"'Deve ser o cansaço', dizem. Mas o tom é forçado. Vocês dois sabem que há algo mais.", isNarrator = true }
            },
            nextLabel = "cena4"
        };

        storyScenes["cena3_choice2"] = new StoryDataEntry
        {
            label = "cena3_choice2",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Você decide observar em silêncio. Coletar evidências. Entender o padrão.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"A figura no reflexo... ela parecia familiar. Muito familiar.", isNarrator = true }
            },
            nextLabel = "cena4"
        };

        storyScenes["cena3_choice3"] = new StoryDataEntry
        {
            label = "cena3_choice3",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Você muda de assunto rapidamente, tentando esquecer o que viu.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mas a imagem da mulher não sai da sua cabeça. Quem é ela?", isNarrator = true }
            },
            nextLabel = "cena4"
        };

        // CENA 4 - O Primeiro Loop
        storyScenes["cena4"] = new StoryDataEntry
        {
            label = "cena4",
            background = "bg fernando_room_night",
            music = "bg_night_room",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"A noite cai. Você está no seu quarto, tentando estudar.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mas a sensação de 'algo errado' não sai da cabeça.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"De repente, o relógio digital pisca e volta cinco minutos. 22:45 vira 22:40.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Seu coração acelera. Isso não é normal. Isso não é possível.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Uma luz suave surge no canto do quarto.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"E então você a vê — a mulher do reflexo. Etérea, translúcida, com um sorriso perturbador.", isNarrator = true, sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Sempre ao seu lado...", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Narrador", text = @"Ela desaparece antes que você possa reagir.", isNarrator = true }
            },
            choices = new List<StoryChoiceEntry>
            {
                new StoryChoiceEntry { text = @"Tentar entender o padrão.", nextLabel = "cena4_choice1", statEffect = "resistance", statChange = 3 },
                new StoryChoiceEntry { text = @"Ligar para seu parceiro.", nextLabel = "cena4_choice2", statEffect = "relationship", statChange = 2 },
                new StoryChoiceEntry { text = @"Tentar dormir e esquecer.", nextLabel = "cena4_choice3", statEffect = "freedom", statChange = -3 }
            }
        };

        storyScenes["cena4_choice1"] = new StoryDataEntry
        {
            label = "cena4_choice1",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Você anota tudo freneticamente. Hora, local, sensações, padrões.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Há algo acontecendo. Algo além da compreensão normal. Mas você vai descobrir.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Você PRECISA descobrir.", isNarrator = true }
            },
            nextLabel = "ato1_final"
        };

        storyScenes["cena4_choice2"] = new StoryDataEntry
        {
            label = "cena4_choice2",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Você pega o telefone com mãos trêmulas e liga.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Vocês precisam conversar sobre isso. Sobre tudo. Juntos vocês vão entender.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Juntos vocês são mais fortes.", isNarrator = true }
            },
            nextLabel = "ato1_final"
        };

        storyScenes["cena4_choice3"] = new StoryDataEntry
        {
            label = "cena4_choice3",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Você decide que é só cansaço. Delírio. Estresse.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Vai dormir e esquecer tudo pela manhã.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mas enquanto você fecha os olhos, ouve o sussurro uma última vez:", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"Você já me perdeu uma vez. Vai me perder de novo?", color = "#FF1493" }
            },
            nextLabel = "ato1_final"
        };

        // Final do Ato 1 - TEMPORÁRIO (será substituído pelas cenas 5-8)
        storyScenes["ato1_final"] = new StoryDataEntry
        {
            label = "ato1_final",
            background = "bg sunset_music_room",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Tem algo errado. Não é só com você... é com vocês dois.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"E essa mulher... Ellysa... quem é ela? O que ela quer?", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"O ciclo está apenas começando... Novamente.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Narrador", text = @"FIM DO ATO 1", isNarrator = true }
            },
            nextLabel = "ato1_cena5_diario"
        };

        // ===========================
        // ATO 1 - CENAS FALTANTES (5-8)
        // ===========================

        // Cena 5: O Diário de Fernando
        storyScenes["ato1_cena5_diario"] = new StoryDataEntry
        {
            label = "ato1_cena5_diario",
            background = "bg fernando_room_night",
            music = "bg_night_room",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Fernando está em seu quarto, cercado por papéis com equações e diagramas.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Ele criou uma verdadeira investigação matemática dos eventos impossíveis.", isNarrator = true },
                new StoryDialogue { speaker = "Fernando", text = @"Tem que haver um padrão. Sempre há um padrão.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Narrador", text = @"Na parede, ele colou um mapa temporal: cada evento estranho marcado com hora, data e intensidade.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Os pontos formam uma curva. Uma progressão. Algo está escalando.", isNarrator = true },
                new StoryDialogue { speaker = "Fernando", text = @"Começou pequeno. Déjà-vus. Depois os sussurros. Agora... loops temporais.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Fernando", text = @"Se isso continuar nessa taxa... em uma semana, algo muito maior vai acontecer.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Narrador", text = @"Ele olha para suas anotações sobre Mia. Ela também está sendo afetada.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mas os padrões dela são diferentes. Biológicos. Químicos.", isNarrator = true },
                new StoryDialogue { speaker = "Fernando", text = @"É como se... fossem dois lados da mesma moeda.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Narrador", text = @"De repente, uma equação se completa sozinha no papel.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Ele não escreveu aquilo.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"A equação descreve... um loop fechado. Um ciclo que se repete infinitamente.", isNarrator = true },
                new StoryDialogue { speaker = "???", text = @"Você está começando a entender, matemático.", color = "#FF1493" }
            },
            choices = new List<StoryChoiceEntry>
            {
                new StoryChoiceEntry { text = @"Analisar a equação com mais detalhes", nextLabel = "ato1_c5_analisar", statEffect = "resistance", statChange = 2 },
                new StoryChoiceEntry { text = @"Destruir todas as anotações", nextLabel = "ato1_c5_destruir", statEffect = "freedom", statChange = -1 },
                new StoryChoiceEntry { text = @"Ir imediatamente falar com Mia", nextLabel = "ato1_c5_mia", statEffect = "relationship", statChange = 2 }
            }
        };

        storyScenes["ato1_c5_analisar"] = new StoryDataEntry
        {
            label = "ato1_c5_analisar",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Fernando", text = @"Não. Eu preciso entender isso.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Narrador", text = @"Ele estuda a equação. É complexa. Elegante. Perfeita.", isNarrator = true },
                new StoryDialogue { speaker = "Fernando", text = @"Essa equação... ela descreve duas variáveis entrelaçadas.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Fernando", text = @"Quando uma muda, a outra compensa. Como... como duas pessoas em um relacionamento.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Narrador", text = @"Um fragmento de memória surge. Uma memória de Ellysa.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"+1 Fragmento de Memória (1/20)", isNarrator = true }
            },
            nextLabel = "ato1_cena6_experimentos"
        };

        storyScenes["ato1_c5_destruir"] = new StoryDataEntry
        {
            label = "ato1_c5_destruir",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Fernando", text = @"Não! Eu não quero saber! Não quero fazer parte disso!", color = "#00BFFF" },
                new StoryDialogue { speaker = "Narrador", text = @"Ele rasga os papéis freneticamente. Apaga o quadro.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mas quando termina... os papéis estão de volta. Intactos.", isNarrator = true },
                new StoryDialogue { speaker = "???", text = @"Você não pode fugir do conhecimento, Fernando.", color = "#FF1493" },
                new StoryDialogue { speaker = "???", text = @"Apenas pode decidir o que fazer com ele.", color = "#FF1493" }
            },
            nextLabel = "ato1_cena6_experimentos"
        };

        storyScenes["ato1_c5_mia"] = new StoryDataEntry
        {
            label = "ato1_c5_mia",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Fernando", text = @"Mia precisa ver isso. Agora.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Narrador", text = @"Ele pega seu caderno e corre para fora.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mas quando chega à casa de Mia...", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Ela já está esperando na porta. Com seu próprio caderno.", isNarrator = true },
                new StoryDialogue { speaker = "Mia", text = @"Fernando? Eu ia te ligar. Preciso te mostrar algo.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"Eles se olham. E sabem. Ambos descobriram algo.", isNarrator = true }
            },
            nextLabel = "ato1_cena6_experimentos"
        };

        // Cena 6: Experimentos de Mia
        storyScenes["ato1_cena6_experimentos"] = new StoryDataEntry
        {
            label = "ato1_cena6_experimentos",
            background = "bg school_lab",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Laboratório da escola. Tarde da noite.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mia está sozinha, rodeada por equipamentos científicos.", isNarrator = true },
                new StoryDialogue { speaker = "Mia", text = @"Tudo bem, Mia. Método científico. Observação, hipótese, teste.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"Ela coleta uma amostra de sangue do próprio braço.", isNarrator = true },
                new StoryDialogue { speaker = "Mia", text = @"Se há algo afetando minha biologia, vai aparecer aqui.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"Ela coloca a amostra no microscópio e...", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Para.", isNarrator = true },
                new StoryDialogue { speaker = "Mia", text = @"Isso... isso é impossível.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"Suas células estão se movendo em padrões. Padrões geométricos complexos.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Como se estivessem dançando. Ou sendo controladas.", isNarrator = true },
                new StoryDialogue { speaker = "Mia", text = @"Células não fazem isso. Elas não podem. É... é biologicamente impossível.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"Ela testa seus neurotransmissores. Serotonina, dopamina, oxitocina.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Todos flutuando sem causa externa identificável.", isNarrator = true },
                new StoryDialogue { speaker = "Mia", text = @"É como se alguém estivesse... ajustando minha química. De fora.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "???", text = @"Porque eu estou, querida bióloga.", color = "#FF1493" }
            },
            choices = new List<StoryChoiceEntry>
            {
                new StoryChoiceEntry { text = @"Fazer mais testes para entender o mecanismo", nextLabel = "ato1_c6_testes", statEffect = "resistance", statChange = 2 },
                new StoryChoiceEntry { text = @"Documentar tudo para mostrar a Fernando", nextLabel = "ato1_c6_documentar", statEffect = "collaboration", statChange = 2 },
                new StoryChoiceEntry { text = @"Tentar reverter o efeito quimicamente", nextLabel = "ato1_c6_reverter", statEffect = "resistance", statChange = 3 }
            }
        };

        storyScenes["ato1_c6_testes"] = new StoryDataEntry
        {
            label = "ato1_c6_testes",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Mia", text = @"Preciso entender o mecanismo. Como você está fazendo isso.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"Ela prepara mais testes. Análise genética. Ressonância.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"E encontra algo. Uma assinatura energética. Não biológica.", isNarrator = true },
                new StoryDialogue { speaker = "Mia", text = @"Você não é... humana. Nem nunca foi.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "???", text = @"Perspicaz.", color = "#FF1493" },
                new StoryDialogue { speaker = "Narrador", text = @"+1 Fragmento de Memória (2/20)", isNarrator = true }
            },
            nextLabel = "ato1_cena7_manipulacao"
        };

        storyScenes["ato1_c6_documentar"] = new StoryDataEntry
        {
            label = "ato1_c6_documentar",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Mia", text = @"Fernando precisa ver isso. Isso confirma suas teorias matemáticas.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"Ela tira fotos, faz cópias, documenta tudo.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Juntos, eles terão evidências irrefutáveis.", isNarrator = true },
                new StoryDialogue { speaker = "???", text = @"Trabalho em equipe. Como eu esperava.", color = "#FF1493" }
            },
            nextLabel = "ato1_cena7_manipulacao"
        };

        storyScenes["ato1_c6_reverter"] = new StoryDataEntry
        {
            label = "ato1_c6_reverter",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Mia", text = @"Se consigo identificar, posso neutralizar.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"Ela prepara um composto. Inibe os receptores afetados.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"E injeta em si mesma.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Por um momento... funciona. Ela se sente livre.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mas então DÓI.", isNarrator = true },
                new StoryDialogue { speaker = "Mia", text = @"AAAHH!", color = "#8A2BE2" },
                new StoryDialogue { speaker = "???", text = @"Ah, Mia. Você não pode me remover sem se remover também.", color = "#FF1493" },
                new StoryDialogue { speaker = "???", text = @"Estou entrelaçada em cada célula sua. E de Fernando.", color = "#FF1493" }
            },
            nextLabel = "ato1_cena7_manipulacao"
        };

        // Cena 7: Primeira Manipulação Consciente
        storyScenes["ato1_cena7_manipulacao"] = new StoryDataEntry
        {
            label = "ato1_cena7_manipulacao",
            background = "bg void_space",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"O mundo PARA.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Não é um loop. Não é déjà-vu.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"É... pausa. Como se alguém apertasse pause na realidade.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mia e Fernando se encontram num espaço que não é lugar nenhum.", isNarrator = true },
                new StoryDialogue { speaker = "Fernando", text = @"Mia? Como você chegou aqui?", color = "#00BFFF" },
                new StoryDialogue { speaker = "Mia", text = @"Eu... eu não sei. Eu estava no laboratório e...", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"Ellysa se materializa entre eles. Pela primeira vez, completamente sólida.", isNarrator = true, sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Olá, meus queridos experimentos.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Vocês têm sido muito ocupados. Investigando. Descobrindo.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Impressionante. A maioria desiste muito antes disso.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Fernando", text = @"Quem é você? O que quer conosco?", color = "#00BFFF" },
                new StoryDialogue { speaker = "Ellysa", text = @"Sou Ellysa. Quanto ao que quero...", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Narrador", text = @"Ela estende a mão. A realidade ao redor se distorce.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Imagens surgem: Mia e Fernando em mil realidades diferentes.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Juntos. Separados. Felizes. Destruídos.", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"Quero saber se o amor de vocês pode sobreviver... a mim.", color = "#FF1493", sprite = "ellysa" }
            },
            choices = new List<StoryChoiceEntry>
            {
                new StoryChoiceEntry { text = @"Atacar Ellysa (mesmo sabendo que é inútil)", nextLabel = "ato1_c7_atacar", statEffect = "resistance", statChange = 4 },
                new StoryChoiceEntry { text = @"Perguntar por que ela está fazendo isso", nextLabel = "ato1_c7_perguntar", statEffect = "empathy", statChange = 3 },
                new StoryChoiceEntry { text = @"Proteger Mia/Fernando acima de tudo", nextLabel = "ato1_c7_proteger", statEffect = "relationship", statChange = 4 }
            }
        };

        storyScenes["ato1_c7_atacar"] = new StoryDataEntry
        {
            label = "ato1_c7_atacar",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Fernando", text = @"VOCÊ NÃO TEM DIREITO!", color = "#00BFFF" },
                new StoryDialogue { speaker = "Narrador", text = @"Ele tenta alcançá-la, mas sua mão passa através dela.", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"Ah, coragem. Adoro isso.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Mas você vai precisar de mais que coragem, querido.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Narrador", text = @"Ela toca a testa dele. Dor. Memórias se embaralham.", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"Vê? Isso é o que posso fazer. E faço por amor.", color = "#FF1493", sprite = "ellysa" }
            },
            nextLabel = "ato1_cena8_decisao"
        };

        storyScenes["ato1_c7_perguntar"] = new StoryDataEntry
        {
            label = "ato1_c7_perguntar",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Mia", text = @"Por quê? Por que está fazendo isso conosco?", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"Ellysa para. Algo muda em sua expressão.", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"Porque... porque eu já fui como vocês.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Humana. Apaixonada. E perdi tudo.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Fernando", text = @"E agora faz outros sofrerem?", color = "#00BFFF" },
                new StoryDialogue { speaker = "Ellysa", text = @"Não. Agora tento entender. Se o amor vale a dor.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Narrador", text = @"+1 Fragmento de Memória (3/20)", isNarrator = true }
            },
            nextLabel = "ato1_cena8_decisao"
        };

        storyScenes["ato1_c7_proteger"] = new StoryDataEntry
        {
            label = "ato1_c7_proteger",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Fernando", text = @"Mia, fica atrás de mim!", color = "#00BFFF" },
                new StoryDialogue { speaker = "Mia", text = @"Fernando, não!", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"Eles se protegem mutuamente. Unidos.", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"Ah... isso. Isso é lindo.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"É por isso que escolhi vocês. Esse amor inabalável.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Vamos ver quanto tempo ele dura.", color = "#FF1493", sprite = "ellysa" }
            },
            nextLabel = "ato1_cena8_decisao"
        };

        // Cena 8: Decisão de Confiança (Final do Ato 1)
        storyScenes["ato1_cena8_decisao"] = new StoryDataEntry
        {
            label = "ato1_cena8_decisao",
            background = "bg school_courtyard_evening",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"A realidade volta. Eles estão no pátio da escola.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mas tudo mudou. Eles viram a verdade.", isNarrator = true },
                new StoryDialogue { speaker = "Fernando", text = @"Mia... você também viu aquilo?", color = "#00BFFF" },
                new StoryDialogue { speaker = "Mia", text = @"Vi. Tudo. E agora?", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"Eles se encaram. Uma escolha crucial paira no ar.", isNarrator = true },
                new StoryDialogue { speaker = "Fernando", text = @"Temos duas opções. Contar tudo um ao outro. Sem segredos.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Fernando", text = @"Ou... guardar nossas descobertas. Para nos proteger.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Mia", text = @"Proteção ou confiança. Essa é a escolha.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"O que eles não sabem: essa escolha definirá tudo que vem depois.", isNarrator = true }
            },
            choices = new List<StoryChoiceEntry>
            {
                new StoryChoiceEntry { text = @"Compartilhar TUDO - Sem segredos", nextLabel = "ato1_final_confianca", statEffect = "relationship", statChange = 10 },
                new StoryChoiceEntry { text = @"Guardar algumas descobertas - Por segurança", nextLabel = "ato1_final_segredos", statEffect = "secrets", statChange = 2 },
                new StoryChoiceEntry { text = @"Propor investigar juntos daqui pra frente", nextLabel = "ato1_final_juntos", statEffect = "collaboration", statChange = 5 }
            }
        };

        storyScenes["ato1_final_confianca"] = new StoryDataEntry
        {
            label = "ato1_final_confianca",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Mia", text = @"Sem segredos. Prometo.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Fernando", text = @"Sem segredos.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Narrador", text = @"Eles passam horas compartilhando. Cada descoberta. Cada medo.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Quando terminam, o vínculo entre eles é mais forte.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mas Ellysa observa. E sorri.", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"Confiança absoluta. Que vulnerabilidade linda.", color = "#FF1493" },
                new StoryDialogue { speaker = "Narrador", text = @"FIM DO ATO 1", isNarrator = true }
            },
            nextLabel = "end_act1"
        };

        storyScenes["ato1_final_segredos"] = new StoryDataEntry
        {
            label = "ato1_final_segredos",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Fernando", text = @"Alguns... alguns detalhes eu guardo. Por segurança.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Mia", text = @"Eu também. Algumas coisas são... delicadas demais.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"Eles compartilham o suficiente. Mas não tudo.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Pequenos segredos começam a se acumular.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"E Ellysa percebe cada um deles.", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"Segredos. As primeiras rachaduras.", color = "#FF1493" },
                new StoryDialogue { speaker = "Narrador", text = @"FIM DO ATO 1", isNarrator = true }
            },
            nextLabel = "end_act1"
        };

        storyScenes["ato1_final_juntos"] = new StoryDataEntry
        {
            label = "ato1_final_juntos",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Mia", text = @"Daqui pra frente, fazemos isso juntos. Como equipe.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Fernando", text = @"Matemática e biologia. Lógica e intuição.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Fernando", text = @"Juntos somos mais fortes que qualquer entidade.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Narrador", text = @"Eles apertam as mãos. Um pacto.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"E pela primeira vez, Ellysa parece... preocupada?", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"Colaboração. Inesperado. Interessante.", color = "#FF1493" },
                new StoryDialogue { speaker = "Narrador", text = @"FIM DO ATO 1", isNarrator = true }
            },
            nextLabel = "cena5_diario_fernando"
        };

        // Cena 5: O Diário de Fernando
        storyScenes["cena5_diario_fernando"] = new StoryDataEntry
        {
            label = "cena5_diario_fernando",
            background = "bg fernando_room_night",
            music = "bg_night_room",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Dias depois. Fernando está em seu quarto, cercado por pilhas de cadernos e anotações.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Ele passou noites analisando os padrões. Os loops temporais. Os sussurros.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Agora, ele vê: tudo se conecta.", isNarrator = true },
                new StoryDialogue { speaker = "Fernando", text = @"Padrões matemáticos. Fractais de realidade.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Fernando", text = @"Cada evento estranho é um ponto em uma equação maior.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Narrador", text = @"Ele desenha diagramas complexos no quadro negro improvisado na parede.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Círculos conectados, setas indicando causalidades impossíveis.", isNarrator = true },
                new StoryDialogue { speaker = "Fernando", text = @"Se eu assumir que o tempo não é linear... mas fractal...", color = "#00BFFF" },
                new StoryDialogue { speaker = "Fernando", text = @"Então os loops fazem sentido. São iterações de uma função.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Narrador", text = @"Mas quem controla a função?", isNarrator = true },
                new StoryDialogue { speaker = "Fernando", text = @"Quem? Ou o quê?", color = "#00BFFF" }
            },
            choices = new List<StoryChoiceEntry>
            {
                new StoryChoiceEntry { text = "Continuar analisando os padrões sozinho", nextLabel = "cena5_fernando_solo", statEffect = "resistance", statChange = 2 },
                new StoryChoiceEntry { text = "Buscar ajuda de colegas matemáticos", nextLabel = "cena5_fernando_ajuda", statEffect = "collaboration", statChange = 1 },
                new StoryChoiceEntry { text = "Compartilhar descobertas com Mia", nextLabel = "cena6_experimentos_mia", statEffect = "relationship", statChange = 3 }
            }
        };

        // Cena 5 - Choice 1: Analisar sozinho
        storyScenes["cena5_fernando_solo"] = new StoryDataEntry
        {
            label = "cena5_fernando_solo",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Fernando mergulha mais fundo nos cálculos.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Ele descobre anomalias estatísticas impossíveis.", isNarrator = true },
                new StoryDialogue { speaker = "Fernando", text = @"Probabilidade zero. Alguém está manipulando as variáveis.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Narrador", text = @"Mas sozinho, ele não consegue ver o quadro completo.", isNarrator = true }
            },
            nextLabel = "cena6_experimentos_mia"
        };

        // Cena 5 - Choice 2: Buscar ajuda
        storyScenes["cena5_fernando_ajuda"] = new StoryDataEntry
        {
            label = "cena5_fernando_ajuda",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Fernando contata um professor de matemática.", isNarrator = true },
                new StoryDialogue { speaker = "Professor", text = @"Isso é... fascinante. Mas perigoso.", color = "#808080" },
                new StoryDialogue { speaker = "Professor", text = @"Você está lidando com algo além da matemática.", color = "#808080" },
                new StoryDialogue { speaker = "Fernando", text = @"Eu sei. Mas preciso entender.", color = "#00BFFF" }
            },
            nextLabel = "cena6_experimentos_mia"
        };

        // Cena 6: Experimentos de Mia
        storyScenes["cena6_experimentos_mia"] = new StoryDataEntry
        {
            label = "cena6_experimentos_mia",
            background = "bg lab",
            music = "bg_lab",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Enquanto isso, Mia está no laboratório da escola.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Ela observa células em uma lâmina.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mas algo está errado.", isNarrator = true },
                new StoryDialogue { speaker = "Mia", text = @"Isso não é possível.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"As células se regeneram diante dos olhos dela.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Não devagar, como esperado. Instantaneamente.", isNarrator = true },
                new StoryDialogue { speaker = "Mia", text = @"Regeneração celular acelerada. Sem causa externa.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Mia", text = @"Como se... algo estivesse influenciando a biologia.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"Ela anota freneticamente.", isNarrator = true },
                new StoryDialogue { speaker = "Mia", text = @"Preciso contar pro Fernando.", color = "#8A2BE2" }
            },
            choices = new List<StoryChoiceEntry>
            {
                new StoryChoiceEntry { text = "Investigar mais no laboratório", nextLabel = "cena6_mia_lab", statEffect = "resistance", statChange = 1 },
                new StoryChoiceEntry { text = "Testar em si mesma", nextLabel = "cena6_mia_teste", statEffect = "freedom", statChange = -2 },
                new StoryChoiceEntry { text = "Buscar Fernando imediatamente", nextLabel = "cena7_manipulacao_ellysa", statEffect = "relationship", statChange = 2 }
            }
        };

        // Cena 6 - Choice 1: Investigar mais
        storyScenes["cena6_mia_lab"] = new StoryDataEntry
        {
            label = "cena6_mia_lab",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Mia passa horas no laboratório.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Ela documenta impossibilidades biológicas.", isNarrator = true },
                new StoryDialogue { speaker = "Mia", text = @"DNA se reescrevendo sozinho.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Mia", text = @"Isso desafia tudo que sei.", color = "#8A2BE2" }
            },
            nextLabel = "cena7_manipulacao_ellysa"
        };

        // Cena 6 - Choice 2: Testar em si
        storyScenes["cena6_mia_teste"] = new StoryDataEntry
        {
            label = "cena6_mia_teste",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Mia faz um pequeno corte no dedo.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Ele cicatriza instantaneamente.", isNarrator = true },
                new StoryDialogue { speaker = "Mia", text = @"Meu corpo... não é mais meu?", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"O medo cresce.", isNarrator = true }
            },
            nextLabel = "cena7_manipulacao_ellysa"
        };

        // Cena 7: Primeira Manipulação Consciente
        storyScenes["cena7_manipulacao_ellysa"] = new StoryDataEntry
        {
            label = "cena7_manipulacao_ellysa",
            background = "bg school_hall",
            music = "bg_suspense",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Mia e Fernando se encontram no corredor da escola.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Eles compartilham suas descobertas.", isNarrator = true },
                new StoryDialogue { speaker = "Fernando", text = @"Mia, você não vai acreditar.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Mia", text = @"Nem você.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"De repente, o corredor distorce.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Paredes se curvam, luzes piscam erraticamente.", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"Vocês estão se aproximando demais da verdade.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Narrador", text = @"Ellysa aparece, sólida e ameaçadora.", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"Mas ainda não estão prontos.", color = "#FF1493", sprite = "ellysa" }
            },
            choices = new List<StoryChoiceEntry>
            {
                new StoryChoiceEntry { text = "Reagir com medo e recuar", nextLabel = "cena7_medo", statEffect = "resistance", statChange = -1 },
                new StoryChoiceEntry { text = "Mostrar curiosidade e perguntar", nextLabel = "cena7_curiosidade", statEffect = "empathy", statChange = 2 },
                new StoryChoiceEntry { text = "Responder com raiva", nextLabel = "cena7_raiva", statEffect = "freedom", statChange = 1 }
            }
        };

        // Cena 7 - Choice 1: Medo
        storyScenes["cena7_medo"] = new StoryDataEntry
        {
            label = "cena7_medo",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Mia", text = @"O que... o que você é?", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Fernando", text = @"Isso não pode ser real.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Ellysa", text = @"Medo é uma reação compreensível.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Mas ele os torna vulneráveis.", color = "#FF1493", sprite = "ellysa" }
            },
            nextLabel = "cena8_decisao_confianca"
        };

        // Cena 7 - Choice 2: Curiosidade
        storyScenes["cena7_curiosidade"] = new StoryDataEntry
        {
            label = "cena7_curiosidade",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Fernando", text = @"Quem é você? Por que está fazendo isso?", color = "#00BFFF" },
                new StoryDialogue { speaker = "Ellysa", text = @"Interessante. Vocês perguntam em vez de fugir.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Eu sou Ellysa. Deusa do Amor e Destino.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"E vocês são meu... experimento.", color = "#FF1493", sprite = "ellysa" }
            },
            nextLabel = "cena8_decisao_confianca"
        };

        // Cena 7 - Choice 3: Raiva
        storyScenes["cena7_raiva"] = new StoryDataEntry
        {
            label = "cena7_raiva",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Fernando", text = @"Pare com isso! Saia das nossas vidas!", color = "#00BFFF" },
                new StoryDialogue { speaker = "Ellysa", text = @"Raiva. Uma emoção poderosa.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Mas vocês ainda não entendem o jogo.", color = "#FF1493", sprite = "ellysa" }
            },
            nextLabel = "cena8_decisao_confianca"
        };

        // Cena 8: Decisão de Confiança
        storyScenes["cena8_decisao_confianca"] = new StoryDataEntry
        {
            label = "cena8_decisao_confianca",
            background = "bg school_courtyard",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Ellysa desaparece, deixando Mia e Fernando sozinhos.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"A realidade volta ao normal.", isNarrator = true },
                new StoryDialogue { speaker = "Mia", text = @"Fernando... o que a gente faz agora?", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Fernando", text = @"Não sei. Mas sei que não podemos mais ignorar isso.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Fernando", text = @"Precisamos confiar um no outro completamente.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Mia", text = @"Confiar... mesmo com tudo isso?", color = "#8A2BE2" }
            },
            choices = new List<StoryChoiceEntry>
            {
                new StoryChoiceEntry { text = @"Compartilhar todas as informações e trabalhar juntos", nextLabel = "ato1_final_confianca", statEffect = "relationship", statChange = 5 },
                new StoryChoiceEntry { text = @"Guardar alguns segredos para proteger o outro", nextLabel = "ato1_final_segredos", statEffect = "freedom", statChange = 1 }
            }
        };

        // Final Ato 1 - Confiança
        storyScenes["ato1_final_confianca"] = new StoryDataEntry
        {
            label = "ato1_final_confianca",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Eles decidem compartilhar tudo.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Cada medo, cada descoberta.", isNarrator = true },
                new StoryDialogue { speaker = "Fernando", text = @"Juntos somos mais fortes.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Mia", text = @"Juntos.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"O Ato 1 termina com uma aliança forjada.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mas Ellysa observa... e sorri.", isNarrator = true }
            },
            nextLabel = "end_act1"
        };

        // Final Ato 1 - Segredo
        storyScenes["ato1_final_segredo"] = new StoryDataEntry
        {
            label = "ato1_final_segredo",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Eles guardam alguns segredos.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Tentando proteger um ao outro.", isNarrator = true },
                new StoryDialogue { speaker = "Fernando", text = @"Algumas coisas é melhor não compartilhar.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Mia", text = @"Talvez você tenha razão.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"O Ato 1 termina com dúvidas persistentes.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"E Ellysa... aproveita-se disso.", isNarrator = true }
            },
            nextLabel = "end_act1"
        };

        // Fim do Ato 1
        storyScenes["end_act1"] = new StoryDataEntry
        {
            label = "end_act1",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"FIM DO ATO 1 - INVISIBLE SCARS", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Obrigado por jogar! Mais atos em breve.", isNarrator = true }
            },
            nextLabel = null
        };

    }

    public StoryDataEntry GetScene(string label)
    {
        if (storyScenes.ContainsKey(label))
        {
            return storyScenes[label];
        }
        Debug.LogError($"Scene not found: {label}");
        return null;
    }

    public bool HasScene(string label)
    {
        return storyScenes.ContainsKey(label);
    }

}
