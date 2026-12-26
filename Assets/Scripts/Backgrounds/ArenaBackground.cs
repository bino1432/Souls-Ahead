using System;
using UnityEngine;

/// <summary>
/// Animates the layered arena: wind, drifting shadows, light shafts, eyes, birds and bubbles.
/// Motion advances in steps, like drawings in a cartoon, while the game runs at full frame rate.
/// Positions are in artwork pixels: 4096 x 2304, measured from the top left.
/// </summary>
public class ArenaBackground : MonoBehaviour
{
    [Serializable]
    public class EyePair
    {
        public Vector2 center;
        public float size;
        public Transform leftWhite, rightWhite, leftPupil, rightPupil;

        [NonSerialized] public Vector2 look, lookTarget;
        [NonSerialized] public float nextLook, nextBlink, blinkStart;
    }

    const float CanvasWidth = 4096f, CanvasHeight = 2304f, PixelsPerUnit = 216f;
    const float WhiteTexturePixels = 128f, PupilTexturePixels = 64f, BubbleTexturePixels = 64f;
    const float BlinkSeconds = 0.3f;

    static readonly int TimeId = Shader.PropertyToID("_BackgroundTime");
    static readonly int WindId = Shader.PropertyToID("_BackgroundWind");

    // Flight offset x, y in pixels, and scale.
    static readonly Vector3[] BirdPaths =
    {
        new(0, 0, .62f), new(-150, -70, .5f), new(-190, 75, .52f),
        new(-330, -120, .42f), new(-2100, -190, .36f), new(-2230, -150, .33f)
    };

    [SerializeField, Range(1, 60)] int drawingsPerSecond = 24;
    [SerializeField, Range(0, 2)] float wind = 1f;

    [Header("Layers")]
    [SerializeField] Transform floorShadows;
    [SerializeField] SpriteRenderer lightShafts;
    [SerializeField] EyePair[] eyes;
    [SerializeField] SpriteRenderer[] birds;
    [SerializeField] Sprite[] birdFrames;
    [SerializeField] SpriteRenderer[] bubbles;

    float elapsed;
    int lastDrawing;

    void OnEnable()
    {
        elapsed = 0f;
        lastDrawing = 0;
        for (int i = 0; i < eyes.Length; i++)
        {
            eyes[i].look = eyes[i].lookTarget = Vector2.zero;
            eyes[i].nextLook = 1f + i * 0.7f;
            eyes[i].nextBlink = 2f + i * 1.6f;
            eyes[i].blinkStart = -10f;
        }
        Draw(0f, 0f);
    }

    void OnDisable()
    {
        Shader.SetGlobalFloat(TimeId, 0f);
        Shader.SetGlobalFloat(WindId, 0f);
    }

    void Update()
    {
        elapsed += Time.deltaTime;
        int drawing = Mathf.FloorToInt(elapsed * drawingsPerSecond);
        if (drawing == lastDrawing)
            return;

        float step = (drawing - lastDrawing) / (float)drawingsPerSecond;
        lastDrawing = drawing;
        Draw(drawing / (float)drawingsPerSecond, Mathf.Min(step, 0.1f));
    }

    void Draw(float t, float step)
    {
        Shader.SetGlobalFloat(TimeId, t);
        Shader.SetGlobalFloat(WindId, wind);

        floorShadows.localPosition = PixelOffset(
            (Mathf.Sin(t * .5f) * 42f + Mathf.Sin(t * 1.3f) * 12f) * wind,
            Mathf.Sin(t * .7f) * 9f * wind);

        lightShafts.transform.localPosition = PixelOffset(Mathf.Sin(t * .21f) * 30f, 0f);
        SetAlpha(lightShafts, .8f + .2f * Mathf.Sin(t * .6f) * Mathf.Sin(t * .23f + 1f));

        foreach (EyePair pair in eyes)
            DrawEyes(pair, t, step);
        DrawBirds(t);
        DrawBubbles(t);
    }

    static void DrawEyes(EyePair pair, float t, float step)
    {
        if (t > pair.nextLook)
        {
            pair.nextLook = t + UnityEngine.Random.Range(.7f, 3f);
            pair.lookTarget = UnityEngine.Random.value < .3f
                ? Vector2.zero
                : new Vector2(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-.7f, .8f));
        }
        pair.look = Vector2.Lerp(pair.look, pair.lookTarget, 1f - Mathf.Exp(-step * 14f));

        if (t > pair.nextBlink)
        {
            pair.blinkStart = t;
            // Sometimes blink twice in a row.
            pair.nextBlink = t + (UnityEngine.Random.value < .25f ? .38f : UnityEngine.Random.Range(2f, 6f));
        }

        float blink = (t - pair.blinkStart) / BlinkSeconds;
        float open = blink < 1f ? Mathf.Max(.07f, Mathf.Abs(1f - 2f * blink)) : 1f;
        float size = pair.size;
        float centerY = pair.center.y + (1f - open) * size * .4f;

        var whiteScale = new Vector3(size * 2.6f * (1f + (1f - open) * .18f), size * 2.67f * open, 0f) / WhiteTexturePixels;
        var pupilScale = new Vector3(size * 1.3f, size * 1.3f * open, 0f) / PupilTexturePixels;
        whiteScale.z = pupilScale.z = 1f;

        for (int side = -1; side <= 1; side += 2)
        {
            float centerX = pair.center.x + side * size * 1.15f;
            Transform white = side < 0 ? pair.leftWhite : pair.rightWhite;
            Transform pupil = side < 0 ? pair.leftPupil : pair.rightPupil;
            white.localPosition = CanvasPoint(centerX, centerY);
            white.localScale = whiteScale;
            pupil.localPosition = CanvasPoint(centerX + pair.look.x * size * .27f, centerY + pair.look.y * size * .5f * open);
            pupil.localScale = pupilScale;
        }
    }

    void DrawBirds(float t)
    {
        const float Span = 3400f, StartX = 1000f;
        for (int i = 0; i < birds.Length; i++)
        {
            Vector3 path = BirdPaths[i % BirdPaths.Length];
            float travelled = Mathf.Repeat(t * 105f + path.x + 1500f, Span);
            float y = 560f + path.y + Mathf.Sin(t * .55f + i * .9f) * 34f - travelled * .05f;
            birds[i].transform.localPosition = CanvasPoint(StartX + travelled, y);
            birds[i].transform.localScale = new Vector3(path.z, path.z, 1f);

            // Flap for two thirds of the cycle, then hold one drawing to glide.
            bool flapping = Mathf.Repeat(t * .32f + i * .21f, 1f) < .66f;
            birds[i].sprite = birdFrames[flapping ? Mathf.FloorToInt(t * 11f + i * 3) % birdFrames.Length : 1];
        }
    }

    void DrawBubbles(float t)
    {
        for (int i = 0; i < bubbles.Length; i++)
        {
            float speed = .05f + i * 37 % 50 / 900f;
            float offset = Mathf.Repeat(i * .618f, 1f);
            float life = Mathf.Repeat(t * speed + offset, 1f);
            float radius = (7f + i * 29 % 19) * Mathf.Min(1f, life * 10f);
            float x = 2470f + i * 397 % 1560 + Mathf.Sin(t * 1.1f + offset * 20f) * 22f;

            float scale = 2f * radius / BubbleTexturePixels;
            bubbles[i].transform.localPosition = CanvasPoint(x, 1880f - life * 820f);
            bubbles[i].transform.localScale = new Vector3(scale, scale, 1f);
            SetAlpha(bubbles[i], life > .85f ? (1f - life) / .15f : 1f);
        }
    }

    static void SetAlpha(SpriteRenderer target, float alpha)
    {
        Color color = target.color;
        color.a = alpha;
        target.color = color;
    }

    static Vector3 CanvasPoint(float x, float y) =>
        PixelOffset(x - CanvasWidth / 2f, y - CanvasHeight / 2f);

    static Vector3 PixelOffset(float x, float y) => new(x / PixelsPerUnit, -y / PixelsPerUnit, 0f);
}
