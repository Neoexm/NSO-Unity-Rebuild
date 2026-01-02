using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Linq;
using ngov3;

public class FixRuntimeErrors : EditorWindow
{
    [MenuItem("Tools/Fix Runtime Errors")]
    public static void ShowWindow()
    {
        GetWindow<FixRuntimeErrors>("Fix Runtime Errors");
    }

    private void OnGUI()
    {
        GUILayout.Label("Fix Runtime Errors", EditorStyles.boldLabel);
        
        GUILayout.Space(10);
        
        if (GUILayout.Button("Fix TimeSeparator References"))
        {
            FixTimeSeparatorReferences();
        }
        
        GUILayout.Space(5);
        
        if (GUILayout.Button("Fix All Issues"))
        {
            FixTimeSeparatorReferences();
        }
    }

    private static void FixTimeSeparatorReferences()
    {
        Debug.Log("Starting to fix TimeSeparator references...");
        
        // Load the TimeSeparator prefab (should be DaypartSeparator)
        string timeSeparatorPath = "Assets/Prefab/App_Jine_DaypartSeparator_2D.prefab";
        JineCell2D timeSeparatorPrefab = AssetDatabase.LoadAssetAtPath<JineCell2D>(timeSeparatorPath);
        
        if (timeSeparatorPrefab == null)
        {
            Debug.LogError($"Could not load TimeSeparator prefab at {timeSeparatorPath}");
            return;
        }
        
        int fixedCount = 0;
        
        // Find all scenes
        string[] sceneGuids = AssetDatabase.FindAssets("t:Scene");
        foreach (string guid in sceneGuids)
        {
            string scenePath = AssetDatabase.GUIDToAssetPath(guid);
            UnityEngine.SceneManagement.Scene scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
            
            // Find all JineView2D components in the scene
            JineView2D[] jineViews = GameObject.FindObjectsOfType<JineView2D>(true);
            foreach (JineView2D jineView in jineViews)
            {
                SerializedObject so = new SerializedObject(jineView);
                SerializedProperty timeSeparatorProp = so.FindProperty("TimeSeparator");
                
                if (timeSeparatorProp != null && timeSeparatorProp.objectReferenceValue == null)
                {
                    timeSeparatorProp.objectReferenceValue = timeSeparatorPrefab;
                    so.ApplyModifiedProperties();
                    EditorUtility.SetDirty(jineView);
                    fixedCount++;
                    Debug.Log($"Fixed TimeSeparator reference in scene: {scenePath}, GameObject: {jineView.gameObject.name}");
                }
            }
            
            EditorSceneManager.SaveScene(scene);
        }
        
        // Find all prefabs
        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab");
        foreach (string guid in prefabGuids)
        {
            string prefabPath = AssetDatabase.GUIDToAssetPath(guid);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            
            if (prefab != null)
            {
                JineView2D jineView = prefab.GetComponentInChildren<JineView2D>(true);
                if (jineView != null)
                {
                    SerializedObject so = new SerializedObject(jineView);
                    SerializedProperty timeSeparatorProp = so.FindProperty("TimeSeparator");
                    
                    if (timeSeparatorProp != null && timeSeparatorProp.objectReferenceValue == null)
                    {
                        timeSeparatorProp.objectReferenceValue = timeSeparatorPrefab;
                        so.ApplyModifiedProperties();
                        EditorUtility.SetDirty(jineView);
                        PrefabUtility.SavePrefabAsset(prefab);
                        fixedCount++;
                        Debug.Log($"Fixed TimeSeparator reference in prefab: {prefabPath}");
                    }
                }
            }
        }
        
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        Debug.Log($"Finished fixing TimeSeparator references. Fixed {fixedCount} instances.");
        EditorUtility.DisplayDialog("Fix Complete", $"Fixed {fixedCount} TimeSeparator references.", "OK");
    }
}
