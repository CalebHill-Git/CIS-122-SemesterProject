//written by Chase Pangburn
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class BootstrapLoader
{
    private const string BootstrapSceneName = "Bootstrap";



    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Initialize()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        EnsureBootstrapLoaded(SceneManager.GetActiveScene());
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        EnsureBootstrapLoaded(scene);
    }

    private static void EnsureBootstrapLoaded(Scene activeScene)
    {
        if (!SceneManager.GetSceneByName(BootstrapSceneName).isLoaded)
        {
            SceneManager.LoadScene(BootstrapSceneName, LoadSceneMode.Additive);
        }
    }
}
