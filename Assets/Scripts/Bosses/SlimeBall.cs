using UnityEngine;

/// <summary>A ball that goes up, falls in an arc and bursts on the floor.</summary>
public class SlimeBall : BossHazard
{
    static readonly Rect hitbox = new(-34f, -34f, 80f, 68f);

    [SerializeField] float flightSeconds = 1.9f;
    [SerializeField] float gravity = 12f;

    Vector2 velocity;
    float floorY;
    bool burst;

    public void Launch(Vector2 landing)
    {
        floorY = landing.y;
        Vector2 path = landing - (Vector2)transform.position;
        velocity = new Vector2(path.x / flightSeconds, path.y / flightSeconds + gravity * flightSeconds / 2f);
        Clips.Play("projetil_gosma_voo");
        Aim();
    }

    void Update()
    {
        if (burst) return;
        velocity.y -= gravity * Time.deltaTime;
        transform.position += (Vector3)velocity * Time.deltaTime;
        Aim();

        if (transform.position.y <= floorY)
        {
            transform.position = new Vector3(transform.position.x, floorY);
            Vanish();
        }
        else if (Hit(hitbox)) Vanish();
    }

    // The drawing points left.
    void Aim() => transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(-velocity.y, -velocity.x) * Mathf.Rad2Deg);

    protected override void Vanish()
    {
        if (burst) return;
        burst = true;
        transform.rotation = Quaternion.identity;
        End("projetil_gosma_impacto");
    }
}
