using UnityEngine;

/// <summary>One ring of the wolf's roar. Only for show.</summary>
[RequireComponent(typeof(ClipPlayer))]
public class SoundWave : MonoBehaviour
{
    const float Speed = 525f, Seconds = 1.6f, StartScale = 0.35f, EndScale = 1.3f, FadeStart = 0.6f;

    SpriteRenderer sprite;
    float age;

    void Awake()
    {
        sprite = GetComponent<SpriteRenderer>();
        Resize();
    }

    void Start() => GetComponent<ClipPlayer>().Play("onda_sonora");

    void Update()
    {
        age += Time.deltaTime;
        if (age >= Seconds)
        {
            Destroy(gameObject);
            return;
        }
        transform.position += new Vector3(Speed / Artwork.PixelsPerUnit * Time.deltaTime, 0f);
        Resize();
    }

    void Resize()
    {
        float t = age / Seconds;
        transform.localScale = Vector3.one * Mathf.Lerp(StartScale, EndScale, t);
        sprite.color = new Color(1f, 1f, 1f, Mathf.InverseLerp(1f, FadeStart, t));
    }
}
