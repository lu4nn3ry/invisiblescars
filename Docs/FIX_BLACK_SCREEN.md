# 🐛 Fix: Tela Preta no Menu

## Problema:
Ao iniciar o jogo, o menu aparece todo preto em vez de mostrar o background e os botões.

## Causas Prováveis:

### 1. Camera Faltando
Unity precisa de uma Camera na cena para renderizar qualquer coisa.

### 2. EventSystem Faltando
Sem EventSystem, os botões não funcionam e podem não aparecer.

### 3. Background Image não Carregado
Sprite pode não estar configurado corretamente.

### 4. Canvas RenderMode Incorreto
Canvas pode estar em modo errado.

### 5. Lighting/Skybox
Cena pode estar muito escura.

---

## 🔧 SOLUÇÕES:

### Solução 1 - Adicionar Camera e EventSystem à Scene

Vou atualizar UIBuilder.cs para criar automaticamente:
- Main Camera
- Directional Light
- EventSystem

### Solução 2 - Verificar Import Settings das Imagens

As imagens em Resources/GUI/ precisam ter:
- Texture Type: Sprite (2D and UI)
- Max Size: 2048 ou maior
- Compression: None para qualidade

### Solução 3 - Canvas Settings

Canvas deve ter:
- Render Mode: Screen Space - Overlay
- Canvas Scaler com Reference Resolution 1920x1080


---

## ✅ CORREÇÕES APLICADAS:

### 1. UIBuilder.cs Atualizado:

**CreateMainMenuUI():**
- ✅ Adiciona Main Camera automaticamente
- ✅ Adiciona Directional Light
- ✅ Adiciona EventSystem (para UI funcionar)
- ✅ Background com fallback se imagem não carregar
- ✅ Canvas Scaler configurado corretamente

**CreateGameUI():**
- ✅ Adiciona Main Camera
- ✅ Adiciona Light
- ✅ Adiciona EventSystem

### 2. Import Settings para Imagens:

Criar script de import automático para garantir que todas as imagens em Resources/GUI/ sejam Sprites.

---

## 🎯 Para Testar:

1. **Deletar scenes antigas:**
   ```
   Delete MainMenu.unity e GameScene.unity
   ```

2. **Recriar no Unity:**
   ```
   File → New Scene → Save as MainMenu
   Tools → Build Ren'Py UI → Create Main Menu UI
   
   File → New Scene → Save as GameScene  
   Tools → Build Ren'Py UI → Create Game UI
   ```

3. **Verificar:**
   - Main Camera deve aparecer na Hierarchy
   - EventSystem deve aparecer
   - Background deve estar visível
   - Botões devem funcionar

---

## 🐛 Se Ainda Estiver Preto:

### Debug Checklist:
1. Verificar Console do Unity para erros
2. Verificar que main_menu.png está em Resources/GUI/
3. Verificar import settings da imagem (deve ser Sprite 2D/UI)
4. Verificar que Camera está na posição (0, 0, -10)
5. Verificar que Canvas está em Screen Space Overlay

### Solução Manual:
Se o script não funcionar, criar manualmente:
1. GameObject → Camera → Main Camera
2. GameObject → Light → Directional Light
3. GameObject → UI → Event System
4. GameObject → UI → Canvas
5. Configurar Canvas Scaler

