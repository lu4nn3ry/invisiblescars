#!/usr/bin/env bash
# =============================================================================
# Lint do projeto Invisible Scars (Ren'Py)
#
# Uso:
#   ./scripts/lint.sh
# =============================================================================
set -euo pipefail

PROJECT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"

echo "=== Lint: Invisible Scars ==="
echo "Projeto: $PROJECT_DIR"

RENPY="${RENPY:-$HOME/bin/renpy}"
if [ ! -x "$RENPY" ]; then
  RENPY="$HOME/apps/renpy-8.6.2-sdk/renpy.sh"
fi

"$RENPY" "$PROJECT_DIR" lint
