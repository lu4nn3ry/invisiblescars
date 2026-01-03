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
                new StoryDialogue { speaker = "Narrador", text = "O som de um violão ecoa pelos corredores vazios da escola ao entardecer.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = "Mia está sentada em uma sala de música abandonada, dedilhando uma melodia simples que ela compôs para Fernando.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = "A luz alaranjada do sol poente atravessa as janelas empoeiradas, iluminando partículas de poeira que dançam no ar.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = "Fernando entra na sala, carregando uma pilha de livros de biologia e um caderno cheio de anotações.", isNarrator = true, sprite = "fernando normal" },
                new StoryDialogue { speaker = "Fernando", text = "Você tá tocando aquela música de novo. Não cansa dela não?", color = "#00BFFF", sprite = "fernando normal" },
                new StoryDialogue { speaker = "Mia", text = "É pra você. Como eu poderia cansar?", color = "#8A2BE2", sprite = "mia normal" },
                new StoryDialogue { speaker = "Narrador", text = "Ele ri, mas o som é cortado por um silêncio estranho. Mia sente um arrepio, como se já tivesse vivido essa cena antes.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = "Ela olha para Fernando, e por um instante, o rosto dele parece tremeluzir — não é uma ilusão de luz, mas algo mais profundo, como uma memória que não encaixa.", isNarrator = true },
            },
            choices = new List<StoryChoiceEntry>
            {
                new StoryChoiceEntry { text = "Perguntar se ele tá bem.", nextLabel = "cena1_mia_choice1", statEffect = "relationship", statChange = 1 },
                new StoryChoiceEntry { text = "Ignorar a sensação e continuar tocando.", nextLabel = "cena1_mia_choice2", statEffect = "freedom", statChange = -1 },
                new StoryChoiceEntry { text = "Dizer que sentiu algo estranho.", nextLabel = "cena1_mia_choice3", statEffect = "resistance", statChange = 1 }
            }
        };

        // Resposta Choice 1 - Mia
        storyScenes["cena1_mia_choice1"] = new StoryDataEntry
        {
            label = "cena1_mia_choice1",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Mia", text = "Você tá bem? Parece... distante.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Fernando", text = "Eu? Tô ótimo. Só cansado, acho. Esses livros não se leem sozinhos.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Narrador", text = "Ele desvia o olhar, e Mia nota que suas mãos tremem ligeiramente ao ajustar os livros.", isNarrator = true }
            },
            nextLabel = "cena2_intro"
        };

        // Resposta Choice 2 - Mia
        storyScenes["cena1_mia_choice2"] = new StoryDataEntry
        {
            label = "cena1_mia_choice2",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Mia", text = "Só estou tentando aperfeiçoar a melodia.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = "Mia foca no violão, mas a sensação incômoda continua. Algo não está certo.", isNarrator = true }
            },
            nextLabel = "cena2_intro"
        };

        // Resposta Choice 3 - Mia
        storyScenes["cena1_mia_choice3"] = new StoryDataEntry
        {
            label = "cena1_mia_choice3",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Mia", text = "É estranho... Parece que já vivemos isso antes.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Fernando", text = "Ah, déjà-vu? Acontece. Deve ser o cansaço.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Narrador", text = "Mas Mia sente que é mais do que isso. Muito mais.", isNarrator = true }
            },
            nextLabel = "cena2_intro"
        };

        // CENA 1 - O Começo Silencioso (Perspectiva Fernando)
        storyScenes["cena1_fernando"] = new StoryDataEntry
        {
            label = "cena1_fernando",
            background = "bg sunset_music_room",
            music = "bg_music_room",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = "O som de um violão ecoa pelos corredores vazios da escola ao entardecer.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = "Fernando está sentado em uma sala de música abandonada, dedilhando uma melodia simples que ele compôs para Mia.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = "A luz alaranjada do sol poente atravessa as janelas empoeiradas, iluminando partículas de poeira que dançam no ar.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = "Mia entra na sala, carregando uma pilha de livros de biologia e um caderno cheio de anotações.", isNarrator = true, sprite = "mia normal" },
                new StoryDialogue { speaker = "Mia", text = "Você tá tocando aquela música de novo. Não cansa dela não?", color = "#8A2BE2", sprite = "mia normal" },
                new StoryDialogue { speaker = "Fernando", text = "É pra você. Como eu poderia cansar?", color = "#00BFFF", sprite = "fernando normal" },
                new StoryDialogue { speaker = "Narrador", text = "Ela ri, mas o som é cortado por um silêncio estranho. Fernando sente um arrepio, como se já tivesse vivido essa cena antes.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = "Ele olha para Mia, e por um instante, o rosto dela parece tremeluzir — não é uma ilusão de luz, mas algo mais profundo, como uma memória que não encaixa.", isNarrator = true },
            },
            choices = new List<StoryChoiceEntry>
            {
                new StoryChoiceEntry { text = "Perguntar se ela tá bem.", nextLabel = "cena1_fernando_choice1", statEffect = "relationship", statChange = 1 },
                new StoryChoiceEntry { text = "Ignorar a sensação e continuar tocando.", nextLabel = "cena1_fernando_choice2", statEffect = "freedom", statChange = -1 },
                new StoryChoiceEntry { text = "Dizer que sentiu algo estranho.", nextLabel = "cena1_fernando_choice3", statEffect = "resistance", statChange = 1 }
            }
        };

        // Respostas Fernando
        storyScenes["cena1_fernando_choice1"] = new StoryDataEntry
        {
            label = "cena1_fernando_choice1",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Fernando", text = "Você tá bem? Parece... distante.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Mia", text = "Eu? Tô ótima. Só cansada, acho. Esses livros não se leem sozinhos.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = "Ela desvia o olhar, e Fernando nota que suas mãos tremem ligeiramente ao ajustar os livros.", isNarrator = true }
            },
            nextLabel = "cena2_intro"
        };

        storyScenes["cena1_fernando_choice2"] = new StoryDataEntry
        {
            label = "cena1_fernando_choice2",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Fernando", text = "Só estou tentando aperfeiçoar a melodia.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Narrador", text = "Fernando foca no violão, mas a sensação incômoda continua. Ele é matemático, acostumado a padrões, e isso o incomoda profundamente.", isNarrator = true }
            },
            nextLabel = "cena2_intro"
        };

        storyScenes["cena1_fernando_choice3"] = new StoryDataEntry
        {
            label = "cena1_fernando_choice3",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Fernando", text = "É estranho... Parece que já vivemos isso antes.", color = "#00BFFF" },
                new StoryDialogue { speaker = "Mia", text = "Ah, déjà-vu? Acontece. Deve ser o cansaço.", color = "#8A2BE2" },
                new StoryDialogue { speaker = "Narrador", text = "Fernando sabe que não é só déjà-vu. Há um padrão aqui. Ele só precisa descobrir qual.", isNarrator = true }
            },
            nextLabel = "cena2_intro"
        };

        // CENA 2 - O Primeiro "Erro"
        storyScenes["cena2_intro"] = new StoryDataEntry
        {
            label = "cena2_intro",
            background = "bg school_yard_evening",
            music = "bg_school_yard",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = "Mais tarde, os dois caminham pelo pátio da escola.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = "O céu está tingido de roxo e laranja, mas há uma quietude anormal — nenhum som de pássaros, nenhum vento.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = "Há um vazio no ar, como se ela estivesse ali fisicamente, mas não de verdade.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = "De repente, um sussurro — baixo, quase inaudível, como uma voz feminina distante:", isNarrator = true },
                new StoryDialogue { speaker = "???", text = "Sempre ao seu lado... mas você me vê?", color = "#FF1493" },
            },
            choices = new List<StoryChoiceEntry>
            {
                new StoryChoiceEntry { text = "Insistir que ouviu algo e pedir atenção.", nextLabel = "cena2_choice1", statEffect = "resistance", statChange = 1 },
                new StoryChoiceEntry { text = "Anotar o momento mentalmente.", nextLabel = "cena2_choice2", statEffect = "resistance", statChange = 2 },
                new StoryChoiceEntry { text = "Deixar pra lá e seguir andando.", nextLabel = "cena2_choice3", statEffect = "freedom", statChange = -2 }
            }
        };

        storyScenes["cena2_choice1"] = new StoryDataEntry
        {
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = "Você insiste que há algo errado. Seu parceiro olha ao redor, preocupado.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = "Por um momento, ambos sentem a mesma coisa: estão sendo observados.", isNarrator = true }
            },
            nextLabel = "cena3_intro"
        };

        storyScenes["cena2_choice2"] = new StoryDataEntry
        {
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = "Você grava cada detalhe na memória. Hora, local, sensação. Está construindo um padrão.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = "Isso será útil. Você sente isso no fundo da alma.", isNarrator = true }
            },
            nextLabel = "cena3_intro"
        };

        storyScenes["cena2_choice3"] = new StoryDataEntry
        {
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = "Você decide ignorar. Talvez seja só cansaço mesmo.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = "Mas a sensação de vazio não desaparece. Algo observa vocês das sombras.", isNarrator = true }
            },
            nextLabel = "cena3_intro"
        };

        // CENA 3 - O Reflexo no Vidro
        storyScenes["cena3_intro"] = new StoryDataEntry
        {
            label = "cena3_intro",
            background = "bg courtyard",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = "Os dois chegam ao corredor principal da escola. As luzes fluorescentes piscam ocasionalmente.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = "Você para diante de uma janela e vê seu reflexo ao lado do seu parceiro.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = "Mas, por um segundo, há uma terceira figura — uma mulher de cabelos longos, olhos brilhantes e um sorriso enigmático.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = "Ela está flutuando entre vocês dois. Você pisca, e ela desaparece.", isNarrator = true, sprite = "ellysa" }
            },
            choices = new List<StoryChoiceEntry>
            {
                new StoryChoiceEntry { text = "Contar sobre o reflexo.", nextLabel = "cena3_choice1", statEffect = "relationship", statChange = 2 },
                new StoryChoiceEntry { text = "Ficar em silêncio e observar.", nextLabel = "cena3_choice2", statEffect = "resistance", statChange = 1 },
                new StoryChoiceEntry { text = "Mudar de assunto rapidamente.", nextLabel = "cena3_choice3", statEffect = "freedom", statChange = -1 }
            }
        };

        storyScenes["cena3_choice1"] = new StoryDataEntry
        {
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = "Você conta sobre o reflexo. Seu parceiro te olha com preocupação.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = "'Deve ser o cansaço', dizem. Mas o tom é forçado. Vocês dois sabem que há algo mais.", isNarrator = true }
            },
            nextLabel = "cena4_intro"
        };

        storyScenes["cena3_choice2"] = new StoryDataEntry
        {
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = "Você decide observar em silêncio. Coletar evidências. Entender o padrão.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = "A figura no reflexo... ela parecia familiar. Muito familiar.", isNarrator = true }
            },
            nextLabel = "cena4_intro"
        };

        storyScenes["cena3_choice3"] = new StoryDataEntry
        {
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = "Você muda de assunto rapidamente, tentando esquecer o que viu.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = "Mas a imagem da mulher não sai da sua cabeça. Quem é ela?", isNarrator = true }
            },
            nextLabel = "cena4_intro"
        };

        // CENA 4 - O Primeiro Loop
        storyScenes["cena4_intro"] = new StoryDataEntry
        {
            label = "cena4_intro",
            background = "bg fernando_room_night",
            music = "bg_night_room",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = "A noite cai. Você está no seu quarto, tentando estudar.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = "Mas a sensação de 'algo errado' não sai da cabeça.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = "De repente, o relógio digital pisca e volta cinco minutos. 22:45 vira 22:40.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = "Seu coração acelera. Isso não é normal. Isso não é possível.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = "Uma luz suave surge no canto do quarto.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = "E então você a vê — a mulher do reflexo. Etérea, translúcida, com um sorriso perturbador.", isNarrator = true, sprite = "ellysa" },
                new StoryDialogue { speaker = "Ellysa", text = "Sempre ao seu lado...", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Narrador", text = "Ela desaparece antes que você possa reagir.", isNarrator = true }
            },
            choices = new List<StoryChoiceEntry>
            {
                new StoryChoiceEntry { text = "Tentar entender o padrão.", nextLabel = "cena4_choice1", statEffect = "resistance", statChange = 3 },
                new StoryChoiceEntry { text = "Ligar para seu parceiro.", nextLabel = "cena4_choice2", statEffect = "relationship", statChange = 2 },
                new StoryChoiceEntry { text = "Tentar dormir e esquecer.", nextLabel = "cena4_choice3", statEffect = "freedom", statChange = -3 }
            }
        };

        storyScenes["cena4_choice1"] = new StoryDataEntry
        {
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = "Você anota tudo freneticamente. Hora, local, sensações, padrões.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = "Há algo acontecendo. Algo além da compreensão normal. Mas você vai descobrir.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = "Você PRECISA descobrir.", isNarrator = true }
            },
            nextLabel = "ato1_final"
        };

        storyScenes["cena4_choice2"] = new StoryDataEntry
        {
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = "Você pega o telefone com mãos trêmulas e liga.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = "Vocês precisam conversar sobre isso. Sobre tudo. Juntos vocês vão entender.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = "Juntos vocês são mais fortes.", isNarrator = true }
            },
            nextLabel = "ato1_final"
        };

        storyScenes["cena4_choice3"] = new StoryDataEntry
        {
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = "Você decide que é só cansaço. Delírio. Estresse.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = "Vai dormir e esquecer tudo pela manhã.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = "Mas enquanto você fecha os olhos, ouve o sussurro uma última vez:", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = "Você já me perdeu uma vez. Vai me perder de novo?", color = "#FF1493" }
            },
            nextLabel = "ato1_final"
        };

        // Final do Ato 1
        storyScenes["ato1_final"] = new StoryDataEntry
        {
            label = "ato1_final",
            background = "bg sunset_music_room",
            dialogues = new List<StoryDialogue>
            {
                new StoryDialogue { speaker = "Narrador", text = "Tem algo errado. Não é só com você... é com vocês dois.", isNarrator = true },
                new StoryDialogue { speaker = "Narrador", text = "E essa mulher... Ellysa... quem é ela? O que ela quer?", isNarrator = true },
                new StoryDialogue { speaker = "Ellysa", text = "O ciclo está apenas começando... Novamente.", color = "#FF1493", sprite = "ellysa" },
                new StoryDialogue { speaker = "Narrador", text = "FIM DO ATO 1", isNarrator = true }
            },
            nextLabel = "end_act1"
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
