using UnityEngine;
using UnityEditor;
using System.IO;
using System.Text;

public class FixTooltipAsset
{
    public static void Execute()
    {
        Debug.Log("Starting to fix Tooltip.asset...");
        
        string tooltipPath = "Assets/Resources/master/Tooltip.asset";
        
        if (!File.Exists(tooltipPath))
        {
            Debug.LogError($"Tooltip.asset not found at {tooltipPath}");
            return;
        }
        
        try
        {
            // Read the file content
            string content = File.ReadAllText(tooltipPath, Encoding.UTF8);
            
            // Replace any malformed Unicode sequences
            // Unity YAML should use \uXXXX format for Unicode characters
            
            // Look for and fix common issues:
            // 1. \u followed by less than 4 hex digits at end of line or followed by non-hex character
            // 2. \u followed by more than 4 hex digits
            
            string originalContent = content;
            
            // Actually, since the file is already using proper escape sequences,
            // the issue might be with a specific character. Let's try to reload and resave it through Unity.
            
            // Load the asset
            Object tooltipAsset = AssetDatabase.LoadAssetAtPath<Object>(tooltipPath);
            
            if (tooltipAsset != null)
            {
                // Mark it dirty and force a save
                EditorUtility.SetDirty(tooltipAsset);
                AssetDatabase.SaveAssets();
                
                Debug.Log("Successfully reloaded and saved Tooltip.asset");
            }
            else
            {
                Debug.LogError("Could not load Tooltip.asset as Unity asset. It may be corrupted.");
                
                // Try to fix common Unicode escape issues
                // Replace any incomplete Unicode escapes
                StringBuilder sb = new StringBuilder(content);
                
                // This is a more conservative fix - just ensure the file is UTF-8 encoded
                File.WriteAllText(tooltipPath, content, new UTF8Encoding(false));
                
                AssetDatabase.Refresh();
                
                Debug.Log("Attempted to fix Tooltip.asset by re-encoding as UTF-8");
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Error fixing Tooltip.asset: {ex.Message}");
        }
    }
}
