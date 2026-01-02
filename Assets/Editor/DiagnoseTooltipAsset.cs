using UnityEngine;
using UnityEditor;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

public class DiagnoseTooltipAsset
{
    public static void Execute()
    {
        Debug.Log("Diagnosing Tooltip.asset...");
        
        string tooltipPath = "Assets/Resources/master/Tooltip.asset";
        
        if (!File.Exists(tooltipPath))
        {
            Debug.LogError($"Tooltip.asset not found at {tooltipPath}");
            return;
        }
        
        try
        {
            // Try to load the asset
            Object tooltipAsset = AssetDatabase.LoadAssetAtPath<Object>(tooltipPath);
            
            if (tooltipAsset != null)
            {
                Debug.Log($"Successfully loaded Tooltip.asset of type {tooltipAsset.GetType().Name}");
                
                // Try to cast to TooltipMaster
                if (tooltipAsset is TooltipMaster tooltipMaster)
                {
                    Debug.Log($"Successfully cast to TooltipMaster. Param count: {tooltipMaster.param.Count}");
                }
                else
                {
                    Debug.LogWarning("Could not cast to TooltipMaster");
                }
            }
            else
            {
                Debug.LogError("Failed to load Tooltip.asset");
                
                // Analyze the file content
                string content = File.ReadAllText(tooltipPath, Encoding.UTF8);
                string[] lines = content.Split('\n');
                
                Debug.Log($"File has {lines.Length} lines");
                
                // Look for the problematic line
                if (lines.Length >= 352)
                {
                    Debug.Log($"Line 352: {lines[351]}");
                    
                    // Check surrounding lines for context
                    for (int i = 349; i < 355 && i < lines.Length; i++)
                    {
                        string line = lines[i];
                        
                        // Check for Unicode escape sequences on this line
                        var matches = Regex.Matches(line, @"\\u[0-9A-Fa-f]{0,6}");
                        if (matches.Count > 0)
                        {
                            Debug.Log($"Line {i + 1} has {matches.Count} Unicode sequence(s):");
                            foreach (Match match in matches)
                            {
                                Debug.Log($"  - {match.Value}");
                            }
                        }
                    }
                }
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Exception: {ex.Message}\n{ex.StackTrace}");
        }
    }
}
