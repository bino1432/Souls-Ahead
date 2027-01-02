using System;

/// <summary>A sound that plays when an animation reaches a frame.</summary>
[Serializable]
public struct SoundCue
{
    public int frame;
    public SoundEffect sound;

    /// <summary>Plays the cues after one frame, up to and including another.</summary>
    public static void Play(SoundCue[] cues, int after, int upTo)
    {
        foreach (SoundCue cue in cues)
            if (cue.frame > after && cue.frame <= upTo)
                cue.sound.Play();
    }
}
