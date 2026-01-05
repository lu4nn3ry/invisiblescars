using UnityEngine;
using UnityEditor;

/// <summary>
/// Auto Tag Setup - Automatically creates required tags for the project
/// Runs automatically on Unity load
/// </summary>
[InitializeOnLoad]
public class AutoTagSetup
{
    static AutoTagSetup()
    {
        // Run on Unity editor load
        EditorApplication.delayCall += SetupRequiredTags;
    }

    [MenuItem("Tools/InvisibleScars/Setup Required Tags")]
    public static void SetupRequiredTags()
    {
        string[] requiredTags = new string[]
        {
            "Player",
            "NPC",
            "Collectible",
            "Interactable",
            "Animal",
            "CoconutTree",
            "HorseCart"
        };

        SerializedObject tagManager = new SerializedObject(
            AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tagsProp = tagManager.FindProperty("tags");

        bool needsUpdate = false;
        int tagsAdded = 0;

        foreach (string tag in requiredTags)
        {
            // Check if tag already exists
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

            // Add if not exists
            if (!found)
            {
                tagsProp.InsertArrayElementAtIndex(0);
                SerializedProperty newTag = tagsProp.GetArrayElementAtIndex(0);
                newTag.stringValue = tag;
                needsUpdate = true;
                tagsAdded++;
                Debug.Log($"✅ Tag '{tag}' criada automaticamente!");
            }
        }

        if (needsUpdate)
        {
            tagManager.ApplyModifiedProperties();
            Debug.Log($"🏷️ Setup de tags completo! {tagsAdded} tags adicionadas.");
        }
        else
        {
            Debug.Log("✓ Todas as tags necessárias já existem.");
        }
    }

    [MenuItem("Tools/InvisibleScars/Verify Tags")]
    public static void VerifyTags()
    {
        string[] requiredTags = new string[]
        {
            "Player",
            "NPC",
            "Collectible",
            "Interactable",
            "Animal",
            "CoconutTree",
            "HorseCart"
        };

        SerializedObject tagManager = new SerializedObject(
            AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
        SerializedProperty tagsProp = tagManager.FindProperty("tags");

        Debug.Log("=== VERIFICAÇÃO DE TAGS ===");

        foreach (string tag in requiredTags)
        {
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

            if (found)
            {
                Debug.Log($"✓ Tag '{tag}' existe");
            }
            else
            {
                Debug.LogWarning($"✗ Tag '{tag}' NÃO existe!");
            }
        }

        Debug.Log("=== FIM DA VERIFICAÇÃO ===");
    }
}
