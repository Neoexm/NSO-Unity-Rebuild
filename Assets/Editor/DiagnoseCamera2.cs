using UnityEngine;
using UnityEngine.Rendering.Universal;

public class DiagnoseCamera2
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
            Debug.Log($"Main Camera: {mainCam.name}");
            Debug.Log($"  Orthographic: {mainCam.orthographic}");
            Debug.Log($"  Orthographic Size: {mainCam.orthographicSize}");
            Debug.Log($"  Field of View: {mainCam.fieldOfView}");
            Debug.Log($"  Near Clip: {mainCam.nearClipPlane}");
            Debug.Log($"  Far Clip: {mainCam.farClipPlane}");
            Debug.Log($"  Position: {mainCam.transform.position}");
        }
    }
}
