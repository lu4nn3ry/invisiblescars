# Invisible Scars

Visual novel narrativa (Ren'Py) sobre amor, memória e controle.

- **Plataforma alvo (MVP):** Android (Google Play), offline
- **Engine:** Ren'Py
- **Package (Android):** `com.lu4nn3ry.invisiblescars`
- **Versão:** `1.0.1` (`versionCode` 101)

## Sinopse

Mia e Fernando vivem um romance marcado por mistério e por uma presença que parece manipular a realidade: **Ellysa/RC**. O jogador escolhe a perspectiva e toma decisões que alteram a relação, a percepção dos eventos e o desfecho.

## Status (MVP)

Base jogável já implementada (V1.0):
- Seleção de perspectiva (Mia / Fernando / aleatória)
- Ato 1 com 4 cenas
- Sistema de escolhas com consequências
- Mecânicas de intervenção/loops, medidores e múltiplos finais
- Conteúdo e docs de design em `docs/`

## Como rodar (desktop)

1. Instale o [Ren'Py SDK](https://www.renpy.org/latest.html).
2. Abra o Ren'Py Launcher e adicione este diretório como projeto (ou coloque o repo dentro da pasta de projetos).
3. Clique em **Launch Project**.

## Build Android (Google Play / AAB)

> Requer Ren'Py + Android build tools (instalados pelo próprio Ren'Py Launcher).

1. No Ren'Py Launcher: `Android` -> `Install SDK` (primeira vez).
2. `Android` -> `Configure` e confirme:
   - Name: `Cicatrizes invisíveis`
   - Package: `com.lu4nn3ry.invisiblescars`
   - Version: `1.0.1`
   - Numeric version (`versionCode`): `101` (incrementar a cada release)
   - Orientation: Landscape (`sensorLandscape`, jogo base 1920x1080)
   - Store: Play Bundle
3. Gere o ícone/presplash se necessário (`Android` -> `Configure` / imagens do projeto).
4. `Android` -> `Build Android Package (Play Bundle)` para gerar o `.aab`.
5. Assine/configure o upload key no Google Play Console (guarde a keystore em local seguro; **não commitar**).

### Checklist Play Console (MVP)

> Status detalhado e atualizado: [`docs/PLAY_STATUS.md`](docs/PLAY_STATUS.md).

- [x] AAB assinado enviado (versão 101 em teste interno e teste fechado)
- [x] Conteúdo do app (classificação, público-alvo, segurança dos dados, anúncios, política de privacidade etc.)
- [x] Ícone 512x512 e feature graphic 1024x500
- [ ] Capturas de tela reais do app (as de `screenshots/` são mockups — não enviar)
- [ ] Enviar as 3 mudanças da ficha (nome + descrições) para revisão
- [ ] 12 testadores ativos por 14 dias no teste fechado (hoje: 2) para liberar a produção
- [ ] Teste em dispositivo Android real (fluxo completo, saves, desempenho)

## Estrutura

- `game/` — código e assets do jogo Ren'Py (`script.rpy`, `characters.rpy`, `mechanics.rpy`, `screens.rpy`, etc.)
- `docs/` — design/narrativa e relatórios
- `reference_assets/` — materiais de referência/branding (não renomear para `assets/`: colide com a pasta de staging do build Android)

## Créditos / Licenças

- Código do projeto: ver `LICENSE` (MIT, Luan Nery / lu4nn3ry).
- O projeto foi iniciado a partir de um template de GUI Ren'Py (Skolaztika). Verifique/licencie fontes e assets de terceiros antes da publicação comercial.
- Ícone do app: identidade visual da organização/autor (loopedsouls/lu4nn3ry).
