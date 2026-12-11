#!/usr/bin/env bash
# =============================================================================
# Build Android (AAB) do Invisible Scars
#
# Requer: Java JDK (openjdk-21), Ren'Py SDK 8.6.2 em ~/apps/renpy-8.6.2-sdk
#
# Uso:
#   ./scripts/build-android.sh
#
# Gera o .aab em dist/ (padrão Google Play Bundle).
# =============================================================================
set -euo pipefail

PROJECT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
RENPY_SDK_DIR="${RENPY_SDK_DIR:-$HOME/apps/renpy-8.6.2-sdk}"
JAVA_HOME="${JAVA_HOME:-/usr/lib/jvm/java-21-openjdk-amd64}"

echo "=== Build Android: Invisible Scars ==="
echo "Projeto:        $PROJECT_DIR"
echo "Ren'Py SDK:     $RENPY_SDK_DIR"
echo "Java JDK:       $JAVA_HOME"

export JAVA_HOME
export PATH="$JAVA_HOME/bin:$PATH"

if [ ! -x "$RENPY_SDK_DIR/renpy.sh" ]; then
  echo "ERRO: renpy.sh não encontrado em $RENPY_SDK_DIR"
  exit 1
fi

# Garante pasta de saída
mkdir -p "$PROJECT_DIR/dist"
mkdir -p "$RENPY_SDK_DIR/tmp"

echo ""
echo ">>> Iniciando android_build --bundle ..."
cd "$RENPY_SDK_DIR"
RAPT_NO_TERMS=1 ./renpy.sh launcher android_build "$PROJECT_DIR" --bundle --destination "$PROJECT_DIR/dist"

echo ""
echo "=== Build concluído. Verifique dist/ ==="
ls -lh "$PROJECT_DIR/dist"
