using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>The player's lives. Losing the last one restarts the fight.</summary>
[DefaultExecutionOrder(20)] // After PlayerController, which sets the shadow's color.
[RequireComponent(typeof(PlayerController), typeof(BoxCollider2D))]
public class PlayerHealth : MonoBehaviour
{
    const float BlinkSeconds = 0.08f, BlinkAlpha = 0.35f, FadeSeconds = 0.8f;

    [SerializeField, Min(1)] int lives = 3;
    [SerializeField, Tooltip("Seconds without taking damage after being hit.")]
    float safeSeconds = 1.5f;
    [SerializeField, Tooltip("Seconds between dying and the fight restarting.")]
    float restartSeconds = 3f;
    [SerializeField] SpriteRenderer body, shadow;

    PlayerController controller;
    BoxCollider2D box;
    float hitTime = float.NegativeInfinity;

    public int Lives => lives;
    public bool IsDead => lives <= 0;

    public event Action Changed;

    void Awake()
    {
        controller = GetComponent<PlayerController>();
        box = GetComponent<BoxCollider2D>();
    }

    /// <summary>Takes one life if the area touches the player and nothing protects them. True if it did.</summary>
    public bool TryHit(Rect area)
    {
        if (IsDead || controller.IsInvincible || Time.time - hitTime < safeSeconds) return false;

        Bounds bounds = box.bounds;
        if (!area.Overlaps(new Rect(bounds.min, bounds.size))) return false;

        lives--;
        hitTime = Time.time;
        Changed?.Invoke();
        if (IsDead) StartCoroutine(Restart());
        return true;
    }

    IEnumerator Restart()
    {
        yield return new WaitForSeconds(restartSeconds);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void LateUpdate()
    {
        float sinceHit = Time.time - hitTime;
        float alpha = IsDead ? Mathf.Clamp01(1f - sinceHit / FadeSeconds)
            : sinceHit < safeSeconds && (int)(sinceHit / BlinkSeconds) % 2 == 0 ? BlinkAlpha
            : 1f;

        body.color = new Color(1f, 1f, 1f, alpha);
        if (IsDead) shadow.color *= new Color(1f, 1f, 1f, alpha);
    }
}
