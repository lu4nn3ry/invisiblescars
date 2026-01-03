# Controles Touch para Android/iOS

## Descrição
Sistema de controles touch adicionado ao jogo com botões virtuais na tela.

## Componentes Criados

### 1. TouchController.cs
- Gerencia os botões virtuais na tela
- Detecta toques e converte em comandos de movimento
- Botões:
  - **◄ (Esquerda)**: Move o personagem para a esquerda
  - **► (Direita)**: Move o personagem para a direita
  - **▲ (Pular)**: Faz o personagem pular

### 2. MobileTouchSetup.cs
- Cria automaticamente o TouchController em plataformas móveis
- Adicione este componente ao GameController ou qualquer GameObject na cena

### 3. PlayerController.cs (Modificado)
- Agora detecta automaticamente se há TouchController disponível
- Usa controles touch em plataformas móveis
- Mantém suporte para teclado no editor e PC

## Como Usar

### Opção 1: Adicionar via Unity Editor
1. Abra a cena principal (SampleScene)
2. Selecione o GameObject "GameController"
3. Clique em "Add Component"
4. Procure por "Mobile Touch Setup"
5. Adicione o componente

### Opção 2: Criar GameObject manualmente
1. Na cena, crie um novo GameObject vazio
2. Renomeie para "TouchController"
3. Adicione o componente "TouchController"
4. Opcionalmente, ajuste as configurações no Inspector:
   - Button Size: Tamanho dos botões (padrão: 100)
   - Button Opacity: Transparência (padrão: 0.5)
   - Cores dos botões

## Personalização

Você pode ajustar os seguintes parâmetros no Inspector do TouchController:

- **Button Size**: Tamanho dos botões em pixels
- **Button Opacity**: Transparência dos botões (0-1)
- **Left/Right/Jump Button Color**: Cores personalizadas para cada botão

## Teste no Editor

Os controles touch funcionam no Unity Editor usando o mouse:
- Clique e segure nos botões para testar
- Funciona tanto no Game View quanto em builds Android

## Build para Android

Os controles serão automaticamente ativados ao fazer build para Android ou iOS.
Certifique-se de que o MobileTouchSetup está presente na cena antes de fazer o build.

## Compatibilidade

- ✅ Android (Testado)
- ✅ iOS (Compatível)
- ✅ Unity Editor (Para testes)
- ✅ Mantém compatibilidade com controles de teclado
