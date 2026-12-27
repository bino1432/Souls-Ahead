using UnityEngine;

/// <summary>A ball that flies in an arc and bursts on the floor.</summary>
public class BossBlob : BossProjectile
{
    [SerializeField] Sprite[] flyFrames, burstFrames;
    [SerializeField] float flightSeconds = 0.95f;
    [SerializeField] float gravity = 30f;

    Vector2 velocity;
    float floorY;
    bool burst;

    public void Launch(Vector2 landing, PlayerHealth target)
    {
        SetTarget(target);
        floorY = landing.y;
        Vector2 path = landing - (Vector2)transform.position;
        velocity = new Vector2(path.x / flightSeconds, path.y / flightSeconds + gravity * flightSeconds / 2f);
        Drawing.flipY = velocity.x > 0f;
        Play(flyFrames, true);
        Aim();
    }

    void Update()
    {
        Animate();
        if (burst)
        {
            if (ClipEnded) Destroy(gameObject);
            return;
        }

        velocity.y -= gravity * Time.deltaTime;
        transform.position += (Vector3)velocity * Time.deltaTime;
        Aim();

        if (transform.position.y <= floorY)
        {
            transform.position = new Vector3(transform.position.x, floorY);
            Vanish();
        }
        else if (TryHitPlayer()) Vanish();
    }

    // The drawing points left.
    void Aim() => transform.right = -velocity;

    protected override void Vanish()
    {
        if (burst) return;
        burst = true;
        Drawing.flipY = false;
        transform.rotation = Quaternion.identity;
        Play(burstFrames, false);
    }
}
