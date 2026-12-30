using System.Collections;
using UnityEngine;

/// <summary>The wolf's paw: its shadow follows the player, stops, and the paw comes down there.</summary>
public class WolfPaw : BossHazard
{
    const int FirstFrame = 3, LastFrame = 7;

    static readonly Rect hitbox = new(-170f, 0f, 340f, 900f);

    [SerializeField] float followSeconds = 1.3f;
    [SerializeField, Tooltip("Seconds the shadow stays still before the paw comes down.")]
    float lockSeconds = 0.4f;
    [SerializeField] float followSpeed = 9f;

    bool down;

    public void Strike() => StartCoroutine(FollowAndStrike());

    IEnumerator FollowAndStrike()
    {
        Clips.Play("lobo_3b_pata_1_aviso");
        for (float left = followSeconds; left > 0f; left -= Time.deltaTime)
        {
            Vector3 position = transform.position;
            position.x = Mathf.MoveTowards(position.x, PlayerX, followSpeed * Time.deltaTime);
            transform.position = position;
            yield return null;
        }
        yield return new WaitForSeconds(lockSeconds);

        down = true;
        Clips.Play("lobo_3b_pata_2_golpe");
        while (!Clips.Ended)
        {
            if (Clips.Frame >= FirstFrame && Clips.Frame <= LastFrame) Hit(hitbox);
            yield return null;
        }
        Vanish();
    }

    protected override void Vanish()
    {
        if (down) End("lobo_3b_pata_3_sobe");
        else Destroy(gameObject);
    }
}
