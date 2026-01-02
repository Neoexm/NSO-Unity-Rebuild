using UnityEngine;
using UnityEditor;
using ngov3;
using System.Reflection;

namespace NSO.Editor
{
    [InitializeOnLoad]
    public class AutoFixReferences
    {
        static AutoFixReferences()
        {
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
            // Run once on load/compile
            EditorApplication.delayCall += FixReferences;
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.ExitingEditMode)
            {
                FixReferences();
            }
        }

        [MenuItem("Tools/Force Fix References Now")]
        public static void FixReferences()
        {
            bool changed = false;

            // Fix WindowManager
            var windowManager = Object.FindObjectOfType<WindowManager>();
            if (windowManager != null)
            {
                var field = typeof(WindowManager).GetField("_windowBase2D", BindingFlags.NonPublic | BindingFlags.Instance);
                if (field != null)
                {
                    var currentValue = field.GetValue(windowManager) as Window2D;
                    if (currentValue == null)
                    {
                        var prefab = AssetDatabase.LoadAssetAtPath<Window2D>("Assets/Prefab/WindowBase2D.prefab");
                        if (prefab != null)
                        {
                            field.SetValue(windowManager, prefab);
                            EditorUtility.SetDirty(windowManager);
                            Debug.Log("<color=green>AutoFix: Assigned WindowBase2D to WindowManager</color>");
                            changed = true;
                        }
                        else
                        {
                            Debug.LogError("AutoFix: Could not load Assets/Prefab/WindowBase2D.prefab");
                        }
                    }
                }
            }

            // Fix JineView2D
            var jineView = Object.FindObjectOfType<JineView2D>();
            if (jineView != null)
            {
                var field = typeof(JineView2D).GetField("_jineWaku", BindingFlags.NonPublic | BindingFlags.Instance);
                if (field != null)
                {
                    var currentValue = field.GetValue(jineView) as GameObject;
                    if (currentValue == null)
                    {
                        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefab/AmeJine.prefab");
                        if (prefab != null)
                        {
                            field.SetValue(jineView, prefab);
                            EditorUtility.SetDirty(jineView);
                            Debug.Log("<color=green>AutoFix: Assigned AmeJine to JineView2D</color>");
                            changed = true;
                        }
                        else
                        {
                            Debug.LogError("AutoFix: Could not load Assets/Prefab/AmeJine.prefab");
                        }
                    }
                }
            }

            if (changed)
            {
                AssetDatabase.SaveAssets();
            }
        }
    }
}
