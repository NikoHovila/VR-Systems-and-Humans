using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

using Google.XR.Cardboard;

// The project has its own global class called SceneManager, so Unity's one is aliased
// the same way the other scripts do it.
using UnitySceneManager = UnityEngine.SceneManagement.SceneManager;

/// <summary>
/// Recenters the Cardboard head tracker after every scene load.
///
/// Why: the camera's rotation comes straight from the phone's sensors (TrackedPoseDriver ->
/// &lt;XRHMD&gt;/centerEyeRotation). That rotation survives a scene change, while the Player
/// object's rotation is reset to whatever the new scene says. So the camera ends up facing
/// "Player rotation + wherever your head was pointing", e.g. the back wall.
/// Recentering makes the direction you are physically facing right now count as "forward",
/// so the view lines up with the Player rotation set in the scene.
///
/// No scene setup needed: this object creates itself and survives scene changes.
/// </summary>
public class RecenterOnSceneLoad : MonoBehaviour
{
    // Wait a few frames so the new scene and the head tracker have settled.
    private const int FramesToWait = 3;
    private const float ExtraDelaySeconds = 0.1f;

    private static RecenterOnSceneLoad instance;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Create()
    {
        if (instance != null)
            return;

        GameObject go = new GameObject("RecenterOnSceneLoad");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<RecenterOnSceneLoad>();
    }

    private void OnEnable()
    {
        UnitySceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        UnitySceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode != LoadSceneMode.Single)
            return;

        StopAllCoroutines();
        StartCoroutine(RecenterRoutine());
    }

    private IEnumerator RecenterRoutine()
    {
        for (int i = 0; i < FramesToWait; i++)
            yield return null;

        yield return new WaitForSecondsRealtime(ExtraDelaySeconds);

        // Cardboard only exists on the phone, not in the editor.
        if (Application.isEditor || !Application.isMobilePlatform)
            yield break;

        try
        {
            Api.Recenter();
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("RecenterOnSceneLoad: Recenter failed: " + e.Message);
        }
    }
}