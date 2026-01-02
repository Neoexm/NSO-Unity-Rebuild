using UnityEngine;
using UnityEditor;
using TMPro;
using System.Collections.Generic;
using System.Linq;

public class TMPFontFixer : EditorWindow
{
    private TMP_FontAsset replacementFont;
    private List<string> missingCharacters = new List<string>();
    
    [MenuItem("Tools/Fix TMP Font Issues")]
    public static void ShowWindow()
    {
        GetWindow<TMPFontFixer>("TMP Font Fixer");
    }
    
    private void OnGUI()
    {
        GUILayout.Label("TextMeshPro Font Fixer", EditorStyles.boldLabel);
        
        replacementFont = (TMP_FontAsset)EditorGUILayout.ObjectField("Replacement Font", replacementFont, typeof(TMP_FontAsset), false);
        
        if (GUILayout.Button("Find Broken Font References"))
        {
            FindBrokenReferences();
        }
        
        if (GUILayout.Button("Fix All Broken References"))
        {
            if (replacementFont == null)
            {
                EditorUtility.DisplayDialog("Error", "Please assign a replacement font first", "OK");
                return;
            }
            FixBrokenReferences();
        }
        
        if (GUILayout.Button("Remove Missing Scripts"))
        {
            RemoveMissingScripts();
        }
        
        EditorGUILayout.Space();
        GUILayout.Label("Emoji Support", EditorStyles.boldLabel);
        
        if (GUILayout.Button("Add Emoji Support to Font"))
        {
            if (replacementFont == null)
            {
                EditorUtility.DisplayDialog("Error", "Please assign a font first", "OK");
                return;
            }
            AddEmojiSupport();
        }
        
        if (GUILayout.Button("FIX EVERYTHING"))
        {
            if (replacementFont == null)
            {
                EditorUtility.DisplayDialog("Error", "Please assign a replacement font first", "OK");
                return;
            }
            RemoveMissingScripts();
            FixBrokenReferences();
            AddEmojiSupport();
        }
    }
    
    private void RemoveMissingScripts()
    {
        int sceneCount = 0;
        int prefabCount = 0;
        
        var allObjects = FindObjectsOfType<GameObject>(true);
        foreach (var go in allObjects)
        {
            int count = GameObjectUtility.RemoveMonoBehavioursWithMissingScript(go);
            if (count > 0)
            {
                sceneCount += count;
                EditorUtility.SetDirty(go);
                Debug.Log($"Removed {count} missing scripts from: {GetGameObjectPath(go)}", go);
            }
        }
        
        string[] guids = AssetDatabase.FindAssets("t:Prefab");
        for (int i = 0; i < guids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[i]);
            
            if (EditorUtility.DisplayCancelableProgressBar("Removing Missing Scripts", path, (float)i / guids.Length))
            {
                break;
            }
            
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) continue;
            
            var allChildren = prefab.GetComponentsInChildren<Transform>(true);
            bool modified = false;
            
            foreach (var child in allChildren)
            {
                int count = GameObjectUtility.RemoveMonoBehavioursWithMissingScript(child.gameObject);
                if (count > 0)
                {
                    prefabCount += count;
                    modified = true;
                    Debug.Log($"Removed {count} missing scripts from: {path} -> {GetGameObjectPath(child.gameObject)}", prefab);
                }
            }
            
            if (modified)
            {
                EditorUtility.SetDirty(prefab);
            }
        }
        
        EditorUtility.ClearProgressBar();
        AssetDatabase.SaveAssets();
        
        EditorUtility.DisplayDialog("Cleanup Complete", 
            $"Removed {sceneCount} missing scripts from scene\n" +
            $"Removed {prefabCount} missing scripts from prefabs", "OK");
    }
    
    private void FindBrokenReferences()
    {
        int sceneCount = 0;
        int prefabCount = 0;
        
        var sceneTMPs = FindObjectsOfType<TMP_Text>(true);
        foreach (var tmp in sceneTMPs)
        {
            if (tmp.font == null)
            {
                Debug.LogWarning($"Broken font reference in scene: {GetGameObjectPath(tmp.gameObject)}", tmp.gameObject);
                sceneCount++;
            }
        }
        
        string[] guids = AssetDatabase.FindAssets("t:Prefab");
        for (int i = 0; i < guids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[i]);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null) continue;
            
            var tmpTexts = prefab.GetComponentsInChildren<TMP_Text>(true);
            foreach (var tmp in tmpTexts)
            {
                if (tmp.font == null)
                {
                    Debug.LogWarning($"Broken font reference in prefab: {path} -> {GetGameObjectPath(tmp.gameObject)}", prefab);
                    prefabCount++;
                }
            }
        }
        
        EditorUtility.DisplayDialog("Search Complete", 
            $"Found {sceneCount} broken references in scene\n" +
            $"Found {prefabCount} broken references in prefabs\n" +
            $"Check Console for details", "OK");
    }
    
    private void FixBrokenReferences()
    {
        int sceneCount = 0;
        int prefabCount = 0;
        int errorCount = 0;
        
        var sceneTMPs = FindObjectsOfType<TMP_Text>(true);
        foreach (var tmp in sceneTMPs)
        {
            if (tmp.font == null)
            {
                try
                {
                    Undo.RecordObject(tmp, "Fix Font");
                    tmp.font = replacementFont;
                    EditorUtility.SetDirty(tmp);
                    sceneCount++;
                    Debug.Log($"Fixed font in scene: {GetGameObjectPath(tmp.gameObject)}", tmp.gameObject);
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"Failed to fix font in scene: {GetGameObjectPath(tmp.gameObject)} - {e.Message}", tmp.gameObject);
                    errorCount++;
                }
            }
        }
        
        string[] guids = AssetDatabase.FindAssets("t:Prefab");
        for (int i = 0; i < guids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[i]);
            
            if (EditorUtility.DisplayCancelableProgressBar("Fixing Prefabs", path, (float)i / guids.Length))
            {
                break;
            }
            
            GameObject prefab = null;
            try
            {
                prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Failed to load prefab: {path} - {e.Message}");
                errorCount++;
                continue;
            }
            
            if (prefab == null) continue;
            
            var tmpTexts = prefab.GetComponentsInChildren<TMP_Text>(true);
            bool modified = false;
            bool hasCriticalError = false;
            
            foreach (var tmp in tmpTexts)
            {
                if (tmp == null) continue;
                
                if (tmp.font == null)
                {
                    try
                    {
                        tmp.font = replacementFont;
                        modified = true;
                        prefabCount++;
                        Debug.Log($"Fixed font in prefab: {path} -> {GetGameObjectPath(tmp.gameObject)}", prefab);
                    }
                    catch (System.Exception e)
                    {
                        Debug.LogError($"Failed to fix font in prefab: {path} -> {GetGameObjectPath(tmp.gameObject)} - {e.Message}", prefab);
                        errorCount++;
                        hasCriticalError = true;
                    }
                }
            }
            
            if (modified && !hasCriticalError)
            {
                try
                {
                    EditorUtility.SetDirty(prefab);
                }
                catch (System.Exception e)
                {
                    Debug.LogError($"Failed to save prefab: {path} - {e.Message}", prefab);
                    errorCount++;
                }
            }
        }
        
        EditorUtility.ClearProgressBar();
        AssetDatabase.SaveAssets();
        
        string message = $"Fixed {sceneCount} references in scene\nFixed {prefabCount} references in prefabs";
        if (errorCount > 0)
        {
            message += $"\n\nFailed to fix {errorCount} components (see Console for details)";
        }
        
        EditorUtility.DisplayDialog("Fix Complete", message, "OK");
    }
    
    private void AddEmojiSupport()
    {
        if (replacementFont.fallbackFontAssetTable == null)
        {
            replacementFont.fallbackFontAssetTable = new List<TMP_FontAsset>();
        }
        
        TMP_FontAsset liberationSans = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/Resources/fonts & materials/LiberationSans SDF.asset");
        
        if (liberationSans == null)
        {
            liberationSans = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        }
        
        if (liberationSans != null && !replacementFont.fallbackFontAssetTable.Contains(liberationSans))
        {
            replacementFont.fallbackFontAssetTable.Add(liberationSans);
            EditorUtility.SetDirty(replacementFont);
            AssetDatabase.SaveAssets();
            Debug.Log("Added LiberationSans as fallback font");
            EditorUtility.DisplayDialog("Success", "Added LiberationSans as fallback font. This should help with emoji support.", "OK");
        }
        else if (liberationSans == null)
        {
            EditorUtility.DisplayDialog("Warning", 
                "Could not find LiberationSans SDF font for fallback.\n\n" +
                "You may need to manually add the emoji character (U+2705) to your font using:\n" +
                "Window > TextMesh Pro > Font Asset Creator", "OK");
        }
        else
        {
            EditorUtility.DisplayDialog("Info", "LiberationSans is already set as a fallback font", "OK");
        }
    }
    
    private string GetGameObjectPath(GameObject obj)
    {
        string path = obj.name;
        while (obj.transform.parent != null)
        {
            obj = obj.transform.parent.gameObject;
            path = obj.name + "/" + path;
        }
        return path;
    }
}
