#!/usr/bin/env bash
# =============================================================================
# Verifica se todos os assets (imagens/backgrounds/efeitos) declarados
# existem no projeto. Retorna código diferente de zero se houver faltas.
# =============================================================================
set -euo pipefail

PROJECT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
GAME_DIR="$PROJECT_DIR/game"
KNOWN_MISSING="$PROJECT_DIR/scripts/known-missing-assets.txt"

MISSING=0
MISSING_UNKNOWN=0

echo "=== Verificação de assets do Invisible Scars ==="
echo "Projeto: $GAME_DIR"
echo ""

# Extrai caminhos de arquivos declarados com `image X = "caminho"` em *.rpy
while IFS= read -r line; do
  # ignora comentários
  case "$line" in
    \#*) continue ;;
  esac

  # captura o caminho entre aspas
  path=$(echo "$line" | sed -n "s/.*=[[:space:]]*\"\([^\"]*\)\".*/\1/p")
  [ -z "$path" ] && continue

  full="$GAME_DIR/$path"
  if [ ! -f "$full" ]; then
    # verifica se e um ausente conhecido (documentado)
    if [ -f "$KNOWN_MISSING" ] && grep -qxF "$path" "$KNOWN_MISSING"; then
      echo "  (conhecido/esperado) $path"
    else
      echo "FALTANDO: $path"
      MISSING_UNKNOWN=1
    fi
    MISSING=1
  fi
done < <(grep -rhoE 'image[[:space:]]+[^=]+=[[:space:]]*"[^"]+"' "$GAME_DIR" | sort -u)

if [ "$MISSING_UNKNOWN" -eq 0 ]; then
  if [ "$MISSING" -eq 0 ]; then
    echo "OK: todos os assets declarados existem."
  else
    echo "OK: todos os assets necessarios existem. (Ausentes conhecidos/documentados estao em scripts/known-missing-assets.txt)"
  fi
else
  echo ""
  echo "FALHA: existem assets ausentes nao documentados. Revise os caminhos acima."
fi

exit $MISSING_UNKNOWN
