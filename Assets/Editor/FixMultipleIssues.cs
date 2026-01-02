using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering.Universal;
using ngov3;
using System.Collections.Generic;

public class FixMultipleIssues
{
    public static void Execute()
    {
        // 1. Fix stack camera - add to Main Camera stack
        FixStackCamera();
        
        // 2. Fix TooltipManager missing prefab
        FixTooltipManager();
        
        // 3. Fix NotificationManager missing prefab
        FixNotificationManager();
        
        EditorUtility.SetDirty(UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene().GetRootGameObjects()[0]);
        Debug.Log("All fixes applied.");
    }

    static void FixStackCamera()
    {
        GameObject mainCamObj = GameObject.Find("Main Camera");
        GameObject stackObj = GameObject.Find("stack");
        
        if (mainCamObj == null || stackObj == null)
        {
            Debug.LogError("Main Camera or stack not found");
            return;
        }

        Camera mainCam = mainCamObj.GetComponent<Camera>();
        Camera stackCam = stackObj.GetComponent<Camera>();
        
        if (mainCam == null || stackCam == null)
        {
            Debug.LogError("Camera components missing");
            return;
        }

        var urpData = mainCam.GetComponent<UniversalAdditionalCameraData>();
        if (urpData != null)
        {
            try
            {
                // Check if stack camera is already in the stack
                var cameraStack = urpData.cameraStack;
                if (cameraStack == null)
                {
                    Debug.LogWarning("Camera stack is null, cannot add overlay camera");
                    return;
                }
                
                if (!cameraStack.Contains(stackCam))
                {
                    cameraStack.Add(stackCam);
                    Debug.Log("Added stack camera to Main Camera's camera stack");
                }
                else
                {
                    Debug.Log("Stack camera already in Main Camera's stack");
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Error accessing camera stack: {e.Message}");
            }
        }
    }

    static void FixTooltipManager()
    {
        TooltipManager mgr = GameObject.FindObjectOfType<TooltipManager>();
        if (mgr == null)
        {
            Debug.LogWarning("TooltipManager not found in scene");
            return;
        }

        // Try to load the tooltip prefab
        GameObject tooltip2DPrefabGO = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefab/Tooltip2D.prefab");
        
        if (tooltip2DPrefabGO == null)
        {
            Debug.LogError("Tooltip2D prefab not found at Assets/Prefab/Tooltip2D.prefab");
            return;
        }

        // Get the Tooltip2D component from the prefab
        Tooltip2D tooltip2DPrefab = tooltip2DPrefabGO.GetComponent<Tooltip2D>();
        if (tooltip2DPrefab == null)
        {
            Debug.LogError("Tooltip2D component not found on prefab");
            return;
        }

        // Use reflection to set private field
        var type = typeof(TooltipManager);
        var field = type.GetField("_tooltip2DPrefab", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        
        if (field != null)
        {
            field.SetValue(mgr, tooltip2DPrefab);
            EditorUtility.SetDirty(mgr);
            Debug.Log("TooltipManager: _tooltip2DPrefab assigned");
        }
        else
        {
            Debug.LogError("Could not find _tooltip2DPrefab field");
        }
    }

    static void FixNotificationManager()
    {
        NotificationManager mgr = GameObject.FindObjectOfType<NotificationManager>();
        if (mgr == null)
        {
            Debug.LogWarning("NotificationManager not found in scene");
            return;
        }

        // Try to load the notification prefab
        GameObject notificationPrefabGO = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefab/Notification.prefab");
        
        if (notificationPrefabGO == null)
        {
            Debug.LogError("Notification prefab not found at Assets/Prefab/Notification.prefab");
            return;
        }

        // Get the Notification component from the prefab
        Notification notificationPrefab = notificationPrefabGO.GetComponent<Notification>();
        if (notificationPrefab == null)
        {
            Debug.LogError("Notification component not found on prefab");
            return;
        }

        // Use reflection to set private field (note: the field is _notiferPrefab, not _notificationPrefab)
        var type = typeof(NotificationManager);
        var field = type.GetField("_notiferPrefab", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        
        if (field != null)
        {
            field.SetValue(mgr, notificationPrefab);
            EditorUtility.SetDirty(mgr);
            Debug.Log("NotificationManager: _notiferPrefab assigned");
        }
        else
        {
            Debug.LogError("Could not find _notiferPrefab field on NotificationManager");
        }
    }
}
