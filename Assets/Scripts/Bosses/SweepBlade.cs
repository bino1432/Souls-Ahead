using System.Collections;
using UnityEngine;

/// <summary>A blade that cuts along the whole floor. The player has to jump it.</summary>
public class SweepBlade : BossHazard
{
    const float Height = 75f;
    const int FirstFrame = 1, LastFrame = 9;

    // How far the blade reaches while it comes out, frame by frame.
    static readonly float[] reach = { 583f, 1008f, 1393f, 1750f };

    public void Warn() => Clips.Play("lamina_rasteira_1_aviso");

    public void Cut() => StartCoroutine(CutFloor());

    IEnumerator CutFloor()
    {
        Clips.Play("lamina_rasteira_2_corta");
        while (!Clips.Ended)
        {
            float length = reach[Mathf.Min(Clips.Frame, reach.Length - 1)];
            if (Clips.Frame >= FirstFrame && Clips.Frame <= LastFrame) Hit(new Rect(-length, 0f, length, Height));
            yield return null;
        }
        Destroy(gameObject);
    }

    protected override void Vanish() => Destroy(gameObject);
}
