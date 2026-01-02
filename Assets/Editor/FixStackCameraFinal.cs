using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using System.Collections.Generic;

public class FixStackCameraFinal
{
    public static void Execute()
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

        // Use SerializedObject to modify the camera stack
        var mainCamData = mainCam.GetComponent<UniversalAdditionalCameraData>();
        if (mainCamData != null)
        {
            SerializedObject so = new SerializedObject(mainCamData);
            SerializedProperty cameraStackProp = so.FindProperty("m_CameraStack");
            
            if (cameraStackProp != null && cameraStackProp.isArray)
            {
                // Check if stack camera is already in the list
                bool found = false;
                for (int i = 0; i < cameraStackProp.arraySize; i++)
                {
                    var element = cameraStackProp.GetArrayElementAtIndex(i);
                    if (element.objectReferenceValue == stackCam)
                    {
                        found = true;
                        break;
                    }
                }
                
                if (!found)
                {
                    cameraStackProp.arraySize++;
                    cameraStackProp.GetArrayElementAtIndex(cameraStackProp.arraySize - 1).objectReferenceValue = stackCam;
                    so.ApplyModifiedProperties();
                    Debug.Log("Added stack camera to Main Camera's camera stack via SerializedObject");
                }
                else
                {
                    Debug.Log("Stack camera already in Main Camera's stack");
                }
            }
            else
            {
                Debug.LogError("Could not find m_CameraStack property");
            }
        }

        // Fix the Canvas to use the stack camera
        Canvas stackCanvas = stackObj.GetComponentInChildren<Canvas>();
        if (stackCanvas != null)
        {
            if (stackCanvas.renderMode == RenderMode.ScreenSpaceCamera)
            {
                stackCanvas.worldCamera = stackCam;
                EditorUtility.SetDirty(stackCanvas);
                Debug.Log($"Set MetaCanvas worldCamera to stack camera");
            }
        }

        EditorUtility.SetDirty(mainCamData);
        UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
            UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene()
        );
        
        Debug.Log("Stack camera fixes complete");
    }
}
