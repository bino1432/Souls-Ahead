using System.Collections;
using UnityEngine;

/// <summary>A sword that comes out of the floor, stays for a while and leaves.</summary>
public class GroundSword : BossHazard
{
    const float Width = 70f;

    static readonly char[] models = { 'a', 'b', 'c' };
    static readonly float[] heights = { 440f, 370f, 490f };

    int model;
    bool risen;

    public void Warn()
    {
        model = Random.Range(0, models.Length);
        Play("1_aviso");
    }

    public void Rise()
    {
        risen = true;
        StartCoroutine(Stab());
    }

    public void Leave() => Vanish();

    IEnumerator Stab()
    {
        var blade = new Rect(-Width / 2f, 0f, Width, heights[model]);
        Play("2_sai");
        while (!Clips.Ended)
        {
            if (Clips.Frame >= 1) Hit(blade);
            yield return null;
        }

        Play("3_fica");
        while (true)
        {
            Hit(blade);
            yield return null;
        }
    }

    protected override void Vanish()
    {
        if (risen) End(ClipName("4_some"));
        else Destroy(gameObject);
    }

    void Play(string part) => Clips.Play(ClipName(part));

    string ClipName(string part) => $"espada_sombria_{models[model]}_{part}";
}
