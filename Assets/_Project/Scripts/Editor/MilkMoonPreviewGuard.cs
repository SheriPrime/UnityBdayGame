using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// A directly opened rhythm scene is a sandbox, including its Back-to-village action.
// An explicit regression-test save override remains owned by the test runner.
[InitializeOnLoad]
public static class MilkMoonPreviewGuard
{
    const string SaveKey="Wissgame.TestSavePath",OwnedKey="MilkMoon.PreviewSave";
    static MilkMoonPreviewGuard(){EditorApplication.playModeStateChanged+=Changed;}
    static void Changed(PlayModeStateChange state)
    {
        if(state==PlayModeStateChange.ExitingEditMode&&(SceneManager.GetActiveScene().name=="MilkMoon"||SceneManager.GetActiveScene().name=="CocoaCave"||SceneManager.GetActiveScene().name=="RoofRun")&&string.IsNullOrEmpty(SessionState.GetString(SaveKey,"")))
        {
            string path=Path.Combine(Application.temporaryCachePath,"milkmoon-preview-"+Guid.NewGuid().ToString("N")+".json");
            SessionState.SetString(SaveKey,path);SessionState.SetString(OwnedKey,path);
        }
        if(state==PlayModeStateChange.EnteredEditMode&&!string.IsNullOrEmpty(SessionState.GetString(OwnedKey,"")))
        {
            SessionState.EraseString(SaveKey);SessionState.EraseString(OwnedKey);
        }
    }
}
