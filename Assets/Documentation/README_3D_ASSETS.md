# 3D Assets Guide - InvisibleScars

## Estrutura de Pastas

```
Assets/
├── Models/               # Modelos 3D
│   ├── Characters/      # Mia, Fernando (personagens jogáveis)
│   ├── NPCs/           # Personagens não-jogáveis
│   ├── Props/          # Objetos (móveis, itens)
│   └── Environments/   # Cenários, ambientes
│
├── Animations/          # Animações
│   ├── Characters/     # Animações de Mia e Fernando
│   └── NPCs/          # Animações de NPCs
│
├── Textures/           # Texturas e mapas
│   ├── Characters/    # Texturas de personagens
│   ├── Props/        # Texturas de objetos
│   └── Environments/ # Texturas de cenários
│
└── Materials/         # Materiais do Unity
    ├── Characters/   
    ├── Props/       
    └── Environments/
```

## Formatos Suportados

### Modelos 3D (coloque em Assets/Models/)
- **.FBX** ⭐ **RECOMENDADO** - Melhor compatibilidade, suporta animações
- **.OBJ** - Apenas geometria, sem animações
- **.blend** - Blender (requer Blender instalado)
- **.dae** - Collada

### Texturas (coloque em Assets/Textures/)
- **.PNG** ⭐ **RECOMENDADO** - Transparência, sem compressão
- **.JPG** - Fotos, backgrounds
- **.TGA** - Alta qualidade
- **.PSD** - Photoshop (mantém camadas)

## Como Importar

1. **Personagens (Mia/Fernando):**
   - Exporte do Blender/Maya como `.fbx`
   - Coloque em `Assets/Models/Characters/`
   - Nomeie: `Mia.fbx`, `Fernando.fbx`

2. **Animações:**
   - Exporte animações separadas: `Mia@Idle.fbx`, `Mia@Walk.fbx`, `Mia@Talk.fbx`
   - Coloque em `Assets/Animations/Characters/`

3. **NPCs:**
   - Coloque em `Assets/Models/NPCs/`
   - Exemplo: `Ellysa.fbx`, `Therapist.fbx`

4. **Props (objetos):**
   - Móveis, itens de cena
   - Coloque em `Assets/Models/Props/`

## Configurações Recomendadas

### No Blender (antes de exportar):
- **Scale:** 1.0 (Unity usa escala 1:1)
- **Apply Transforms** antes de exportar
- **Triangular faces** para melhor compatibilidade
- **Rig:** Usar Armature para personagens animados

### Exportação FBX do Blender:
- ✅ Selected Objects
- ✅ Apply Scalings: FBX All
- ✅ Forward: -Z Forward
- ✅ Up: Y Up
- ✅ Apply Unit
- ✅ Bake Animation (se tiver animação)

### Nas configurações do Unity:
- **Scale Factor:** 1
- **Rig Type:** Humanoid (para personagens)
- **Animation Type:** Legacy ou Mecanim

## Exemplo de Workflow

1. Crie seu modelo no Blender
2. Exporte como `Mia.fbx`
3. Copie para `Assets/Models/Characters/Mia.fbx`
4. No Unity, selecione o arquivo
5. Na aba Inspector, configure:
   - Rig → Animation Type: Humanoid
   - Materials → Extract Materials
6. Arraste para a cena!

## Dicas

- Mantenha polígonos baixos para visual novels (2k-5k tris por personagem)
- Use texturas 2048x2048 ou menores
- Nomeie os ossos do rig em inglês (Spine, Head, LeftArm, etc)
- Separe meshes: corpo, cabelo, roupas (para customização)
