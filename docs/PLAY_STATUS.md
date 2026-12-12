# Play Console — Status e pendências

> Levantamento feito direto no Play Console em **12/12/2026**.
> App: **Cicatrizes invisíveis** (`com.lu4nn3ry.invisiblescars`)

## Resumo

- **Versão em teste:** `101 (1.0.1)` nas faixas **Teste interno** e **Teste fechado – Alpha**, 1 país/região (Brasil), desde 11/12/2026.
- **Produção:** inativa. A solicitação de acesso à produção está **bloqueada**.
- **Status da atualização:** ainda não enviado para análise (3 mudanças pendentes).

## Concluído

- [x] AAB `101 (1.0.1)` publicado em teste interno e teste fechado.
- [x] **11 declarações de "Conteúdo do app"** concluídas (nada pendente):
  - ID de publicidade, status de comerciante, apps de saúde, recursos financeiros, apps governamentais, segurança dos dados, público-alvo e conteúdo, classificações de conteúdo, anúncios, detalhes de login e política de privacidade.
- [x] Ícone do app (`512x512`) anexado à ficha.
- [x] Recurso gráfico / feature graphic (`1024x500`) anexado à ficha.
- [x] Nome, breve descrição (80/80) e descrição completa (1506/4000) preenchidos.
- [x] Sem problemas de política na conta (Status da política "Tudo em dia").

## Pendências

### 1. Capturas de tela de celular (prontas para envio)

4 capturas reais foram geradas rodando o jogo no Ren'Py 8.6.2 (1920x1080 paisagem) e validadas com o modelo VL:

| Arquivo | Conteúdo | Avaliação VL |
|---------|----------|--------------|
| `screenshot_main_menu.png` | Menu principal | 3/5 |
| `screenshot_story_fernando.png` | Fernando na sala de música (sem UI) | 4/5 |
| `screenshot_story_mia.png` | Mia + Fernando, diálogo no corredor | 4/5 |
| `screenshot_fernando_mia.png` | Fernando e Mia juntos, sala de música | 3/5 |

> ⚠️ O upload automático via ferramenta `dom_upload_file` não está disponível neste ambiente. **Envio manual necessário:** anexar as 4 imagens em **Páginas de detalhes do app → Recursos para telefone → Capturas de tela do telefone**. Não pressionar "Enviar … mudanças para revisão" após o upload (reiniciaria a análise em andamento).

Os backgrounds usados pelo jogo foram substituídos por versões geradas por IA em `game/images/ai/` (1920x1080 cada):
- `library.jpg`, `school_hallway.jpg`, `classroom.jpg`, `school_courtyard.jpg`, `ellysa_realm.jpg`

O helper temporário `game/zz_capture.rpy` e a pasta `_shots/` foram removidos do repositório.

### 2. Enviar as 3 mudanças para revisão

Em **Visão geral da publicação** existem 3 alterações prontas (nome "Cicatrizes invisíveis" + breve descrição + descrição completa, pt-BR). Usar o botão **"Enviar 3 mudanças para revisão"**.

### 3. Acesso à produção (maior bloqueio)

Requisitos da Play para liberar **"Solicitar a produção"**:

- [ ] Publicar uma versão de teste fechado (feito — versão 101 no Alpha).
- [ ] Ter **pelo menos 12 testadores** que aceitaram participar — **hoje são 2**.
- [ ] Manter o teste fechado com **12+ testadores por pelo menos 14 dias**.

Faltam **10 testadores**. O período de 14 dias só conta a partir do momento em que os 12 estiverem participando (a lista de e-mails atual, "Apóstolos", e o link de teste em `https://play.google.com/apps/testing/com.lu4nn3ry.invisiblescars` podem ser usados para convidar).

### 4. Teste aberto (opcional)

A seção **Teste aberto** ainda não foi iniciada. Não é obrigatória para o acesso à produção, mas serve para divulgar a build.

### 5. Avisos técnicos para a próxima versão

Apontados pelo Play para a versão 101 (não bloqueiam, mas devem ser corrigidos em uma próxima build):

- `androidx.fragment:fragment` desatualizado.
- Exibição de ponta a ponta (edge-to-edge) no Android 15+.
- Restrições de redimensionamento/orientação (jogo fixa a orientação).

## Ordem sugerida

1. Capturar e enviar as capturas de tela reais.
2. Enviar as 3 mudanças da ficha para revisão.
3. Convidar os 10 testadores que faltam e iniciar a contagem de 14 dias.
4. Depois dos 12 testadores por 14 dias, solicitar o acesso à produção.
