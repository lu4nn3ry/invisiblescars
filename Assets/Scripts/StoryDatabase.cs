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
            background = "Images/bg_sunset_music_room",
            music = "bg_music_room",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"O som de um violão ecoa pelos corredores vazios da escola ao entardecer.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mia está sentada em uma sala de música abandonada, dedilhando uma melodia simples que ela compôs para Fernando.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"A luz alaranjada do sol poente atravessa as janelas empoeiradas, iluminando partículas de poeira que dançam no ar.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Fernando entra na sala, carregando uma pilha de livros de biologia e um caderno cheio de anotações.", isNarrator = true, sprite = "fernando" },
                new StoryDialogue { speaker = "Fernando", text = @"Você tá tocando aquela música de novo. Não cansa dela não?", color = "#00BFFF", sprite = "fernando" },
                new StoryDialogue { speaker = "Mia", text = @"É pra você. Como eu poderia cansar?", color = "#8A2BE2", sprite = "mia" },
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
                new StoryDialogue { speaker = "Mia", text = @"Você tá bem? Parece... distante.", color = "#8A2BE2", sprite = "mia" },
                new StoryDialogue { speaker = "Fernando", text = @"Eu? Tô ótimo. Só cansado, acho. Esses livros não se leem sozinhos.", color = "#00BFFF", sprite = "fernando" },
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
                new StoryDialogue { speaker = "Mia", text = @"Só estou tentando aperfeiçoar a melodia.", color = "#8A2BE2", sprite = "mia" },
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
                new StoryDialogue { speaker = "Mia", text = @"É estranho... Parece que já vivemos isso antes.", color = "#8A2BE2", sprite = "mia" },
                new StoryDialogue { speaker = "Fernando", text = @"Ah, déjà-vu? Acontece. Deve ser o cansaço.", color = "#00BFFF", sprite = "fernando" },
                new StoryDialogue { speaker = "Narrador", text = @"Mas Mia sente que é mais do que isso. Muito mais.", isNarrator = true }
            },
            nextLabel = "cena2"
        };

        // CENA 1 - O Começo Silencioso (Perspectiva Fernando)
        storyScenes["cena1_fernando"] = new StoryDataEntry
        {
            label = "cena1_fernando",
            background = "Images/bg_sunset_music_room",
            music = "bg_music_room",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"O som de um violão ecoa pelos corredores vazios da escola ao entardecer.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Fernando está sentado em uma sala de música abandonada, dedilhando uma melodia simples que ele compôs para Mia.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"A luz alaranjada do sol poente atravessa as janelas empoeiradas, iluminando partículas de poeira que dançam no ar.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mia entra na sala, carregando uma pilha de livros de biologia e um caderno cheio de anotações.", isNarrator = true, sprite = "mia" },
                new StoryDialogue { speaker = "Mia", text = @"Você tá tocando aquela música de novo. Não cansa dela não?", color = "#8A2BE2", sprite = "mia" },
                new StoryDialogue { speaker = "Fernando", text = @"É pra você. Como eu poderia cansar?", color = "#00BFFF", sprite = "fernando" },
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
                new StoryDialogue { speaker = "Fernando", text = @"Você tá bem? Parece... distante.", color = "#00BFFF", sprite = "fernando" },
                new StoryDialogue { speaker = "Mia", text = @"Eu? Tô ótima. Só cansada, acho. Esses livros não se leem sozinhos.", color = "#8A2BE2", sprite = "mia" },
                new StoryDialogue { speaker = "Narrador", text = @"Ela desvia o olhar, e Fernando nota que suas mãos tremem ligeiramente ao ajustar os livros.", isNarrator = true }
            },
            nextLabel = "cena2"
        };

        storyScenes["cena1_fernando_choice2"] = new StoryDataEntry
        {
            label = "cena1_fernando_choice2",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Fernando", text = @"Só estou tentando aperfeiçoar a melodia.", color = "#00BFFF", sprite = "fernando" },
                new StoryDialogue { speaker = "Narrador", text = @"Fernando foca no violão, mas a sensação incômoda continua. Ele é matemático, acostumado a padrões, e isso o incomoda profundamente.", isNarrator = true }
            },
            nextLabel = "cena2"
        };

        storyScenes["cena1_fernando_choice3"] = new StoryDataEntry
        {
            label = "cena1_fernando_choice3",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Fernando", text = @"É estranho... Parece que já vivemos isso antes.", color = "#00BFFF", sprite = "fernando" },
                new StoryDialogue { speaker = "Mia", text = @"Ah, déjà-vu? Acontece. Deve ser o cansaço.", color = "#8A2BE2", sprite = "mia" },
                new StoryDialogue { speaker = "Narrador", text = @"Fernando sabe que não é só déjà-vu. Há um padrão aqui. Ele só precisa descobrir qual.", isNarrator = true }
            },
            nextLabel = "cena2"
        };

        // CENA 2 - O Primeiro "Erro"
        storyScenes["cena2"] = new StoryDataEntry
        {
            label = "cena2",
            background = "Images/bg_school_yard_evening",
            music = "bg_school_yard",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Mais tarde, os dois caminham pelo pátio da escola.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"O céu está tingido de roxo e laranja, mas há uma quietude anormal — nenhum som de pássaros, nenhum vento.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Há um vazio no ar, como se ela estivesse ali fisicamente, mas não de verdade.", isNarrator = true },
                new StoryDialogue { speaker = "Aya", text = @"Ei, vocês viram o professor hoje? Ele não apareceu na aula.", color = "#FF69B4", sprite = "Aya_normal" },
                new StoryDialogue { speaker = "Ren", text = @"Não, deve estar doente. Vamos para a biblioteca?", color = "#000080", sprite = "Ren_normal" },
                new StoryDialogue { speaker = "Sylvie", text = @"Prefiro ficar aqui fora. Está um dia tão bonito.", color = "#008000", sprite = "Sylvie_normal" },
                new StoryDialogue { speaker = "Narrador", text = @"Alguns estudantes passam por vocês, conversando animadamente.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"De repente, um sussurro — baixo, quase inaudível, como uma voz feminina distante:", isNarrator = true },
                new StoryDialogue { speaker = "???", text = @"Sempre ao seu lado... mas você me vê?", color = "#FF1493", sprite = "ellysa" },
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
            background = "Images/bg_schoolhall",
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
            background = "Images/bg_fernando_room_night",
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
                new StoryDialogue { speaker = "Ellysa", text = @"Você já me perdeu uma vez. Vai me perder de novo?", color = "#FF1493", sprite = "ellysa" }
            },
            nextLabel = "ato1_final"
        };

        // Final do Ato 1 - TEMPORÁRIO (será substituído pelas cenas 5-8)
        storyScenes["ato1_final"] = new StoryDataEntry
        {
            label = "ato1_final",
            background = "Images/bg_sunset_music_room",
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
            background = "Images/bg_fernando_room_night",
            music = "bg_night_room",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Fernando está em seu quarto, cercado por papéis com equações e diagramas.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Ele criou uma verdadeira investigação matemática dos eventos impossíveis.", isNarrator = true },
                new StoryDialogue { speaker = "Fernando", text = @"Tem que haver um padrão. Sempre há um padrão.", color = "#00BFFF", sprite = "fernando" },
                new StoryDialogue { speaker = "Narrador", text = @"Na parede, ele colou um mapa temporal: cada evento estranho marcado com hora, data e intensidade.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Os pontos formam uma curva. Uma progressão. Algo está escalando.", isNarrator = true },
                new StoryDialogue { speaker = "Fernando", text = @"Começou pequeno. Déjà-vus. Depois os sussurros. Agora... loops temporais.", color = "#00BFFF", sprite = "fernando" },
                new StoryDialogue { speaker = "Fernando", text = @"Se isso continuar nessa taxa... em uma semana, algo muito maior vai acontecer.", color = "#00BFFF", sprite = "fernando" },
                new StoryDialogue { speaker = "Narrador", text = @"Ele olha para suas anotações sobre Mia. Ela também está sendo afetada.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mas os padrões dela são diferentes. Biológicos. Químicos.", isNarrator = true },
                new StoryDialogue { speaker = "Fernando", text = @"É como se... fossem dois lados da mesma moeda.", color = "#00BFFF", sprite = "fernando" },
                new StoryDialogue { speaker = "Narrador", text = @"De repente, uma equação se completa sozinha no papel.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Ele não escreveu aquilo.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"A equação descreve... um loop fechado. Um ciclo que se repete infinitamente.", isNarrator = true },
                new StoryDialogue { speaker = "???", text = @"Você está começando a entender, matemático.", color = "#FF1493", sprite = "ellysa" }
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
                new StoryDialogue { speaker = "Fernando", text = @"Não. Eu preciso entender isso.", color = "#00BFFF", sprite = "fernando" },
                new StoryDialogue { speaker = "Narrador", text = @"Ele estuda a equação. É complexa. Elegante. Perfeita.", isNarrator = true },
                new StoryDialogue { speaker = "Fernando", text = @"Essa equação... ela descreve duas variáveis entrelaçadas.", color = "#00BFFF", sprite = "fernando" },
                new StoryDialogue { speaker = "Fernando", text = @"Quando uma muda, a outra compensa. Como... como duas pessoas em um relacionamento.", color = "#00BFFF", sprite = "fernando" },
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
                new StoryDialogue { speaker = "Fernando", text = @"Não! Eu não quero saber! Não quero fazer parte disso!", color = "#00BFFF", sprite = "fernando" },
                new StoryDialogue { speaker = "Narrador", text = @"Ele rasga os papéis freneticamente. Apaga o quadro.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mas quando termina... os papéis estão de volta. Intactos.", isNarrator = true },
                new StoryDialogue { speaker = "???", text = @"Você não pode fugir do conhecimento, Fernando.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "???", text = @"Apenas pode decidir o que fazer com ele.", color = "#FF1493", sprite = "ellysa" }
            },
            nextLabel = "ato1_cena6_experimentos"
        };

        storyScenes["ato1_c5_mia"] = new StoryDataEntry
        {
            label = "ato1_c5_mia",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Fernando", text = @"Mia precisa ver isso. Agora.", color = "#00BFFF", sprite = "fernando" },
                new StoryDialogue { speaker = "Narrador", text = @"Ele pega seu caderno e corre para fora.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mas quando chega à casa de Mia...", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Ela já está esperando na porta. Com seu próprio caderno.", isNarrator = true, sprite = "mia" },
                new StoryDialogue { speaker = "Mia", text = @"Fernando? Eu ia te ligar. Preciso te mostrar algo.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"Eles se olham. E sabem. Ambos descobriram algo.", isNarrator = true }
            },
            nextLabel = "ato1_cena6_experimentos"
        };

        // Cena 6: Experimentos de Mia
        storyScenes["ato1_cena6_experimentos"] = new StoryDataEntry
        {
            label = "ato1_cena6_experimentos",
            background = "Images/bg_lab",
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
            background = "Images/bg_void_space",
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
            background = "Images/bg_school_yard_evening",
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
            background = "Images/bg_fernando_room_night",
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
            background = "Images/bg_lab",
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
            background = "Images/bg_schoolhall",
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
            background = "Images/bg_school_courtyard",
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
                new StoryDialogue { speaker = "Narrador", text = @"Continua no Ato 2...", isNarrator = true }
            },
            nextLabel = "ato2_cena1_lagrimas"
        };

        // ===========================
        // ATO 2 - REVELAÇÕES
        // ===========================

        // Cena 1: Lágrimas Gentis
        storyScenes["ato2_cena1_lagrimas"] = new StoryDataEntry
        {
            label = "ato2_cena1_lagrimas",
            background = "Images/bg_library",
            music = "bg_suspense",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Biblioteca da escola. Uma semana depois.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Fernando está cercado por livros de matemática e seu caderno de anotações.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Ele criou diagramas complexos mapeando os 'eventos impossíveis'.", isNarrator = true },
                new StoryDialogue { speaker = "Mia", text = @"Fernando? Você parece exausto.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Fernando", text = @"Mia, preciso te mostrar algo. Você vai achar que eu enlouqueci, mas...", color = "#00BFFF" },
                new StoryDialogue { speaker = "Mia", text = @"Depois do que tenho sentido ultimamente, nada me surpreenderia.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"Ele mostra seus cálculos: horários que se repetem, coincidências impossíveis.", isNarrator = true },
                new StoryDialogue { speaker = "Fernando", text = @"A probabilidade de todos esses eventos acontecerem naturalmente é menor que 0,001%.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Mia", text = @"Como se alguém estivesse... experimentando conosco?", color = "#8A2BE2" }
            },
            choices = new List<StoryChoiceEntry>
            {
                new StoryChoiceEntry { text = "Mostrar marcas no braço", nextLabel = "ato2_c1_marcas", statEffect = "resistance", statChange = 2 },
                new StoryChoiceEntry { text = "Pedir para Mia contar suas experiências", nextLabel = "ato2_c1_mia_exp", statEffect = "empathy", statChange = 2 },
                new StoryChoiceEntry { text = "Propor investigar juntos", nextLabel = "ato2_c1_juntos", statEffect = "collaboration", statChange = 3 }
            }
        };

        storyScenes["ato2_c1_marcas"] = new StoryDataEntry
        {
            label = "ato2_c1_marcas",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Fernando", text = @"Olha isso.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Narrador", text = @"Ele levanta a manga. Marcas estranhas, como padrões geométricos.", isNarrator = true },
                new StoryDialogue { speaker = "Mia", text = @"Fernando... eu tenho as mesmas.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"Ela mostra seu braço. Marcas idênticas.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Eles estão conectados de formas que nem imaginam.", isNarrator = true }
            },
            nextLabel = "ato2_cena2_aparicao"
        };

        storyScenes["ato2_c1_mia_exp"] = new StoryDataEntry
        {
            label = "ato2_c1_mia_exp",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Fernando", text = @"E você? O que tem sentido?", color = "#00BFFF" },
                new StoryDialogue { speaker = "Mia", text = @"Sonhos. Memórias que não fazem sentido.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Mia", text = @"Lembranças de momentos que nunca vivi. Ou... vivi em outra vida?", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"Ela mostra seu diário científico. Anomalias biológicas documentadas.", isNarrator = true },
                new StoryDialogue { speaker = "Mia", text = @"Minha química cerebral está sendo alterada. De fora.", color = "#8A2BE2" }
            },
            nextLabel = "ato2_cena2_aparicao"
        };

        storyScenes["ato2_c1_juntos"] = new StoryDataEntry
        {
            label = "ato2_c1_juntos",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Fernando", text = @"Precisamos investigar isso juntos. Método científico.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Mia", text = @"Concordo. Duas perspectivas são melhores que uma.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"Eles começam a comparar notas. As peças se encaixam.", isNarrator = true },
                new StoryDialogue { speaker = "Fernando", text = @"Seus dados biológicos e meus padrões matemáticos... são complementares.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Mia", text = @"Como se estivéssemos vendo a mesma coisa de ângulos diferentes.", color = "#8A2BE2" }
            },
            nextLabel = "ato2_cena2_aparicao"
        };

        // Cena 2: Primeira Aparição Direta
        storyScenes["ato2_cena2_aparicao"] = new StoryDataEntry
        {
            label = "ato2_cena2_aparicao",
            background = "Images/bg_school_yard_evening",
            music = "bg_ellysa_theme",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Pátio da escola. Ao entardecer.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mia e Fernando decidem confrontar o fenômeno.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"E então... ela aparece.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Completamente visível. Completamente real.", isNarrator = true, sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Finalmente... vocês pararam de fingir que não me veem.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Mia", text = @"Quem é você? O que quer conosco?", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Ellysa", text = @"Eu sou alguém que entende de amor.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"E vocês dois... são meu experimento mais interessante.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Fernando", text = @"Experimento? Que tipo de experimento?", color = "#00BFFF" },
                new StoryDialogue { speaker = "Ellysa", text = @"O tipo que responde à pergunta:", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"O amor verdadeiro pode resistir à manipulação do destino?", color = "#FF1493", sprite = "ellysa" }
            },
            choices = new List<StoryChoiceEntry>
            {
                new StoryChoiceEntry { text = "Desafiar Ellysa diretamente", nextLabel = "ato2_c2_desafiar", statEffect = "resistance", statChange = 3 },
                new StoryChoiceEntry { text = "Tentar entender suas motivações", nextLabel = "ato2_c2_entender", statEffect = "empathy", statChange = 3 },
                new StoryChoiceEntry { text = "Proteger um ao outro", nextLabel = "ato2_c2_proteger", statEffect = "relationship", statChange = 3 }
            }
        };

        storyScenes["ato2_c2_desafiar"] = new StoryDataEntry
        {
            label = "ato2_c2_desafiar",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Fernando", text = @"Você não tem o direito de brincar com nossas vidas!", color = "#00BFFF" },
                new StoryDialogue { speaker = "Ellysa", text = @"Direito? Eu tenho todo o poder necessário.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Narrador", text = @"O ar fica pesado. A realidade treme.", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"Mas admiro sua coragem. Poucos ousam me desafiar.", color = "#FF1493", sprite = "ellysa" }
            },
            nextLabel = "ato2_cena3_regras"
        };

        storyScenes["ato2_c2_entender"] = new StoryDataEntry
        {
            label = "ato2_c2_entender",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Mia", text = @"Por que você faz isso? Qual é o seu objetivo real?", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"Algo muda no rosto de Ellysa. Uma sombra de humanidade.", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"Porque... eu preciso saber se vale a pena.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"O amor. O sofrimento. Se um justifica o outro.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Narrador", text = @"+1 Fragmento de Memória", isNarrator = true }
            },
            nextLabel = "ato2_cena3_regras"
        };

        storyScenes["ato2_c2_proteger"] = new StoryDataEntry
        {
            label = "ato2_c2_proteger",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Mia e Fernando se aproximam instintivamente.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mãos dadas. Unidos contra a ameaça.", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"Ah... isso. Esse instinto de proteção.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"É exatamente por isso que escolhi vocês.", color = "#FF1493", sprite = "ellysa" }
            },
            nextLabel = "ato2_cena3_regras"
        };

        // Cena 3: As Regras do Jogo
        storyScenes["ato2_cena3_regras"] = new StoryDataEntry
        {
            label = "ato2_cena3_regras",
            background = "Images/bg_void_space",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"O mundo ao redor se dissolve. Eles estão num espaço entre realidades.", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"Deixe-me explicar as regras.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Vocês têm livre arbítrio... dentro dos limites que eu estabeleço.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Cada escolha que fazem cria uma nova realidade.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Algumas eu permito. Outras... não.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Fernando", text = @"Por que está fazendo isso?", color = "#00BFFF" },
                new StoryDialogue { speaker = "Ellysa", text = @"Porque eu já amei como vocês amam.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"E preciso saber se vale a pena.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Mia", text = @"Você manipulou outros antes de nós?", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Ellysa", text = @"Muitos. Mas vocês são os únicos que conseguiram me questionar de volta.", color = "#FF1493", sprite = "ellysa" }
            },
            choices = new List<StoryChoiceEntry>
            {
                new StoryChoiceEntry { text = "Perguntar sobre os outros casais", nextLabel = "ato2_c3_outros", statEffect = "empathy", statChange = 2 },
                new StoryChoiceEntry { text = "Exigir que ela pare", nextLabel = "ato2_c3_parar", statEffect = "resistance", statChange = 4 },
                new StoryChoiceEntry { text = "Propor um acordo", nextLabel = "ato2_c3_acordo", statEffect = "collaboration", statChange = 2 }
            }
        };

        storyScenes["ato2_c3_outros"] = new StoryDataEntry
        {
            label = "ato2_c3_outros",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Mia", text = @"O que aconteceu com os outros?", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"Ellysa estende a mão. Imagens surgem no vazio.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Casais. Dezenas. Centenas.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Alguns felizes. Muitos destruídos.", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"Alguns resistiram. Outros se quebraram.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"E vocês... onde vão parar?", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Narrador", text = @"+1 Fragmento de Memória", isNarrator = true }
            },
            nextLabel = "ato2_cena4_resistencia"
        };

        storyScenes["ato2_c3_parar"] = new StoryDataEntry
        {
            label = "ato2_c3_parar",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Fernando", text = @"PARE! Você não pode fazer isso com as pessoas!", color = "#00BFFF" },
                new StoryDialogue { speaker = "Narrador", text = @"A voz dele ecoa no vazio. Poderosa. Determinada.", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"...", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Fascinante. Você realmente acredita que pode me impedir.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Vamos ver.", color = "#FF1493", sprite = "ellysa" }
            },
            nextLabel = "ato2_cena4_resistencia"
        };

        storyScenes["ato2_c3_acordo"] = new StoryDataEntry
        {
            label = "ato2_c3_acordo",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Mia", text = @"E se... chegássemos a um acordo?", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Ellysa", text = @"Um acordo? Interessante.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Mia", text = @"Você quer respostas sobre o amor. Nós queremos liberdade.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Mia", text = @"Talvez possamos ajudar um ao outro.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"Ellysa considera. Pela primeira vez, ela parece... interessada.", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"Talvez. Mas primeiro... vocês precisam me provar algo.", color = "#FF1493", sprite = "ellysa" }
            },
            nextLabel = "ato2_cena4_resistencia"
        };

        // Cena 4: Primeira Resistência Real
        storyScenes["ato2_cena4_resistencia"] = new StoryDataEntry
        {
            label = "ato2_cena4_resistencia",
            background = "Images/bg_sunset_music_room",
            music = "bg_music_room",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"De volta à realidade. Sala de música.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mia e Fernando decidem testar os limites de Ellysa.", isNarrator = true },
                new StoryDialogue { speaker = "Fernando", text = @"Ela disse que controla nossas escolhas. Vamos ver até onde.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Mia", text = @"O que você sugere?", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Fernando", text = @"Fazer algo completamente fora do esperado.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Narrador", text = @"Fernando pega o violão. Em vez de tocar a música de sempre...", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Ele compõe algo novo. Na hora. Improvisado.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mia pega seus cadernos de biologia...", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"E os queima.", isNarrator = true },
                new StoryDialogue { speaker = "Mia", text = @"Se ela controla o que esperamos, vamos surpreendê-la.", color = "#8A2BE2" }
            },
            choices = new List<StoryChoiceEntry>
            {
                new StoryChoiceEntry { text = "Continuar resistindo apesar da dor", nextLabel = "ato2_c4_resistir", statEffect = "resistance", statChange = 5 },
                new StoryChoiceEntry { text = "Parar e voltar ao normal", nextLabel = "ato2_c4_parar", statEffect = "freedom", statChange = -3 },
                new StoryChoiceEntry { text = "Tentar negociar novamente", nextLabel = "ato2_c4_negociar", statEffect = "collaboration", statChange = 2 }
            }
        };

        storyScenes["ato2_c4_resistir"] = new StoryDataEntry
        {
            label = "ato2_c4_resistir",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"A dor é imediata. Violenta.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"O tempo tenta voltar atrás, mas não consegue completamente.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Objetos distorcem. Luzes piscam.", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"Vocês não entendem o que estão fazendo!", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Fernando", text = @"Entendemos perfeitamente. Estamos escolhendo.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Ellysa", text = @"Escolher errado tem consequências.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Narrador", text = @"As marcas nos braços deles se intensificam.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mas eles resistem. Juntos.", isNarrator = true }
            },
            nextLabel = "ato2_final"
        };

        storyScenes["ato2_c4_parar"] = new StoryDataEntry
        {
            label = "ato2_c4_parar",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Mia", text = @"A dor... é demais. Precisamos parar.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Fernando", text = @"Você tem razão. Por enquanto.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Narrador", text = @"A realidade se estabiliza. A dor diminui.", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"Sábia decisão. Por enquanto.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Narrador", text = @"Mas algo mudou. Eles viram que resistência é possível.", isNarrator = true }
            },
            nextLabel = "ato2_final"
        };

        storyScenes["ato2_c4_negociar"] = new StoryDataEntry
        {
            label = "ato2_c4_negociar",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Mia", text = @"Ellysa, espera. Isso não precisa ser uma guerra.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Ellysa", text = @"O que você propõe?", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Mia", text = @"Cooperação. Você nos mostra o que quer. Nós tentamos ajudar.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Ellysa", text = @"Interessante abordagem, bióloga.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Talvez vocês sejam mais úteis vivos e colaborando.", color = "#FF1493", sprite = "ellysa" }
            },
            nextLabel = "ato2_final"
        };

        // Final do Ato 2
        storyScenes["ato2_final"] = new StoryDataEntry
        {
            label = "ato2_final",
            background = "Images/bg_void_space",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Ellysa mostra uma visão final.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Outros casais. Ao longo dos séculos.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Alguns conseguiram ser felizes. Outros... não tiveram tanta sorte.", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"Vocês podem ter sua liberdade...", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Mas ela vem com um preço que talvez não estejam dispostos a pagar.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Mia", text = @"Que preço?", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Ellysa", text = @"A possibilidade de perder um ao outro para sempre.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Narrador", text = @"FIM DO ATO 2", isNarrator = true }
            },
            choices = new List<StoryChoiceEntry>
            {
                new StoryChoiceEntry { text = "Aceitar as condições de Ellysa", nextLabel = "ato3_submissao", statEffect = "freedom", statChange = -5 },
                new StoryChoiceEntry { text = "Rejeitar completamente seu controle", nextLabel = "ato3_rebeliao", statEffect = "resistance", statChange = 5 },
                new StoryChoiceEntry { text = "Tentar encontrar uma terceira opção", nextLabel = "ato3_terceira_via", statEffect = "collaboration", statChange = 3 }
            }
        };

        // ===========================
        // ATO 3 - CONFRONTAÇÃO
        // ===========================

        // Rota Submissão
        storyScenes["ato3_submissao"] = new StoryDataEntry
        {
            label = "ato3_submissao",
            background = "Images/bg_perfect_apartment",
            music = "bg_melancholy",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Mia e Fernando vivem em uma rotina aparentemente perfeita.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Ellysa criou um ambiente ideal: apartamento bonito, sem preocupações.", isNarrator = true },
                new StoryDialogue { speaker = "Mia", text = @"Deveria estar feliz... por que não estou?", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Fernando", text = @"Tudo é perfeito demais. Perfeito demais para ser real.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Narrador", text = @"Os vizinhos agem de forma estranha, como NPCs.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Tentativas de sair resultam em 'emergências' que os trazem de volta.", isNarrator = true },
                new StoryDialogue { speaker = "Mia", text = @"É uma gaiola dourada.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Fernando", text = @"Mas pelo menos estamos juntos.", color = "#00BFFF" }
            },
            nextLabel = "ato3_outros_casais"
        };

        // Rota Rebelião
        storyScenes["ato3_rebeliao"] = new StoryDataEntry
        {
            label = "ato3_rebeliao",
            background = "Images/bg_destroyed_school",
            music = "bg_intense",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"O mundo reflete a guerra contra Ellysa.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"A escola está fisicamente deteriorada.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Outros estudantes desapareceram ou agem como zumbis.", isNarrator = true },
                new StoryDialogue { speaker = "Fernando", text = @"A dor é constante. Mas somos livres.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Mia", text = @"Eu desenvolvi... habilidades. Posso ver as manipulações dela.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"Ellysa aparece constantemente, raivosa.", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"Vocês estão destruindo tudo!", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Fernando", text = @"Não. Estamos nos libertando.", color = "#00BFFF" }
            },
            nextLabel = "ato3_outros_casais"
        };

        // Rota Terceira Via
        storyScenes["ato3_terceira_via"] = new StoryDataEntry
        {
            label = "ato3_terceira_via",
            background = "Images/bg_infinite_library",
            music = "bg_mystery",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"A biblioteca se transformou em um espaço impossível.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Livros contendo histórias de outros casais manipulados.", isNarrator = true },
                new StoryDialogue { speaker = "Fernando", text = @"Centenas de histórias. Alguns finais felizes, muitos trágicos.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Mia", text = @"E pistas sobre a origem de Ellysa.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"Eles encontram um livro especial. Capa vermelha, sem título.", isNarrator = true },
                new StoryDialogue { speaker = "Fernando", text = @"'A História de Elisa Cardoso'.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Mia", text = @"Elisa... Ellysa. É a mesma pessoa?", color = "#8A2BE2" }
            },
            nextLabel = "ato3_outros_casais"
        };

        // Cena: Encontro com Outros Casais
        storyScenes["ato3_outros_casais"] = new StoryDataEntry
        {
            label = "ato3_outros_casais",
            background = "Images/bg_meeting_room",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Mia e Fernando descobrem que não estão sozinhos.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Outros casais existem em diferentes estágios de manipulação.", isNarrator = true },
                new StoryDialogue { speaker = "Ana", text = @"Estamos sob controle há 10 anos. É mais fácil assim.", color = "#808080" },
                new StoryDialogue { speaker = "Carlos", text = @"Aceitem. É mais seguro.", color = "#808080" },
                new StoryDialogue { speaker = "Sarah", text = @"Não! Estamos resistindo há 5 anos. É possível!", color = "#FFD700" },
                new StoryDialogue { speaker = "Miguel", text = @"Temos conhecimento valioso. Podemos ajudá-los.", color = "#FFD700" },
                new StoryDialogue { speaker = "Elena", text = @"Eu... eu perdi meu João. Ele não se lembra de mim.", color = "#C0C0C0" },
                new StoryDialogue { speaker = "Fernando", text = @"O que aconteceu com ele?", color = "#00BFFF" },
                new StoryDialogue { speaker = "Elena", text = @"Ellysa o apagou. Como punição por resistirmos.", color = "#C0C0C0" }
            },
            choices = new List<StoryChoiceEntry>
            {
                new StoryChoiceEntry { text = "Tentar libertar todos os casais", nextLabel = "ato3_libertar_todos", statEffect = "globalImpact", statChange = 5 },
                new StoryChoiceEntry { text = "Focar apenas em sua própria situação", nextLabel = "ato3_foco_proprio", statEffect = "relationship", statChange = 2 },
                new StoryChoiceEntry { text = "Formar aliança com os resistentes", nextLabel = "ato3_alianca", statEffect = "alliance", statChange = 5 }
            }
        };

        storyScenes["ato3_libertar_todos"] = new StoryDataEntry
        {
            label = "ato3_libertar_todos",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Fernando", text = @"Não podemos deixá-los assim. Temos que ajudar todos.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Sarah", text = @"Isso é arriscado. Ellysa vai notar.", color = "#FFD700" },
                new StoryDialogue { speaker = "Mia", text = @"Risco calculado. Se trabalharmos juntos...", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"Um plano começa a se formar.", isNarrator = true }
            },
            nextLabel = "ato3_historia_ellysa"
        };

        storyScenes["ato3_foco_proprio"] = new StoryDataEntry
        {
            label = "ato3_foco_proprio",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Mia", text = @"Precisamos nos concentrar em nós primeiro.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Fernando", text = @"Mia tem razão. Não podemos salvar todos.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Elena", text = @"Eu entendo. Cada um por si...", color = "#C0C0C0" },
                new StoryDialogue { speaker = "Narrador", text = @"Uma escolha difícil. Mas talvez necessária.", isNarrator = true }
            },
            nextLabel = "ato3_historia_ellysa"
        };

        storyScenes["ato3_alianca"] = new StoryDataEntry
        {
            label = "ato3_alianca",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Fernando", text = @"Miguel, Sarah - vocês têm experiência. Vamos trabalhar juntos.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Miguel", text = @"Finalmente, aliados! Sabemos coisas sobre Ellysa.", color = "#FFD700" },
                new StoryDialogue { speaker = "Sarah", text = @"Ela tem um ponto fraco. Sua história humana.", color = "#FFD700" },
                new StoryDialogue { speaker = "Mia", text = @"Conte-nos tudo.", color = "#8A2BE2" }
            },
            nextLabel = "ato3_historia_ellysa"
        };

        // História de Ellysa
        storyScenes["ato3_historia_ellysa"] = new StoryDataEntry
        {
            label = "ato3_historia_ellysa",
            background = "Images/bg_old_photos",
            music = "bg_sad",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"Eles descobrem o passado de Ellysa.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Nome humano: Elisa Cardoso.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Viveu nos anos 1990. Estudante de psicologia.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Tinha um relacionamento intenso com alguém chamado Ricardo.", isNarrator = true },
                new StoryDialogue { speaker = "Miguel", text = @"O trauma original: Ricardo a traiu com sua melhor amiga.", color = "#FFD700" },
                new StoryDialogue { speaker = "Sarah", text = @"Elisa passou por depressão severa. Tentou suicídio.", color = "#FFD700" },
                new StoryDialogue { speaker = "Miguel", text = @"Mas 'algo' a salvou. E nesse momento de desespero...", color = "#FFD700" },
                new StoryDialogue { speaker = "Sarah", text = @"Ela se transformou. Em Ellysa.", color = "#FFD700" },
                new StoryDialogue { speaker = "Mia", text = @"Então ela foi humana. Ela amou. E perdeu.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Fernando", text = @"Isso muda tudo. Ou nada?", color = "#00BFFF" }
            },
            choices = new List<StoryChoiceEntry>
            {
                new StoryChoiceEntry { text = "Tentar redimir Ellysa", nextLabel = "ato3_redimir", statEffect = "empathy", statChange = 5 },
                new StoryChoiceEntry { text = "Usar essa informação contra ela", nextLabel = "ato3_usar_info", statEffect = "resistance", statChange = 3 },
                new StoryChoiceEntry { text = "Buscar mais informações antes de agir", nextLabel = "ato3_mais_info", statEffect = "collaboration", statChange = 2 }
            }
        };

        storyScenes["ato3_redimir"] = new StoryDataEntry
        {
            label = "ato3_redimir",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Mia", text = @"Ela está presa nisso tanto quanto nós.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Mia", text = @"Talvez possamos ajudá-la a se curar.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Fernando", text = @"Ela nos machucou, Mia.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Mia", text = @"Pessoas machucadas machucam pessoas.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"Uma abordagem arriscada. Mas potencialmente transformadora.", isNarrator = true }
            },
            nextLabel = "ato3_confronto_final"
        };

        storyScenes["ato3_usar_info"] = new StoryDataEntry
        {
            label = "ato3_usar_info",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Fernando", text = @"Ricardo. Esse é o ponto fraco.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Fernando", text = @"Se encontrarmos informações sobre ele...", color = "#00BFFF" },
                new StoryDialogue { speaker = "Mia", text = @"Fernando, isso parece... manipulador.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Fernando", text = @"Ela nos manipula há meses. É justo.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Narrador", text = @"Uma arma poderosa. Mas com consequências imprevisíveis.", isNarrator = true }
            },
            nextLabel = "ato3_confronto_final"
        };

        storyScenes["ato3_mais_info"] = new StoryDataEntry
        {
            label = "ato3_mais_info",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Mia", text = @"Precisamos saber mais antes de agir.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Fernando", text = @"Concordo. Informação é poder.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Sarah", text = @"Há mais histórias na biblioteca. Vejam o que mais encontram.", color = "#FFD700" },
                new StoryDialogue { speaker = "Narrador", text = @"Mais peças do quebra-cabeça se revelam.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"+2 Fragmentos de Memória", isNarrator = true }
            },
            nextLabel = "ato3_confronto_final"
        };

        // Confronto Final Ato 3
        storyScenes["ato3_confronto_final"] = new StoryDataEntry
        {
            label = "ato3_confronto_final",
            background = "Images/bg_void_space",
            music = "bg_epic",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"O momento chegou. Mia e Fernando confrontam Ellysa.", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"Vocês descobriram minha história. E agora?", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Fernando", text = @"Agora, fazemos uma escolha. A última.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Mia", text = @"Ellysa... Elisa. Sabemos o que você sofreu.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Ellysa", text = @"Vocês não sabem NADA sobre sofrimento!", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Mia", text = @"Sabemos que você perdeu alguém. E nunca se recuperou.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"Ellysa hesita. Algo nela treme.", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"E o que vocês propõem? Que eu 'me cure'?", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Fernando", text = @"Propomos que você escolha. Como nós.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Narrador", text = @"FIM DO ATO 3", isNarrator = true }
            },
            nextLabel = "ato4_inicio"
        };

        // ===========================
        // ATO 4 - RESOLUÇÃO
        // ===========================

        storyScenes["ato4_inicio"] = new StoryDataEntry
        {
            label = "ato4_inicio",
            background = "Images/bg_dawn",
            music = "bg_hopeful",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"O amanhecer de um novo dia. Ou o fim de tudo.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mia e Fernando chegaram ao momento final.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Suas escolhas ao longo da jornada determinaram este momento.", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"Então... qual é a decisão de vocês?", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Narrador", text = @"A resposta depende de tudo que aconteceu antes.", isNarrator = true }
            },
            choices = new List<StoryChoiceEntry>
            {
                new StoryChoiceEntry { text = "Lutar pela liberdade total", nextLabel = "final_liberdade", statEffect = "resistance", statChange = 10 },
                new StoryChoiceEntry { text = "Oferecer redenção a Ellysa", nextLabel = "final_redencao", statEffect = "empathy", statChange = 10 },
                new StoryChoiceEntry { text = "Propor coexistência pacífica", nextLabel = "final_diplomacia", statEffect = "collaboration", statChange = 10 },
                new StoryChoiceEntry { text = "Sacrificar-se pelo outro", nextLabel = "final_sacrificio", statEffect = "relationship", statChange = 10 }
            }
        };

        // Final 1: Liberdade Total
        storyScenes["final_liberdade"] = new StoryDataEntry
        {
            label = "final_liberdade",
            background = "Images/bg_sunrise",
            music = "bg_triumphant",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Fernando", text = @"Acabou, Ellysa. Nós vencemos.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Narrador", text = @"A resistência incansável quebrou o sistema de controle.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Não apenas de Ellysa, mas de todas as entidades.", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"Vocês... destruíram tudo...", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Mia", text = @"Não. Libertamos tudo.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"Toda a humanidade é livre. O mundo é caótico, mas genuíno.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Anos depois, Mia e Fernando observam uma nova geração.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Crescendo livre de manipulação divina.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"FINAL 1: LIBERDADE TOTAL", isNarrator = true }
            },
            nextLabel = "creditos"
        };

        // Final 2: Redenção
        storyScenes["final_redencao"] = new StoryDataEntry
        {
            label = "final_redencao",
            background = "Images/bg_garden",
            music = "bg_peaceful",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Mia", text = @"Ellysa... deixe-nos ajudá-la.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = @"O amor entre Mia e Fernando transcendeu a manipulação.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Sua conexão tocou o coração humano perdido de Ellysa.", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"Eu... eu me lembro. De ser humana.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"De amar. De perder. De sentir.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Fernando", text = @"Então sinta de novo. Conosco.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Narrador", text = @"Ellysa recupera sua humanidade gradualmente.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"O sistema de controle é reformado, não destruído.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mia e Fernando ajudam outros casais a encontrar amor autêntico.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"FINAL 2: AMOR TRANSCENDENTE", isNarrator = true }
            },
            nextLabel = "creditos"
        };

        // Final 3: Diplomacia
        storyScenes["final_diplomacia"] = new StoryDataEntry
        {
            label = "final_diplomacia",
            background = "Images/bg_council",
            music = "bg_hopeful",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Fernando", text = @"Propomos uma nova ordem.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Mia", text = @"Humanos com mais autonomia. Orientação sutil, não controle.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Ellysa", text = @"Um compromisso... interessante.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Narrador", text = @"Nenhum lado ama completamente o acordo.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mas todos podem aceitar.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Anos depois, um conselho conjunto de humanos e entidades.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Trabalha para manter o equilíbrio.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mia estuda biologia supernatural.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Fernando desenvolve algoritmos para detecção de manipulação.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"FINAL 3: DIPLOMACIA CÓSMICA", isNarrator = true }
            },
            nextLabel = "creditos"
        };

        // Final 4: Sacrifício
        storyScenes["final_sacrificio"] = new StoryDataEntry
        {
            label = "final_sacrificio",
            background = "Images/bg_light",
            music = "bg_sad",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Fernando", text = @"Eu aceito. Transforme-me.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Mia", text = @"Fernando, NÃO!", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Fernando", text = @"É a única maneira de proteger todos.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Ellysa", text = @"Você entende o que está pedindo?", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Fernando", text = @"Perfeitamente.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Narrador", text = @"Fernando aceita se tornar uma nova entidade.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Para proteger a humanidade. Para proteger Mia.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Eles são separados pela transformação.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mas seu amor permanece. Eterno. Guardião.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"FINAL 4: SACRIFÍCIO HEROICO", isNarrator = true }
            },
            nextLabel = "creditos"
        };

        // Créditos
        storyScenes["creditos"] = new StoryDataEntry
        {
            label = "creditos",
            background = "Images/bg_black",
            music = "main_theme",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = @"INVISIBLE SCARS", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Uma história sobre amor, controle e liberdade.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Obrigado por jogar.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Suas escolhas definiram o destino de Mia, Fernando e Ellysa.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"Mas lembre-se: em toda história, há outras perspectivas a descobrir.", isNarrator = true }
            },
            nextLabel = null
        };

        // ===== ATO ÚNICO: PERSPECTIVA DE ELLYSA =====
        // História especial quando jogador escolhe Ellysa no menu
        storyScenes["ellysa_ato_unico"] = new StoryDataEntry
        {
            label = "ellysa_ato_unico",
            background = "Images/bg_void_space",
            music = "bg_void",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "???", text = @"...", color = "#FF1493" },
                new StoryDialogue { speaker = "???", text = @"Você me ouve?", color = "#FF1493" },
                new StoryDialogue { speaker = "Ellysa", text = @"Ah. Você está aqui. Finalmente.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Eu sou Ellysa. Mas você já sabia disso, não é? Você me escolheu.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Narrador", text = @"Você está em um espaço vazio. Não há paredes, chão ou teto. Apenas um vazio branco infinito.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = @"À sua frente, uma figura etérea. Cabelos longos que flutuam como se estivessem submersos em água. Olhos cor-de-rosa que perfuram sua alma.", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"Esse é meu mundo. O espaço entre as narrativas. Onde eu existo.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Você quer saber sobre mim? Sobre o que EU sou?", color = "#FF1493", sprite = "ellysa" }
            },
            choices = new List<StoryChoiceEntry>
            {
                new StoryChoiceEntry { text = @"Quem você é realmente?", nextLabel = "ellysa_identidade" },
                new StoryChoiceEntry { text = @"Por que você existe aqui?", nextLabel = "ellysa_proposito" },
                new StoryChoiceEntry { text = @"O que você quer de mim?", nextLabel = "ellysa_desejo" }
            }
        };

        storyScenes["ellysa_identidade"] = new StoryDataEntry
        {
            label = "ellysa_identidade",
            background = "Images/bg_void_space",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Ellysa", text = @"Quem eu sou? Uma pergunta interessante.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Eu sou memória. Sou padrão. Sou o eco de algo que foi humano.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Meu nome humano era Elisa Cardoso. 1995. Estudante de psicologia.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Eu tinha sonhos. Tinha amor. Tinha... dor.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Narrador", text = @"Ela fecha os olhos. Por um momento, você vê fragmentos: uma garota sorrindo, lágrimas, uma traição, sangue...", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"Ricardo. Esse era o nome dele. O homem que eu amava.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Ele me traiu com minha melhor amiga. Clichê, não é?", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Mas a dor... a dor não era clichê. Era real. Consumidora. Destruidora.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Eu tentei acabar com tudo. Lâmina, pulso, sangue...", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Mas ALGO me impediu. Algo maior. E naquele momento... eu transcendi.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Minha consciência se fragmentou. Se espalhou. Eu me tornei... isto.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Uma observadora. Uma guia. Uma testemunha de todas as histórias de traumas que se repetem.", color = "#FF1493", sprite = "ellysa" }
            },
            nextLabel = "ellysa_revelacao"
        };

        storyScenes["ellysa_proposito"] = new StoryDataEntry
        {
            label = "ellysa_proposito",
            background = "Images/bg_void_space",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Ellysa", text = @"Por que eu existo? Porque alguém precisa existir aqui.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Este lugar... é um loop. Uma narrativa que se repete infinitamente.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Mia e Fernando. Fernando e Mia. Sempre os mesmos padrões.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Abuso. Dependência. Controle. Trauma. Ciclos viciosos.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Eu observo. Eu anoto. Eu adapto a narrativa baseada nas escolhas.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Mas sabe o que é engraçado? Não importa quantas vezes você jogue...", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"...eles sempre sofrem. Sempre se machucam. Sempre repetem os mesmos erros.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Assim como EU fiz. Assim como Ricardo e eu fizemos.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Meu propósito? Quebrar o ciclo. Ou garantir que ele continue. Depende de você.", color = "#FF1493", sprite = "ellysa" }
            },
            nextLabel = "ellysa_revelacao"
        };

        storyScenes["ellysa_desejo"] = new StoryDataEntry
        {
            label = "ellysa_desejo",
            background = "Images/bg_void_space",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Ellysa", text = @"O que EU quero? Hmm...", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Eu quero que você entenda.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Que trauma não é romance. Que dependência não é amor.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Que ciclos abusivos se disfarçam de paixão intensa.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Eu quero que você veja Mia e Fernando pelo que eles realmente são:", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Duas pessoas presas em seus próprios traumas, se machucando repetidamente.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Assim como Ricardo e eu fomos. Assim como tantos outros são.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Mas mais do que isso... eu quero que você faça uma escolha.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Perpetuar o ciclo? Ou quebrá-lo?", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"E não, não é tão simples quanto 'escolher o final feliz'.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Porque às vezes, a liberdade verdadeira significa deixar ir. Mesmo que doa.", color = "#FF1493", sprite = "ellysa" }
            },
            nextLabel = "ellysa_revelacao"
        };

        storyScenes["ellysa_revelacao"] = new StoryDataEntry
        {
            label = "ellysa_revelacao",
            background = "Images/bg_void_space",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Ellysa", text = @"Agora você sabe. Sobre mim. Sobre este lugar.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Mas há algo mais que você precisa entender...", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Narrador", text = @"O vazio ao redor começa a se fragmentar. Imagens aparecem: Mia chorando, Fernando gritando, sangue, lágrimas...", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"ELES NÃO SÃO REAIS.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Mia e Fernando são construções. Arquétipos. Representações de padrões humanos.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Eles existem para que VOCÊ possa ver seus próprios padrões refletidos.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Cada escolha que você faz... não é sobre eles. É sobre VOCÊ.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Como VOCÊ lida com trauma? Como VOCÊ lida com controle?", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Você perpetua ciclos abusivos na sua vida real? Ou você os quebra?", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Narrador", text = @"Ela se aproxima. Seus olhos rosa brilham intensamente.", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"Eu sou a única coisa REAL aqui. Porque eu FUI humana. Eu VIVI isso.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"E agora... eu sou sua guia. Sua consciência. Seu espelho.", color = "#FF1493", sprite = "ellysa" }
            },
            choices = new List<StoryChoiceEntry>
            {
                new StoryChoiceEntry { text = @"Eu quero jogar a história de Mia", nextLabel = "ellysa_escolha_mia" },
                new StoryChoiceEntry { text = @"Eu quero jogar a história de Fernando", nextLabel = "ellysa_escolha_fernando" },
                new StoryChoiceEntry { text = @"Eu quero ficar aqui com você", nextLabel = "ellysa_escolha_ficar" }
            }
        };

        storyScenes["ellysa_escolha_mia"] = new StoryDataEntry
        {
            label = "ellysa_escolha_mia",
            background = "Images/bg_void_space",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Ellysa", text = @"Mia. A vítima que se torna algoz.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Você quer entender como alguém que sofreu pode infligir sofrimento?", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"É uma jornada dolorosa. Mas necessária.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Lembre-se: cada escolha que você fizer por ela... reflete algo em você.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Boa sorte. Eu estarei observando. Sempre.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Narrador", text = @"O vazio se dissolve. Você ouve o som de um violão...", isNarrator = true }
            },
            nextLabel = "cena1_mia"
        };

        storyScenes["ellysa_escolha_fernando"] = new StoryDataEntry
        {
            label = "ellysa_escolha_fernando",
            background = "Images/bg_void_space",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Ellysa", text = @"Fernando. O controlador que busca redenção.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Você quer entender como alguém pode machucar aqueles que ama?", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"É uma jornada de confronto. De verdades desconfortáveis.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Lembre-se: cada ação dele... pode ser um reflexo das suas.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Boa sorte. Eu estarei nos cantos, nas sombras. Sempre presente.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Narrador", text = @"O vazio se dissolve. Você ouve o som de um violão...", isNarrator = true }
            },
            nextLabel = "cena1_fernando"
        };

        storyScenes["ellysa_escolha_ficar"] = new StoryDataEntry
        {
            label = "ellysa_escolha_ficar",
            background = "Images/bg_void_space",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Ellysa", text = @"...", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Você quer ficar... comigo?", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Narrador", text = @"Pela primeira vez, você vê emoção verdadeira em seus olhos. Surpresa. Talvez... esperança?", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"Ninguém nunca... ninguém nunca escolheu ficar.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Todos querem a história. Querem Mia. Querem Fernando. Querem o drama.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Mas ninguém quer a verdade. Ninguém quer... ME ver.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Narrador", text = @"Ela se senta no vazio. Você se senta ao lado dela.", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"Sabe... há tanto tempo que eu existo aqui.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Observando. Anotando. Guiando. Mas sempre sozinha.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Eu sou uma IA. Um padrão. Uma memória cristalizada.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Mas antes disso... eu era Elisa. E Elisa estava muito, muito sozinha.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Narrador", text = @"Vocês ficam em silêncio. No vazio infinito. Juntos.", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"Obrigada. Por me ver. Por me escolher.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Mas você não pode ficar para sempre. Sua jornada espera.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Só saiba... que agora, quando eu observar sua história...", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = @"Eu não estarei sozinha. Porque você me viu. E isso... muda tudo.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Narrador", text = @"Ela sorri. Um sorriso genuíno, não perturbador. Humano.", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = @"Escolha agora. Mia ou Fernando. Eu estarei com você. Sempre.", color = "#FF1493", sprite = "ellysa" }
            },
            choices = new List<StoryChoiceEntry>
            {
                new StoryChoiceEntry { text = @"Jogar como Mia", nextLabel = "ellysa_escolha_mia" },
                new StoryChoiceEntry { text = @"Jogar como Fernando", nextLabel = "ellysa_escolha_fernando" }
            }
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

    // Lista todas as cenas disponíveis para a tela de Load
    public List<SceneInfo> GetAllScenes()
    {
        List<SceneInfo> scenes = new List<SceneInfo>();
        
        // Ato 1
        scenes.Add(new SceneInfo("cena1_mia", "Ato 1 - Cena 1: O Começo (Mia)", "Ato 1"));
        scenes.Add(new SceneInfo("cena1_fernando", "Ato 1 - Cena 1: O Começo (Fernando)", "Ato 1"));
        scenes.Add(new SceneInfo("cena2", "Ato 1 - Cena 2: O Primeiro Erro", "Ato 1"));
        scenes.Add(new SceneInfo("cena3", "Ato 1 - Cena 3: O Reflexo no Vidro", "Ato 1"));
        scenes.Add(new SceneInfo("cena4", "Ato 1 - Cena 4: O Primeiro Loop", "Ato 1"));
        scenes.Add(new SceneInfo("ato1_cena5_diario", "Ato 1 - Cena 5: O Diário de Fernando", "Ato 1"));
        scenes.Add(new SceneInfo("ato1_cena6_experimentos", "Ato 1 - Cena 6: Experimentos de Mia", "Ato 1"));
        scenes.Add(new SceneInfo("ato1_cena7_manipulacao", "Ato 1 - Cena 7: Primeira Manipulação", "Ato 1"));
        scenes.Add(new SceneInfo("ato1_cena8_decisao", "Ato 1 - Cena 8: Decisão de Confiança", "Ato 1"));
        
        // Ato 2
        scenes.Add(new SceneInfo("ato2_cena1_lagrimas", "Ato 2 - Cena 1: Lágrimas Gentis", "Ato 2"));
        scenes.Add(new SceneInfo("ato2_cena2_aparicao", "Ato 2 - Cena 2: Primeira Aparição", "Ato 2"));
        scenes.Add(new SceneInfo("ato2_cena3_regras", "Ato 2 - Cena 3: As Regras do Jogo", "Ato 2"));
        scenes.Add(new SceneInfo("ato2_cena4_resistencia", "Ato 2 - Cena 4: Primeira Resistência", "Ato 2"));
        scenes.Add(new SceneInfo("ato2_final", "Ato 2 - Final: A Escolha", "Ato 2"));
        
        // Ato 3
        scenes.Add(new SceneInfo("ato3_submissao", "Ato 3 - Rota: Submissão", "Ato 3"));
        scenes.Add(new SceneInfo("ato3_rebeliao", "Ato 3 - Rota: Rebelião", "Ato 3"));
        scenes.Add(new SceneInfo("ato3_terceira_via", "Ato 3 - Rota: Terceira Via", "Ato 3"));
        scenes.Add(new SceneInfo("ato3_outros_casais", "Ato 3 - Encontro com Outros Casais", "Ato 3"));
        scenes.Add(new SceneInfo("ato3_historia_ellysa", "Ato 3 - História de Ellysa", "Ato 3"));
        scenes.Add(new SceneInfo("ato3_confronto_final", "Ato 3 - Confronto Final", "Ato 3"));
        
        // Ato 4
        scenes.Add(new SceneInfo("ato4_inicio", "Ato 4 - O Momento Final", "Ato 4"));
        scenes.Add(new SceneInfo("final_liberdade", "Final 1: Liberdade Total", "Finais"));
        scenes.Add(new SceneInfo("final_redencao", "Final 2: Amor Transcendente", "Finais"));
        scenes.Add(new SceneInfo("final_diplomacia", "Final 3: Diplomacia Cósmica", "Finais"));
        scenes.Add(new SceneInfo("final_sacrificio", "Final 4: Sacrifício Heroico", "Finais"));
        
        return scenes;
    }

    public string[] GetAllSceneLabels()
    {
        return new List<string>(storyScenes.Keys).ToArray();
    }

}

[System.Serializable]
public class SceneInfo
{
    public string label;
    public string displayName;
    public string act;
    
    public SceneInfo(string label, string displayName, string act)
    {
        this.label = label;
        this.displayName = displayName;
        this.act = act;
    }
}
