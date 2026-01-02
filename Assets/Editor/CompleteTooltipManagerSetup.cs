using UnityEngine;
using UnityEditor;
using ngov3;

public class CompleteTooltipManagerSetup
{
    public static void Execute()
    {
        GameObject tooltip2DParent = GameObject.Find("Tooltip2DParent");
        if (tooltip2DParent == null)
        {
            Debug.LogError("Tooltip2DParent not found");
            return;
        }

        TooltipManager mgr = tooltip2DParent.GetComponent<TooltipManager>();
        if (mgr == null)
        {
            Debug.LogError("TooltipManager not found on Tooltip2DParent");
            return;
        }

        var type = typeof(TooltipManager);
        var flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;

        // Set _sprite2DParent to the TooltipManager's own transform
        var sprite2DParentField = type.GetField("_sprite2DParent", flags);
        if (sprite2DParentField != null)
        {
            sprite2DParentField.SetValue(mgr, tooltip2DParent.transform);
            Debug.Log("Set _sprite2DParent to Tooltip2DParent transform");
        }

        // Try to load and assign other tooltip prefabs
        GameObject pienPrefabGO = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefab/PienTorial2D.prefab");
        if (pienPrefabGO != null)
        {
            PienTorialTooltip2D pienPrefab = pienPrefabGO.GetComponent<PienTorialTooltip2D>();
            if (pienPrefab != null)
            {
                var pienField = type.GetField("_pienTorialTooltip2DPrefab", flags);
                if (pienField != null)
                {
                    pienField.SetValue(mgr, pienPrefab);
                    Debug.Log("Set _pienTorialTooltip2DPrefab");
                }
            }
        }

        GameObject statusPrefabGO = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefab/StatusTooltip2D.prefab");
        if (statusPrefabGO != null)
        {
            StatusTooltip2D statusPrefab = statusPrefabGO.GetComponent<StatusTooltip2D>();
            if (statusPrefab != null)
            {
                var statusField = type.GetField("_statusTooltip2DPrefab", flags);
                if (statusField != null)
                {
                    statusField.SetValue(mgr, statusPrefab);
                    Debug.Log("Set _statusTooltip2DPrefab");
                }
            }
        }

        EditorUtility.SetDirty(mgr);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene()
        );
        
        Debug.Log("TooltipManager setup complete in BiosToLoad");
    }
}
