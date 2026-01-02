using UnityEngine;
using TMPro;

[RequireComponent(typeof(TMP_Text))]
public class TMPFallbackFixer : MonoBehaviour
{
    private TMP_Text textComponent;
    private string lastText;
    
    private void Awake()
    {
        textComponent = GetComponent<TMP_Text>();
    }
    
    private void LateUpdate()
    {
        if (textComponent.text != lastText)
        {
            lastText = textComponent.text;
            textComponent.text = ReplaceUnsupportedCharacters(textComponent.text);
        }
    }
    
    private string ReplaceUnsupportedCharacters(string text)
    {
        if (string.IsNullOrEmpty(text))
            return text;
            
        return text.Replace("\u2705", "[X]")
                   .Replace("✅", "[X]");
    }
}
