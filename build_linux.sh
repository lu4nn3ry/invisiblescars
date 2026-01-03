#!/bin/bash
#
# Build Linux standalone - Invisible Scars
# Cria build Linux sem precisar abrir Unity Editor
#

echo "🚀 Building Invisible Scars - Linux Standalone"
echo "=============================================="

BUILD_DIR="Build/Linux"
PROJECT_DIR="$(pwd)"
UNITY_PATH="/usr/bin/unity-editor"

# Verificar se Unity está instalado
if ! command -v unity-editor &> /dev/null; then
    echo "❌ Unity Editor não encontrado!"
    echo "   Instale Unity 2022.3 ou configure UNITY_PATH"
    echo ""
    echo "   Para instalar: https://unity.com/download"
    exit 1
fi

echo "📁 Project: $PROJECT_DIR"
echo "📦 Output: $BUILD_DIR"
echo ""

# Criar diretório de build
mkdir -p "$BUILD_DIR"

echo "🔨 Iniciando build via Unity batch mode..."
echo ""

# Build via Unity command line
unity-editor \
    -quit \
    -batchmode \
    -nographics \
    -silent-crashes \
    -logFile build_log.txt \
    -projectPath "$PROJECT_DIR" \
    -buildLinux64Player "$BUILD_DIR/InvisibleScars.x86_64" \
    -executeMethod BuildScript.BuildLinux

BUILD_STATUS=$?

echo ""
if [ $BUILD_STATUS -eq 0 ]; then
    echo "✅ Build concluído com sucesso!"
    echo ""
    echo "📦 Arquivos gerados:"
    ls -lh "$BUILD_DIR"
    echo ""
    echo "🎮 Para executar:"
    echo "   cd $BUILD_DIR"
    echo "   chmod +x InvisibleScars.x86_64"
    echo "   ./InvisibleScars.x86_64"
else
    echo "❌ Build falhou! Código de erro: $BUILD_STATUS"
    echo ""
    echo "📋 Log completo em: build_log.txt"
    tail -50 build_log.txt
    exit 1
fi

echo ""
echo "📊 Tamanho do build:"
du -sh "$BUILD_DIR"
