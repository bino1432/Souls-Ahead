using System.Collections.Generic;
using UnityEngine;

/// <summary>Something a boss leaves in the arena that hurts the player. Drawn facing left.</summary>
[RequireComponent(typeof(SpriteRenderer))]
public abstract class BossProjectile : MonoBehaviour
{
    static readonly List<BossProjectile> active = new();

    [SerializeField, Range(1, 60)] int framesPerSecond = 24;
    [SerializeField, Tooltip("Area that hurts, from the pivot, in world units.")]
    Rect hitbox;

    PlayerHealth player;
    SpriteRenderer sprite;
    Sprite[] clip;
    bool loop;
    float clipTime;

    protected int Frame => (int)(clipTime * framesPerSecond);
    protected bool ClipEnded => !loop && Frame >= clip.Length;
    protected SpriteRenderer Drawing => sprite;

    /// <summary>Makes everything the boss launched disappear.</summary>
    public static void VanishAll()
    {
        foreach (BossProjectile projectile in active.ToArray()) projectile.Vanish();
    }

    protected abstract void Vanish();

    protected virtual void Awake() => sprite = GetComponent<SpriteRenderer>();

    void OnEnable() => active.Add(this);

    void OnDisable() => active.Remove(this);

    protected void SetTarget(PlayerHealth target) => player = target;

    protected void Play(Sprite[] frames, bool looping)
    {
        clip = frames;
        loop = looping;
        clipTime = 0f;
        sprite.sprite = frames[0];
    }

    protected void Animate()
    {
        clipTime += Time.deltaTime;
        sprite.sprite = clip[loop ? Frame % clip.Length : Mathf.Min(Frame, clip.Length - 1)];
    }

    protected bool TryHitPlayer()
    {
        // The scale also mirrors the area when facing right.
        Vector2 a = transform.TransformPoint(hitbox.min), b = transform.TransformPoint(hitbox.max);
        Vector2 min = Vector2.Min(a, b);
        return player.TryHit(new Rect(min, Vector2.Max(a, b) - min));
    }
}
