using UnityEngine;
using UnityEditor;
using ngov3;

public class FixPrefabs
{
    public static void Execute()
    {
        string[] paths = new string[]
        {
            "Assets/Prefab/App_Jine_Ame_2D.prefab",
            "Assets/Prefab/App_Jine_Pi_2D.prefab",
            "Assets/Prefab/App_Jine_Pi_2D_Button.prefab",
            "Assets/Prefab/App_Jine_Separator_2D.prefab",
            "Assets/Prefab/App_Jine_DaypartSeparator_2D.prefab"
        };

        foreach (var path in paths)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
            {
                Debug.LogError($"Prefab not found at {path}");
                continue;
            }

            // We need to instantiate the prefab to modify it safely if we want to save it back?
            // Or we can modify the asset directly if we use PrefabUtility.
            // But RemoveMonoBehavioursWithMissingScript works on GameObject.
            
            // Let's try to load the prefab contents
            string prefabPath = path;
            GameObject contents = PrefabUtility.LoadPrefabContents(prefabPath);

            // Remove missing scripts from root and children
            int count = GameObjectUtility.RemoveMonoBehavioursWithMissingScript(contents);
            int childCount = 0;
            foreach(Transform child in contents.transform)
            {
                childCount += GameObjectUtility.RemoveMonoBehavioursWithMissingScript(child.gameObject);
                // recursive?
                childCount += RemoveMissingRecursive(child.gameObject);
            }
            
            Debug.Log($"Removed {count + childCount} missing scripts from {path}");

            // Add JineCell2D if missing
            if (contents.GetComponent<JineCell2D>() == null)
            {
                contents.AddComponent<JineCell2D>();
                Debug.Log($"Added JineCell2D to {path}");
            }

            // Save
            PrefabUtility.SaveAsPrefabAsset(contents, prefabPath);
            PrefabUtility.UnloadPrefabContents(contents);
        }
    }

    static int RemoveMissingRecursive(GameObject go)
    {
        int count = GameObjectUtility.RemoveMonoBehavioursWithMissingScript(go);
        foreach(Transform child in go.transform)
        {
            count += RemoveMissingRecursive(child.gameObject);
        }
        return count;
    }
}
