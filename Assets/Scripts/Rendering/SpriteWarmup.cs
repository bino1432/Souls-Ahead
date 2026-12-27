using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Draws every image the scene uses once, off screen, as the scene opens. Unity otherwise prepares an image
/// the first time it is seen, which freezes the game in the middle of a fight.
/// Runs by itself: nothing needs to be added to the scene.
/// </summary>
static class SpriteWarmup
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Register()
    {
        SceneManager.sceneLoaded -= WarmUp;
        SceneManager.sceneLoaded += WarmUp;
    }

    static void WarmUp(Scene scene, LoadSceneMode mode)
    {
#if UNITY_EDITOR
        // The Editor opens assets only when something asks for them. A build has already loaded them all.
        Object[] assets = UnityEditor.EditorUtility.CollectDependencies(scene.GetRootGameObjects());
#else
        Object[] assets = Resources.FindObjectsOfTypeAll<Sprite>();
#endif
        RenderTexture previous = RenderTexture.active;
        RenderTexture target = RenderTexture.GetTemporary(8, 8);

        var drawn = new HashSet<Texture2D>();
        foreach (Object asset in assets)
        {
            Texture2D image = asset is Sprite sprite ? sprite.texture : null;
            if (image != null && drawn.Add(image)) Graphics.Blit(image, target);
        }

        RenderTexture.active = previous;
        RenderTexture.ReleaseTemporary(target);
    }
}
