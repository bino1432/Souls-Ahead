using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Plays a character's introduction once, before the fight starts. Put one on the player and on each boss:
/// they play together, and the fight starts when the longest one ends.
/// Code that moves or attacks should wait for <see cref="FightStarted"/>.
/// </summary>
[DefaultExecutionOrder(5)] // After the character's own script, to replace the sprite it chose.
public class FightIntro : MonoBehaviour
{
    static readonly List<FightIntro> playing = new();

    [SerializeField, Range(1, 60)] int framesPerSecond = 24;
    [SerializeField, Tooltip("The character's own renderer.")]
    SpriteRenderer body;
    [SerializeField] Sprite[] bodyFrames;
    [SerializeField, Tooltip("Optional effect drawn over the character, frame for frame.")]
    SpriteRenderer effect;
    [SerializeField] Sprite[] effectFrames;
    [SerializeField] SoundCue[] sounds;

    float time;

    /// <summary>True once every introduction in the scene has ended, or if there are none.</summary>
    public static bool FightStarted => playing.Count == 0;

    /// <summary>True while this character's introduction is on screen.</summary>
    public bool IsPlaying => playing.Contains(this);

    /// <summary>Frame on screen, from 0.</summary>
    public int Frame { get; private set; }

    void OnEnable()
    {
        time = 0f;
        Frame = -1;
        playing.Add(this);
    }

    void OnDisable() => End();

    void LateUpdate()
    {
        if (!IsPlaying) return;

        int frame = (int)(time * framesPerSecond);
        if (frame >= bodyFrames.Length)
        {
            End();
            return;
        }

        SoundCue.Play(sounds, Frame, frame);
        Frame = frame;
        body.sprite = bodyFrames[frame];
        if (effect != null)
        {
            effect.enabled = frame < effectFrames.Length;
            if (effect.enabled) effect.sprite = effectFrames[frame];
        }

        // Never skip a drawing, even if the game stutters while the scene loads.
        time += Mathf.Min(Time.deltaTime, 1f / framesPerSecond);
    }

    void End()
    {
        playing.Remove(this);
        if (effect != null) effect.enabled = false;
    }
}
