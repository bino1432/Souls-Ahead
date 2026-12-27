using System;
using UnityEngine;

/// <summary>The animations a boss uses in one phase.</summary>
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
