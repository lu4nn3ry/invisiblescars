#!/usr/bin/env bash
# =============================================================================
# Verifica cobertura de backgrounds (cenarios) do Invisible Scars
#
# Garante que todo `scene` / `show bg X` referenciado em game/script.rpy
# tenha:
#   a) uma declaracao `image bg X = "caminho"` em game/characters.rpy
#   b) o arquivo fisico existente em game/
#
# Uso:
#   ./scripts/check-bg-coverage.sh
# =============================================================================
set -uo pipefail

PROJECT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
GAME_DIR="$PROJECT_DIR/game"
SCRIPT_RPY="$GAME_DIR/script.rpy"
CHARACTERS_RPY="$GAME_DIR/characters.rpy"

FAILURES=0

pass() { echo "  [PASS] $1"; }
fail() { echo "  [FAIL] $1"; FAILURES=$((FAILURES + 1)); }
info() { echo "  [INFO] $1"; }

echo "============================================"
echo "  Cobertura de backgrounds (cenarios)"
echo "============================================"
echo "Projeto: $GAME_DIR"
echo ""

# -------------------------------------------------
# A. Extrai todos os backgrounds declarados em characters.rpy
#    Formato esperado: image bg NOME = "caminho"
# -------------------------------------------------
declare -A DECLARED_BG
while IFS= read -r line; do
  # captura: image bg NOME = "caminho"
  nome=$(echo "$line" | sed -n 's/.*image[[:space:]]\+bg[[:space:]]\+\([^[:space:]=]*\)[[:space:]]*=.*/\1/p')
  caminho=$(echo "$line" | sed -n 's/.*=[[:space:]]*"\([^"]*\)".*/\1/p')
  if [ -n "$nome" ] && [ -n "$caminho" ]; then
    DECLARED_BG["$nome"]="$caminho"
  fi
done < <(grep -nE '^image[[:space:]]+bg[[:space:]]+' "$CHARACTERS_RPY")

info "Backgrounds declarados em characters.rpy: ${#DECLARED_BG[@]}"

# -------------------------------------------------
# B. Extrai todos os backgrounds usados em script.rpy
#    Formatos: scene bg NOME, show bg NOME, show bg NOME at X, etc.
# -------------------------------------------------
declare -A USED_BG
while IFS= read -r line; do
  # ignora comentarios
  case "$line" in
    \#*) continue ;;
  esac
  # captura bg NOME apos scene/show
  nome=$(echo "$line" | sed -nE 's/.*(scene|show)[[:space:]]+bg[[:space:]]+([A-Za-z0-9_]+).*/\2/p')
  if [ -n "$nome" ]; then
    USED_BG["$nome"]=1
  fi
done < <(grep -nE '(scene|show)[[:space:]]+bg[[:space:]]+' "$SCRIPT_RPY")

info "Backgrounds usados em script.rpy: ${#USED_BG[@]}"

# -------------------------------------------------
# C. Verifica se todo bg usado tem declaracao
# -------------------------------------------------
echo ""
echo "--- Verificando declaracoes ---"
for nome in $(printf '%s\n' "${!USED_BG[@]}" | sort -u); do
  if [ -z "${DECLARED_BG[$nome]:-}" ]; then
    fail "bg '$nome' usado em script.rpy NAO tem declaracao em characters.rpy"
  else
    pass "bg '$nome' declarado"
  fi
done

# -------------------------------------------------
# D. Verifica se todo bg declarado tem arquivo fisico
# -------------------------------------------------
echo ""
echo "--- Verificando arquivos fisicos ---"
for nome in $(printf '%s\n' "${!DECLARED_BG[@]}" | sort -u); do
  caminho="${DECLARED_BG[$nome]}"
  full="$GAME_DIR/$caminho"
  if [ ! -f "$full" ]; then
    fail "bg '$nome' aponta para arquivo ausente: $caminho"
  else
    pass "bg '$nome' -> $caminho (existe)"
  fi
done

# -------------------------------------------------
# E. Verifica se todo bg usado tem arquivo fisico (via declaracao)
# -------------------------------------------------
echo ""
echo "--- Verificando cobertura completa (usado -> declaracao -> arquivo) ---"
for nome in $(printf '%s\n' "${!USED_BG[@]}" | sort -u); do
  caminho="${DECLARED_BG[$nome]:-}"
  if [ -z "$caminho" ]; then
    # ja reportado em C
    continue
  fi
  full="$GAME_DIR/$caminho"
  if [ ! -f "$full" ]; then
    fail "bg '$nome' (usado) nao tem arquivo fisico: $caminho"
  else
    pass "bg '$nome' (usado) -> $caminho OK"
  fi
done

# -------------------------------------------------
# F. Lista backgrounds declarados mas nunca usados (avisos, nao falhas)
# -------------------------------------------------
echo ""
echo "--- Backgrounds declarados mas nao usados (aviso) ---"
UNUSED=0
for nome in $(printf '%s\n' "${!DECLARED_BG[@]}" | sort -u); do
  if [ -z "${USED_BG[$nome]:-}" ]; then
    info "bg '$nome' declarado mas nao usado em script.rpy"
    UNUSED=$((UNUSED + 1))
  fi
done
if [ "$UNUSED" -eq 0 ]; then
  pass "nenhum background declarado sem uso"
fi

# -------------------------------------------------
# Resultado
# -------------------------------------------------
echo ""
echo "============================================"
if [ "$FAILURES" -eq 0 ]; then
  echo "  COBERTURA DE BACKGROUNDS: OK"
else
  echo "  $FAILURES FALHA(S) DE COBERTURA DE BACKGROUNDS"
fi
echo "============================================"

exit $FAILURES
