# Como Criar as Tags Necessárias no Unity

## 🏷️ Tags Requeridas

O projeto InvisibleScars precisa das seguintes tags para funcionar corretamente:

### Tags Obrigatórias

1. **Player** - Já existe (tag padrão Unity)
2. **NPC** - Para shopkeepers e NPCs interativos
3. **Collectible** - Para itens coletáveis
4. **Interactable** - Para objetos interativos (opcional)

---

## 📝 Como Criar Tags no Unity

### Método 1: Via Inspector

1. Abra o Unity Editor
2. Vá em **Edit → Project Settings**
3. Selecione **Tags and Layers** no menu lateral
4. Na seção **Tags**, clique no **+** para adicionar nova tag
5. Digite o nome da tag
6. Clique em **Save**

### Método 2: Via Script (Automático)

Execute este código no Unity uma vez:

```csharp
using UnityEngine;
using UnityEditor;

public class TagSetup
{
    [MenuItem("Tools/Setup Required Tags")]
    public static void SetupTags()
    {
        string[] requiredTags = new string[] 
        { 
            "NPC", 
            "Collectible", 
            "Interactable" 
        };
        
        SerializedObject tagManager = new SerializedObject(
            AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tagsProp = tagManager.FindProperty("tags");
        
        foreach (string tag in requiredTags)
        {
            // Verifica se tag já existe
            bool found = false;
            for (int i = 0; i < tagsProp.arraySize; i++)
            {
                SerializedProperty t = tagsProp.GetArrayElementAtIndex(i);
                if (t.stringValue.Equals(tag))
                {
                    found = true;
                    break;
                }
            }
            
            // Adiciona se não existir
            if (!found)
            {
                tagsProp.InsertArrayElementAtIndex(0);
                SerializedProperty newTag = tagsProp.GetArrayElementAtIndex(0);
                newTag.stringValue = tag;
                Debug.Log($"Tag '{tag}' criada!");
            }
            else
            {
                Debug.Log($"Tag '{tag}' já existe");
            }
        }
        
        tagManager.ApplyModifiedProperties();
        Debug.Log("✅ Setup de tags completo!");
    }
}
```

Depois acesse: **Tools → Setup Required Tags**

---

## 🎯 Uso das Tags

### Tag: NPC

**Onde é usada:**
- `NPCShopkeeper.cs` - Define automaticamente em Awake()
- `ColossusEnemy.cs` - Detecta NPCs para atacar
- `EllysaPlayerController.cs` - Detecta NPCs para interação

**Código:**
```csharp
gameObject.tag = "NPC";
```

### Tag: Collectible

**Onde é usada:**
- `CollectibleItem.cs` - Define automaticamente em Start()
- `EllysaPlayerController.CheckCollectibles()` - Detecta itens

**Código:**
```csharp
if (col.CompareTag("Collectible"))
{
    // Coleta o item
}
```

### Tag: Interactable (Opcional)

**Onde é usada:**
- `EllysaPlayerController.CheckInteraction()` - Objetos gerais interativos
- Pode ser usada para portas, alavancas, baús, etc.

**Código:**
```csharp
if (col.CompareTag("Interactable"))
{
    // Permite interação
}
```

---

## ⚠️ Erro se Tags Não Existirem

Se as tags não estiverem criadas, você verá:

```
Tag: NPC is not defined.
UnityEngine.Component:CompareTag (string)
```

**Solução:** Criar as tags usando os métodos acima.

---

## 🔧 Verificação de Tag Segura

Se quiser evitar erros quando tag não existe, use:

```csharp
// Método inseguro (gera erro se tag não existir)
if (col.CompareTag("NPC"))

// Método seguro
if (col.gameObject.tag == "NPC")

// Método mais seguro ainda
if (col.gameObject.tag != "Untagged" && col.CompareTag("NPC"))
```

---

## 📋 Checklist de Setup

- [ ] Criar tag "NPC"
- [ ] Criar tag "Collectible"  
- [ ] Criar tag "Interactable" (opcional)
- [ ] Verificar que NPCs recebem tag automaticamente
- [ ] Verificar que coletáveis recebem tag automaticamente
- [ ] Testar interações no jogo

---

## 🎮 Teste no Unity

1. Criar as tags
2. Abrir cena `start3d.unity`
3. Play
4. Verificar console - não deve haver erros de tag
5. NPCs devem interagir corretamente
6. Coletáveis devem ser detectados
7. Colossus deve detectar NPCs

---

## 💡 Dica

As tags **NPC** e **Collectible** são definidas automaticamente pelos scripts, então você só precisa:

1. **Criar as tags no Unity** (uma vez)
2. **Os scripts fazem o resto**

Não precisa atribuir manualmente nos GameObjects!

