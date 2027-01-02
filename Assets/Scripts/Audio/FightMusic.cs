using UnityEngine;

/// <summary>The music of a boss fight. The boss's own script says when to change it.</summary>
public class FightMusic : MonoBehaviour
{
    const float EnterSeconds = 0.12f, ChangeSeconds = 0.9f, StopSeconds = 2.5f;

    [SerializeField, Range(0f, 1f)] float volume = 0.55f;
    [SerializeField, Range(0f, 1f)] float victoryVolume = 0.7f;
    [SerializeField] AudioClip firstPhases, lastPhase, victory;

    Track first, last, end;

    class Track
    {
        readonly AudioSource source;
        float level, target, speed;

        public Track(GameObject owner, AudioClip clip, bool loop)
        {
            source = owner.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.clip = clip;
            source.loop = loop;
            source.priority = 0;
            source.volume = 0f;
        }

        public void Enter()
        {
            FadeTo(1f, EnterSeconds);
            source.Play();
        }

        public void Leave(float seconds) => FadeTo(0f, seconds);

        void FadeTo(float newTarget, float seconds)
        {
            target = newTarget;
            speed = 1f / seconds;
        }

        public void Update(float volume)
        {
            if (!source.isPlaying) return;
            level = Mathf.MoveTowards(level, target, speed * Time.unscaledDeltaTime);
            source.volume = level * volume;
            if (level == 0f && target == 0f) source.Stop();
        }
    }

    void Awake()
    {
        first = new Track(gameObject, firstPhases, true);
        last = new Track(gameObject, lastPhase, true);
        end = new Track(gameObject, victory, false);
    }

    void Update()
    {
        first.Update(volume);
        last.Update(volume);
        end.Update(victoryVolume);
    }

    public void StartFight() => first.Enter();

    public void StartLastPhase()
    {
        first.Leave(ChangeSeconds);
        last.Enter();
    }

    public void Stop()
    {
        first.Leave(StopSeconds);
        last.Leave(StopSeconds);
    }

    public void PlayVictory() => end.Enter();
}
