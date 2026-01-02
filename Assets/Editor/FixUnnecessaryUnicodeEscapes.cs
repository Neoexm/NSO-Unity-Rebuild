using UnityEngine;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Collections.Generic;

public class FixUnnecessaryUnicodeEscapes
{
    public static void Execute()
    {
        Debug.Log("Fixing unnecessary Unicode escapes in Tooltip.asset...");
        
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
            
            // Dictionary of unnecessary Unicode escapes that should be replaced with their literal characters
            Dictionary<string, string> replacements = new Dictionary<string, string>()
            {
                { "\\u002f", "/" },  // Forward slash doesn't need escaping
                { "\\u002F", "/" },  // Forward slash (uppercase)
                { "\\u003a", ":" },  // Colon doesn't need escaping
                { "\\u003A", ":" },  // Colon (uppercase)
                { "\\u0020", " " },  // Space (non-breaking spaces should use \u00A0)
            };
            
            bool modified = false;
            string modifiedContent = content;
            
            foreach (var replacement in replacements)
            {
                if (modifiedContent.Contains(replacement.Key))
                {
                    int count = Regex.Matches(modifiedContent, Regex.Escape(replacement.Key)).Count;
                    modifiedContent = modifiedContent.Replace(replacement.Key, replacement.Value);
                    Debug.Log($"Replaced {count} instance(s) of {replacement.Key} with '{replacement.Value}'");
                    modified = true;
                }
            }
            
            if (modified)
            {
                // Create backup
                string backupPath = tooltipPath + ".backup2";
                File.Copy(tooltipPath, backupPath, true);
                Debug.Log($"Created backup at {backupPath}");
                
                // Write fixed content
                File.WriteAllText(tooltipPath, modifiedContent, new UTF8Encoding(false));
                
                Debug.Log("Successfully removed unnecessary Unicode escapes from Tooltip.asset");
                
                UnityEditor.AssetDatabase.Refresh();
            }
            else
            {
                Debug.Log("No unnecessary Unicode escapes found in Tooltip.asset");
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Error fixing Tooltip.asset: {ex.Message}\n{ex.StackTrace}");
        }
    }
}
