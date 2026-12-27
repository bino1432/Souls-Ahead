using UnityEngine;

/// <summary>A blade of energy that crosses the arena along the floor.</summary>
public class BossWave : BossProjectile
{
    [SerializeField] Sprite[] flyFrames, vanishFrames;
    [SerializeField] float speed = 8f;

    float direction, limit;
    bool vanishing;

    public void Launch(float facing, float arenaHalfWidth, PlayerHealth target)
    {
        SetTarget(target);
        direction = facing;
        limit = arenaHalfWidth;
        Vector3 scale = transform.localScale;
        transform.localScale = new Vector3(-facing * Mathf.Abs(scale.x), scale.y, scale.z);
        Play(flyFrames, true);
    }

    void Update()
    {
        Animate();
        if (vanishing)
        {
            if (ClipEnded) Destroy(gameObject);
            return;
        }

        transform.position += new Vector3(direction * speed * Time.deltaTime, 0f);
        if (TryHitPlayer() || transform.position.x * direction > limit) Vanish();
    }

    protected override void Vanish()
    {
        if (vanishing) return;
        vanishing = true;
        Play(vanishFrames, false);
    }
}
