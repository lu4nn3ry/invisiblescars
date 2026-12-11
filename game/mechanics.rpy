# Invisible Scars - Sistema de Mecânicas
# Sistema avançado de mecânicas para o jogo

# === SISTEMA DE VARIÁVEIS PRINCIPAIS ===

# Medidores principais
default relationship_level = 0  # 0-100: força do relacionamento
default freedom_meter = 100     # 0-100: grau de liberdade dos personagens
default ellysa_intervention = 0 # 0-100: nível de intervenção de Ellysa
default resistance_level = 0    # 0-100: resistência às manipulações
default loop_count = 0          # Contador de loops temporais

# Medidores específicos do Ato 2
default collaboration_level = 0      # 0-100: cooperação entre Mia e Fernando
default ellysa_visibility = 0        # 0-100: quão visível Ellysa está
default resistance_pain = 0          # 0-100: dor física por resistir
default other_couples_knowledge = 0  # 0-100: conhecimento sobre outras vítimas

# Medidores específicos do Ato 3
default alliance_strength = 0        # 0-100: força das alianças com outros casais
default ellysa_memory_fragments = 0  # 0-20: fragmentos coletados da vida humana de Ellysa
default empathy_level = 0           # 0-100: capacidade de entender Ellysa
default global_impact = 0           # 0-100: impacto das ações no mundo mais amplo
default sacrifice_willingness = 0   # 0-100: disposição para sacrifício pessoal
default moral_weight = 0            # -100 a +100: peso moral das decisões
default reality_stability = 100     # 0-100: quão estável está a realidade
default entities_awareness = 0      # 0-4: quantas entidades sabem das ações

# Sistema de escolhas e histórico
default choice_history = []
default ellysa_interventions = []
default current_perspective = "mia"  # "mia", "fernando" ou "ellysa"
default exploration_x = 960
default exploration_depth = 0.66
default exploration_facing = 1
default exploration_walking = False
default exploration_left = False
default exploration_right = False
default exploration_up = False
default exploration_down = False
default exploration_touch_walk = 0.0
default exploration_target = None
default ato2_ending = ""
default ato3_route = ""              # "submissao", "rebeliao", "terceira_via"
default ato3_ending = ""

# Sistema de alianças com outros casais
default couple_relationships = {
    "ana_carlos": 0,      # Os Submissos Felizes
    "sarah_miguel": 0,    # Os Resistentes Antigos  
    "elena_joao": 0       # Os Perdidos
}

# Sistema de conquistas
default achievements = {
    "primeira_resistencia": False,
    "loop_master": False,
    "ellysa_aware": False,
    "collaboration_expert": False,
    "knowledge_seeker": False,
    "pain_endurer": False,
    "freedom_fighter": False,
    "relationship_master": False,
    # Conquistas do Ato 3
    "alliance_builder": False,
    "ellysa_historian": False,
    "empathy_master": False,
    "global_savior": False,
    "sacrifice_hero": False,
    "moral_compass": False,
    "reality_breaker": False,
    "entity_challenger": False
}

init python:
    # === FUNÇÕES DE MECÂNICAS ===

    def update_exploration_movement():
        """Move o avatar suavemente enquanto uma tecla direcional está pressionada."""
        global exploration_x, exploration_depth
        global exploration_facing, exploration_walking, exploration_touch_walk

        horizontal = int(exploration_right) - int(exploration_left)
        vertical = int(exploration_down) - int(exploration_up)

        if horizontal:
            exploration_x = max(
                120,
                min(config.screen_width - 120,
                    exploration_x + horizontal * config.screen_width * 0.55 * 0.03)
            )
            exploration_facing = 1 if horizontal > 0 else -1

        if vertical:
            exploration_depth = max(
                0.12,
                min(0.9, exploration_depth + vertical * 0.55 * 0.03)
            )

        if not horizontal and not vertical:
            exploration_touch_walk = max(0.0, exploration_touch_walk - 0.03)

        exploration_walking = bool(horizontal or vertical or exploration_touch_walk)

    def exploration_nudge(horizontal, vertical):
        """Passo curto dos controles de toque, com uma breve animação."""
        global exploration_x, exploration_depth, exploration_facing
        global exploration_walking, exploration_touch_walk

        exploration_x = max(
            120,
            min(config.screen_width - 120,
                exploration_x + horizontal * config.screen_width * 0.06)
        )
        exploration_depth = max(0.12, min(0.9, exploration_depth + vertical * 0.05))

        if horizontal:
            exploration_facing = 1 if horizontal > 0 else -1

        exploration_touch_walk = 0.24
        exploration_walking = True
    
    def add_choice_to_history(choice_name):
        """Adiciona uma escolha ao histórico"""
        choice_history.append(choice_name)
        return
    
    def ellysa_intervention_check():
        """Verifica se Ellysa deve intervir baseado nas estatísticas"""
        import random
        
        # Calcular probabilidade de intervenção
        base_chance = 20  # 20% base
        
        # Ajustar baseado no nível de resistência
        if resistance_level > 50:
            base_chance += 30
        elif resistance_level > 25:
            base_chance += 15
        
        # Ajustar baseado no medidor de liberdade
        if freedom_meter > 70:
            base_chance += 25
        elif freedom_meter < 30:
            base_chance -= 10
        
        # Ajustar baseado no relacionamento
        if relationship_level > 80:
            base_chance += 20  # Ellysa fica ciumenta
        
        return random.randint(1, 100) <= base_chance
    
    # === FUNÇÕES ESPECÍFICAS DO ATO 3 ===
    
    def add_memory_fragment(fragment_name):
        """Adiciona um fragmento de memória de Ellysa"""
        global ellysa_memory_fragments
        if ellysa_memory_fragments < 20:
            ellysa_memory_fragments += 1
            renpy.notify(f"Fragmento de memória descoberto: {fragment_name}")
    
    def update_alliance(couple_name, change):
        """Atualiza relacionamento com outros casais"""
        global couple_relationships, alliance_strength
        
        if couple_name in couple_relationships:
            couple_relationships[couple_name] = max(0, min(100, couple_relationships[couple_name] + change))
            
            # Recalcular força total das alianças
            alliance_strength = sum(couple_relationships.values()) // len(couple_relationships)
    
    def affect_reality_stability(change):
        """Afeta a estabilidade da realidade"""
        global reality_stability
        reality_stability = max(0, min(100, reality_stability + change))
        
        if reality_stability <= 20:
            renpy.notify("⚠️ A realidade está se fragmentando!")
        elif reality_stability <= 50:
            renpy.notify("⚠️ Distorções na realidade detectadas!")
    
    def increase_entities_awareness():
        """Aumenta o número de entidades cientes das ações"""
        global entities_awareness
        if entities_awareness < 4:
            entities_awareness += 1
            
            entity_names = ["Fortuna", "Harmony", "Destiny", "Serenity"]
            if entities_awareness <= len(entity_names):
                renpy.notify(f"⚠️ {entity_names[entities_awareness-1]} está ciente de suas ações!")
    
    def calculate_moral_impact(action_type, magnitude=1):
        """Calcula impacto moral de uma ação"""
        global moral_weight
        
        moral_values = {
            "save_innocent": 20,
            "sacrifice_self": 30,
            "help_others": 15,
            "betray_ally": -25,
            "prioritize_self": -10,
            "lie_for_good": -5,
            "harm_for_good": -15
        }
        
        if action_type in moral_values:
            moral_weight += moral_values[action_type] * magnitude
            moral_weight = max(-100, min(100, moral_weight))
    
    def determine_ato3_route():
        """Determina a rota do Ato 3 baseada no final do Ato 2"""
        global ato3_route
        
        if ato2_ending == "submissao":
            ato3_route = "vida_perfeita"
        elif ato2_ending == "rebeliao":
            ato3_route = "guerra_declarada"
        elif ato2_ending == "terceira_via":
            ato3_route = "investigacao_profunda"
        else:
            ato3_route = "investigacao_profunda"  # Default
        
        return ato3_route
    
    def calculate_ellysa_mood():
        """Calcula o humor atual de Ellysa baseado nas estatísticas"""
        if resistance_level > 70:
            return "angry"
        elif relationship_level > 80:
            return "jealous"
        elif freedom_meter < 30:
            return "satisfied"
        elif collaboration_level > 60:
            return "intrigued"
        else:
            return "neutral"
    
    def check_achievements():
        """Verifica e desbloqueia conquistas baseado no progresso"""
        global achievements
        
        # Primeira Resistência
        if resistance_level >= 10 and not achievements["primeira_resistencia"]:
            achievements["primeira_resistencia"] = True
            renpy.notify("🏆 Conquista desbloqueada: Primeira Resistência")
        
        # Mestre dos Loops
        if loop_count >= 3 and not achievements["loop_master"]:
            achievements["loop_master"] = True
            renpy.notify("🏆 Conquista desbloqueada: Mestre dos Loops")
        
        # Consciência de Ellysa
        if ellysa_visibility >= 50 and not achievements["ellysa_aware"]:
            achievements["ellysa_aware"] = True
            renpy.notify("🏆 Conquista desbloqueada: Consciência Divina")
        
        # Especialista em Colaboração
        if collaboration_level >= 80 and not achievements["collaboration_expert"]:
            achievements["collaboration_expert"] = True
            renpy.notify("🏆 Conquista desbloqueada: Especialista em Colaboração")
        
        # Buscador de Conhecimento
        if other_couples_knowledge >= 70 and not achievements["knowledge_seeker"]:
            achievements["knowledge_seeker"] = True
            renpy.notify("🏆 Conquista desbloqueada: Buscador de Conhecimento")
        
        # Resistente à Dor
        if resistance_pain >= 60 and resistance_level >= 50 and not achievements["pain_endurer"]:
            achievements["pain_endurer"] = True
            renpy.notify("🏆 Conquista desbloqueada: Resistente à Dor")
        
        # Lutador da Liberdade
        if freedom_meter >= 90 and not achievements["freedom_fighter"]:
            achievements["freedom_fighter"] = True
            renpy.notify("🏆 Conquista desbloqueada: Lutador da Liberdade")
        
        # Mestre do Relacionamento
        if relationship_level >= 90 and not achievements["relationship_master"]:
            achievements["relationship_master"] = True
            renpy.notify("🏆 Conquista desbloqueada: Mestre do Relacionamento")
        
        # === CONQUISTAS DO ATO 3 ===
        
        # Construtor de Alianças
        if alliance_strength >= 80 and not achievements["alliance_builder"]:
            achievements["alliance_builder"] = True
            renpy.notify("🏆 Conquista desbloqueada: Construtor de Alianças")
        
        # Historiador de Ellysa
        if ellysa_memory_fragments >= 15 and not achievements["ellysa_historian"]:
            achievements["ellysa_historian"] = True
            renpy.notify("🏆 Conquista desbloqueada: Historiador de Ellysa")
        
        # Mestre da Empatia
        if empathy_level >= 90 and not achievements["empathy_master"]:
            achievements["empathy_master"] = True
            renpy.notify("🏆 Conquista desbloqueada: Mestre da Empatia")
        
        # Salvador Global
        if global_impact >= 80 and not achievements["global_savior"]:
            achievements["global_savior"] = True
            renpy.notify("🏆 Conquista desbloqueada: Salvador Global")
        
        # Herói do Sacrifício
        if sacrifice_willingness >= 80 and not achievements["sacrifice_hero"]:
            achievements["sacrifice_hero"] = True
            renpy.notify("🏆 Conquista desbloqueada: Herói do Sacrifício")
        
        # Bússola Moral
        if moral_weight >= 80 and not achievements["moral_compass"]:
            achievements["moral_compass"] = True
            renpy.notify("🏆 Conquista desbloqueada: Bússola Moral")
        
        # Quebrador da Realidade
        if reality_stability <= 20 and not achievements["reality_breaker"]:
            achievements["reality_breaker"] = True
            renpy.notify("🏆 Conquista desbloqueada: Quebrador da Realidade")
        
        # Desafiador de Entidades
        if entities_awareness >= 3 and not achievements["entity_challenger"]:
            achievements["entity_challenger"] = True
            renpy.notify("🏆 Conquista desbloqueada: Desafiador de Entidades")
    
    def determine_ending():
        """Determina qual final o jogador verá baseado nas estatísticas do Ato 4"""
        
        # Final 1: Liberdade Total
        if resistance_level >= 80 and freedom_meter >= 80 and empathy_level < 40:
            return "ending_freedom_total"
        
        # Final 2: Amor Transcendente
        elif relationship_level >= 90 and collaboration_level >= 80 and empathy_level >= 80:
            return "ending_love_transcendent"
        
        # Final 3: Diplomacia Cósmica
        elif collaboration_level >= 70 and global_impact >= 70 and ato3_stance == "negociacao":
            return "ending_cosmic_diplomacy"
        
        # Final 4: Sacrifício Heroico
        elif sacrifice_willingness >= 80 and moral_weight >= 70 and global_impact >= 80:
            return "ending_heroic_sacrifice"
        
        # Final 5: Ciclo Renovado
        elif resistance_level < 40 and relationship_level >= 70 and global_impact < 30:
            return "ending_renewed_cycle"
        
        # Final 6: Revelação Cósmica
        elif ellysa_memory_fragments >= 18 and entities_awareness >= 3 and other_couples_knowledge >= 80:
            return "ending_cosmic_revelation"
        
        # Final 7: Amor Impossível
        elif resistance_level >= 70 and 40 <= relationship_level <= 70:
            return "ending_impossible_love"
        
        # Final padrão se nenhuma condição específica for atendida
        else:
            return "ending_balanced_resolution"
    
    def check_100_percent_completion():
        """Verifica se o jogador completou 100% do jogo"""
        completed_achievements = sum(1 for achievement in achievements.values() if achievement)
        total_achievements = len(achievements)
        
        conditions = [
            ellysa_memory_fragments >= 20,  # Todos os fragmentos coletados
            completed_achievements >= (total_achievements * 0.8),  # 80% das conquistas
            hasattr(persistent, 'completed_endings') and len(persistent.completed_endings) >= 5,  # 5+ finais vistos
            relationship_level + empathy_level + global_impact >= 200  # Alto engajamento geral
        ]
        
        return all(conditions)
    
    def unlock_ending(ending_name):
        """Registra um final como completado"""
        if not hasattr(persistent, 'completed_endings'):
            persistent.completed_endings = set()
        
        persistent.completed_endings.add(ending_name)
        persistent.total_playthroughs = getattr(persistent, 'total_playthroughs', 0) + 1

# === SISTEMA DE INTERVENÇÕES DE ELLYSA ===

label ellysa_random_intervention:
    """Sistema de intervenções aleatórias de Ellysa"""
    
    python:
        import random
        
        # Determinar tipo de intervenção baseado no humor de Ellysa
        ellysa_mood = calculate_ellysa_mood()
        
        intervention_types = []
        
        if ellysa_mood == "angry":
            intervention_types = ["time_loop", "memory_distortion", "pain_infliction"]
        elif ellysa_mood == "jealous":
            intervention_types = ["separation_attempt", "false_memory", "rival_creation"]
        elif ellysa_mood == "satisfied":
            intervention_types = ["gentle_guidance", "positive_manipulation"]
        elif ellysa_mood == "intrigued":
            intervention_types = ["test_situation", "puzzle_creation"]
        else:
            intervention_types = ["minor_manipulation", "observation"]
        
        chosen_intervention = random.choice(intervention_types)
    
    if chosen_intervention == "time_loop":
        call ellysa_time_loop from _call_ellysa_time_loop
    elif chosen_intervention == "memory_distortion":
        call ellysa_memory_distortion from _call_ellysa_memory_distortion
    elif chosen_intervention == "pain_infliction":
        call ellysa_pain_infliction from _call_ellysa_pain_infliction
    elif chosen_intervention == "separation_attempt":
        call ellysa_separation_attempt from _call_ellysa_separation_attempt
    elif chosen_intervention == "false_memory":
        call ellysa_false_memory from _call_ellysa_false_memory
    elif chosen_intervention == "gentle_guidance":
        call ellysa_gentle_guidance from _call_ellysa_gentle_guidance
    elif chosen_intervention == "test_situation":
        call ellysa_test_situation from _call_ellysa_test_situation
    else:
        call ellysa_minor_manipulation from _call_ellysa_minor_manipulation
    
    return

label ellysa_time_loop:
    """Intervenção: Loop temporal"""
    
    show effect_mysterious
    with dissolve
    
    "{color=#8a2be2}O tempo parece vacilar...{/color}"
    
    python:
        global loop_count
        loop_count += 1
        
        # Reverter algumas estatísticas
        if freedom_meter > 50:
            freedom_meter -= 10
        
        ellysa_interventions.append("time_loop")
    
    "Você sente como se os últimos minutos se repetissem..."
    
    hide effect_mysterious
    with dissolve
    
    return

label ellysa_memory_distortion:
    """Intervenção: Distorção de memória"""
    
    "{color=#ff1493}Suas memórias começam a ficar nebulosas...{/color}"
    
    python:
        global resistance_pain
        resistance_pain += 2
        
        ellysa_interventions.append("memory_distortion")
    
    "Você tem certeza de que isso aconteceu antes... ou não?"
    
    return

label ellysa_pain_infliction:
    """Intervenção: Infligir dor por resistência"""
    
    "{color=#ff0000}Uma dor súbita atravessa seu corpo...{/color}"
    
    python:
        global resistance_pain
        resistance_pain += 5
        
        ellysa_interventions.append("pain_infliction")
    
    "A dor é um lembrete: resistir tem consequências."
    
    return

label ellysa_separation_attempt:
    """Intervenção: Tentativa de separar Mia e Fernando"""
    
    "{color=#8a2be2}Uma força invisível parece empurrar vocês para longe um do outro...{/color}"
    
    python:
        global relationship_level
        if relationship_level > 20:
            relationship_level -= 15
        
        ellysa_interventions.append("separation_attempt")
    
    "Vocês sentem uma resistência estranha ao tentar se aproximar."
    
    return

label ellysa_false_memory:
    """Intervenção: Implantação de memória falsa"""
    
    "{color=#ff1493}Uma lembrança surge em sua mente... mas é real?{/color}"
    
    python:
        ellysa_interventions.append("false_memory")
    
    "Você se lembra de uma briga que... aconteceu? Ou foi implantada?"
    
    return

label ellysa_gentle_guidance:
    """Intervenção: Orientação gentil"""
    
    "{color=#9370db}Uma sensação calorosa envolve vocês...{/color}"
    
    python:
        global relationship_level
        relationship_level += 5
        
        ellysa_interventions.append("gentle_guidance")
    
    "Vocês se sentem mais próximos, mais conectados."
    
    return

label ellysa_test_situation:
    """Intervenção: Situação de teste"""
    
    "{color=#8a2be2}Ellysa observa curiosa enquanto apresenta um novo desafio...{/color}"
    
    python:
        ellysa_interventions.append("test_situation")
    
    "Vocês sentem que estão sendo testados de alguma forma."
    
    return

label ellysa_minor_manipulation:
    """Intervenção: Manipulação menor"""
    
    "{color=#dda0dd}Algo sutil muda ao redor de vocês...{/color}"
    
    python:
        global freedom_meter
        if freedom_meter > 10:
            freedom_meter -= 5
        
        ellysa_interventions.append("minor_manipulation")
    
    "Uma sensação de que nem tudo está sob seu controle."
    
    return

# === SISTEMA DE FINAIS ===

label determine_ending:
    """Determina e mostra o final apropriado"""
    
    python:
        final_type = determine_ending()
    
    if final_type == "freedom_ending":
        jump final_liberdade
    elif final_type == "love_ending":
        jump final_amor
    elif final_type == "submission_ending":
        jump final_submissao
    elif final_type == "truth_ending":
        jump final_verdade
    else:
        jump final_neutro

label final_liberdade:
    scene black
    with fade
    
    centered "{size=+10}Final: Liberdade Conquistada{/size}"
    
    "Através de resistência incansável e determinação, Mia e Fernando conseguiram quebrar o controle de Ellysa."
    "Sua liberdade foi conquistada com sangue, suor e lágrimas, mas foi conquistada."
    "O amor verdadeiro prevaleceu sobre a manipulação divina."
    
    centered "{color=#00ff00}Final Alcançado: Liberdade{/color}"
    
    return

label final_amor:
    scene black
    with fade
    
    centered "{size=+10}Final: Amor Verdadeiro{/size}"
    
    "O relacionamento entre Mia e Fernando se fortaleceu a ponto de transcender as manipulações de Ellysa."
    "Trabalhando juntos, eles encontraram uma forma de coexistir com a deusa."
    "O amor deles se tornou mais forte que qualquer intervenção externa."
    
    centered "{color=#ff69b4}Final Alcançado: Amor{/color}"
    
    return

label final_submissao:
    scene black
    with fade
    
    centered "{size=+10}Final: Aceitação do Destino{/size}"
    
    "Mia e Fernando aceitaram o controle de Ellysa sobre suas vidas."
    "Em troca de segurança e garantia de ficarem juntos, abriram mão de sua liberdade."
    "Eles são felizes... dentro dos limites permitidos."
    
    centered "{color=#8a2be2}Final Alcançado: Submissão{/color}"
    
    return

label final_verdade:
    scene black
    with fade
    
    centered "{size=+10}Final: A Verdade Revelada{/size}"
    
    "Descobrindo a história completa de Ellysa e dos outros casais, Mia e Fernando encontraram uma forma de libertar não apenas a si mesmos, mas também à deusa."
    "A verdade sobre o passado de Ellysa trouxe redenção para todos."
    "Às vezes, entender é o primeiro passo para a cura."
    
    centered "{color=#ffd700}Final Alcançado: Verdade{/color}"
    
    return

label final_neutro:
    scene black
    with fade
    
    centered "{size=+10}Final: Caminho Incerto{/size}"
    
    "O futuro de Mia e Fernando permanece incerto."
    "Eles nem conquistaram completamente sua liberdade, nem se submeteram totalmente."
    "Sua história continua, algures entre o controle e a autonomia."
    
    centered "{color=#808080}Final Alcançado: Incerteza{/color}"
    
    return

# === SISTEMA DE SALVAMENTO DE ESTATÍSTICAS ===

init python:
    def save_statistics():
        """Salva as estatísticas atuais do jogo"""
        stats = {
            "relationship_level": relationship_level,
            "freedom_meter": freedom_meter,
            "ellysa_intervention": ellysa_intervention,
            "resistance_level": resistance_level,
            "loop_count": loop_count,
            "collaboration_level": collaboration_level,
            "ellysa_visibility": ellysa_visibility,
            "resistance_pain": resistance_pain,
            "other_couples_knowledge": other_couples_knowledge,
            "choice_history": choice_history,
            "achievements": achievements,
            "ato2_ending": ato2_ending
        }
        
        # Salvar em arquivo persistente
        persistent.game_statistics = stats
        
        return stats
    
    def load_statistics():
        """Carrega estatísticas salvas"""
        if hasattr(persistent, 'game_statistics'):
            stats = persistent.game_statistics
            
            global relationship_level, freedom_meter, ellysa_intervention
            global resistance_level, loop_count, collaboration_level
            global ellysa_visibility, resistance_pain, other_couples_knowledge
            global choice_history, achievements, ato2_ending
            
            relationship_level = stats.get("relationship_level", 0)
            freedom_meter = stats.get("freedom_meter", 100)
            ellysa_intervention = stats.get("ellysa_intervention", 0)
            resistance_level = stats.get("resistance_level", 0)
            loop_count = stats.get("loop_count", 0)
            collaboration_level = stats.get("collaboration_level", 0)
            ellysa_visibility = stats.get("ellysa_visibility", 0)
            resistance_pain = stats.get("resistance_pain", 0)
            other_couples_knowledge = stats.get("other_couples_knowledge", 0)
            choice_history = stats.get("choice_history", [])
            achievements = stats.get("achievements", {})
            ato2_ending = stats.get("ato2_ending", "")
        
        return True
