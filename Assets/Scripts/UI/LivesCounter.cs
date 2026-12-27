using UnityEngine;
using UnityEngine.UI;

/// <summary>Temporary display of the player's lives, and the message shown on death.</summary>
public class LivesCounter : MonoBehaviour
{
    [SerializeField] Text counter;
    [SerializeField] Text deathMessage;

    PlayerHealth player;

    void Start()
    {
        player = FindAnyObjectByType<PlayerHealth>();
        player.Changed += Refresh;
        Refresh();
    }

    void OnDestroy()
    {
        if (player != null) player.Changed -= Refresh;
    }

    void Refresh()
    {
        counter.text = $"Vidas: {player.Lives}";
        deathMessage.enabled = player.IsDead;
    }
}
