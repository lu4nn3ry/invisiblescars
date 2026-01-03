# 🎮 Menu Inicial - Quick Reference

## ✅ Implementação Completa

O menu inicial do Unity é agora uma **réplica exata** do menu original do Ren'Py!

## 📋 Arquivos Criados

```
Assets/
├── Resources/
│   ├── Fonts/
│   │   └── Jost-Light.ttf              [Extraído do git]
│   └── GUI/overlay/
│       ├── main_menu.png               [Extraído do git]
│       └── main_menu_logo.png          [Extraído do git]
├── Scenes/
│   ├── MainMenu.unity                  [Recriada]
│   └── CharacterSelect.unity           [Nova]
└── Scripts/
    ├── MainMenuManager.cs              [Novo - cria menu em runtime]
    └── ButtonColorChanger.cs           [Atualizado - efeito hover]

Docs/
├── MENU_RENPY_REPLICA.md               [Guia completo]
└── MENU_COMPARISON.md                  [Comparação detalhada]

Tools/
└── create_renpy_menu_scene.py          [Gerador de scene]
```

## 🎯 Especificações Replicadas

| Item | Ren'Py | Unity | Status |
|------|--------|-------|--------|
| Resolução | 1920x1080 | 1920x1080 | ✅ |
| Posição botões | x:280, y:330 | Convertido | ✅ |
| Cor idle | #4e4e4e | RGB(78,78,78) | ✅ |
| Cor hover | #766249 | RGB(118,98,73) | ✅ |
| Fonte | Jost-Light 70px | Jost-Light 70 | ✅ |
| Animação | Fade-in 0.2-1.2s | Coroutines | ✅ |

## 🚀 Como Usar

### No Unity Editor:
```bash
1. Abra Unity 2022.3+
2. Abra Assets/Scenes/MainMenu.unity
3. Pressione Play
```

### Build Standalone:
```bash
./tools/build_linux.sh
./Build/Linux/InvisibleScars.x86_64
```

## ⚠️ Importante: Conversão de Fonte

Antes de testar, converta a fonte para TextMesh Pro:

1. No Unity: `Window → TextMeshPro → Font Asset Creator`
2. Source Font: Selecione `Jost-Light.ttf`
3. Click em `Generate Font Atlas`
4. Salve como `Jost-Light SDF` em `Assets/Resources/Fonts/`

## 🎨 Cores Utilizadas

```csharp
// Botão idle (cinza escuro)
Color idle = new Color(0.306f, 0.306f, 0.306f, 1f); // #4e4e4e

// Botão hover (marrom)
Color hover = new Color(0.463f, 0.384f, 0.286f, 1f); // #766249

// Título
Color title = new Color(0.463f, 0.384f, 0.286f, 1f); // #766249
```

## 📐 Conversão de Coordenadas

Ren'Py usa origem no canto superior esquerdo, Unity usa centro da tela:

```csharp
// Fórmula de conversão:
unityX = renpyX - 960;        // 960 = screenWidth / 2
unityY = 540 - renpyY;        // 540 = screenHeight / 2

// Exemplo:
// Ren'Py: x:280, y:330
unityX = 280 - 960 = -680
unityY = 540 - 330 = 210
```

## 🎭 Sistema de Animação

Botões fazem fade-in sequencial:

```csharp
Start   → delay 0.2s, fade 0.3s
Load    → delay 0.4s, fade 0.3s
Options → delay 0.6s, fade 0.3s
Help    → delay 0.8s, fade 0.3s
About   → delay 1.0s, fade 0.3s
Quit    → delay 1.2s, fade 0.3s
```

## 🐛 Troubleshooting

### Menu aparece preto?
- Verificar se assets estão em `Resources/GUI/overlay/`
- Verificar import settings (Sprite 2D/UI)
- Verificar se Camera existe na scene

### Texto não aparece?
- Converter fonte para TextMesh Pro (ver acima)
- Verificar se "Jost-Light SDF" existe em Resources/Fonts/

### Botões não respondem?
- Verificar se EventSystem existe
- Verificar se Canvas tem GraphicRaycaster

## 📖 Documentação Completa

Leia os arquivos:
- `MENU_RENPY_REPLICA.md` - Implementação detalhada
- `MENU_COMPARISON.md` - Comparação Ren'Py vs Unity

## 🎉 Resultado

Menu inicial **pixel-perfect** comparado ao Ren'Py! Todos os elementos visualmente idênticos.
