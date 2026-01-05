#!/bin/bash
# ============================================================
# InvisibleScars - Android Build Script
# ============================================================
# Este script faz o build do jogo para Android usando Unity em batch mode
# Requisitos:
#   - Unity 2022.3 instalado
#   - Android SDK instalado (via Unity Hub)
#   - JDK instalado
# ============================================================

set -e

# Cores para output
RED='\033[0;31m'
GREEN='\033[0;32m'
YELLOW='\033[1;33m'
BLUE='\033[0;34m'
NC='\033[0m' # No Color

# Diretório do projeto
PROJECT_DIR="$(cd "$(dirname "$0")/.." && pwd)"
BUILD_DIR="$PROJECT_DIR/Build/Android"

# Configurações de build
APP_NAME="InvisibleScars"
BUNDLE_ID="com.invisiblescars.game"
VERSION="1.0.0"
BUILD_NUMBER="1"

# Detectar Unity
detect_unity() {
    echo -e "${BLUE}🔍 Procurando instalação do Unity...${NC}"
    
    # Caminhos comuns do Unity no Linux
    UNITY_PATHS=(
        "/opt/unity/Editor/Unity"
        "$HOME/Unity/Hub/Editor/*/Editor/Unity"
        "/usr/bin/unity-editor"
        "$HOME/.local/share/unityhub/Editor/*/Editor/Unity"
    )
    
    for path in "${UNITY_PATHS[@]}"; do
        # Expand glob
        for expanded in $path; do
            if [ -f "$expanded" ]; then
                UNITY_PATH="$expanded"
                echo -e "${GREEN}✅ Unity encontrado: $UNITY_PATH${NC}"
                return 0
            fi
        done
    done
    
    # Tentar encontrar com which
    if command -v unity-editor &> /dev/null; then
        UNITY_PATH=$(which unity-editor)
        echo -e "${GREEN}✅ Unity encontrado: $UNITY_PATH${NC}"
        return 0
    fi
    
    echo -e "${RED}❌ Unity não encontrado!${NC}"
    echo -e "${YELLOW}Por favor, defina UNITY_PATH manualmente ou instale Unity via Unity Hub${NC}"
    exit 1
}

# Verificar Android SDK
check_android_sdk() {
    echo -e "${BLUE}🔍 Verificando Android SDK...${NC}"
    
    # Caminhos comuns do Android SDK
    SDK_PATHS=(
        "$HOME/Android/Sdk"
        "$ANDROID_HOME"
        "$ANDROID_SDK_ROOT"
        "/opt/android-sdk"
        "$HOME/.android/sdk"
    )
    
    for path in "${SDK_PATHS[@]}"; do
        if [ -d "$path" ] && [ -d "$path/platform-tools" ]; then
            ANDROID_SDK="$path"
            echo -e "${GREEN}✅ Android SDK encontrado: $ANDROID_SDK${NC}"
            return 0
        fi
    done
    
    echo -e "${YELLOW}⚠️ Android SDK não encontrado. Unity pode usar SDK integrado.${NC}"
}

# Criar diretório de build
prepare_build_dir() {
    echo -e "${BLUE}📁 Preparando diretório de build...${NC}"
    mkdir -p "$BUILD_DIR"
    
    # Limpar builds antigos
    rm -f "$BUILD_DIR"/*.apk
    rm -f "$BUILD_DIR"/*.aab
}

# Criar script C# para build
create_build_script() {
    echo -e "${BLUE}📝 Criando script de build...${NC}"
    
    mkdir -p "$PROJECT_DIR/Assets/Editor"
    
    cat > "$PROJECT_DIR/Assets/Editor/AndroidBuilder.cs" << 'CSHARP'
using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;
using System;
using System.Linq;

public class AndroidBuilder
{
    static string[] GetScenes()
    {
        return EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => s.path)
            .ToArray();
    }
    
    [MenuItem("Build/Android/Build APK (Development)")]
    public static void BuildAPKDevelopment()
    {
        BuildAPK(true);
    }
    
    [MenuItem("Build/Android/Build APK (Release)")]
    public static void BuildAPKRelease()
    {
        BuildAPK(false);
    }
    
    public static void BuildAPK(bool development = false)
    {
        string buildPath = "Build/Android/InvisibleScars.apk";
        
        // Configure player settings
        PlayerSettings.companyName = "InvisibleScars";
        PlayerSettings.productName = "InvisibleScars";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.invisiblescars.game");
        PlayerSettings.bundleVersion = "1.0.0";
        PlayerSettings.Android.bundleVersionCode = 1;
        
        // Android specific settings
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24; // Android 7.0
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel33; // Android 13
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;
        
        // Graphics settings
        PlayerSettings.SetGraphicsAPIs(BuildTarget.Android, 
            new[] { UnityEngine.Rendering.GraphicsDeviceType.OpenGLES3 });
        
        // Build options
        BuildPlayerOptions buildOptions = new BuildPlayerOptions
        {
            scenes = GetScenes(),
            locationPathName = buildPath,
            target = BuildTarget.Android,
            options = development ? 
                BuildOptions.Development | BuildOptions.AllowDebugging :
                BuildOptions.None
        };
        
        // Switch platform if needed
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        }
        
        Debug.Log($"🏗️ Starting Android build: {buildPath}");
        Debug.Log($"📱 Scenes: {string.Join(", ", GetScenes())}");
        
        // Build
        BuildReport report = BuildPipeline.BuildPlayer(buildOptions);
        BuildSummary summary = report.summary;
        
        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"✅ Build succeeded: {summary.totalSize / (1024 * 1024):F2} MB");
            Debug.Log($"📍 Output: {buildPath}");
        }
        else
        {
            Debug.LogError($"❌ Build failed with {summary.totalErrors} errors");
            foreach (var step in report.steps)
            {
                foreach (var message in step.messages)
                {
                    if (message.type == LogType.Error)
                    {
                        Debug.LogError(message.content);
                    }
                }
            }
            EditorApplication.Exit(1);
        }
    }
    
    [MenuItem("Build/Android/Build AAB (Release)")]
    public static void BuildAAB()
    {
        string buildPath = "Build/Android/InvisibleScars.aab";
        
        // Same settings as APK
        PlayerSettings.companyName = "InvisibleScars";
        PlayerSettings.productName = "InvisibleScars";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.invisiblescars.game");
        PlayerSettings.bundleVersion = "1.0.0";
        PlayerSettings.Android.bundleVersionCode = 1;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
        PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel33;
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;
        
        // Enable App Bundle
        EditorUserBuildSettings.buildAppBundle = true;
        
        BuildPlayerOptions buildOptions = new BuildPlayerOptions
        {
            scenes = GetScenes(),
            locationPathName = buildPath,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };
        
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
        {
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        }
        
        Debug.Log($"🏗️ Starting Android App Bundle build: {buildPath}");
        
        BuildReport report = BuildPipeline.BuildPlayer(buildOptions);
        
        // Reset App Bundle flag
        EditorUserBuildSettings.buildAppBundle = false;
        
        if (report.summary.result == BuildResult.Succeeded)
        {
            Debug.Log($"✅ AAB Build succeeded: {report.summary.totalSize / (1024 * 1024):F2} MB");
        }
        else
        {
            Debug.LogError("❌ AAB Build failed");
            EditorApplication.Exit(1);
        }
    }
    
    // Called from command line
    public static void BuildFromCommandLine()
    {
        string[] args = Environment.GetCommandLineArgs();
        bool development = Array.Exists(args, arg => arg == "-development");
        bool aab = Array.Exists(args, arg => arg == "-aab");
        
        if (aab)
        {
            BuildAAB();
        }
        else
        {
            BuildAPK(development);
        }
    }
}
CSHARP

    # Create meta file
    cat > "$PROJECT_DIR/Assets/Editor/AndroidBuilder.cs.meta" << 'META'
fileFormatVersion: 2
guid: a1b2c3d4e5f67890abcdef1234567890
MonoImporter:
  externalObjects: {}
  serializedVersion: 2
  defaultReferences: []
  executionOrder: 0
  icon: {instanceID: 0}
  userData: 
  assetBundleName: 
  assetBundleVariant: 
META
}

# Executar build
run_build() {
    local build_type=$1
    
    echo -e "${BLUE}🏗️ Iniciando build Android ($build_type)...${NC}"
    
    local extra_args=""
    if [ "$build_type" == "development" ]; then
        extra_args="-development"
    elif [ "$build_type" == "aab" ]; then
        extra_args="-aab"
    fi
    
    # Run Unity in batch mode
    "$UNITY_PATH" \
        -batchmode \
        -nographics \
        -projectPath "$PROJECT_DIR" \
        -executeMethod AndroidBuilder.BuildFromCommandLine \
        -buildTarget Android \
        $extra_args \
        -logFile "$BUILD_DIR/build_log.txt" \
        -quit
    
    local exit_code=$?
    
    if [ $exit_code -eq 0 ]; then
        echo -e "${GREEN}✅ Build concluído com sucesso!${NC}"
        
        # Show output files
        echo -e "${BLUE}📦 Arquivos gerados:${NC}"
        ls -lh "$BUILD_DIR"/*.apk 2>/dev/null || true
        ls -lh "$BUILD_DIR"/*.aab 2>/dev/null || true
    else
        echo -e "${RED}❌ Build falhou! Verifique o log: $BUILD_DIR/build_log.txt${NC}"
        tail -50 "$BUILD_DIR/build_log.txt"
        exit 1
    fi
}

# Instalar no dispositivo
install_on_device() {
    echo -e "${BLUE}📱 Instalando no dispositivo...${NC}"
    
    if ! command -v adb &> /dev/null; then
        echo -e "${RED}❌ ADB não encontrado. Instale Android SDK platform-tools.${NC}"
        exit 1
    fi
    
    local apk_file=$(ls -t "$BUILD_DIR"/*.apk 2>/dev/null | head -1)
    
    if [ -z "$apk_file" ]; then
        echo -e "${RED}❌ Nenhum APK encontrado em $BUILD_DIR${NC}"
        exit 1
    fi
    
    echo -e "${YELLOW}Instalando: $apk_file${NC}"
    adb install -r "$apk_file"
    
    if [ $? -eq 0 ]; then
        echo -e "${GREEN}✅ Instalação concluída!${NC}"
        echo -e "${BLUE}🚀 Iniciando aplicativo...${NC}"
        adb shell am start -n "$BUNDLE_ID/com.unity3d.player.UnityPlayerActivity"
    else
        echo -e "${RED}❌ Falha na instalação${NC}"
    fi
}

# Menu principal
show_menu() {
    echo ""
    echo -e "${GREEN}╔════════════════════════════════════════╗${NC}"
    echo -e "${GREEN}║     InvisibleScars - Android Build     ║${NC}"
    echo -e "${GREEN}╚════════════════════════════════════════╝${NC}"
    echo ""
    echo "1) Build APK (Development)"
    echo "2) Build APK (Release)"
    echo "3) Build AAB (Google Play)"
    echo "4) Instalar no dispositivo"
    echo "5) Sair"
    echo ""
    read -p "Escolha uma opção: " choice
    
    case $choice in
        1)
            detect_unity
            prepare_build_dir
            create_build_script
            run_build "development"
            ;;
        2)
            detect_unity
            prepare_build_dir
            create_build_script
            run_build "release"
            ;;
        3)
            detect_unity
            prepare_build_dir
            create_build_script
            run_build "aab"
            ;;
        4)
            install_on_device
            ;;
        5)
            echo -e "${GREEN}Até logo!${NC}"
            exit 0
            ;;
        *)
            echo -e "${RED}Opção inválida${NC}"
            show_menu
            ;;
    esac
}

# Parse command line arguments
if [ $# -gt 0 ]; then
    case $1 in
        --dev|--development)
            detect_unity
            check_android_sdk
            prepare_build_dir
            create_build_script
            run_build "development"
            ;;
        --release)
            detect_unity
            check_android_sdk
            prepare_build_dir
            create_build_script
            run_build "release"
            ;;
        --aab)
            detect_unity
            check_android_sdk
            prepare_build_dir
            create_build_script
            run_build "aab"
            ;;
        --install)
            install_on_device
            ;;
        --help|-h)
            echo "Uso: $0 [opção]"
            echo ""
            echo "Opções:"
            echo "  --dev, --development  Build APK de desenvolvimento"
            echo "  --release             Build APK de release"
            echo "  --aab                 Build Android App Bundle (Google Play)"
            echo "  --install             Instalar APK no dispositivo conectado"
            echo "  --help, -h            Mostrar esta ajuda"
            echo ""
            echo "Sem argumentos, mostra menu interativo."
            ;;
        *)
            echo -e "${RED}Opção desconhecida: $1${NC}"
            echo "Use --help para ver opções disponíveis"
            exit 1
            ;;
    esac
else
    show_menu
fi
