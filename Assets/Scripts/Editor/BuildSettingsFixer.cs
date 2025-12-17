using UnityEngine;
using UnityEditor;
using System.Linq;
using System.Collections.Generic;

public class BuildSettingsFixer
{
    [MenuItem("Tools/Fix Build Settings")]
    public static void FixScenes()
    {
        var currentScenes = EditorBuildSettings.scenes.ToList();
        var newScenes = new List<EditorBuildSettingsScene>();

        // Find MainMenu_Principal
        var mainScene = currentScenes.FirstOrDefault(s => s.path.Contains("MainMenu_Principal.unity"));
        
        if (mainScene != null)
        {
            newScenes.Add(mainScene);
            currentScenes.Remove(mainScene);
        }
        else
        {
            Debug.LogError("MainMenu_Principal.unity not found in Build Settings!");
            return;
        }

        // Add the rest
        newScenes.AddRange(currentScenes);

        EditorBuildSettings.scenes = newScenes.ToArray();
        Debug.Log("Build Settings Updated: MainMenu_Principal is now #0");
    }
}