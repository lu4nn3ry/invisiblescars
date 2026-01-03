# 🎮 Build Guide - Invisible Scars

## 🚀 Build Automático (Sem Unity Editor)

### Linux Build:
```bash
chmod +x tools/build_linux.sh
./tools/build_linux.sh
```

**Output:** `Build/Linux/InvisibleScars.x86_64`

### Via Unity Command Line:
```bash
# Linux
unity-editor -quit -batchmode -nographics \
  -projectPath "$(pwd)" \
  -buildLinux64Player "Build/Linux/InvisibleScars.x86_64" \
  -executeMethod BuildScript.BuildLinux

# Windows
unity-editor -quit -batchmode -nographics \
  -projectPath "$(pwd)" \
  -buildWindows64Player "Build/Windows/InvisibleScars.exe" \
  -executeMethod BuildScript.BuildWindows

# WebGL
unity-editor -quit -batchmode -nographics \
  -projectPath "$(pwd)" \
  -buildTarget WebGL \
  -executeMethod BuildScript.BuildWebGL
```

---

## 🎯 Build Manual (Unity Editor)

### 1. Abrir Unity:
```
Unity Hub → Open Project → invisiblescars
```

### 2. Build Settings:
```
File → Build Settings
```

### 3. Configurar:
- ✅ Add Open Scenes (MainMenu + GameScene)
- ✅ Platform: PC, Mac & Linux Standalone
- ✅ Target Platform: Linux
- ✅ Architecture: x86_64

### 4. Player Settings:
```
Player Settings:
  Company Name: [seu nome]
  Product Name: Invisible Scars
  Version: 1.0.0
  
  Icon: (opcional)
  
  Resolution and Presentation:
    Fullscreen Mode: Windowed
    Default Screen Width: 1920
    Default Screen Height: 1080
  
  Scripting Backend: Mono
```

### 5. Build:
```
Click "Build"
Escolher pasta: Build/Linux
Nome: InvisibleScars
Aguardar compilação
```

---

## 📦 Build Outputs

### Linux:
```
Build/Linux/
├── InvisibleScars.x86_64 (executável)
├── InvisibleScars_Data/ (dados do jogo)
│   ├── Managed/
│   ├── Resources/
│   ├── StreamingAssets/
│   └── ...
└── UnityPlayer.so
```

### Windows:
```
Build/Windows/
├── InvisibleScars.exe
├── InvisibleScars_Data/
└── UnityPlayer.dll
```

### WebGL:
```
Build/WebGL/
├── index.html
├── Build/
│   ├── InvisibleScars.data
│   ├── InvisibleScars.framework.js
│   ├── InvisibleScars.loader.js
│   └── InvisibleScars.wasm
└── TemplateData/
```

---

## 🎮 Executar Build

### Linux:
```bash
cd Build/Linux
chmod +x InvisibleScars.x86_64
./InvisibleScars.x86_64
```

### Windows:
```cmd
cd Build\Windows
InvisibleScars.exe
```

### WebGL:
```bash
cd Build/WebGL
python3 -m http.server 8000
# Abrir: http://localhost:8000
```

---

## 🐛 Troubleshooting

### Build falha:
```bash
# Ver log completo
cat build_log.txt

# Verificar cenas
ls -la Assets/Scenes/*.unity

# Verificar scripts
find Assets/Scripts -name "*.cs"
```

### Unity não encontrado:
```bash
# Localizar Unity
which unity-editor

# Ou especificar caminho
UNITY_PATH="/opt/unity/Editor/Unity" ./tools/build_linux.sh
```

### Permissões Linux:
```bash
# Dar permissão de execução
chmod +x Build/Linux/InvisibleScars.x86_64

# Ou recursivo
chmod -R +x Build/Linux/
```

### Falta de bibliotecas (Linux):
```bash
# Instalar dependências
sudo apt-get install libgl1-mesa-glx libxcursor1 libxrandr2
```

---

## 📊 Tamanhos Esperados

| Platform | Tamanho Aproximado |
|----------|-------------------|
| Linux | ~50-100 MB |
| Windows | ~50-100 MB |
| WebGL | ~30-60 MB |

---

## 🚀 Deploy

### Itch.io:
```bash
# Criar zip
cd Build
zip -r InvisibleScars-Linux.zip Linux/

# Upload em: https://itch.io/game/new
```

### Steam:
```bash
# Usar Steam SDK para criar depot
# Seguir: https://partner.steamgames.com/
```

### GitHub Releases:
```bash
# Criar release
gh release create v1.0.0 Build/Linux/InvisibleScars.x86_64
```

---

## ✅ Checklist Pré-Build

- [ ] Todas as cenas adicionadas em Build Settings
- [ ] Scripts compilam sem erro
- [ ] Assets importados corretamente
- [ ] Player Settings configurados
- [ ] Testado em Play mode
- [ ] Saves funcionando
- [ ] Áudio funcionando (se tiver)
- [ ] UI responsiva testada

---

## 🎯 Build Script Avançado

No Unity Editor:
```
Menu: Build → Build Linux
Menu: Build → Build Windows
Menu: Build → Build WebGL
```

O script `BuildScript.cs` também pode ser executado via linha de comando para CI/CD.

---

**Tempo de build:** 2-5 minutos
**Status:** Pronto para distribuição
**Platforms:** Linux, Windows, WebGL
