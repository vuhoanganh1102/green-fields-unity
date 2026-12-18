using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GreenFields.Editor
{
    // A new Unity workspace can open with an unsaved scene and no GameBootstrap.
    [InitializeOnLoad]
    internal static class PlayFromBoot
    {
        const string BootPath = "Assets/_Project/Scenes/Boot.unity";

        static PlayFromBoot()
        {
            if (Application.isBatchMode) return;
            EditorApplication.delayCall += Configure;
            EditorSceneManager.activeSceneChangedInEditMode += (_, _) => Configure();
            EditorApplication.playModeStateChanged += state =>
            {
                if (state == PlayModeStateChange.EnteredEditMode) Configure();
            };
        }

        static void Configure()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            var boot = AssetDatabase.LoadAssetAtPath<SceneAsset>(BootPath);
            if (!boot) return;
            var current = EditorSceneManager.playModeStartScene;
            if (current && current != boot) return;
            // Only override Play for Untitled. Leave the editing scene in memory.
            if (string.IsNullOrEmpty(SceneManager.GetActiveScene().path))
                EditorSceneManager.playModeStartScene = boot;
            else if (current == boot)
                EditorSceneManager.playModeStartScene = null;
        }
    }
}
