#!/bin/bash
#
# Build Linux standalone - Invisible Scars
# Cria build Linux sem precisar abrir Unity Editor
#

echo "🚀 Building Invisible Scars - Linux Standalone"
echo "=============================================="

BUILD_DIR="Build/Linux"
PROJECT_DIR="$(pwd)"
UNITY_PATH="/home/luann/Unity/Hub/Editor/2022.3.62f3/Editor/Unity"

# Verificar se Unity está instalado
if [ ! -f "$UNITY_PATH" ]; then
    echo "❌ Unity Editor não encontrado em: $UNITY_PATH"
    echo "   Procurando outras instalações..."
    
    # Tentar encontrar Unity
    UNITY_PATH=$(find ~/Unity/Hub/Editor -name "Unity" -type f 2>/dev/null | head -1)
    
    if [ -z "$UNITY_PATH" ]; then
        echo "   Unity não encontrado!"
        echo "   Instale Unity 2022.3+ via Unity Hub"
        exit 1
    fi
    
    echo "   ✓ Encontrado: $UNITY_PATH"
fi

echo "📁 Project: $PROJECT_DIR"
echo "📦 Output: $BUILD_DIR"
echo ""

# Criar diretório de build
mkdir -p "$BUILD_DIR"

echo "🔨 Iniciando build via Unity batch mode..."
echo ""

# Build via Unity command line
"$UNITY_PATH" \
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
