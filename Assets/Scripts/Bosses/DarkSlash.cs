using UnityEngine;

/// <summary>A flying cut that crosses the arena in a straight line.</summary>
public class DarkSlash : BossHazard
{
    // Smaller than the drawing, so jumping over it does not need perfect timing.
    static readonly Rect hitbox = new(-30f, -45f, 40f, 90f);

    [SerializeField, Tooltip("Artwork pixels per second.")]
    float speed = 500f;

    float direction, limit;
    bool vanishing;

    public void Launch(float facing, float arenaHalfWidth)
    {
        direction = facing;
        limit = arenaHalfWidth;
        Clips.Play("corte_sombrio_voo");
    }

    void Update()
    {
        if (vanishing) return;
        transform.position += new Vector3(direction * speed / Artwork.PixelsPerUnit * Time.deltaTime, 0f);
        if (Hit(hitbox) || transform.position.x * direction > limit) Vanish();
    }

    protected override void Vanish()
    {
        if (vanishing) return;
        vanishing = true;
        End("corte_sombrio_some");
    }
}
