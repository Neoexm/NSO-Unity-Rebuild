using UnityEngine;
using UnityEngine.Audio;
using UnityEditor;
using ngov3;

public class FixAudioMixer
{
    public static void Execute()
    {
        var audioManager = GameObject.Find("AudioManager");
        if (audioManager == null)
        {
            Debug.LogError("AudioManager not found");
            return;
        }

        var shaderAudioFader = audioManager.GetComponent<ShaderAudioFader>();
        if (shaderAudioFader == null)
        {
            Debug.LogError("ShaderAudioFader component not found on AudioManager");
            return;
        }

        var mixer = AssetDatabase.LoadAssetAtPath<AudioMixer>("Assets/Sound.mixer");
        if (mixer == null)
        {
            Debug.LogError("AudioMixer asset not found at Assets/Sound.mixer");
            return;
        }

        var serializedObject = new SerializedObject(shaderAudioFader);
        var prop = serializedObject.FindProperty("_audioMixer");
        if (prop != null)
        {
            prop.objectReferenceValue = mixer;
            serializedObject.ApplyModifiedProperties();
            Debug.Log("Successfully assigned AudioMixer to ShaderAudioFader");
        }
        else
        {
            Debug.LogError("_audioMixer property not found");
        }
    }
}
