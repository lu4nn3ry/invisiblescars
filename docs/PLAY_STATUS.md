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

### 1. Capturas de tela de celular (bloqueia a ficha completa)

A ficha está **sem nenhuma captura de tela** (0 de 2–8 exigidas pela Play).

> ⚠️ As imagens em `screenshots/` são **mockups simulados** (retrato 1080x1920) criados para a loja. O jogo real roda em **1920x1080 (paisagem)** — essas imagens **não devem ser enviadas** ao Play, pois não representam o app.

O que fazer: rodar o jogo e capturar 4–8 telas reais (menu principal, cena de diálogo, escolhas, medidores), em paisagem 1920x1080 ou retrato 1080x1920 (16:9 ou 9:16, lados entre 320 e 3840 px), e anexar em **Páginas de detalhes do app → Recursos para telefone → Capturas de tela do telefone**.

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
