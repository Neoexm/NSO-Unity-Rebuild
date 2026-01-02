using UnityEngine;
using UnityEditor;
using TMPro;
using System.Collections.Generic;

public class FontReplacer : EditorWindow
{
    private TMP_FontAsset oldFont;
    private TMP_FontAsset newFont;
    
    [MenuItem("Tools/Replace TMP Fonts")]
    public static void ShowWindow()
    {
        GetWindow<FontReplacer>("Font Replacer");
    }
    
    private void OnGUI()
    {
        GUILayout.Label("Replace TextMeshPro Fonts", EditorStyles.boldLabel);
        
        oldFont = (TMP_FontAsset)EditorGUILayout.ObjectField("Old Font", oldFont, typeof(TMP_FontAsset), false);
        newFont = (TMP_FontAsset)EditorGUILayout.ObjectField("New Font", newFont, typeof(TMP_FontAsset), false);
        
        if (GUILayout.Button("Replace in Scene"))
        {
            ReplaceInScene();
        }
        
        if (GUILayout.Button("Replace in All Prefabs"))
        {
            ReplaceInPrefabs();
        }
        
        if (GUILayout.Button("Replace Everywhere"))
        {
            ReplaceInScene();
            ReplaceInPrefabs();
        }
    }
    
    private void ReplaceInScene()
    {
        if (oldFont == null || newFont == null)
        {
            Debug.LogError("Both fonts must be assigned");
            return;
        }
        
        int count = 0;
        var tmpTexts = FindObjectsOfType<TMP_Text>(true);
        
        foreach (var tmp in tmpTexts)
        {
            if (tmp.font == oldFont)
            {
                Undo.RecordObject(tmp, "Replace Font");
                tmp.font = newFont;
                EditorUtility.SetDirty(tmp);
                count++;
            }
        }
        
        Debug.Log($"Replaced font in {count} scene objects");
    }
    
    private void ReplaceInPrefabs()
    {
        if (oldFont == null || newFont == null)
        {
            Debug.LogError("Both fonts must be assigned");
            return;
        }
        
        int count = 0;
        string[] guids = AssetDatabase.FindAssets("t:Prefab");
        
        for (int i = 0; i < guids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[i]);
            
            if (EditorUtility.DisplayCancelableProgressBar("Replacing Fonts in Prefabs", path, (float)i / guids.Length))
            {
                break;
            }
            
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) continue;
            
            var tmpTexts = prefab.GetComponentsInChildren<TMP_Text>(true);
            bool modified = false;
            
            foreach (var tmp in tmpTexts)
            {
                if (tmp.font == oldFont)
                {
                    tmp.font = newFont;
                    modified = true;
                    count++;
                }
            }
            
            if (modified)
            {
                EditorUtility.SetDirty(prefab);
            }
        }
        
        EditorUtility.ClearProgressBar();
        AssetDatabase.SaveAssets();
        Debug.Log($"Replaced font in {count} prefab components");
    }
}
