using UnityEngine;

/// <summary>Plays the animations of a <see cref="BossAnimations"/> on this object's SpriteRenderer.</summary>
[RequireComponent(typeof(SpriteRenderer))]
public class ClipPlayer : MonoBehaviour
{
    [SerializeField] BossAnimations animations;

    SpriteRenderer sprite;
    BossAnimations.Clip clip;
    float time;
    int heardFrame;

    public BossAnimations Animations { set => animations = value; }
    public float Speed { get; set; } = 1f;
    public string ClipName => clip?.name;

    /// <summary>Frame of the current animation, from 0. Keeps counting past the end unless it loops.</summary>
    public int Frame
    {
        get
        {
            if (clip == null) return 0;
            int frame = (int)(time * clip.framesPerSecond);
            return clip.loop ? frame % clip.frames.Length : frame;
        }
    }

    public bool Ended => clip == null || Frame >= clip.frames.Length;

    void Awake() => sprite = GetComponent<SpriteRenderer>();

    public void Play(string clipName)
    {
        clip = animations.Find(clipName);
        time = 0f;
        heardFrame = -1;
        Show();
    }

    void Update()
    {
        if (clip == null) return;
        time += Time.deltaTime * Speed;
        Show();
    }

    void Show()
    {
        int frame = Frame;
        sprite.sprite = clip.frames[Mathf.Min(frame, clip.frames.Length - 1)];
        SoundCue.Play(clip.sounds, heardFrame, frame);
        heardFrame = frame;
    }
}
