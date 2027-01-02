using UnityEngine;

// Put this on the spear prefab. Set its Collider2D to "Is Trigger".
[RequireComponent(typeof(SpriteRenderer), typeof(Rigidbody2D), typeof(Collider2D))]
public class SpearProjectile : MonoBehaviour
{
    public Sprite[] flySprites;            // stormthorn_fly, 6 sprites
    public Sprite[] impactSprites;         // stormthorn_impact, 8 sprites
    public int damage = 1;
    public float speed = 18f;              // units per second
    public float lifetime = 3f;
    public float framesPerSecond = 24f;
    public float impactFramesPerSecond = 20f;
    public SoundEffect throwSound, hitSound;

    SpriteRenderer sr; Rigidbody2D rb; Transform owner;
    float direction = 1f, clock, throwerX; bool hit;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
    }

    public void Launch(float dir, Transform thrower)
    {
        direction = dir; owner = thrower; throwerX = thrower.position.x;
        Vector3 s = transform.localScale; s.x = Mathf.Abs(s.x) * dir; transform.localScale = s;   // turns sprite and collider
        throwSound.Play();
    }

    void Update()
    {
        clock += Time.deltaTime;
        int f = (int)(clock * (hit ? impactFramesPerSecond : framesPerSecond));
        if (hit)
        {
            if (f >= impactSprites.Length) { Destroy(gameObject); return; }
            sr.sprite = impactSprites[f];
        }
        else
        {
            sr.sprite = flySprites[f % flySprites.Length];
            if (clock > lifetime) Destroy(gameObject);
        }
    }

    void FixedUpdate()
    {
        if (!hit) rb.MovePosition(rb.position + Vector2.right * direction * speed * Time.fixedDeltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (hit || (owner != null && other.transform.IsChildOf(owner)) || other.TryGetComponent(out SpearProjectile _)) return;
        hit = true; clock = 0f;
        // Burst on the side of the target that faces the thrower.
        rb.interpolation = RigidbodyInterpolation2D.None;
        transform.position = other.ClosestPoint(new Vector2(throwerX, rb.position.y));
        if (!other.TryGetComponent(out IDamageable target)) { hitSound.Play(0.5f); return; }   // wall or floor
        if (target is not BossShield) hitSound.Play();   // the shield has its own sounds
        target.TakeDamage(damage);
    }
}
