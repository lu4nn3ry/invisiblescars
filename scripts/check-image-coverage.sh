#!/usr/bin/env bash
# =============================================================================
# Verifica cobertura de TODAS as imagens (sprites, backgrounds, efeitos,
# entidades) do Invisible Scars
#
# Garante que todo `show NOME` / `scene NOME` / `hide NOME` referenciado em
# game/script.rpy tenha:
#   a) uma declaracao `image NOME = "caminho"` em game/characters.rpy
#   b) o arquivo fisico existente em game/
#
# Uso:
#   ./scripts/check-image-coverage.sh
# =============================================================================

PROJECT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
GAME_DIR="$PROJECT_DIR/game"
SCRIPT_RPY="$GAME_DIR/script.rpy"
CHARACTERS_RPY="$GAME_DIR/characters.rpy"
KNOWN_MISSING="$PROJECT_DIR/scripts/known-missing-assets.txt"

FAILURES=0

pass() { echo "  [PASS] $1"; }
fail() { echo "  [FAIL] $1"; FAILURES=$((FAILURES + 1)); }
info() { echo "  [INFO] $1"; }

echo "============================================"
echo "  Cobertura de imagens (nada fica sem sprite)"
echo "============================================"
echo "Projeto: $GAME_DIR"
echo ""

export GAME_DIR
export KNOWN_MISSING

python3 << 'PYEOF'
import re
import os
import sys

GAME_DIR = os.environ.get("GAME_DIR", "")
SCRIPT_RPY = os.path.join(GAME_DIR, "script.rpy")
CHARACTERS_RPY = os.path.join(GAME_DIR, "characters.rpy")
KNOWN_MISSING = os.environ.get("KNOWN_MISSING", "")

failures = 0

def pass_(msg):
    print(f"  [PASS] {msg}")

def fail_(msg):
    global failures
    print(f"  [FAIL] {msg}")
    failures += 1

def info_(msg):
    print(f"  [INFO] {msg}")

# -------------------------------------------------
# A. Extrair declaracoes de imagem em characters.rpy
#    Formato: image NOME = "caminho"  (NOME pode conter espacos)
# -------------------------------------------------
declared_img = {}   # nome -> caminho
declared_order = []

with open(CHARACTERS_RPY, encoding="utf-8", errors="ignore") as f:
    for line in f:
        stripped = line.strip()
        if stripped.startswith("#") or not stripped:
            continue
        m = re.match(r'^image\s+(.+?)\s*=\s*"([^"]+)"', stripped)
        if m:
            nome = m.group(1).strip()
            caminho = m.group(2)
            declared_img[nome] = caminho
            declared_order.append(nome)

info_(f"Imagens declaradas em characters.rpy: {len(declared_img)}")

# -------------------------------------------------
# B. Extrair imagens usadas em script.rpy
#    Formatos: scene NOME, show NOME, hide NOME
#    Nome pode conter espacos (atributos do Ren'Py).
#    Para em palavra-chave (at, left, right, center, with, etc.)
# -------------------------------------------------
STOP_TOKENS = {
    "at", "left", "right", "center", "with", "true", "false", "none", "null",
    "zorder", "layer", "transform", "alpha", "zoom",
    "xalign", "yalign", "xoffset", "yoffset", "xpos", "ypos",
    "xmaximum", "ymaximum", "xminimum", "yminimum",
    "xpadd", "ypadd", "xfit", "yfit", "xanchor", "yanchor",
    "xmax", "ymax", "xmin", "ymin",
}

# cores built-in do Ren'Py que nao precisam de declaracao
BUILTIN_COLORS = {"black", "white", "gray", "red", "green", "blue", "yellow",
                  "magenta", "cyan", "transparent"}

used_img = set()

with open(SCRIPT_RPY, encoding="utf-8", errors="ignore") as f:
    for line in f:
        stripped = line.strip()
        if stripped.startswith("#") or not stripped:
            continue
        m = re.match(r'^(scene|show|hide)\s+(.+)$', stripped)
        if not m:
            continue
        rest = m.group(2)
        # remover comentario inline
        rest = re.sub(r'\s+#.*$', '', rest)
        tokens = rest.split()

        # Em Ren'Py, o primeiro token apos scene/show/hide e o nome da imagem.
        # Tokens seguintes sao atributos (ex: fernando balanced -> imagem fernando,
        # atributo balanced). Nomes com espaco (ex: bg school_hallway) sao detectados
        # tentando primeiro token sozinho, depois primeiro + segundo.
        if not tokens:
            continue

        primeiro = tokens[0]

        # pular telas Ren'Py (nao sao imagens)
        if primeiro.startswith("screen"):
            continue

        # pular cores built-in
        if primeiro in BUILTIN_COLORS:
            continue

        # tentar primeiro token sozinho
        if primeiro in declared_img:
            used_img.add(primeiro)
            continue

        # tentar primeiro + segundo (para nomes como "bg school_hallway")
        if len(tokens) >= 2:
            composto = primeiro + " " + tokens[1]
            if composto in declared_img:
                used_img.add(composto)
                continue

        # nenhum corresponde -> reportar como usado sem declaracao
        used_img.add(primeiro)

info_(f"Imagens usadas em script.rpy: {len(used_img)}")

# carregar known-missing
known_missing_paths = set()
if os.path.exists(KNOWN_MISSING):
    with open(KNOWN_MISSING, encoding="utf-8") as f:
        for line in f:
            line = line.strip()
            if line and not line.startswith("#"):
                known_missing_paths.add(line)

# -------------------------------------------------
# C. Verifica se toda imagem usada tem declaracao
# -------------------------------------------------
print()
print("--- Verificando declaracoes ---")
for nome in sorted(used_img):
    if nome in BUILTIN_COLORS:
        continue
    if nome not in declared_img:
        fail_(f"imagem '{nome}' usada em script.rpy NAO tem declaracao em characters.rpy")
    else:
        pass_(f"imagem '{nome}' declarada")

# -------------------------------------------------
# D. Verifica se toda imagem declarada tem arquivo fisico
# -------------------------------------------------
print()
print("--- Verificando arquivos fisicos ---")
for nome in sorted(declared_img):
    caminho = declared_img[nome]
    full = os.path.join(GAME_DIR, caminho)
    if not os.path.isfile(full):
        if caminho in known_missing_paths:
            info_(f"imagem '{nome}' aponta para arquivo ausente (conhecido/documentado): {caminho}")
        else:
            fail_(f"imagem '{nome}' aponta para arquivo ausente: {caminho}")
    else:
        pass_(f"imagem '{nome}' -> {caminho} (existe)")

# -------------------------------------------------
# E. Verifica cobertura completa (usado -> declaracao -> arquivo)
# -------------------------------------------------
print()
print("--- Verificando cobertura completa (usado -> declaracao -> arquivo) ---")
for nome in sorted(used_img):
    if nome in BUILTIN_COLORS:
        continue
    caminho = declared_img.get(nome)
    if not caminho:
        continue  # ja reportado em C
    full = os.path.join(GAME_DIR, caminho)
    if not os.path.isfile(full):
        if caminho in known_missing_paths:
            info_(f"imagem '{nome}' (usada) aponta para arquivo ausente (conhecido/documentado): {caminho}")
        else:
            fail_(f"imagem '{nome}' (usada) nao tem arquivo fisico: {caminho}")
    else:
        pass_(f"imagem '{nome}' (usada) -> {caminho} OK")

# -------------------------------------------------
# F. Lista imagens declaradas mas nunca usadas (avisos, nao falhas)
# -------------------------------------------------
print()
print("--- Imagens declaradas mas nao usadas (aviso) ---")
unused = 0
for nome in sorted(declared_img):
    if nome not in used_img:
        info_(f"imagem '{nome}' declarada mas nao usada em script.rpy")
        unused += 1
if unused == 0:
    pass_("nenhuma imagem declarada sem uso")

# -------------------------------------------------
# Resultado
# -------------------------------------------------
print()
print("============================================")
if failures == 0:
    print("  COBERTURA DE IMAGENS: OK")
else:
    print(f"  {failures} FALHA(S) DE COBERTURA DE IMAGENS")
print("============================================")

sys.exit(1 if failures > 0 else 0)
PYEOF

exit $?
