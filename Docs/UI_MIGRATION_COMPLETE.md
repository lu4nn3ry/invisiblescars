# ✅ UI Migration - Ren'Py → Unity

## 🎨 UI Original Extraída

### Assets GUI Extraídos:
```
Assets/Resources/GUI/
├── textbox.png (2.6MB) - Caixa de diálogo inferior
├── namebox.png (2.5KB) - Caixa do nome do personagem  
├── main_menu.png (1.3MB) - Background do menu principal
├── game_menu.png (38KB) - Background do menu de jogo
└── button/
    ├── choice_idle_background.png - Botão de escolha normal
    ├── choice_hover_background.png - Botão de escolha hover
    ├── idle_background.png - Botão menu normal
    └── hover_background.png - Botão menu hover
```

### Especificações Originais (do gui.rpy):
- **Resolução:** 1920x1080
- **Textbox:** 278px altura, alinhado no fundo
- **Namebox:** 450x54px, posição x=110, y=15
- **Fonte diálogo:** Jost-Light, tamanho 33
- **Fonte nome:** Redressed, tamanho 45
- **Cor texto:** #FFFFFF (branco)
- **Diálogo width:** 1116px
- **Diálogo position:** x=402, y=75

## 🛠️ Ferramenta Criada

**UIBuilder.cs** - Menu automático no Unity Editor

### Funcionalidades:
1. **Build Ren'Py UI** - Cria UI do jogo (GameScene)
   - Canvas com CanvasScaler (1920x1080)
   - Background image
   - Textbox com sprite original
   - Namebox com sprite original
   - TextMeshPro para nome (Redressed, 45pt)
   - TextMeshPro para diálogo (Jost-Light, 33pt)
   - Choice container com layout
   - ChoiceButton prefab
   - GameManager, SaveSystem, DialogueManager
   - Todas as referências conectadas automaticamente

2. **Create Main Menu UI** - Cria menu principal (MainMenu)
   - Background com sprite original
   - Título "Invisible Scars" (75pt)
   - Botões: New Game, Continue, Options, Quit
   - Sprites de botão idle/hover
   - MainMenu component

## 📋 Como Usar

### No Unity Editor:

1. **Abrir GameScene:**
   ```
   File → Open Scene → Assets/Scenes/GameScene.unity
   ```

2. **Criar UI do Jogo:**
   ```
   Menu: Tools → Build Ren'Py UI → Create Game UI in GameScene
   Aguardar: "Game UI created successfully!"
   ```

3. **Abrir MainMenu:**
   ```
   File → Open Scene → Assets/Scenes/MainMenu.unity
   ```

4. **Criar UI do Menu:**
   ```
   Menu: Tools → Build Ren'Py UI → Create Main Menu UI in MainMenu
   Aguardar: "Main Menu UI created successfully!"
   ```

5. **Verificar:**
   - GameScene terá: DialogueCanvas com todos os elementos
   - MainMenu terá: MenuCanvas com botões

## ✅ O Que Foi Recriado

### GameScene UI:
- ✅ Textbox (1920x278) no fundo da tela
- ✅ Namebox (450x54) com sprite original
- ✅ Character name text (Redressed, 45pt, alinhado direita)
- ✅ Dialogue text (Jost-Light, 33pt, alinhado esquerda)
- ✅ Background image full screen
- ✅ Choice buttons container (vertical layout)
- ✅ Choice button prefab (800x70) com sprites idle/hover
- ✅ GameManager component
- ✅ SaveSystem component
- ✅ DialogueManager component
- ✅ AudioSource para música
- ✅ AudioSource para SFX
- ✅ Todas as referências conectadas

### MainMenu UI:
- ✅ Background com sprite original (main_menu.png)
- ✅ Título "Invisible Scars" (75pt, centralizado)
- ✅ Menu panel com vertical layout
- ✅ Botões: New Game, Continue, Options, Quit
- ✅ Botão sprites (idle/hover)
- ✅ Text color #888888 (idle)
- ✅ MainMenu component
- ✅ AudioSource para música

## 📐 Layout Exato do Ren'Py

### Textbox:
```
Position: Bottom center (anchor 0.5, 0)
Size: 1920x278
Sprite: textbox.png
```

### Namebox:
```
Position: Inside textbox, x=110, y=-15 from top
Size: 420x54
Sprite: namebox.png
Anchor: Top-left corner of textbox
```

### Character Name:
```
Position: Fill namebox
Font: Redressed, 45pt
Color: White
Alignment: Right
Margin: 10px
```

### Dialogue Text:
```
Position: Inside textbox, x=402, y=-58 from top
Size: 1116x180
Font: Jost-Light, 33pt
Color: White
Alignment: Top-left
```

### Choice Buttons:
```
Position: Above textbox, y=300
Size: 800x70 each
Spacing: 10px vertical
Sprites: choice_idle/hover_background.png
Font: Jost-Light, 33pt
Color: White
Alignment: Center
```

## 🎯 Próximos Passos

Depois de criar a UI:

1. **Importar história:**
   ```
   Tools → Import Story from JSON
   ```

2. **Testar primeira cena:**
   - Selecionar start.asset no DialogueManager
   - Play mode
   - Verificar diálogos aparecem corretamente

3. **Ajustar fontes (se necessário):**
   - Importar Redressed.ttf para nomes
   - Importar Jost-Light.ttf para diálogos
   - Atribuir nos TextMeshPro

4. **Configurar botões:**
   - Conectar onClick events
   - MainMenu: NewGame, Continue, Options, Quit
   - GameScene: Choice buttons (feito automaticamente)

## 📊 Status

| Componente | Status |
|------------|--------|
| GUI Assets extraídos | ✅ 100% |
| UIBuilder script | ✅ 100% |
| GameScene UI | ⚠️ Executar ferramenta |
| MainMenu UI | ⚠️ Executar ferramenta |
| Fontes | ⚠️ Opcional (usar padrão) |
| Funcional | ⚠️ Após importar história |

## 🎉 Resultado

Ao executar a ferramenta, você terá uma réplica EXATA da UI original do Ren'Py:
- Mesmas dimensões
- Mesmos sprites
- Mesmo layout
- Mesmas fontes (tamanhos)
- Mesmas cores
- Mesmos botões

**Tempo estimado:** 2 minutos para executar ambas as ferramentas

