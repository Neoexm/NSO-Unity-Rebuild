using UnityEngine;
using UnityEditor;

public class FixCameraCulling
{
    public static void Execute()
    {
        Camera mainCam = Camera.main;
        if (mainCam == null)
        {
            GameObject camObj = GameObject.Find("Main Camera");
            if (camObj != null) mainCam = camObj.GetComponent<Camera>();
        }

        if (mainCam != null)
        {
            int currentMask = mainCam.cullingMask;
            Debug.Log($"Current culling mask: {currentMask} (binary: {System.Convert.ToString(currentMask, 2)})");
            
            // Check if UI layer (layer 5) is included
            int uiLayerMask = 1 << 5; // Layer 5
            bool hasUILayer = (currentMask & uiLayerMask) != 0;
            
            Debug.Log($"UI Layer (5) included: {hasUILayer}");
            Debug.Log($"UI Layer mask value: {uiLayerMask}");
            
            if (!hasUILayer)
            {
                // Add UI layer to culling mask
                int newMask = currentMask | uiLayerMask;
                mainCam.cullingMask = newMask;
                Debug.Log($"Updated culling mask to: {newMask} (binary: {System.Convert.ToString(newMask, 2)})");
                EditorUtility.SetDirty(mainCam);
            }
            
            // Fix background color alpha
            Color bg = mainCam.backgroundColor;
            if (bg.a < 1f)
            {
                mainCam.backgroundColor = new Color(bg.r, bg.g, bg.b, 1f);
                Debug.Log($"Updated background color alpha to 1.0");
                EditorUtility.SetDirty(mainCam);
            }
            
            Debug.Log("Camera culling mask fix completed.");
        }
        else
        {
            Debug.LogError("Main Camera not found.");
        }
    }
}
