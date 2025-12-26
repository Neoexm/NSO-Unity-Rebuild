using UnityEngine;
using UnityEditor;
using System.Reflection;
using ngov3;

public class FixJineViewReferences
{
    public static void Execute()
    {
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
            Debug.LogError($"JineView2D component not found on {go.name}");
            return;
        }

        // Load Prefabs
        JineCell2D ameJine = AssetDatabase.LoadAssetAtPath<JineCell2D>("Assets/Prefab/App_Jine_Ame_2D.prefab");
        JineCell2D piJine = AssetDatabase.LoadAssetAtPath<JineCell2D>("Assets/Prefab/App_Jine_Pi_2D.prefab");
        JineCell2D piJineWithButton = AssetDatabase.LoadAssetAtPath<JineCell2D>("Assets/Prefab/App_Jine_Pi_2D_Button.prefab");
        JineCell2D separator = AssetDatabase.LoadAssetAtPath<JineCell2D>("Assets/Prefab/App_Jine_Separator_2D.prefab");
        JineCell2D timeSeparator = AssetDatabase.LoadAssetAtPath<JineCell2D>("Assets/Prefab/App_Jine_DaypartSeparator_2D.prefab");

        if (ameJine == null) Debug.LogError("Failed to load AmeJine prefab");
        if (piJine == null) Debug.LogError("Failed to load PiJine prefab");
        if (piJineWithButton == null) Debug.LogError("Failed to load PiJineWithButton prefab");
        if (separator == null) Debug.LogError("Failed to load Separator prefab");
        if (timeSeparator == null) Debug.LogError("Failed to load TimeSeparator prefab");

        // Find _jineWaku
        string wakuPath = "Window2DParenStrage/WindowBase2D_JINE/Nakami/App_JINE_2D/Nakami2D/2DScroll View/Viewport/Content";
        GameObject wakuGo = GameObject.Find(wakuPath);
        RectTransform jineWaku = wakuGo != null ? wakuGo.GetComponent<RectTransform>() : null;

        if (jineWaku == null) Debug.LogError("Failed to find _jineWaku RectTransform");

        // Set Fields using Reflection
        var type = typeof(JineView2D);
        BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        SetField(type, component, "AmeJine", ameJine, flags);
        SetField(type, component, "PiJine", piJine, flags);
        SetField(type, component, "PiJineWithButton", piJineWithButton, flags);
        SetField(type, component, "Separator", separator, flags);
        SetField(type, component, "TimeSeparator", timeSeparator, flags);
        SetField(type, component, "_jineWaku", jineWaku, flags);

        EditorUtility.SetDirty(component);
        Debug.Log("JineView2D references updated successfully.");
    }

    private static void SetField(System.Type type, object instance, string fieldName, object value, BindingFlags flags)
    {
        FieldInfo field = type.GetField(fieldName, flags);
        if (field != null)
        {
            field.SetValue(instance, value);
            Debug.Log($"Set {fieldName}");
        }
        else
        {
            Debug.LogError($"Field {fieldName} not found on {type.Name}");
        }
    }
}
