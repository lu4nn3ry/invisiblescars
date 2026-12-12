# Screenshots

Estas imagens são **capturas reais do jogo** Cicatrizes Invisíveis, geradas rodando o projeto no Ren'Py SDK 8.6.2 (desktop, 1920x1080 paisagem).

- Formato: 1920x1080 (paisagem/16:9)
- Geradas a partir do jogo real (sem mockups)
- Prontas para envio ao Google Play (Recursos para telefone → Capturas de tela do telefone)

Arquivos:

| Arquivo | Conteúdo | Avaliação VL |
|---------|----------|--------------|
| `screenshot_main_menu.png` | Menu principal com título do jogo | 3/5 — título em inglês, efeito glitch |
| `screenshot_story_fernando.png` | Fernando sozinho na sala de música, sem UI de diálogo | 4/5 — personagem destacado, cenário atmosférico |
| `screenshot_story_mia.png` | Cena de diálogo (Mia + Fernando) no corredor escolar | 4/5 — atmosfera, texto legível, UI em português |
| `screenshot_fernando_mia.png` | Fernando e Mia juntos na sala de música | 3/5 — ambos os personagens, UI cobre parte inferior |

Para regenerar: rode o jogo no Ren'Py 8.6.2 e use `renpy.screenshot()` com `config.screenshot_crop = (0, 0, 1920, 1080)` e `renpy.set_physical_size((1920, 1080))`.

**Não enviar:** telas quase vazias (status_meters) ou mockups antigos — não agregam valor à ficha da loja.
