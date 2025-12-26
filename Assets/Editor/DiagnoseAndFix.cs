using UnityEngine;
using UnityEditor;
using ngov3;
using UnityEngine.Rendering.Universal;

public class DiagnoseAndFix
{
    public static void Execute()
    {
        DiagnosePrefabs();
        DiagnoseCamera();
    }

    static void DiagnosePrefabs()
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
            GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (go == null)
            {
                Debug.LogError($"Prefab not found at {path}");
                continue;
            }

            JineCell2D comp = go.GetComponent<JineCell2D>();
            if (comp != null)
            {
                Debug.Log($"[OK] {path} has JineCell2D on root.");
            }
            else
            {
                Debug.LogError($"[FAIL] {path} does NOT have JineCell2D on root.");
                // Check children
                var childComp = go.GetComponentInChildren<JineCell2D>(true);
                if (childComp != null)
                {
                    Debug.Log($"  But found JineCell2D on child: {childComp.gameObject.name}");
                }
                else
                {
                    Debug.Log($"  No JineCell2D found in children either.");
                }
                
                // Check for missing scripts
                Component[] components = go.GetComponents<Component>();
                for (int i = 0; i < components.Length; i++)
                {
                    if (components[i] == null)
                    {
                        Debug.LogWarning($"  Root has missing script at index {i}");
                    }
                }
            }
        }
    }

    static void DiagnoseCamera()
    {
        Camera mainCam = Camera.main;
        if (mainCam == null)
        {
            GameObject camObj = GameObject.Find("Main Camera");
            if (camObj != null) mainCam = camObj.GetComponent<Camera>();
        }

        if (mainCam != null)
        {
            Debug.Log($"Main Camera: {mainCam.name}");
            Debug.Log($"  Position: {mainCam.transform.position}");
            Debug.Log($"  Culling Mask: {mainCam.cullingMask}");
            Debug.Log($"  Clear Flags: {mainCam.clearFlags}");
            Debug.Log($"  Background Color: {mainCam.backgroundColor}");
            
            var urpData = mainCam.GetComponent<UniversalAdditionalCameraData>();
            if (urpData != null)
            {
                Debug.Log($"  URP Render Type: {urpData.renderType}");
                Debug.Log($"  URP Camera Stack Count: {urpData.cameraStack.Count}");
            }
        }
        else
        {
            Debug.LogError("Main Camera not found.");
        }

        GameObject obiCamObj = GameObject.Find("obicamera");
        if (obiCamObj != null)
        {
            Camera obiCam = obiCamObj.GetComponent<Camera>();
            if (obiCam != null)
            {
                Debug.Log($"Obi Camera: {obiCam.name}");
                Debug.Log($"  Position: {obiCam.transform.position}");
                Debug.Log($"  Culling Mask: {obiCam.cullingMask}");
                Debug.Log($"  Target Texture: {obiCam.targetTexture}");
            }
        }
    }
}
