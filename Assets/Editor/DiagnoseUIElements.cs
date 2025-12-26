using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

public class DiagnoseUIElements
{
    public static void Execute()
    {
        Debug.Log("=== UI ELEMENTS DIAGNOSIS ===\n");
        
        // Check MainCanvas
        GameObject mainCanvasGO = GameObject.Find("Main Camera/MainCanvas");
        if (mainCanvasGO != null)
        {
            Canvas canvas = mainCanvasGO.GetComponent<Canvas>();
            CanvasScaler scaler = mainCanvasGO.GetComponent<CanvasScaler>();
            
            Debug.Log($"MainCanvas active: {mainCanvasGO.activeSelf}");
            Debug.Log($"  RectTransform: {mainCanvasGO.GetComponent<RectTransform>().rect}");
            if (canvas) Debug.Log($"  Canvas Render Mode: {canvas.renderMode}");
            if (scaler) Debug.Log($"  CanvasScaler: {scaler.uiScaleMode}, RefResolution: {scaler.referenceResolution}");
        }
        else
        {
            Debug.LogError("MainCanvas not found!");
        }
        
        // Check MainPanel
        GameObject mainPanelGO = GameObject.Find("Main Camera/MainCanvas/MainPanel");
        if (mainPanelGO != null)
        {
            Debug.Log($"\nMainPanel active: {mainPanelGO.activeSelf}");
            RectTransform rt = mainPanelGO.GetComponent<RectTransform>();
            Debug.Log($"  Position: {rt.anchoredPosition}");
            Debug.Log($"  Size: {rt.rect}");
            Debug.Log($"  Anchors: min={rt.anchorMin}, max={rt.anchorMax}");
        }
        else
        {
            Debug.LogError("MainPanel not found!");
        }
        
        // Check some UI children
        CheckUIObject("Main Camera/MainCanvas/MainPanel/ShortCutParent");
        CheckUIObject("Main Camera/MainCanvas/MainPanel/Taskbar");
        CheckUIObject("Window2DParenStrage");
        CheckUIObject("Window2DParenStrage/WindowBase2D_JINE");
        
        Debug.Log("\n=== END UI DIAGNOSIS ===");
    }
    
    static void CheckUIObject(string path)
    {
        GameObject go = GameObject.Find(path);
        if (go != null)
        {
            RectTransform rt = go.GetComponent<RectTransform>();
            Debug.Log($"\n{go.name}:");
            Debug.Log($"  Active: {go.activeSelf} (activeInHierarchy: {go.activeInHierarchy})");
            if (rt != null)
            {
                Debug.Log($"  Rect: {rt.rect}");
                Debug.Log($"  AnchoredPosition: {rt.anchoredPosition}");
            }
        }
        else
        {
            Debug.LogWarning($"{path} not found!");
        }
    }
}
