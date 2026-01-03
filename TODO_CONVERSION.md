# TODO: Conversão Completa Ren'Py → Unity

## 📊 Status Geral: 0% Convertido

### ✅ Já Feito (Estrutura Técnica)
- [x] Scripts base C# criados (7 arquivos)
- [x] Sistema de diálogo implementado
- [x] Sistema de save/load implementado
- [x] 43 imagens copiadas para Unity
- [x] Cenas Unity criadas (MainMenu, GameScene)
- [x] Ferramenta de importação (RenpyStoryImporter.cs)

---

## 🔴 FALTA FAZER - Conteúdo da História

### FASE 1: Extrair e Mapear Estrutura (PRIORIDADE MÁXIMA)
- [ ] Analisar todos os labels do script.rpy (flow principal)
- [ ] Mapear árvore de decisões completa
- [ ] Identificar todos os jumps e branches
- [ ] Listar todos os menus e escolhas
- [ ] Documentar variáveis de progresso

### FASE 2: Converter Diálogos Automaticamente
- [ ] **script.rpy** (369 linhas)
  - [ ] Label: start (seleção de personagem)
  - [ ] Label: continuar_historia (check de progresso)
  - [ ] Label: historia_mia_inicio → jump cena_1
  - [ ] Label: historia_fernando_inicio → jump cena_1
  - [ ] Label: cena_1 → cena_2
  - [ ] Label: cena_2 → cena_3
  - [ ] Label: cena_3 → cena_4
  - [ ] Label: cena_4
  - [ ] Label: final_ato_1_unico

- [ ] **script_mia.rpy** (157 linhas)
  - [ ] Label: historia_mia (cena escola)
  - [ ] Label: cena_2 (primeira anomalia)
  - [ ] Label: cena_3 (reflexo no vidro)
  - [ ] Label: cena_4 (?)
  - [ ] Todos os menus de decisão
  - [ ] Todos os diálogos de Mia
  - [ ] Narrativas descritivas

- [ ] **script_fernando.rpy** (116 linhas)
  - [ ] Label: historia_fernando (sala de música)
  - [ ] Cena do violão
  - [ ] Encontros sobrenaturais
  - [ ] Loops temporais
  - [ ] Todos os menus de decisão
  - [ ] Todos os diálogos de Fernando

### FASE 3: Áudio (FALTANDO)
- [ ] Procurar/criar áudio files:
  - [ ] music_room.mp3
  - [ ] school_yard.mp3
  - [ ] night_room.mp3
  - [ ] whisper.ogg
  - [ ] guitar.ogg
- [ ] Importar para Assets/Resources/Audio/
- [ ] Atribuir aos DialogueData correspondentes

### FASE 4: Conectar Cenas Unity
- [ ] Criar prefab de DialogueUI completo
- [ ] Configurar MainMenu scene
- [ ] Configurar GameScene com UI
- [ ] Criar ScriptableObjects de personagens
- [ ] Linkar DialogueData em sequência
- [ ] Implementar sistema de choices
- [ ] Testar fluxo completo Mia
- [ ] Testar fluxo completo Fernando

### FASE 5: Mecânicas Especiais
- [ ] Sistema de loop temporal (Fernando)
- [ ] Sistema de perfil psicológico (impulsivo/reflexivo/evasivo)
- [ ] Histórico de decisões (Ellysa)
- [ ] Persistent variables migration
- [ ] Save/Load integration com história

---

## 📝 Plano de Execução Automática

### Script Python de Conversão
Criar script que:
1. Parse todos os .rpy files
2. Extrai estrutura de labels
3. Extrai diálogos por personagem
4. Extrai menus e choices
5. Extrai scene/show/play commands
6. Gera JSON intermediário
7. Cria DialogueData assets via Unity C#

### Estrutura de Dados Intermediária (JSON)
```json
{
  "scenes": [
    {
      "label": "start",
      "background": "bg_selectchar",
      "music": null,
      "dialogues": [...],
      "choices": [
        {"text": "Escolher Mia", "jump": "continuar_historia", "var": "pov=mia"},
        {"text": "Escolher Fernando", "jump": "continuar_historia", "var": "pov=fernando"}
      ],
      "next": null
    }
  ]
}
```

---

## 🎯 Prioridades de Conversão

### URGENTE (fazer agora):
1. ✅ Criar script Python parser
2. ✅ Extrair toda estrutura de labels
3. ✅ Gerar JSON de todas as cenas
4. ✅ Criar DialogueData assets automaticamente

### ALTA:
5. Configurar UI scenes no Unity
6. Testar primeira cena (start → character selection)
7. Implementar sistema de choices

### MÉDIA:
8. Converter todos os diálogos
9. Atribuir backgrounds e retratos
10. Adicionar áudio (se disponível)

### BAIXA:
11. Polish de UI
12. Efeitos visuais
13. Transições
14. Otimizações

---

## 📊 Métricas

### Conteúdo Total:
- **642 linhas** de diálogo/narrativa
- **28 story points** (labels + menus)
- **~20 cenas** únicas
- **6 backgrounds** necessários
- **5 áudios** necessários
- **3 personagens** principais

### Progresso Atual:
- Estrutura técnica: **100%** ✅
- Conteúdo convertido: **0%** 🔴
- UI montada: **0%** 🔴
- Áudio: **0%** 🔴
- Testes: **0%** 🔴

### Tempo Estimado:
- Script de conversão: **2-3 horas**
- Conversão automática: **15 minutos**
- Ajustes manuais: **2-3 horas**
- UI setup: **2 horas**
- Testes: **1 hora**
- **TOTAL: 7-9 horas**

---

## 🚀 Ação Imediata

**PRÓXIMO PASSO:** Criar script Python que faz parsing completo dos .rpy files e gera estrutura intermediária JSON.

