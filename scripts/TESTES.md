# Testes — Invisible Scars

## Como executar

```bash
cd ~/projects/invisiblescars
./scripts/test-game.sh
```

## O que é testado

| # | Teste | O que verifica | Status esperado |
|---|-------|---------------|-----------------|
| 1 | Lint do Ren'Py | Scripts, imagens e telas carregam sem erro | `exit 0` |
| 2 | Assets declarados | Toda imagem referenciada em `game/*.rpy` existe em `game/` | Nenhum ausente não documentado |
| 3 | APK assinado | `dist/*.apk` existe e está assinado com keystore | Assinado |
| 4 | Cobertura de backgrounds | Todo `scene`/`show bg X` em `script.rpy` tem declaração e arquivo físico | Nenhuma cena sem cenário |
| 5 | Cobertura de imagens/sprites | Todo `show`/`scene`/`hide X` em `script.rpy` tem declaração e arquivo físico | Nada fica sem sprite |
| 6 | Dispositivo Android | App instalado, processo ativo, screenshot capturado | Rodando no dispositivo |

## Scripts relacionados

- `scripts/check-assets.sh` — verifica existência dos assets (usado pelo teste 2)
- `scripts/check-bg-coverage.sh` — verifica backgrounds (usado pelo teste 4)
- `scripts/check-image-coverage.sh` — verifica sprites/imagens (usado pelo teste 5)
- `scripts/build-android.sh` — gera o APK/AAB (usado pelo teste 3)
- `scripts/lint.sh` — executa apenas o lint (usado pelo teste 1)
- `scripts/known-missing-assets.txt` — lista de assets intencionalmente ausentes (sem fonte nos repositórios; não são criados substitutos)
- `scripts/TESTES.md` — este arquivo
- `scripts/README.md` — documentação dos scripts de utilitário

## Resultados da última execução

```
TODOS OS TESTES PASSARAM
```

- Lint: OK
- Assets: OK (18 ausentes conhecidos/documentados — personagens secundários e efeitos do Ato 3, sem substituto)
- Backgrounds: OK (36 usados, todos com declaração e arquivo físico; 3 declarados mas não usados: ellysa_realm, fernando_room, mia_room)
- Imagens/sprites: OK (56 usadas, todas com declaração e arquivo físico; 13 ausentes conhecidos/documentados — personagens secundários, efeitos e entidades do Ato 3, sem fonte nos repositórios)
- APK: `dist/com.lu4nn3ry.invisiblescars-1.0.1-release.apk` (164 MB, assinado)
- Dispositivo: `192.168.0.22:5555` — app instalado, processo ativo, screenshot em `/tmp/test-screenshot.png`
