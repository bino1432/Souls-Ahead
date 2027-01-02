using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>
/// The fallen knight. He stays at one side of the arena and attacks through three phases: in the second one he
/// dives under the floor to change sides, and in the last one a spirit wolf helps him.
/// Frames, positions and speeds come from the art kit (LEIA-ME.md), in artwork pixels from the feet, facing left.
/// </summary>
[RequireComponent(typeof(BossHealth), typeof(FightIntro), typeof(FightMusic))]
public class ArtoriasBoss : MonoBehaviour
{
    const int DivePhase = 1;
    const float DiveSpeed = 800f;
    const int WolfFrame = 60, WolfVanishFrame = 10;
    const int FightMusicFrame = 67, LastMusicFrame = 70, HelmetFallsFrame = 78;

    const float SweepStart = 244f, SlashStart = 373f, SlimeX = -84f, SlimeY = 626f;
    const float SwordsStart = 420f, SwordSpacing = 150f;
    static readonly (int frame, float height)[] slashes = { (11, 84f), (26, 244f), (40, 406f) };
    static readonly int[] slimeFrames = { 22, 29, 36, 43, 50 };
    static readonly float[] slimeTargets = { -245f, -115f, 15f, 155f, 290f };

    // His back reaches the wall, so there is no safe place behind him.
    static readonly Rect touchArea = new(-170f, 0f, 440f, 500f);
    const float BladeThickness = 36f;

    [Header("Animations")]
    [SerializeField, Tooltip("One per phase. All load with the scene, so changing phase never stutters.")]
    BossAnimations[] phaseAnimations;
    [SerializeField] BossAnimations defeatAnimation;
    [SerializeField] ClipPlayer clips;
    [SerializeField, Tooltip("The puddle he turns into to change sides.")]
    ClipPlayer puddle;

    [Header("Attacks")]
    [SerializeField] SweepBlade sweepPrefab;
    [SerializeField] DarkSlash slashPrefab;
    [SerializeField] SlimeBall slimePrefab;
    [SerializeField] GroundSword swordPrefab;

    [Header("Last phase")]
    [SerializeField] ArtoriasWolf wolfPrefab;
    [SerializeField] BossShield shield;
    [SerializeField, Tooltip("Left edge of the screen, where the wolf appears.")]
    float wolfX = -8.89f;

    [Header("Difficulty, one value per phase")]
    [SerializeField, Tooltip("How fast he moves and attacks. 1 is the speed of the drawings.")]
    float[] speeds = { 1f, 1.25f, 1.25f };
    [SerializeField, Tooltip("Seconds between attacks.")]
    float[] restSeconds = { 0.7f, 0.55f, 0.7f };
    [SerializeField, Range(0.3f, 1f), Tooltip("How fast he goes from one flying cut to the next. Lower leaves more distance between the three.")]
    float tripleCutSpeed = 0.6f;
    [SerializeField, Tooltip("Seconds the sword is harmless after he appears at a new side or starts a phase.")]
    float bladeGrace = 0.35f;

    [Header("Arena")]
    [SerializeField, Tooltip("Distance from the center to the side walls.")]
    float arenaHalfWidth = 9f;

    BossHealth health;
    FightIntro intro;
    FightMusic music;
    PlayerHealth player;
    SpriteRenderer body;
    ArtoriasWolf wolf;
    Func<IEnumerator>[] attacks;
    Func<IEnumerator> lastAttack;
    float bladeSafeUntil;
    int facing = -1;

    public bool IsPlantingSwords { get; private set; }

    /// <summary>False while he changes phase.</summary>
    public bool IsFighting => !health.IsIntangible;

    void Awake()
    {
        health = GetComponent<BossHealth>();
        intro = GetComponent<FightIntro>();
        music = GetComponent<FightMusic>();
        body = clips.GetComponent<SpriteRenderer>();
        puddle.gameObject.SetActive(false);
        attacks = new Func<IEnumerator>[] { SweepAttack, SlashAttack, SlimeAttack, SwordsAttack };
    }

    void OnEnable() => health.PhaseEnded += OnPhaseEnded;

    void OnDisable() => health.PhaseEnded -= OnPhaseEnded;

    void Start()
    {
        player = FindAnyObjectByType<PlayerHealth>();
        player.Changed += OnPlayerHurt;
        StartCoroutine(WaitForFight());
    }

    void Update()
    {
        // Touching the boss or his sword hurts.
        if (!FightIntro.FightStarted || health.IsIntangible) return;
        Hit(touchArea);
        if (Time.time >= bladeSafeUntil) HitWithBlade();
    }

    void OnPlayerHurt()
    {
        if (player.IsDead) music.Stop();
    }

    IEnumerator WaitForFight()
    {
        while (intro.IsPlaying && intro.Frame < FightMusicFrame) yield return null;
        music.StartFight();
        while (intro.IsPlaying) yield return null;
        clips.Animations = phaseAnimations[0];
        clips.Play("idle");
        while (!FightIntro.FightStarted) yield return null;
        StartCoroutine(Fight());
    }

    // ---------------------------------------------------------------- Phases

    void OnPhaseEnded()
    {
        StopAllCoroutines();
        IsPlantingSwords = false;
        BossHazard.VanishAll();
        StartCoroutine(health.IsLastPhase ? Fall() : ChangePhase());
    }

    IEnumerator ChangePhase()
    {
        int next = health.Phase + 1;
        bool lastPhase = next == phaseAnimations.Length - 1;

        // The wolf needs the left side.
        if (lastPhase && facing > 0) yield return Dive();

        clips.Speed = 1f;
        clips.Animations = phaseAnimations[next];
        clips.Play("transicao");
        if (lastPhase)
        {
            yield return Until(WolfFrame);
            wolf = Instantiate(wolfPrefab, new Vector3(wolfX, transform.position.y), Quaternion.identity);
            wolf.Appear(this, shield, player);
            yield return Until(LastMusicFrame);
            music.StartLastPhase();
        }
        yield return ClipEnd();

        health.StartNextPhase();
        StartCoroutine(Fight());
    }

    IEnumerator Fall()
    {
        clips.Speed = 1f;
        clips.Animations = defeatAnimation;
        clips.Play("derrota"); // Stays on its last frame.
        shield.Break();
        music.Stop();
        yield return Until(WolfVanishFrame);
        if (wolf != null) wolf.Vanish();
        yield return Until(HelmetFallsFrame);
        music.PlayVictory();
    }

    // ---------------------------------------------------------------- Choosing what to do

    IEnumerator Fight()
    {
        clips.Speed = speeds[health.Phase];
        bladeSafeUntil = Time.time + bladeGrace;
        int attacksBeforeDive = Random.Range(1, 3);
        while (true)
        {
            clips.Play("idle");
            for (float rest = restSeconds[health.Phase]; rest > 0f || player.IsDead; rest -= Time.deltaTime) yield return null;

            if (health.Phase == DivePhase && attacksBeforeDive-- == 0)
            {
                attacksBeforeDive = Random.Range(1, 3);
                yield return Dive();
                continue;
            }

            lastAttack = ChooseAttack();
            yield return lastAttack();
        }
    }

    Func<IEnumerator> ChooseAttack()
    {
        var options = new List<Func<IEnumerator>>(attacks);
        options.Remove(lastAttack);
        // The swords leave little room, and so do some of the wolf's moves.
        if (wolf != null && wolf.IsThreatening) options.Remove(SwordsAttack);
        return options[Random.Range(0, options.Count)];
    }

    /// <summary>Sinks into the floor and comes out at the other side of the arena.</summary>
    IEnumerator Dive()
    {
        clips.Play("mergulho_1_desce");
        yield return Until(26);
        health.Hidden = true;
        yield return ClipEnd();

        body.enabled = false;
        puddle.gameObject.SetActive(true);
        puddle.Play("mergulho_2_poca_andando");
        Vector3 target = transform.position;
        target.x = -target.x;
        while (transform.position != target)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, DiveSpeed / Artwork.PixelsPerUnit * Time.deltaTime);
            yield return null;
        }

        puddle.gameObject.SetActive(false);
        facing = -facing;
        transform.localScale = new Vector3(-facing, 1f, 1f);
        clips.Play("mergulho_3_sobe");
        body.enabled = true;
        yield return Until(7);
        health.Hidden = false;
        yield return ClipEnd();
        bladeSafeUntil = Time.time + bladeGrace;
    }

    // ---------------------------------------------------------------- Attacks

    /// <summary>A blade along the whole floor.</summary>
    IEnumerator SweepAttack()
    {
        clips.Play("espada_rasteira");
        yield return Until(4);
        SweepBlade blade = Launch(sweepPrefab, Ahead(SweepStart, 0f));
        blade.Warn();
        yield return Until(23);
        blade.Cut();
        yield return ClipEnd();
    }

    /// <summary>Three flying cuts: jump the first, crouch under the second and stay down for the third.</summary>
    IEnumerator SlashAttack()
    {
        // The same in every phase: the player needs time to land from the jump over the first cut.
        clips.Speed = 1f;
        clips.Play("corte_triplo");
        foreach ((int frame, float height) in slashes)
        {
            yield return Until(frame);
            Launch(slashPrefab, Ahead(SlashStart, height)).Launch(facing, arenaHalfWidth);
            clips.Speed = tripleCutSpeed;
        }
        clips.Speed = 1f;
        yield return ClipEnd();
        clips.Speed = speeds[health.Phase];
    }

    /// <summary>Slime balls that rain around the player.</summary>
    IEnumerator SlimeAttack()
    {
        clips.Play("chuva_de_gosma");
        var targets = new List<float>(slimeTargets);
        foreach (int frame in slimeFrames)
        {
            yield return Until(frame);
            int pick = Random.Range(0, targets.Count);
            float x = player.transform.position.x + targets[pick] / Artwork.PixelsPerUnit;
            targets.RemoveAt(pick);
            x = Mathf.Clamp(x, -arenaHalfWidth, arenaHalfWidth);
            Launch(slimePrefab, Ahead(SlimeX, SlimeY)).Launch(new Vector2(x, transform.position.y));
        }
        yield return ClipEnd();
    }

    /// <summary>Swords from the floor: two swords, a gap, two swords, a gap.</summary>
    IEnumerator SwordsAttack()
    {
        IsPlantingSwords = true;
        clips.Play("enfincar_espada");
        yield return Until(22);
        var swords = new List<GroundSword>();
        int gap = Random.Range(0, 3);
        for (int i = 0; ; i++)
        {
            Vector2 place = Ahead(SwordsStart + i * SwordSpacing, 0f);
            if (Mathf.Abs(place.x) > arenaHalfWidth) break;
            if (i % 3 == gap) continue;
            GroundSword sword = Launch(swordPrefab, place);
            sword.Warn();
            swords.Add(sword);
        }

        yield return Until(40);
        foreach (GroundSword sword in swords) sword.Rise();
        yield return Until(70);
        foreach (GroundSword sword in swords) sword.Leave();
        IsPlantingSwords = false;
        yield return ClipEnd();
    }

    // ---------------------------------------------------------------- Helpers

    IEnumerator ClipEnd()
    {
        while (!clips.Ended) yield return null;
    }

    IEnumerator Until(int frame)
    {
        while (clips.Frame < frame) yield return null;
    }

    /// <summary>A place in front of him, in artwork pixels from his feet.</summary>
    Vector2 Ahead(float distance, float height) => Artwork.Point(transform, -distance, height);

    T Launch<T>(T prefab, Vector2 position) where T : BossHazard
    {
        T hazard = Instantiate(prefab, position, Quaternion.identity);
        // The slime turns by itself; everything else faces the same way as he does.
        if (hazard is not SlimeBall) hazard.transform.localScale = transform.localScale;
        hazard.SetTarget(player);
        return hazard;
    }

    void Hit(Rect area) => player.TryHit(Artwork.Area(transform, area));

    void HitWithBlade()
    {
        if (!ArtoriasSword.TryGet(clips.ClipName, clips.Frame, out Vector2 hilt, out Vector2 tip)) return;

        int steps = Mathf.Max(1, Mathf.CeilToInt(Vector2.Distance(hilt, tip) / BladeThickness));
        for (int i = 0; i <= steps; i++)
        {
            Vector2 center = Vector2.Lerp(hilt, tip, i / (float)steps);
            Hit(new Rect(center.x - BladeThickness / 2f, center.y - BladeThickness / 2f, BladeThickness, BladeThickness));
        }
    }
}
