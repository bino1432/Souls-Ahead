using UnityEngine;

/// <summary>Bubbles on the floor as a warning, then rises, stays for a while and sinks.</summary>
public class BossTentacle : BossProjectile
{
    enum Stage { Warning, Rising, Up, Sinking }

    // Frame of the rising clip from which it hurts.
    const int HurtFrame = 3;

    [SerializeField] Sprite[] warningFrames, riseFrames, stayFrames, sinkFrames;
    [SerializeField] float warningSeconds = 0.8f;
    [SerializeField] float staySeconds = 1f;

    Stage stage;
    float stageTime;

    public void Launch(PlayerHealth target)
    {
        SetTarget(target);
        Play(warningFrames, true);
    }

    void Update()
    {
        Animate();
        stageTime += Time.deltaTime;

        switch (stage)
        {
            case Stage.Warning:
                if (stageTime >= warningSeconds) Enter(Stage.Rising, riseFrames, false);
                break;
            case Stage.Rising:
                if (Frame >= HurtFrame) TryHitPlayer();
                if (ClipEnded) Enter(Stage.Up, stayFrames, true);
                break;
            case Stage.Up:
                TryHitPlayer();
                if (stageTime >= staySeconds) Vanish();
                break;
            case Stage.Sinking:
                if (ClipEnded) Destroy(gameObject);
                break;
        }
    }

    void Enter(Stage next, Sprite[] frames, bool loop)
    {
        stage = next;
        stageTime = 0f;
        Play(frames, loop);
    }

    protected override void Vanish()
    {
        if (stage == Stage.Warning) Destroy(gameObject);
        else if (stage != Stage.Sinking) Enter(Stage.Sinking, sinkFrames, false);
    }
}
