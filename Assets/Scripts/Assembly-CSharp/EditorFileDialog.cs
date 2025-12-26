#if UNITY_EDITOR
using UnityEditor;
#endif

public static class EditorFileDialog
{
    public static string OpenFile(string title, string directory, string extension)
    {
#if UNITY_EDITOR
        return EditorUtility.OpenFilePanel(title, directory, extension);
#else
        return null;
#endif
    }

    public static string OpenFolder(string title, string directory)
    {
#if UNITY_EDITOR
        return EditorUtility.OpenFolderPanel(title, directory, "");
#else
        return null;
#endif
    }

    public static string SaveFile(string title, string directory, string defaultName, string extension)
    {
#if UNITY_EDITOR
        return EditorUtility.SaveFilePanel(title, directory, defaultName, extension);
#else
        return null;
#endif
    }
}
