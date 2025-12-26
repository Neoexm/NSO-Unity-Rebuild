using UnityEngine;
using UnityEditor;
using System.Reflection;
using ngov3;

public class VerifyJineViewReferences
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

        var type = typeof(JineView2D);
        BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;

        CheckField(type, component, "AmeJine", flags);
        CheckField(type, component, "PiJine", flags);
        CheckField(type, component, "PiJineWithButton", flags);
        CheckField(type, component, "Separator", flags);
        CheckField(type, component, "TimeSeparator", flags);
        CheckField(type, component, "_jineWaku", flags);
    }

    private static void CheckField(System.Type type, object instance, string fieldName, BindingFlags flags)
    {
        FieldInfo field = type.GetField(fieldName, flags);
        if (field != null)
        {
            object value = field.GetValue(instance);
            Debug.Log($"{fieldName}: {value}");
        }
        else
        {
            Debug.LogError($"Field {fieldName} not found on {type.Name}");
        }
    }
}
