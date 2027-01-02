using System;
using UnityEngine;

/// <summary>A set of named animations, such as everything a boss does in one phase.</summary>
[CreateAssetMenu(menuName = "Souls Ahead/Boss Animations")]
public class BossAnimations : ScriptableObject
{
    [Serializable]
    public class Clip
    {
        public string name;
        public int framesPerSecond = 24;
        public bool loop;
        public Sprite[] frames;
        public SoundCue[] sounds;
    }

    [SerializeField] Clip[] clips;

    public Clip Find(string clipName)
    {
        foreach (Clip clip in clips)
            if (clip.name == clipName)
                return clip;
        throw new ArgumentException($"{name} has no animation called {clipName}.");
    }
}
