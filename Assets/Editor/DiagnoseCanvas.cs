using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

public class DiagnoseCanvas
{
    public static void Execute()
    {
        GameObject mainCanvasGO = GameObject.Find("MainCanvas");
        if (mainCanvasGO == null) mainCanvasGO = GameObject.Find("Main Camera/MainCanvas");
        
        if (mainCanvasGO != null)
        {
            Canvas canvas = mainCanvasGO.GetComponent<Canvas>();
            if (canvas != null)
            {
                Debug.Log($"MainCanvas: {mainCanvasGO.name}");
                Debug.Log($"  Render Mode: {canvas.renderMode}");
                Debug.Log($"  World Camera: {canvas.worldCamera}");
                Debug.Log($"  Plane Distance: {canvas.planeDistance}");
                Debug.Log($"  Sorting Layer: {canvas.sortingLayerName}");
                Debug.Log($"  Sorting Order: {canvas.sortingOrder}");
            }
            else
            {
                Debug.LogError("MainCanvas has no Canvas component.");
            }
        }
        else
        {
            Debug.LogError("MainCanvas not found.");
        }

        GameObject obiCanvasGO = GameObject.Find("obicamera/Canvas");
        if (obiCanvasGO != null)
        {
            Canvas canvas = obiCanvasGO.GetComponent<Canvas>();
            if (canvas != null)
            {
                Debug.Log($"ObiCanvas: {obiCanvasGO.name}");
                Debug.Log($"  Render Mode: {canvas.renderMode}");
                Debug.Log($"  World Camera: {canvas.worldCamera}");
            }
        }
    }
}
