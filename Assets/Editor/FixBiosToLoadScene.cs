using UnityEngine;
using UnityEditor;
using ngov3;

public class FixBiosToLoadScene
{
    public static void Execute()
    {
        // Add TooltipManager to Tooltip2DParent
        GameObject tooltip2DParent = GameObject.Find("Tooltip2DParent");
        if (tooltip2DParent == null)
        {
            Debug.LogError("Tooltip2DParent not found in BiosToLoad scene");
            return;
        }

        // Check if TooltipManager already exists
        TooltipManager existingMgr = tooltip2DParent.GetComponent<TooltipManager>();
        if (existingMgr != null)
        {
            Debug.Log("TooltipManager already exists on Tooltip2DParent");
        }
        else
        {
            // Add TooltipManager component
            TooltipManager mgr = tooltip2DParent.AddComponent<TooltipManager>();
            Debug.Log("Added TooltipManager to Tooltip2DParent");
            
            // Load and assign the tooltip prefab
            GameObject tooltip2DPrefabGO = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefab/Tooltip2D.prefab");
            if (tooltip2DPrefabGO != null)
            {
                Tooltip2D tooltip2DPrefab = tooltip2DPrefabGO.GetComponent<Tooltip2D>();
                if (tooltip2DPrefab != null)
                {
                    var type = typeof(TooltipManager);
                    var field = type.GetField("_tooltip2DPrefab", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    if (field != null)
                    {
                        field.SetValue(mgr, tooltip2DPrefab);
                        Debug.Log("Assigned _tooltip2DPrefab to TooltipManager");
                    }
                }
            }
            
            EditorUtility.SetDirty(mgr);
        }

        // Mark scene as dirty
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene()
        );
        
        Debug.Log("BiosToLoad scene fixes complete");
    }
}
