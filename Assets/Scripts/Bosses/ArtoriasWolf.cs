using System.Collections;
using UnityEngine;

/// <summary>
/// The spirit wolf that helps Artorias in the last phase, from the left edge of the screen.
/// It cannot be hurt, and only its paw hurts the player.
/// </summary>
[RequireComponent(typeof(ClipPlayer))]
public class ArtoriasWolf : MonoBehaviour
{
    const int WaveInterval = 7;

    enum Move { None, Roar, Paw, Howl }

    [SerializeField] WolfPaw pawPrefab;
    [SerializeField] SoundWave wavePrefab;
    [SerializeField, Tooltip("Seconds between the wolf's moves.")]
    float restSeconds = 2f;
    [SerializeField, Tooltip("How hard the roar pushes the player, in units per second. The knight runs at 4.5.")]
    float roarPush = 2.7f;

    ClipPlayer clips;
    SpriteRenderer sprite;
    ArtoriasBoss knight;
    BossShield shield;
    PlayerHealth player;
    PlayerController playerMovement;
    Move lastMove;

    /// <summary>True during the moves that leave the player little room.</summary>
    public bool IsThreatening { get; private set; }

    void Awake()
    {
        clips = GetComponent<ClipPlayer>();
        sprite = GetComponent<SpriteRenderer>();
    }

    void OnDisable() => StopPushing();

    public void Appear(ArtoriasBoss master, BossShield masterShield, PlayerHealth target)
    {
        knight = master;
        shield = masterShield;
        player = target;
        playerMovement = target.GetComponent<PlayerController>();
        StartCoroutine(Fight());
    }

    public void Vanish()
    {
        StopAllCoroutines();
        StopPushing();
        IsThreatening = false;
        if (sprite.enabled) StartCoroutine(Fade());
        else Destroy(gameObject);
    }

    IEnumerator Fade()
    {
        yield return PlayToEnd("lobo_5_some");
        Destroy(gameObject);
    }

    IEnumerator Fight()
    {
        yield return PlayToEnd("lobo_1_invocacao");
        while (true)
        {
            clips.Play("lobo_idle");
            for (float rest = restSeconds; rest > 0f || player.IsDead || !knight.IsFighting; rest -= Time.deltaTime) yield return null;

            Move move = ChooseMove();
            // The swords already leave little room: wait for them.
            while (move != Move.Howl && knight.IsPlantingSwords) yield return null;

            lastMove = move;
            IsThreatening = move != Move.Howl;
            if (move == Move.Roar) yield return Roar();
            else if (move == Move.Paw) yield return Paw();
            else yield return Howl();
            IsThreatening = false;
        }
    }

    Move ChooseMove()
    {
        Move move;
        do move = (Move)Random.Range((int)Move.Roar, (int)Move.Howl + 1);
        while (move == lastMove || (move == Move.Howl && shield.IsUp));
        return move;
    }

    /// <summary>Pushes the player towards the knight.</summary>
    IEnumerator Roar()
    {
        clips.Play("lobo_2_rugido_empurra");
        yield return Until(20);
        playerMovement.Push = roarPush;
        for (int nextWave = 20; clips.Frame < 60;)
        {
            if (clips.Frame >= nextWave)
            {
                nextWave += WaveInterval;
                Instantiate(wavePrefab, Artwork.Point(transform, 536f, 487f), Quaternion.identity);
            }
            yield return null;
        }
        StopPushing();
        while (!clips.Ended) yield return null;
    }

    IEnumerator Paw()
    {
        yield return PlayToEnd("lobo_3a_sobe");
        sprite.enabled = false;

        var start = new Vector2(player.transform.position.x, transform.position.y);
        WolfPaw paw = Instantiate(pawPrefab, start, Quaternion.identity);
        paw.SetTarget(player);
        paw.Strike();
        while (paw != null) yield return null;

        clips.Play("lobo_3c_desce");
        sprite.enabled = true;
        while (!clips.Ended) yield return null;
    }

    IEnumerator Howl()
    {
        clips.Play("lobo_4_uivo_escudo");
        yield return Until(34);
        shield.Raise();
        while (!clips.Ended) yield return null;
    }

    void StopPushing()
    {
        if (playerMovement != null) playerMovement.Push = 0f;
    }

    IEnumerator PlayToEnd(string clip)
    {
        clips.Play(clip);
        while (!clips.Ended) yield return null;
    }

    IEnumerator Until(int frame)
    {
        while (clips.Frame < frame) yield return null;
    }
}
