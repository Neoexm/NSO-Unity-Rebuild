using UnityEngine;
using System.IO;
using System.Text;

public class NormalizeTooltipLineEndings
{
    public static void Execute()
    {
        Debug.Log("Normalizing line endings in Tooltip.asset...");
        
        string tooltipPath = "Assets/Resources/master/Tooltip.asset";
        
        if (!File.Exists(tooltipPath))
        {
            Debug.LogError($"Tooltip.asset not found at {tooltipPath}");
            return;
        }
        
        try
        {
            // Read the file content as bytes
            byte[] bytes = File.ReadAllBytes(tooltipPath);
            string content = Encoding.UTF8.GetString(bytes);
            
            // Count current line ending types
            int crlfCount = 0;
            int lfOnlyCount = 0;
            int crOnlyCount = 0;
            
            for (int i = 0; i < content.Length; i++)
            {
                if (content[i] == '\r')
                {
                    if (i + 1 < content.Length && content[i + 1] == '\n')
                    {
                        crlfCount++;
                        i++; // Skip the \n
                    }
                    else
                    {
                        crOnlyCount++;
                    }
                }
                else if (content[i] == '\n')
                {
                    lfOnlyCount++;
                }
            }
            
            Debug.Log($"Current line endings: CRLF={crlfCount}, LF only={lfOnlyCount}, CR only={crOnlyCount}");
            
            // Normalize to Unix-style (LF only), which is what Unity prefers
            string normalized = content.Replace("\r\n", "\n").Replace("\r", "\n");
            
            if (normalized != content)
            {
                // Create backup
                string backupPath = tooltipPath + ".backup3";
                File.Copy(tooltipPath, backupPath, true);
                Debug.Log($"Created backup at {backupPath}");
                
                // Write normalized content
                File.WriteAllText(tooltipPath, normalized, new UTF8Encoding(false));
                
                Debug.Log("Successfully normalized line endings in Tooltip.asset to Unix (LF)");
                
                UnityEditor.AssetDatabase.Refresh();
            }
            else
            {
                Debug.Log("Line endings are already normalized");
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Error normalizing Tooltip.asset: {ex.Message}\n{ex.StackTrace}");
        }
    }
}
