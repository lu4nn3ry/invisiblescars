#!/usr/bin/env bash
# =============================================================================
# Instala/configura o Android SDK necessário para build do Invisible Scars
#
# Requer: Java JDK (openjdk-21), Ren'Py SDK 8.6.2 em ~/apps/renpy-8.6.2-sdk
#
# Uso:
#   ./scripts/install-android-sdk.sh
# =============================================================================
set -euo pipefail

RENPY_SDK_DIR="${RENPY_SDK_DIR:-$HOME/apps/renpy-8.6.2-sdk}"
JAVA_HOME="${JAVA_HOME:-/usr/lib/jvm/java-21-openjdk-amd64}"

echo "=== Instalação/Configuração do Android SDK ==="
echo "Ren'Py SDK:     $RENPY_SDK_DIR"
echo "Java JDK:       $JAVA_HOME"

export JAVA_HOME
export PATH="$JAVA_HOME/bin:$PATH"

if [ ! -x "$RENPY_SDK_DIR/renpy.sh" ]; then
  echo "ERRO: renpy.sh não encontrado em $RENPY_SDK_DIR"
  exit 1
fi

cd "$RENPY_SDK_DIR"
echo ""
echo ">>> Rodando android_build installsdk ..."
RAPT_NO_TERMS=1 ./renpy.sh launcher android_build installsdk

echo ""
echo "=== SDK instalado/configurado ==="
