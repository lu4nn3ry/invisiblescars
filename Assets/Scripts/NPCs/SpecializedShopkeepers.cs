using UnityEngine;
using InvisibleScars.AI;

namespace InvisibleScars.NPCs
{
    /// <summary>
    /// Ferreiro - Vende armas
    /// </summary>
    public class BlacksmithNPC : NPCShopkeeper
    {
        [Header("Blacksmith Specific")]
        public bool hasForge = true;
        public ParticleSystem sparksParticle;
        public AudioSource hammeringSound;

        private Transform anvil;
        private Transform forge;
        private float hammerTimer;

        protected override void Awake()
        {
            // Configurações padrão do ferreiro
            npcName = GenerateBlacksmithName();
            shopType = ShopType.Weapons;
            personality = GetRandomPersonality();
            primaryColor = new Color(0.4f, 0.3f, 0.25f); // Marrom escuro (avental de couro)
            secondaryColor = new Color(0.2f, 0.2f, 0.2f); // Preto (fuligem)
            stockSize = 10;

            base.Awake();
        }

        protected override void CreateDefaultModel()
        {
            base.CreateDefaultModel();

            // Adiciona bigode/barba
            Transform beard = GameObject.CreatePrimitive(PrimitiveType.Cube).transform;
            beard.name = "Beard";
            beard.SetParent(head);
            beard.localPosition = new Vector3(0, -0.3f, 0.2f);
            beard.localScale = new Vector3(0.4f, 0.3f, 0.2f);
            ApplyMaterial(beard.gameObject, new Color(0.2f, 0.15f, 0.1f));
            Destroy(beard.GetComponent<Collider>());

            // Avental de ferreiro
            Transform apron = GameObject.CreatePrimitive(PrimitiveType.Cube).transform;
            apron.name = "Apron";
            apron.SetParent(body);
            apron.localPosition = new Vector3(0, -0.2f, 0.35f);
            apron.localScale = new Vector3(1.2f, 1.5f, 0.1f);
            ApplyMaterial(apron.gameObject, primaryColor);
            Destroy(apron.GetComponent<Collider>());

            // Bigorna
            if (hasForge)
            {
                CreateForgeSetup();
            }
        }

        private void CreateForgeSetup()
        {
            // Bigorna
            anvil = GameObject.CreatePrimitive(PrimitiveType.Cube).transform;
            anvil.name = "Anvil";
            anvil.SetParent(transform);
            anvil.localPosition = new Vector3(1.5f, 0.4f, 0);
            anvil.localScale = new Vector3(0.8f, 0.8f, 0.5f);
            ApplyMaterial(anvil.gameObject, new Color(0.3f, 0.3f, 0.35f));
            Destroy(anvil.GetComponent<Collider>());

            // Base da bigorna
            Transform anvilBase = GameObject.CreatePrimitive(PrimitiveType.Cube).transform;
            anvilBase.name = "AnvilBase";
            anvilBase.SetParent(anvil);
            anvilBase.localPosition = new Vector3(0, -0.7f, 0);
            anvilBase.localScale = new Vector3(0.8f, 0.5f, 0.8f);
            ApplyMaterial(anvilBase.gameObject, new Color(0.35f, 0.25f, 0.15f));
            Destroy(anvilBase.GetComponent<Collider>());

            // Forja
            forge = GameObject.CreatePrimitive(PrimitiveType.Cube).transform;
            forge.name = "Forge";
            forge.SetParent(transform);
            forge.localPosition = new Vector3(-1.5f, 0.5f, 0);
            forge.localScale = new Vector3(1.2f, 1f, 1f);
            ApplyMaterial(forge.gameObject, new Color(0.3f, 0.2f, 0.15f));
            Destroy(forge.GetComponent<Collider>());

            // Luz do fogo
            GameObject fireLightObj = new GameObject("FireLight");
            fireLightObj.transform.SetParent(forge);
            fireLightObj.transform.localPosition = new Vector3(0, 0.8f, 0);
            Light fireLight = fireLightObj.AddComponent<Light>();
            fireLight.type = LightType.Point;
            fireLight.color = new Color(1f, 0.5f, 0.2f);
            fireLight.intensity = 2f;
            fireLight.range = 4f;
        }

        protected override void Update()
        {
            base.Update();

            // Animação de marteladas
            if (hasForge && anvil != null)
            {
                hammerTimer += Time.deltaTime;
                if (hammerTimer > 2f)
                {
                    hammerTimer = 0;
                    // Aqui poderia tocar som e partículas
                }
            }
        }

        private string GenerateBlacksmithName()
        {
            string[] firstNames = { "Garrick", "Thorn", "Bjorn", "Magnus", "Roderick", "Ingvar", "Harald", "Erik" };
            string[] titles = { "o Forjador", "Martelo de Ferro", "o Ferreiro", "Mãos de Aço", "o Fundidor" };
            
            return $"{firstNames[Random.Range(0, firstNames.Length)]} {titles[Random.Range(0, titles.Length)]}";
        }

        private NPCPersonality GetRandomPersonality()
        {
            // Ferreiros tendem a ser mais sérios
            NPCPersonality[] common = { NPCPersonality.Grumpy, NPCPersonality.Boastful, NPCPersonality.Wise, NPCPersonality.Friendly };
            return common[Random.Range(0, common.Length)];
        }

        protected override string GetFallbackDialogue(NPCInteraction interaction)
        {
            return interaction switch
            {
                NPCInteraction.Greeting => personality switch
                {
                    NPCPersonality.Grumpy => "Hmpf. Se veio comprar armas, veio ao lugar certo. Se veio conversar, vá embora.",
                    NPCPersonality.Boastful => "Ah! Um guerreiro em busca de uma arma digna! Minhas lâminas são as melhores!",
                    _ => "Bem-vindo à forja! Procura algo para cortar inimigos?"
                },
                NPCInteraction.Browsing => "Cada lâmina aqui foi forjada com suor e fogo. Escolha com sabedoria.",
                NPCInteraction.Buying => "Uma boa escolha! Essa lâmina vai te servir bem em batalha.",
                NPCInteraction.Gossip => "Ouvi que guardas encontraram pegadas estranhas perto das minas...",
                NPCInteraction.Quest => "Se conseguir minério de qualidade, posso forjar algo especial para você.",
                _ => base.GetFallbackDialogue(interaction)
            };
        }
    }

    /// <summary>
    /// Armeiro - Vende armaduras e escudos
    /// </summary>
    public class ArmorerNPC : NPCShopkeeper
    {
        [Header("Armorer Specific")]
        public bool hasDisplayArmor = true;

        private Transform displayArmor;

        protected override void Awake()
        {
            npcName = GenerateArmorerName();
            shopType = ShopType.Armor;
            personality = GetRandomPersonality();
            primaryColor = new Color(0.5f, 0.5f, 0.55f); // Cinza metálico
            secondaryColor = new Color(0.6f, 0.5f, 0.4f); // Couro
            stockSize = 12;

            base.Awake();
        }

        protected override void CreateDefaultModel()
        {
            base.CreateDefaultModel();

            // Cria armadura de exibição
            if (hasDisplayArmor)
            {
                CreateDisplayArmor();
            }
        }

        private void CreateDisplayArmor()
        {
            displayArmor = new GameObject("DisplayArmor").transform;
            displayArmor.SetParent(transform);
            displayArmor.localPosition = new Vector3(2f, 0, 0);

            // Manequim
            Transform mannequin = GameObject.CreatePrimitive(PrimitiveType.Capsule).transform;
            mannequin.name = "Mannequin";
            mannequin.SetParent(displayArmor);
            mannequin.localPosition = new Vector3(0, 1, 0);
            mannequin.localScale = new Vector3(0.5f, 0.8f, 0.3f);
            ApplyMaterial(mannequin.gameObject, new Color(0.3f, 0.25f, 0.2f));
            Destroy(mannequin.GetComponent<Collider>());

            // Armadura no manequim
            Transform armorDisplay = GameObject.CreatePrimitive(PrimitiveType.Cube).transform;
            armorDisplay.name = "ArmorChest";
            armorDisplay.SetParent(displayArmor);
            armorDisplay.localPosition = new Vector3(0, 1.2f, 0);
            armorDisplay.localScale = new Vector3(0.6f, 0.7f, 0.35f);
            ApplyMaterial(armorDisplay.gameObject, new Color(0.6f, 0.6f, 0.65f));
            Destroy(armorDisplay.GetComponent<Collider>());

            // Elmo
            Transform helmetDisplay = GameObject.CreatePrimitive(PrimitiveType.Sphere).transform;
            helmetDisplay.name = "HelmetDisplay";
            helmetDisplay.SetParent(displayArmor);
            helmetDisplay.localPosition = new Vector3(0, 2f, 0);
            helmetDisplay.localScale = new Vector3(0.4f, 0.45f, 0.4f);
            ApplyMaterial(helmetDisplay.gameObject, primaryColor);
            Destroy(helmetDisplay.GetComponent<Collider>());
        }

        private string GenerateArmorerName()
        {
            string[] firstNames = { "Wilhelm", "Conrad", "Heinrich", "Otto", "Friedrich", "Aldric", "Bertram" };
            string[] titles = { "o Armeiro", "Escudo de Aço", "o Protetor", "o Blindado" };
            
            return $"{firstNames[Random.Range(0, firstNames.Length)]} {titles[Random.Range(0, titles.Length)]}";
        }

        private NPCPersonality GetRandomPersonality()
        {
            NPCPersonality[] common = { NPCPersonality.Wise, NPCPersonality.Boastful, NPCPersonality.Friendly };
            return common[Random.Range(0, common.Length)];
        }

        protected override string GetFallbackDialogue(NPCInteraction interaction)
        {
            return interaction switch
            {
                NPCInteraction.Greeting => "Procura proteção? Minhas armaduras já salvaram muitas vidas!",
                NPCInteraction.Browsing => "Uma boa armadura é a diferença entre voltar para casa ou virar comida de monstro.",
                NPCInteraction.Buying => "Vista-a com orgulho! Que ela te proteja em todas as batalhas!",
                NPCInteraction.Gossip => "Soldados da guarda estão encomendando muita armadura... algo está por vir.",
                NPCInteraction.Quest => "Se encontrar placas de metal de qualidade, traga-me. Pago bem!",
                _ => base.GetFallbackDialogue(interaction)
            };
        }
    }

    /// <summary>
    /// Alfaiate - Vende roupas
    /// </summary>
    public class TailorNPC : NPCShopkeeper
    {
        [Header("Tailor Specific")]
        public bool hasClothDisplay = true;

        protected override void Awake()
        {
            npcName = GenerateTailorName();
            shopType = ShopType.Clothing;
            personality = GetRandomPersonality();
            primaryColor = new Color(0.7f, 0.5f, 0.7f); // Roxo suave
            secondaryColor = new Color(0.9f, 0.85f, 0.7f); // Creme
            stockSize = 15;

            base.Awake();
        }

        protected override void CreateDefaultModel()
        {
            base.CreateDefaultModel();

            // Óculos
            Transform glasses = GameObject.CreatePrimitive(PrimitiveType.Cube).transform;
            glasses.name = "Glasses";
            glasses.SetParent(head);
            glasses.localPosition = new Vector3(0, 0.05f, 0.25f);
            glasses.localScale = new Vector3(0.5f, 0.1f, 0.05f);
            ApplyMaterial(glasses.gameObject, new Color(0.2f, 0.2f, 0.2f));
            Destroy(glasses.GetComponent<Collider>());

            // Fita métrica no pescoço
            Transform tape = GameObject.CreatePrimitive(PrimitiveType.Cube).transform;
            tape.name = "MeasuringTape";
            tape.SetParent(body);
            tape.localPosition = new Vector3(0, 0.5f, 0.3f);
            tape.localScale = new Vector3(0.6f, 0.05f, 0.02f);
            tape.localRotation = Quaternion.Euler(0, 0, 20);
            ApplyMaterial(tape.gameObject, new Color(1f, 0.9f, 0.3f));
            Destroy(tape.GetComponent<Collider>());
        }

        private string GenerateTailorName()
        {
            string[] firstNames = { "Madame Celeste", "Monsieur Pierre", "Lady Eleanor", "Master Fabian", "Dona Rosa", "Sir Reginald" };
            string[] titles = { "", "o Elegante", "das Sedas", "dos Tecidos Finos", "" };
            
            string name = firstNames[Random.Range(0, firstNames.Length)];
            string title = titles[Random.Range(0, titles.Length)];
            return string.IsNullOrEmpty(title) ? name : $"{name} {title}";
        }

        private NPCPersonality GetRandomPersonality()
        {
            NPCPersonality[] common = { NPCPersonality.Cheerful, NPCPersonality.Friendly, NPCPersonality.Boastful, NPCPersonality.Shy };
            return common[Random.Range(0, common.Length)];
        }

        protected override string GetFallbackDialogue(NPCInteraction interaction)
        {
            return interaction switch
            {
                NPCInteraction.Greeting => "Oh, que maravilha! Um cliente! Deixe-me ver suas medidas...",
                NPCInteraction.Browsing => "Temos sedas de Liyue, algodão de Mondstadt, lã das montanhas!",
                NPCInteraction.Buying => "Perfeito! Você vai ficar fabuloso com isso!",
                NPCInteraction.Gossip => "A condessa vai dar um baile! Todos querem vestidos novos!",
                NPCInteraction.Quest => "Se encontrar tecidos exóticos em suas viagens, traga-me!",
                _ => base.GetFallbackDialogue(interaction)
            };
        }
    }

    /// <summary>
    /// Alquimista - Vende poções e itens de cura
    /// </summary>
    public class AlchemistNPC : NPCShopkeeper
    {
        [Header("Alchemist Specific")]
        public bool hasLab = true;

        private Transform cauldron;
        private Light bubbleLight;

        protected override void Awake()
        {
            npcName = GenerateAlchemistName();
            shopType = ShopType.Potions;
            personality = GetRandomPersonality();
            primaryColor = new Color(0.3f, 0.4f, 0.5f); // Azul escuro (robe)
            secondaryColor = new Color(0.6f, 0.3f, 0.6f); // Roxo
            stockSize = 20;

            base.Awake();
        }

        protected override void CreateDefaultModel()
        {
            base.CreateDefaultModel();

            // Chapéu pontudo
            Transform hat = GameObject.CreatePrimitive(PrimitiveType.Cylinder).transform;
            hat.name = "WizardHat";
            hat.SetParent(head);
            hat.localPosition = new Vector3(0, 0.6f, 0);
            hat.localScale = new Vector3(0.6f, 0.5f, 0.6f);
            ApplyMaterial(hat.gameObject, primaryColor);
            Destroy(hat.GetComponent<Collider>());

            // Ponta do chapéu
            Transform hatTip = GameObject.CreatePrimitive(PrimitiveType.Cylinder).transform;
            hatTip.name = "HatTip";
            hatTip.SetParent(hat);
            hatTip.localPosition = new Vector3(0, 0.8f, 0);
            hatTip.localScale = new Vector3(0.3f, 0.6f, 0.3f);
            ApplyMaterial(hatTip.gameObject, primaryColor);
            Destroy(hatTip.GetComponent<Collider>());

            // Robe longo
            Transform robe = GameObject.CreatePrimitive(PrimitiveType.Capsule).transform;
            robe.name = "Robe";
            robe.SetParent(body);
            robe.localPosition = new Vector3(0, -0.8f, 0);
            robe.localScale = new Vector3(1.3f, 0.6f, 1f);
            ApplyMaterial(robe.gameObject, primaryColor);
            Destroy(robe.GetComponent<Collider>());

            // Caldeirão
            if (hasLab)
            {
                CreateLabSetup();
            }
        }

        private void CreateLabSetup()
        {
            // Caldeirão
            cauldron = GameObject.CreatePrimitive(PrimitiveType.Sphere).transform;
            cauldron.name = "Cauldron";
            cauldron.SetParent(transform);
            cauldron.localPosition = new Vector3(1.5f, 0.4f, 0);
            cauldron.localScale = new Vector3(1f, 0.6f, 1f);
            ApplyMaterial(cauldron.gameObject, new Color(0.15f, 0.15f, 0.15f));
            Destroy(cauldron.GetComponent<Collider>());

            // Luz borbulhante
            GameObject lightObj = new GameObject("BubbleLight");
            lightObj.transform.SetParent(cauldron);
            lightObj.transform.localPosition = new Vector3(0, 0.4f, 0);
            bubbleLight = lightObj.AddComponent<Light>();
            bubbleLight.type = LightType.Point;
            bubbleLight.color = new Color(0.3f, 1f, 0.5f); // Verde brilhante
            bubbleLight.intensity = 1.5f;
            bubbleLight.range = 3f;

            // Prateleira com frascos
            Transform shelf = GameObject.CreatePrimitive(PrimitiveType.Cube).transform;
            shelf.name = "PotionShelf";
            shelf.SetParent(transform);
            shelf.localPosition = new Vector3(-1.5f, 1.5f, -0.5f);
            shelf.localScale = new Vector3(2f, 0.1f, 0.5f);
            ApplyMaterial(shelf.gameObject, new Color(0.4f, 0.3f, 0.2f));
            Destroy(shelf.GetComponent<Collider>());

            // Alguns frascos na prateleira
            Color[] potionColors = { Color.red, Color.blue, Color.green, Color.yellow };
            for (int i = 0; i < 4; i++)
            {
                Transform potion = GameObject.CreatePrimitive(PrimitiveType.Capsule).transform;
                potion.name = $"Potion_{i}";
                potion.SetParent(shelf);
                potion.localPosition = new Vector3(-0.6f + i * 0.4f, 0.3f, 0);
                potion.localScale = new Vector3(0.15f, 0.25f, 0.15f);
                ApplyMaterial(potion.gameObject, potionColors[i]);
                Destroy(potion.GetComponent<Collider>());
            }
        }

        protected override void Update()
        {
            base.Update();

            // Luz pulsante do caldeirão
            if (bubbleLight != null)
            {
                bubbleLight.intensity = 1.2f + Mathf.Sin(Time.time * 3f) * 0.5f;
                bubbleLight.color = Color.Lerp(
                    new Color(0.3f, 1f, 0.5f),
                    new Color(0.5f, 0.3f, 1f),
                    (Mathf.Sin(Time.time * 0.5f) + 1f) * 0.5f
                );
            }
        }

        private string GenerateAlchemistName()
        {
            string[] firstNames = { "Merlin", "Morgana", "Elara", "Thaddeus", "Seraphina", "Aldous", "Beatrix" };
            string[] titles = { "o Sábio", "a Mística", "o Alquimista", "das Poções", "o Curandeiro" };
            
            return $"{firstNames[Random.Range(0, firstNames.Length)]} {titles[Random.Range(0, titles.Length)]}";
        }

        private NPCPersonality GetRandomPersonality()
        {
            NPCPersonality[] common = { NPCPersonality.Mysterious, NPCPersonality.Wise, NPCPersonality.Cheerful };
            return common[Random.Range(0, common.Length)];
        }

        protected override string GetFallbackDialogue(NPCInteraction interaction)
        {
            return interaction switch
            {
                NPCInteraction.Greeting => "Ah... As estrelas previam sua chegada. Entre, viajante...",
                NPCInteraction.Browsing => "Cada poção aqui contém segredos da natureza e da magia...",
                NPCInteraction.Buying => "Use com sabedoria. A linha entre cura e veneno é tênue...",
                NPCInteraction.Gossip => "Senti uma perturbação no éter... algo grande está por vir.",
                NPCInteraction.Quest => "Preciso de ingredientes raros. Ervas da floresta proibida...",
                _ => base.GetFallbackDialogue(interaction)
            };
        }
    }

    /// <summary>
    /// Informante - Vende pistas e informações
    /// </summary>
    public class InformantNPC : NPCShopkeeper
    {
        [Header("Informant Specific")]
        public bool isHooded = true;

        protected override void Awake()
        {
            npcName = GenerateInformantName();
            shopType = ShopType.Clues;
            personality = NPCPersonality.Mysterious;
            primaryColor = new Color(0.2f, 0.2f, 0.25f); // Preto
            secondaryColor = new Color(0.3f, 0.25f, 0.2f); // Marrom escuro
            stockSize = 10;
            priceModifier = 1.5f; // Informações são caras

            base.Awake();
        }

        protected override void CreateDefaultModel()
        {
            base.CreateDefaultModel();

            // Capuz grande
            if (isHooded)
            {
                Transform hood = GameObject.CreatePrimitive(PrimitiveType.Sphere).transform;
                hood.name = "Hood";
                hood.SetParent(head);
                hood.localPosition = new Vector3(0, 0.1f, -0.1f);
                hood.localScale = new Vector3(1.3f, 1.2f, 1.1f);
                ApplyMaterial(hood.gameObject, primaryColor);
                Destroy(hood.GetComponent<Collider>());

                // Escurece o rosto
                Transform shadow = GameObject.CreatePrimitive(PrimitiveType.Sphere).transform;
                shadow.name = "FaceShadow";
                shadow.SetParent(head);
                shadow.localPosition = new Vector3(0, 0, 0.1f);
                shadow.localScale = new Vector3(0.5f, 0.4f, 0.3f);
                ApplyMaterial(shadow.gameObject, new Color(0.05f, 0.05f, 0.05f));
                Destroy(shadow.GetComponent<Collider>());
            }

            // Capa longa
            Transform cloak = GameObject.CreatePrimitive(PrimitiveType.Cube).transform;
            cloak.name = "Cloak";
            cloak.SetParent(body);
            cloak.localPosition = new Vector3(0, -0.2f, -0.2f);
            cloak.localScale = new Vector3(1.5f, 2f, 0.8f);
            ApplyMaterial(cloak.gameObject, primaryColor);
            Destroy(cloak.GetComponent<Collider>());

            // Luz mais fraca e misteriosa
            if (shopLight != null)
            {
                shopLight.intensity = 0.8f;
                shopLight.color = new Color(0.3f, 0.4f, 0.6f);
            }
        }

        private string GenerateInformantName()
        {
            string[] names = { "O Sussurrador", "Sombra", "O Olho que Vê", "A Voz nas Trevas", "O Corvo", "Véu Negro", "O Anônimo" };
            return names[Random.Range(0, names.Length)];
        }

        protected override string GetFallbackDialogue(NPCInteraction interaction)
        {
            return interaction switch
            {
                NPCInteraction.Greeting => "Psst... Procura informação? Veio ao lugar certo... por um preço.",
                NPCInteraction.Browsing => "Segredos, mapas, nomes... tudo tem seu valor.",
                NPCInteraction.Buying => "Uma informação sábia. Use-a antes que outros descubram.",
                NPCInteraction.Gossip => "Há ouvidos nas paredes... e olhos nas sombras. Cuidado com quem confia.",
                NPCInteraction.Quest => "Preciso de olhos e ouvidos em certos lugares... interessado?",
                NPCInteraction.NoMoney => "Informação não é grátis, amigo. Volte quando tiver moedas.",
                _ => base.GetFallbackDialogue(interaction)
            };
        }
    }
}
