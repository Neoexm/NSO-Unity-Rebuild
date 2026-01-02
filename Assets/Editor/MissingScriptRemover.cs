using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.IO;

public class MissingScriptRemover : EditorWindow
{
    [MenuItem("Tools/Remove Missing Scripts")]
    public static void ShowWindow()
    {
        GetWindow(typeof(MissingScriptRemover));
    }

    public void OnGUI()
    {
        GUILayout.Label("Missing Script Remover", EditorStyles.boldLabel);
        GUILayout.Space(10);

        if (GUILayout.Button("Remove Missing Scripts from Everything\n(Prefabs & Scenes)", GUILayout.Height(40)))
        {
            RemoveAll();
        }
    }

    private static void RemoveAll()
    {
        if (!EditorUtility.DisplayDialog("Warning", 
            "This will modify all prefabs and scenes in your project to remove missing scripts.\n\nIt cannot be undone easily.\n\nMake sure you have a backup or are using version control.", 
            "Go Ahead", "Cancel"))
        {
            return;
        }

        RemoveFromPrefabs();
        RemoveFromScenes();
        
        EditorUtility.DisplayDialog("Complete", "Finished removing missing scripts.", "OK");
    }

    private static void RemoveFromPrefabs()
    {
        string[] guids = AssetDatabase.FindAssets("t:Prefab");
        int count = 0;
        int fixedCount = 0;

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            EditorUtility.DisplayProgressBar("Scanning Prefabs", Path.GetFileName(path), (float)count / guids.Length);
            count++;

            // Load prefab contents to modify them without instantiating in scene
            GameObject contents = PrefabUtility.LoadPrefabContents(path);
            
            int removed = RecursivelyRemoveMissingScripts(contents);
            
            if (removed > 0)
            {
                fixedCount++;
                PrefabUtility.SaveAsPrefabAsset(contents, path);
                Debug.Log($"[MissingScriptRemover] Removed {removed} missing scripts from prefab: {path}");
            }
            
            PrefabUtility.UnloadPrefabContents(contents);
        }
        EditorUtility.ClearProgressBar();
        Debug.Log($"[MissingScriptRemover] Scanned {count} prefabs, fixed {fixedCount}.");
    }

    private static void RemoveFromScenes()
    {
        string currentScene = SceneManager.GetActiveScene().path;
        if (!string.IsNullOrEmpty(currentScene))
        {
            if (SceneManager.GetActiveScene().isDirty)
            {
                EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
            }
        }

        string[] guids = AssetDatabase.FindAssets("t:Scene");
        int count = 0;
        int fixedCount = 0;

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            
            // Skip package scenes
            if (path.StartsWith("Packages/"))
            {
                continue;
            }

            EditorUtility.DisplayProgressBar("Scanning Scenes", Path.GetFileName(path), (float)count / guids.Length);
            count++;

            Scene scene;
            try 
            {
                scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[MissingScriptRemover] Could not open scene {path}: {e.Message}");
                continue;
            }

            int removedTotal = 0;

            foreach (GameObject root in scene.GetRootGameObjects())
            {
                removedTotal += RecursivelyRemoveMissingScripts(root);
            }

            if (removedTotal > 0)
            {
                fixedCount++;
                EditorSceneManager.MarkSceneDirty(scene);
                EditorSceneManager.SaveScene(scene);
                Debug.Log($"[MissingScriptRemover] Removed {removedTotal} missing scripts from scene: {path}");
            }
        }
        
        if (!string.IsNullOrEmpty(currentScene))
        {
            EditorSceneManager.OpenScene(currentScene);
        }
        
        EditorUtility.ClearProgressBar();
        Debug.Log($"[MissingScriptRemover] Scanned {count} scenes, fixed {fixedCount}.");
    }

    private static int RecursivelyRemoveMissingScripts(GameObject gameObject)
    {
        int count = GameObjectUtility.RemoveMonoBehavioursWithMissingScript(gameObject);
        
        foreach (Transform child in gameObject.transform)
        {
            count += RecursivelyRemoveMissingScripts(child.gameObject);
        }
        return count;
    }
}
