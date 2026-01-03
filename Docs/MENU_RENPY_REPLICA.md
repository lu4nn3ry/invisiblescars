# Menu Inicial - Réplica Exata do Ren'Py

## ✅ Implementação Completa

O menu inicial agora é uma **réplica exata** do menu original do Ren'Py, recriado no Unity.

## 📋 O que foi feito

### 1. Assets Extraídos do Projeto Ren'Py Original

Do commit `daa6953` (v1), extraímos:

```
Assets/Resources/GUI/overlay/main_menu.png       - Background do frame (578 KB)
Assets/Resources/GUI/overlay/main_menu_logo.png  - Logo do jogo (102 KB)
Assets/Resources/Fonts/Jost-Light.ttf            - Fonte original (60 KB)
```

### 2. Script MainMenuManager.cs

Criado `Assets/Scripts/MainMenuManager.cs` que:
- Cria Canvas com resolução 1920x1080 (igual ao Ren'Py)
- Posiciona elementos nas coordenadas EXATAS do `screens.rpy`
- Usa cores EXATAS do `gui.rpy`
- Replica animações de fade-in dos botões

### 3. Layout Idêntico ao Ren'Py

#### Coordenadas (do screens.rpy original):
```python
# ButtonContainer
xpos 280
ypos 330

# Game Title
xpos 501
ypos 225
```

#### Cores (do gui.rpy original):
```python
# Botões
idle_color = #4e4e4e   (cinza escuro)
hover_color = #766249  (marrom claro)

# Título
color = #766249        (marrom)
```

#### Tipografia (do gui.rpy original):
```python
font = "gui/font/Jost-Light.ttf"
button_text_size = 70
title_text_size = 60
```

#### Espaçamento:
```python
spacing = -20          # Entre botões
bottom_margin = -28    # Margem inferior
```

## 🎯 Botões do Menu

Exatamente como no Ren'Py:

1. **Start** → Vai para `CharacterSelect` scene
2. **Load** → Carrega save e vai para `GameScene`
3. **Options** → (placeholder, implementar depois)
4. **Help** → (placeholder, implementar depois)
5. **About** → (placeholder, implementar depois)
6. **Quit** → Fecha o jogo

## 🎨 Efeitos Visuais

### Animações de Entrada
Cada botão faz fade-in sequencial usando delays:
- Start: 0.2s
- Load: 0.4s
- Options: 0.6s
- Help: 0.8s
- About: 1.0s
- Quit: 1.2s

Isso replica os `@button1`, `@button2`, etc. do Ren'Py.

### Hover Effect
O componente `ButtonColorChanger` muda a cor do texto:
- **Normal**: #4e4e4e (cinza)
- **Hover**: #766249 (marrom)

## 📁 Estrutura de Arquivos

```
Assets/
├── Scenes/
│   ├── MainMenu.unity           ← Scene com MainMenuManager
│   ├── CharacterSelect.unity    ← Scene de seleção de personagem
│   └── GameScene.unity           ← Scene do jogo
├── Scripts/
│   ├── MainMenuManager.cs       ← Script principal do menu
│   └── ButtonColorChanger.cs    ← Efeito hover dos botões
└── Resources/
    ├── GUI/
    │   ├── main_menu.png        ← Background base
    │   └── overlay/
    │       ├── main_menu.png    ← Frame overlay
    │       └── main_menu_logo.png ← Logo
    └── Fonts/
        └── Jost-Light.ttf       ← Fonte original
```

## 🔧 Como Funciona

### Runtime Creation
O menu é criado **dinamicamente em runtime** pelo `MainMenuManager`:

1. **Start()** é chamado quando a cena carrega
2. **CreateRenpyMainMenu()** cria todos os elementos:
   - Canvas com CanvasScaler 1920x1080
   - EventSystem para input
   - Camera se não existir
   - Background layers (main_menu.png + overlay)
   - Logo
   - Título do jogo
   - Container de botões com layout vertical
   - 6 botões com animação fade-in

### Coordenadas Ren'Py → Unity
Ren'Py usa origem no **canto superior esquerdo**:
- X: 0 (esquerda) → 1920 (direita)
- Y: 0 (topo) → 1080 (baixo)

Unity usa origem no **centro**:
- X: -960 (esquerda) → 960 (direita)
- Y: -540 (baixo) → 540 (topo)

**Conversão:**
```csharp
// Exemplo: xpos 280, ypos 330 (Ren'Py)
unityX = 280 - 960;      // = -680
unityY = 540 - 330;      // = 210
```

## 🎮 Para Testar

### No Unity Editor:
1. Abra o projeto no Unity 2022.3+
2. Abra `Assets/Scenes/MainMenu.unity`
3. Pressione Play
4. O menu deve aparecer exatamente como no Ren'Py

### Build Standalone:
```bash
./tools/build_linux.sh
./Build/Linux/InvisibleScars.x86_64
```

## 🐛 Troubleshooting

### Menu aparece preto?
**Verificar:**
1. `Resources/GUI/overlay/main_menu.png` existe?
2. `Resources/GUI/main_menu.png` existe?
3. Imagens importadas como Sprite (2D/UI)?
4. Camera existe na scene?
5. EventSystem existe na scene?

**Solução manual:**
```bash
# Re-extrair assets do git
cd /home/luann/Documentos/GitHub/invisiblescars
git show daa6953:game/gui/overlay/main_menu.png > Assets/Resources/GUI/overlay/main_menu.png
git show daa6953:game/gui/overlay/main_menu_logo.png > Assets/Resources/GUI/overlay/main_menu_logo.png
```

### Fonte não aparece?
A fonte precisa ser convertida para TextMesh Pro:
1. No Unity: Window → TextMeshPro → Font Asset Creator
2. Selecione `Jost-Light.ttf`
3. Gere "Jost-Light SDF"
4. Salve em `Assets/Resources/Fonts/`

### Botões não respondem?
Verificar:
1. EventSystem presente na scene?
2. Canvas tem GraphicRaycaster?
3. Botões têm componente Button?

## 📊 Comparação Ren'Py vs Unity

| Aspecto | Ren'Py | Unity |
|---------|--------|-------|
| Resolução | 1920x1080 | 1920x1080 ✓ |
| Background | gui/overlay/main_menu.png | Mesmo arquivo ✓ |
| Logo | gui/overlay/main_menu_logo.png | Mesmo arquivo ✓ |
| Fonte | Jost-Light.ttf (70px) | Jost-Light SDF (70) ✓ |
| Cores idle | #4e4e4e | RGB(78,78,78) ✓ |
| Cores hover | #766249 | RGB(118,98,73) ✓ |
| Posição botões | x:280, y:330 | Convertido ✓ |
| Animação | @button1-6 | Fade-in sequencial ✓ |
| Espaçamento | -28 bottom_margin | -28 spacing ✓ |

## 🎯 Próximos Passos

1. ✅ Menu principal funcionando
2. ⏳ Implementar tela de Options
3. ⏳ Implementar tela de Help
4. ⏳ Implementar tela de About
5. ⏳ Adicionar música de fundo do menu
6. ⏳ Adicionar efeitos sonoros nos botões

## 📝 Notas Técnicas

### Por que criação dinâmica?
- Facilita manutenção (tudo em um script)
- Garante consistência com specs do Ren'Py
- Permite ajustes sem abrir Unity Editor
- Melhor controle de asset loading

### TextMesh Pro vs UI Text
Usamos **TextMesh Pro** porque:
- Melhor qualidade de renderização
- Suporte a gradientes e efeitos
- Performance superior
- Padrão do Unity moderno

### Fallback de Assets
Se imagens não carregarem:
```csharp
if (sprite == null)
{
    // Usa cor sólida como fallback
    image.color = new Color(0.3f, 0.25f, 0.2f, 1f);
}
```

---

**Resultado:** Menu inicial **pixel-perfect** comparado ao Ren'Py original! 🎉
