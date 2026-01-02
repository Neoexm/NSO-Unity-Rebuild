using UnityEngine;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

public class FixTooltipUnicode
{
    public static void Execute()
    {
        Debug.Log("Starting to fix Tooltip.asset Unicode issues...");
        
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
            
            // Look for problematic Unicode escape sequences
            // Valid format: \uXXXX where XXXX are exactly 4 hexadecimal digits
            // Invalid formats to fix:
            // 1. \u followed by less than 4 hex digits before a non-hex character
            // 2. \u followed by non-hex characters
            
            bool modified = false;
            string originalContent = content;
            
            // Pattern to find all \u sequences
            // This pattern finds \u followed by characters, and we'll validate each one
            var matches = Regex.Matches(content, @"\\u([0-9A-Fa-f]{0,4})");
            
            StringBuilder sb = new StringBuilder(content);
            int offset = 0;
            
            foreach (Match match in matches)
            {
                string hexPart = match.Groups[1].Value;
                
                // Check if it's a valid 4-digit hex sequence
                if (hexPart.Length != 4)
                {
                    int position = match.Index + offset;
                    
                    // Check what comes after the hex digits
                    int checkPos = match.Index + match.Length;
                    if (checkPos < content.Length)
                    {
                        char nextChar = content[checkPos];
                        
                        // If it's followed by a hex digit, it might be a 5+ digit sequence
                        if (IsHexDigit(nextChar))
                        {
                            // Extract up to 8 hex digits (for potential surrogate pairs or mistakes)
                            string extendedHex = hexPart;
                            int idx = checkPos;
                            while (idx < content.Length && IsHexDigit(content[idx]) && extendedHex.Length < 8)
                            {
                                extendedHex += content[idx];
                                idx++;
                            }
                            
                            // If we have more than 4 digits, truncate to 4
                            if (extendedHex.Length > 4)
                            {
                                string fixedSequence = "\\u" + extendedHex.Substring(0, 4);
                                int replaceLength = match.Length + (extendedHex.Length - hexPart.Length);
                                
                                Debug.LogWarning($"Found invalid Unicode sequence at position {match.Index}: \\u{extendedHex} - Fixing to {fixedSequence}");
                                
                                sb.Remove(position, replaceLength);
                                sb.Insert(position, fixedSequence);
                                offset += fixedSequence.Length - replaceLength;
                                modified = true;
                            }
                        }
                        else if (hexPart.Length < 4)
                        {
                            // Pad with zeros
                            string fixedSequence = "\\u" + hexPart.PadRight(4, '0');
                            Debug.LogWarning($"Found incomplete Unicode sequence at position {match.Index}: \\u{hexPart} - Fixing to {fixedSequence}");
                            
                            sb.Remove(position, match.Length);
                            sb.Insert(position, fixedSequence);
                            offset += fixedSequence.Length - match.Length;
                            modified = true;
                        }
                    }
                }
            }
            
            if (modified)
            {
                // Create backup
                string backupPath = tooltipPath + ".backup";
                File.Copy(tooltipPath, backupPath, true);
                Debug.Log($"Created backup at {backupPath}");
                
                // Write fixed content
                string fixedContent = sb.ToString();
                File.WriteAllText(tooltipPath, fixedContent, new UTF8Encoding(false));
                
                Debug.Log("Successfully fixed Unicode sequences in Tooltip.asset");
            }
            else
            {
                Debug.Log("No invalid Unicode sequences found in Tooltip.asset");
                
                // The issue might be something else - try re-encoding
                File.WriteAllText(tooltipPath, content, new UTF8Encoding(false));
                Debug.Log("Re-encoded Tooltip.asset as UTF-8 without BOM");
            }
            
            UnityEditor.AssetDatabase.Refresh();
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"Error fixing Tooltip.asset: {ex.Message}\n{ex.StackTrace}");
        }
    }
    
    private static bool IsHexDigit(char c)
    {
        return (c >= '0' && c <= '9') || (c >= 'A' && c <= 'F') || (c >= 'a' && c <= 'f');
    }
}
