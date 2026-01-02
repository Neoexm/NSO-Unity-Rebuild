using UnityEngine;
using UnityEditor;
using TMPro;
using System.IO;
using System.Collections.Generic;

public class FixTMPFontMaterials : EditorWindow
{
    [MenuItem("Tools/Fix TMP Font Materials")]
    public static void FixAllFontMaterials()
    {
        Debug.Log("Starting TMP Font Material Fix...");
        
        // Find all TMP_FontAsset files in the project
        string[] guids = AssetDatabase.FindAssets("t:TMP_FontAsset");
        List<string> fixedFonts = new List<string>();
        List<string> errorFonts = new List<string>();
        
        foreach (string guid in guids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            TMP_FontAsset fontAsset = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(assetPath);
            
            if (fontAsset != null)
            {
                // Check if material is null
                if (fontAsset.material == null)
                {
                    Debug.LogWarning($"Font asset '{fontAsset.name}' at '{assetPath}' has null material. Attempting to fix...");
                    
                    try
                    {
                        // Try to find or create a material for this font
                        string fontDirectory = Path.GetDirectoryName(assetPath);
                        string materialPath = Path.Combine(fontDirectory, fontAsset.name + ".mat");
                        
                        // Check if a material already exists next to the font
                        Material existingMaterial = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
                        
                        if (existingMaterial != null)
                        {
                            // Assign the existing material
                            fontAsset.material = existingMaterial;
                            EditorUtility.SetDirty(fontAsset);
                            fixedFonts.Add(assetPath + " (assigned existing material)");
                            Debug.Log($"✓ Fixed '{fontAsset.name}' by assigning existing material");
                        }
                        else
                        {
                            // Create a new material
                            Material newMaterial = new Material(Shader.Find("TextMeshPro/Distance Field"));
                            
                            if (newMaterial.shader == null)
                            {
                                // Fallback to mobile shader
                                newMaterial.shader = Shader.Find("TextMeshPro/Mobile/Distance Field");
                            }
                            
                            if (newMaterial.shader != null)
                            {
                                // Set the atlas texture if available
                                if (fontAsset.atlasTexture != null)
                                {
                                    newMaterial.SetTexture("_MainTex", fontAsset.atlasTexture);
                                }
                                
                                // Save the material as an asset
                                AssetDatabase.CreateAsset(newMaterial, materialPath);
                                
                                // Assign the material to the font
                                fontAsset.material = newMaterial;
                                EditorUtility.SetDirty(fontAsset);
                                
                                fixedFonts.Add(assetPath + " (created new material)");
                                Debug.Log($"✓ Fixed '{fontAsset.name}' by creating new material at '{materialPath}'");
                            }
                            else
                            {
                                errorFonts.Add(assetPath + " (shader not found)");
                                Debug.LogError($"✗ Could not find TextMeshPro shader for '{fontAsset.name}'");
                            }
                        }
                    }
                    catch (System.Exception e)
                    {
                        errorFonts.Add(assetPath + $" (error: {e.Message})");
                        Debug.LogError($"✗ Error fixing '{fontAsset.name}': {e.Message}");
                    }
                }
                else
                {
                    Debug.Log($"Font asset '{fontAsset.name}' already has a material assigned.");
                }
            }
        }
        
        // Save all changes
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        // Print summary
        Debug.Log("=== TMP Font Material Fix Complete ===");
        Debug.Log($"Total font assets found: {guids.Length}");
        Debug.Log($"Fixed: {fixedFonts.Count}");
        Debug.Log($"Errors: {errorFonts.Count}");
        
        if (fixedFonts.Count > 0)
        {
            Debug.Log("\nFixed fonts:");
            foreach (string font in fixedFonts)
            {
                Debug.Log($"  - {font}");
            }
        }
        
        if (errorFonts.Count > 0)
        {
            Debug.LogWarning("\nFonts with errors:");
            foreach (string font in errorFonts)
            {
                Debug.LogWarning($"  - {font}");
            }
        }
        
        EditorUtility.DisplayDialog("TMP Font Fix Complete", 
            $"Fixed {fixedFonts.Count} font(s)\nErrors: {errorFonts.Count}\n\nCheck console for details.", 
            "OK");
    }
}
