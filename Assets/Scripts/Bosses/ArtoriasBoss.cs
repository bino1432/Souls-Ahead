using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// The fallen knight: waits for the introductions, then attacks through three phases.
/// Frames, hit areas and speeds come from the art kit (LEIA-ME.md), in artwork pixels from the feet, facing left.
/// The transform sits at the feet; its scale resizes the boss together with all its attacks.
/// </summary>
[RequireComponent(typeof(BossHealth), typeof(FightIntro))]
public class ArtoriasBoss : MonoBehaviour
{
    const float PixelsPerUnit = 108f;

    const float WalkSpeed = 181f, ChargeSpeed = 584f, SpinSpeed = 350f;
    const float LeapHeight = 700f, LeapSeconds = 1.1f;
    const int ChargeStartFrame = 33, BrakeFrames = 9;
    const float BladeThickness = 36f, BladeStep = 36f;

    static readonly Rect Body = Box(-20, 250, 300, 500);
    static readonly Rect Frenzy1 = Box(-342, 363, 803, 726), Frenzy2 = Box(-390, 504, 895, 935), Frenzy3 = Box(-666, 65, 579, 131);
    static readonly Rect Falling = Box(-40, 260, 420, 480), Landing = Box(-180, 110, 1000, 220);
    static readonly Rect Charging = Box(-60, 210, 520, 400);
    static readonly Rect WaveSlash = Box(-294, 482, 930, 964);
    static readonly Rect SwordPlant = Box(-379, 90, 260, 180);
    static readonly Rect ClawWhip = Box(-502, 254, 559, 480);
    static readonly Rect Spin = Box(0, 230, 1080, 330);
    static readonly Vector2 SpitOrigin = new(-286, 385), WaveOrigin = new(-400, 172);

    class Attack
    {
        public int firstPhase;
        public float minDistance, maxDistance; // From the player, in artwork pixels.
        public Func<IEnumerator> run;
    }

    [Header("Animations")]
    [SerializeField, Tooltip("One per phase. All load with the scene, so changing phase never stutters.")]
    BossAnimations[] phaseAnimations;
    [SerializeField] BossAnimations defeatAnimation;
    [SerializeField] SpriteRenderer body;

    [Header("Projectiles")]
    [SerializeField] BossBlob blobPrefab;
    [SerializeField] BossWave wavePrefab;
    [SerializeField] BossTentacle tentaclePrefab;

    [Header("Difficulty, one value per phase")]
    [SerializeField] float[] speeds = { 1.2f, 1.4f, 1.6f };
    [SerializeField, Tooltip("Seconds of rest between attacks.")]
    float[] restSeconds = { 0.7f, 0.55f, 0.4f };
    [SerializeField, Tooltip("Seconds the blade is harmless after the boss turns around, because it switches sides at once.")]
    float turnGrace = 0.35f;
    [SerializeField] int[] tentacles = { 0, 3, 5 };
    [SerializeField, Tooltip("Distance between tentacles, in world units.")]
    float tentacleSpacing = 2.4f;

    [Header("Arena")]
    [SerializeField, Tooltip("Distance from the center to the side walls.")]
    float arenaHalfWidth = 9f;
    [SerializeField, Tooltip("How close to a wall the boss can stand.")]
    float wallMargin = 1.4f;

    BossHealth health;
    FightIntro intro;
    PlayerHealth player;
    Attack[] attacks;
    Attack lastAttack;
    BossAnimations animations;
    BossAnimations.Clip clip;
    float clipTime, floorY, speed = 1f, bladeSafeUntil;
    int facing = -1;

    int Frame => (int)(clipTime * clip.framesPerSecond);
    float X => transform.position.x;
    float PlayerX => player.transform.position.x;
    float PixelSize => transform.localScale.y / PixelsPerUnit;

    static Rect Box(float centerX, float centerY, float width, float height)
    {
        return new Rect(centerX - width / 2f, centerY - height / 2f, width, height);
    }

    void Awake()
    {
        health = GetComponent<BossHealth>();
        intro = GetComponent<FightIntro>();
        floorY = transform.position.y;
        attacks = new[]
        {
            new Attack { run = FrenzyAttack, maxDistance = 700 },
            new Attack { run = LeapAttack, minDistance = 300, maxDistance = 2000 },
            new Attack { run = ChargeAttack, minDistance = 450, maxDistance = 2000 },
            new Attack { run = SpitAttack, minDistance = 450, maxDistance = 2000 },
            new Attack { run = WaveAttack, maxDistance = 2000 },
            new Attack { run = EruptionAttack, firstPhase = 1, maxDistance = 2000 },
            new Attack { run = ClawAttack, firstPhase = 1, maxDistance = 750 },
            new Attack { run = SpinAttack, firstPhase = 2, maxDistance = 800 }
        };
    }

    void OnEnable() => health.PhaseEnded += OnPhaseEnded;

    void OnDisable() => health.PhaseEnded -= OnPhaseEnded;

    void Start()
    {
        player = FindAnyObjectByType<PlayerHealth>();
        StartCoroutine(WaitForFight());
    }

    void Update()
    {
        clipTime += Time.deltaTime * speed;
        // Touching the boss or his sword hurts.
        if (!FightIntro.FightStarted || health.IsIntangible) return;
        Hit(Body);
        if (Time.time >= bladeSafeUntil) HitWithBlade();
    }

    void LateUpdate()
    {
        if (clip == null) return;
        body.sprite = clip.frames[clip.loop ? Frame % clip.frames.Length : Mathf.Min(Frame, clip.frames.Length - 1)];
        body.flipX = facing > 0;
    }

    IEnumerator WaitForFight()
    {
        while (intro.IsPlaying) yield return null;
        animations = phaseAnimations[0];
        Play("idle");
        while (!FightIntro.FightStarted) yield return null;
        StartCoroutine(Fight());
    }

    // ---------------------------------------------------------------- Phases

    void OnPhaseEnded()
    {
        StopAllCoroutines();
        BossProjectile.VanishAll();
        StartCoroutine(EndPhase());
    }

    IEnumerator EndPhase()
    {
        // Come down first if the last hit landed in the middle of a leap.
        if (transform.position.y > floorY)
        {
            Play("salto_3_queda");
            for (float fall = 0f; transform.position.y > floorY;)
            {
                fall += 40f * Time.deltaTime;
                transform.position = new Vector3(X, Mathf.Max(floorY, transform.position.y - fall * Time.deltaTime));
                yield return null;
            }
        }

        speed = 1f;
        if (health.IsLastPhase)
        {
            animations = defeatAnimation;
            Play("derrota"); // Stays on its last frame.
            yield break;
        }

        animations = phaseAnimations[health.Phase + 1];
        Play("transicao");
        yield return ClipEnd();
        health.StartNextPhase();
        StartCoroutine(Fight());
    }

    // ---------------------------------------------------------------- Choosing what to do

    IEnumerator Fight()
    {
        speed = speeds[health.Phase];
        bladeSafeUntil = Time.time + turnGrace;
        while (true)
        {
            Play("idle");
            for (float rest = restSeconds[health.Phase]; rest > 0f || player.IsDead; rest -= Time.deltaTime)
            {
                FacePlayer();
                yield return null;
            }

            // Sometimes close in before attacking.
            if (Distance() > 700f && Random.value < 0.4f) yield return Walk(Random.Range(0.8f, 1.6f));

            FacePlayer();
            lastAttack = ChooseAttack();
            yield return lastAttack.run();
        }
    }

    Attack ChooseAttack()
    {
        float distance = Distance();
        var options = new List<Attack>();
        foreach (Attack attack in attacks)
            if (attack != lastAttack && health.Phase >= attack.firstPhase && distance >= attack.minDistance && distance <= attack.maxDistance)
                options.Add(attack);
        return options[Random.Range(0, options.Count)];
    }

    IEnumerator Walk(float seconds)
    {
        Play("andar");
        for (; seconds > 0f && Distance() > 500f; seconds -= Time.deltaTime)
        {
            FacePlayer();
            Advance(WalkSpeed);
            yield return null;
        }
    }

    // ---------------------------------------------------------------- Attacks

    IEnumerator FrenzyAttack()
    {
        Play("frenesi");
        yield return Strike(10, 13, Frenzy1);
        yield return Strike(20, 23, Frenzy2);
        yield return Strike(35, 38, Frenzy3);
        yield return ClipEnd();
    }

    IEnumerator LeapAttack()
    {
        Play("salto_1_preparo");
        yield return ClipEnd();

        FacePlayer();
        float startX = X, targetX = ClampX(PlayerX);
        bool falling = false;
        Play("salto_2_subida");
        for (float t = 0f; t < 1f; t += Time.deltaTime * speed / LeapSeconds)
        {
            transform.position = new Vector3(Mathf.Lerp(startX, targetX, t), floorY + LeapHeight * PixelSize * 4f * t * (1f - t));
            if (t >= 0.5f && !falling)
            {
                falling = true;
                Play("salto_3_queda");
            }
            if (falling) Hit(Falling);
            yield return null;
        }

        transform.position = new Vector3(targetX, floorY);
        Play("salto_4_impacto");
        yield return Strike(1, 6, Landing);
        yield return ClipEnd();
    }

    IEnumerator ChargeAttack()
    {
        Play("investida_1_preparo");
        yield return Until(ChargeStartFrame);
        while (!ClipEnded())
        {
            Advance(ChargeSpeed);
            yield return null;
        }

        // Runs past the player, or up to the wall.
        Play("investida_2_corrida");
        while ((X - PlayerX) * facing < 250f * PixelSize && !AtWall())
        {
            Advance(ChargeSpeed);
            Hit(Charging);
            yield return null;
        }

        Play("investida_3_freada");
        while (!ClipEnded())
        {
            Advance(ChargeSpeed * Mathf.Clamp01(1f - Frame / (float)BrakeFrames));
            yield return null;
        }
    }

    IEnumerator SpitAttack()
    {
        // Three balls, each one landing closer than the last. The first aims at the player.
        float distance = Mathf.Max(Distance(), 500f) * PixelSize;
        Play("cuspe_triplo");
        yield return Until(19);
        Spit(distance);
        yield return Until(30);
        Spit(distance * 0.7f);
        yield return Until(41);
        Spit(distance * 0.4f);
        yield return ClipEnd();
    }

    void Spit(float distance)
    {
        Launch(blobPrefab, Point(SpitOrigin)).Launch(new Vector2(X + facing * distance, floorY), player);
    }

    IEnumerator WaveAttack()
    {
        Play("onda_de_lamina");
        yield return Strike(15, 16, WaveSlash);
        Launch(wavePrefab, Point(WaveOrigin)).Launch(facing, arenaHalfWidth, player);
        yield return Strike(17, 19, WaveSlash);
        yield return ClipEnd();
    }

    IEnumerator EruptionAttack()
    {
        Play("erupcao");
        yield return Strike(20, 23, SwordPlant);

        int count = tentacles[health.Phase];
        float middle = PlayerX;
        for (int i = 0; i < count; i++)
        {
            float x = middle + (i - (count - 1) / 2f) * tentacleSpacing;
            if (Mathf.Abs(x) < arenaHalfWidth) Launch(tentaclePrefab, new Vector2(x, floorY)).Launch(player);
        }
        yield return ClipEnd();
    }

    IEnumerator ClawAttack()
    {
        Play("chicote_garra");
        yield return Strike(17, 31, ClawWhip);
        yield return ClipEnd();
    }

    IEnumerator SpinAttack()
    {
        Play("giro");
        yield return Until(13);
        while (Frame <= 41)
        {
            Advance(SpinSpeed);
            Hit(Spin);
            yield return null;
        }
        yield return ClipEnd();
    }

    // ---------------------------------------------------------------- Helpers

    void Play(string clipName)
    {
        clip = animations.Find(clipName);
        clipTime = 0f;
    }

    bool ClipEnded() => Frame >= clip.frames.Length;

    IEnumerator ClipEnd() => Until(clip.frames.Length);

    IEnumerator Until(int frame)
    {
        while (Frame < frame) yield return null;
    }

    /// <summary>Waits for the first frame, then hurts the player in the area until the last one ends.</summary>
    IEnumerator Strike(int firstFrame, int lastFrame, Rect area)
    {
        yield return Until(firstFrame);
        do
        {
            Hit(area);
            yield return null;
        }
        while (Frame <= lastFrame);
    }

    void Hit(Rect area)
    {
        Vector2 a = Point(area.min), b = Point(area.max);
        Vector2 min = Vector2.Min(a, b);
        player.TryHit(new Rect(min, Vector2.Max(a, b) - min));
    }

    void HitWithBlade()
    {
        if (clip == null) return;
        int shown = clip.loop ? Frame % clip.frames.Length : Frame;
        if (!ArtoriasSword.TryGet(clip.name, shown, out Vector2 hilt, out Vector2 tip)) return;

        int steps = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(hilt, tip) / BladeStep));
        for (int i = 0; i <= steps; i++)
        {
            Vector2 point = Vector2.Lerp(hilt, tip, i / (float)steps);
            Hit(Box(point.x, point.y, BladeThickness, BladeThickness));
        }
    }

    /// <summary>Converts artwork pixels from the feet, facing left, to a world position.</summary>
    Vector2 Point(Vector2 pixels)
    {
        return (Vector2)transform.position + new Vector2(pixels.x * -facing, pixels.y) * PixelSize;
    }

    T Launch<T>(T prefab, Vector2 position) where T : BossProjectile
    {
        T projectile = Instantiate(prefab, position, Quaternion.identity);
        projectile.transform.localScale = transform.localScale;
        return projectile;
    }

    /// <summary>Distance to the player, in artwork pixels.</summary>
    float Distance() => Mathf.Abs(PlayerX - X) / PixelSize;

    void FacePlayer()
    {
        int side = PlayerX > X ? 1 : -1;
        if (side == facing) return;
        facing = side;
        bladeSafeUntil = Time.time + turnGrace;
    }

    void Advance(float pixelsPerSecond)
    {
        float x = ClampX(X + facing * pixelsPerSecond * PixelSize * speed * Time.deltaTime);
        transform.position = new Vector3(x, transform.position.y);
    }

    float ClampX(float x) => Mathf.Clamp(x, wallMargin - arenaHalfWidth, arenaHalfWidth - wallMargin);

    bool AtWall() => X * facing >= arenaHalfWidth - wallMargin - 0.001f;
}
