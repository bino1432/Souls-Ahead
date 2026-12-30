using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Something a boss puts in the arena that hurts the player. Drawn facing left.</summary>
[RequireComponent(typeof(ClipPlayer))]
public abstract class BossHazard : MonoBehaviour
{
    static readonly List<BossHazard> active = new();

    PlayerHealth player;

    protected ClipPlayer Clips { get; private set; }
    protected float PlayerX => player.transform.position.x;

    /// <summary>Makes everything the boss put in the arena disappear.</summary>
    public static void VanishAll()
    {
        foreach (BossHazard hazard in active.ToArray()) hazard.Vanish();
    }

    /// <summary>Stops hurting and leaves the arena.</summary>
    protected abstract void Vanish();

    public void SetTarget(PlayerHealth target) => player = target;

    void Awake() => Clips = GetComponent<ClipPlayer>();

    void OnEnable() => active.Add(this);

    void OnDisable() => active.Remove(this);

    /// <summary>Hurts the player if they are in the area, in artwork pixels from the pivot.</summary>
    protected bool Hit(Rect area) => player.TryHit(Artwork.Area(transform, area));

    /// <summary>Stops everything else, plays one last animation and destroys the object.</summary>
    protected void End(string lastClip)
    {
        StopAllCoroutines();
        StartCoroutine(PlayAndDestroy(lastClip));
    }

    IEnumerator PlayAndDestroy(string clip)
    {
        Clips.Play(clip);
        while (!Clips.Ended) yield return null;
        Destroy(gameObject);
    }
}
