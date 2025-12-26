using UnityEngine;
using UnityEditor;
using System.Reflection;
using ngov3;

public class CompleteVerification
{
    public static void Execute()
    {
        Debug.Log("=== VERIFICATION REPORT ===\n");
        
        // 1. Verify JineView2D References
        VerifyJineView2D();
        
        // 2. Verify Camera Settings
        VerifyCameraSettings();
        
        Debug.Log("\n=== END VERIFICATION ===");
    }
    
    static void VerifyJineView2D()
    {
        Debug.Log("--- JineView2D References ---");
        string goPath = "Window2DParenStrage/WindowBase2D_JINE/Nakami/App_JINE_2D";
        GameObject go = GameObject.Find(goPath);
        if (go == null)
        {
            Debug.LogError($"GameObject not found at {goPath}");
            return;
        }

        JineView2D component = go.GetComponent<JineView2D>();
        if (component == null)
        {
            Debug.LogError($"JineView2D component not found");
            return;
        }

        var type = typeof(JineView2D);
        BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        bool allAssigned = true;
        allAssigned &= CheckFieldNotNull(type, component, "AmeJine", flags);
        allAssigned &= CheckFieldNotNull(type, component, "PiJine", flags);
        allAssigned &= CheckFieldNotNull(type, component, "PiJineWithButton", flags);
        allAssigned &= CheckFieldNotNull(type, component, "Separator", flags);
        allAssigned &= CheckFieldNotNull(type, component, "TimeSeparator", flags);
        allAssigned &= CheckFieldNotNull(type, component, "_jineWaku", flags);
        
        if (allAssigned)
        {
            Debug.Log("[✓] All JineView2D references are properly assigned!");
        }
        else
        {
            Debug.LogWarning("[✗] Some JineView2D references are still null!");
        }
    }
    
    static bool CheckFieldNotNull(System.Type type, object instance, string fieldName, BindingFlags flags)
    {
        FieldInfo field = type.GetField(fieldName, flags);
        if (field != null)
        {
            object value = field.GetValue(instance);
            bool isNull = value == null || value.Equals(null);
            string status = isNull ? "[✗ NULL]" : "[✓ OK]";
            Debug.Log($"  {status} {fieldName}: {value}");
            return !isNull;
        }
        else
        {
            Debug.LogError($"  [✗] Field {fieldName} not found");
            return false;
        }
    }
    
    static void VerifyCameraSettings()
    {
        Debug.Log("\n--- Camera Settings ---");
        Camera mainCam = Camera.main;
        if (mainCam == null)
        {
            GameObject camObj = GameObject.Find("Main Camera");
            if (camObj != null) mainCam = camObj.GetComponent<Camera>();
        }

        if (mainCam != null)
        {
            Debug.Log($"Camera: {mainCam.name}");
            Debug.Log($"  Position: {mainCam.transform.position}");
            Debug.Log($"  Orthographic: {mainCam.orthographic}");
            Debug.Log($"  Culling Mask: {mainCam.cullingMask} (includes UI Layer 5: {(mainCam.cullingMask & (1 << 5)) != 0})");
            Debug.Log($"  Background Color: {mainCam.backgroundColor}");
            Debug.Log($"  Clear Flags: {mainCam.clearFlags}");
        }
    }
}
