using System;
using UnityEngine;

/// <summary>
/// A boss's health, split into phases. When a phase runs out the boss becomes intangible,
/// and stays so until its own script calls <see cref="StartNextPhase"/>.
/// </summary>
public class BossHealth : MonoBehaviour, IDamageable
{
    [SerializeField, Tooltip("Health of each phase, in order.")]
    int[] phaseHealth = { 20, 15, 15 };
    [SerializeField, Tooltip("Trigger that the player's weapons hit.")]
    Collider2D hurtbox;
    [SerializeField, Tooltip("Optional. While it is up, it takes the hits instead.")]
    BossShield shield;
    [SerializeField, Tooltip("His voice when he is hurt: at the end of a phase and every few hits.")]
    SoundEffect hurtSound;
    [SerializeField, Tooltip("Health left in the current phase. Shown here for testing.")]
    int health;

    const int HitsPerHurtSound = 3;

    bool changingPhase, hidden;
    int hits;

    /// <summary>Current phase, from 0.</summary>
    public int Phase { get; private set; }

    public int Health => health;
    public bool IsLastPhase => Phase == phaseHealth.Length - 1;

    /// <summary>While true, weapons pass through and touching the boss is harmless.</summary>
    public bool IsIntangible => changingPhase || hidden;

    /// <summary>For when the boss leaves the arena for a moment.</summary>
    public bool Hidden
    {
        set
        {
            hidden = value;
            hurtbox.enabled = !IsIntangible;
        }
    }

    public event Action PhaseEnded;

    void Awake() => health = phaseHealth[0];

    public void TakeDamage(int damage)
    {
        if (IsIntangible || !FightIntro.FightStarted) return;
        if (shield != null && shield.IsUp)
        {
            shield.TakeDamage(damage);
            return;
        }

        health = Mathf.Max(0, health - damage);
        // The defeat has its own sound.
        if (health == 0 ? !IsLastPhase : ++hits % HitsPerHurtSound == 0) hurtSound.Play();
        if (health > 0) return;
        changingPhase = true;
        hurtbox.enabled = false;
        PhaseEnded?.Invoke();
    }

    public void StartNextPhase()
    {
        Phase++;
        health = phaseHealth[Phase];
        changingPhase = false;
        hurtbox.enabled = !IsIntangible;
    }
}
