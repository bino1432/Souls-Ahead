using System.Collections;
using UnityEngine;

/// <summary>A shield around a boss. Each hit cracks it, and the third one breaks it.</summary>
[RequireComponent(typeof(ClipPlayer), typeof(Collider2D))]
public class BossShield : MonoBehaviour, IDamageable
{
    ClipPlayer clips;
    SpriteRenderer sprite;
    Collider2D area;
    int hits;

    public bool IsUp => area.enabled;

    void Awake()
    {
        clips = GetComponent<ClipPlayer>();
        sprite = GetComponent<SpriteRenderer>();
        area = GetComponent<Collider2D>();
        area.enabled = sprite.enabled = false;
    }

    public void Raise()
    {
        hits = 0;
        area.enabled = true;
        Show("escudo_1_surge", "escudo_2_inteiro");
    }

    /// <summary>Every hit counts as one, no matter the damage.</summary>
    public void TakeDamage(int damage)
    {
        if (!IsUp) return;
        hits++;
        if (hits == 1) Show("escudo_3_primeiro_tiro", "escudo_4_trincado");
        else if (hits == 2) Show("escudo_5_segundo_tiro", "escudo_6_quase_quebrando");
        else Break();
    }

    public void Break()
    {
        if (!IsUp) return;
        area.enabled = false;
        Show("escudo_7_quebra", null);
    }

    void Show(string clip, string then)
    {
        StopAllCoroutines();
        StartCoroutine(ShowInOrder(clip, then));
    }

    IEnumerator ShowInOrder(string clip, string then)
    {
        sprite.enabled = true;
        clips.Play(clip);
        while (!clips.Ended) yield return null;
        if (then != null) clips.Play(then);
        else sprite.enabled = false;
    }
}
