using UnityEngine;
using UnityEditor;
using System.Reflection;
using ngov3;

public class FixJineViewReferences
{
    [MenuItem("Tools/Fix Jine References")]
    public static void Execute()
    {
        // Try multiple possible names for the parent object
        string[] parentNames = { "Window2DParenStrage", "Window2DParentStrage", "Window2DParentStorage" };
        GameObject parentGo = null;
        foreach (string name in parentNames)
        {
            parentGo = GameObject.Find(name);
            if (parentGo != null) break;
        }

        if (parentGo == null)
        {
            Debug.LogError($"Parent GameObject not found (tried: {string.Join(", ", parentNames)})");
            return;
        }

        // Fix Window2DStorage list
        Window2DStorage storage = parentGo.GetComponent<Window2DStorage>();
        if (storage != null)
        {
            var windows = parentGo.GetComponentsInChildren<Window2D>(true);
            var field = typeof(Window2DStorage).GetField("_preparedWindowInstances", BindingFlags.Instance | BindingFlags.NonPublic);
            if (field != null)
            {
                field.SetValue(storage, new System.Collections.Generic.List<Window2D>(windows));
                EditorUtility.SetDirty(storage);
                Debug.Log($"Updated Window2DStorage with {windows.Length} windows.");
            }
        }

        string goPath = parentGo.name + "/WindowBase2D_JINE/Nakami/App_JINE_2D";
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
        string wakuPath = parentGo.name + "/WindowBase2D_JINE/Nakami/App_JINE_2D/Nakami2D/2DScroll View/Viewport/Content";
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

        // Fix WindowManager
        WindowManager windowManager = Object.FindObjectOfType<WindowManager>();
        if (windowManager != null)
        {
            Window2D windowBasePrefab = AssetDatabase.LoadAssetAtPath<Window2D>("Assets/Prefab/WindowBase2D.prefab");
            if (windowBasePrefab != null)
            {
                var wmType = typeof(WindowManager);
                var wmField = wmType.GetField("_windowBase2D", BindingFlags.Instance | BindingFlags.NonPublic);
                if (wmField != null)
                {
                    wmField.SetValue(windowManager, windowBasePrefab);
                    EditorUtility.SetDirty(windowManager);
                    Debug.Log("WindowManager _windowBase2D assigned.");
                }
                else
                {
                    Debug.LogError("Field _windowBase2D not found on WindowManager.");
                }
            }
            else
            {
                Debug.LogError("Failed to load WindowBase2D prefab.");
            }
        }
        else
        {
            Debug.LogWarning("WindowManager not found in scene.");
        }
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
