using UnityEngine;

// Put this on the knight, next to his SpriteRenderer.
// It reads the current sprite's name (throw_right_7, runthrow_right_5, crouchthrow_left_12, jumpthrow_right_3...),
// so it follows the animation by itself. It runs after PlayerController has chosen the sprite.
[DefaultExecutionOrder(10)]
public class ThrowWeapon : MonoBehaviour
{
    [System.Serializable] public class Point { public float x, y, angle; }
    [System.Serializable] public class Clip { public string name; public int spawnFrame, releaseFrame; public Point[] right, left; }
    [System.Serializable] public class HandData { public Clip[] clips; }

    [Header("Character")]
    public SpriteRenderer body;            // the knight
    public TextAsset handPoints;           // throw_hand_points.json
    public SpriteRenderer handOverlay;     // child at (0,0,0), empty sprite
    public Sprite[] throwHand;             // throw_right_hand, 22 sprites in order
    public Sprite[] runThrowHand;          // runthrow_right_hand, 16 sprites
    public Sprite[] crouchThrowHand;       // crouchthrow_right_hand, 18 sprites
    public Sprite[] jumpThrowHand;         // jumpthrow_right_hand, 16 sprites

    [Header("Weapon (swap these for the next weapon)")]
    public SpriteRenderer heldWeapon;      // child of the knight, pivot in the center
    public Sprite[] formSprites;           // stormthorn_form, 4 sprites
    public Sprite[] holdSprites;           // stormthorn_hold, 6 sprites
    public SpearProjectile projectilePrefab;

    HandData data;
    bool released;
    Clip lastClip;
    int lastFrame;

    void Awake()
    {
        data = JsonUtility.FromJson<HandData>(handPoints.text);
        Hide();
    }

    void LateUpdate()                      // after PlayerController has chosen this frame's sprite
    {
        if (!TryGetFrame(out Clip clip, out int frame, out bool right)) { released = false; lastClip = null; Hide(); return; }
        // The same clip going back to an earlier frame is a new throw. Changing clip mid-throw is not, so it can't throw twice.
        if (frame < clip.spawnFrame || (clip == lastClip && frame < lastFrame)) released = false;
        lastClip = clip;
        lastFrame = frame;

        Point p = (right ? clip.right : clip.left)[frame];
        float ppu = body.sprite.pixelsPerUnit;
        float side = right ? 1f : -1f;
        Vector3 hand = new Vector3(p.x / ppu, p.y / ppu, 0f);

        // Facing right, his fist closes over the weapon. Facing left, the weapon is on his far side.
        handOverlay.enabled = right;
        if (right)
        {
            handOverlay.sprite = HandSprites(clip.name)[frame];
            handOverlay.sortingLayerID = body.sortingLayerID;
            handOverlay.sortingOrder = body.sortingOrder + 2;
        }

        bool held = frame >= clip.spawnFrame && frame < clip.releaseFrame && !released;
        heldWeapon.enabled = held;
        if (held)
        {
            int k = frame - clip.spawnFrame;
            heldWeapon.sprite = k < formSprites.Length ? formSprites[k] : holdSprites[(k - formSprites.Length) % holdSprites.Length];
            heldWeapon.transform.localPosition = hand;
            heldWeapon.transform.localRotation = Quaternion.Euler(0f, 0f, p.angle * side);
            heldWeapon.flipX = !right;
            heldWeapon.sortingLayerID = body.sortingLayerID;
            heldWeapon.sortingOrder = body.sortingOrder + (right ? 1 : -1);
        }

        if (frame >= clip.releaseFrame && !released)
        {
            released = true;
            Point r = (right ? clip.right : clip.left)[clip.releaseFrame];
            Vector3 start = body.transform.TransformPoint(new Vector3(r.x / ppu, r.y / ppu, 0f));
            SpearProjectile spear = Instantiate(projectilePrefab, start, Quaternion.identity);
            spear.Launch(side, transform);
        }
    }

    Sprite[] HandSprites(string clipName)
    {
        if (clipName == "runthrow") return runThrowHand;
        if (clipName == "crouchthrow") return crouchThrowHand;
        if (clipName == "jumpthrow") return jumpThrowHand;
        return throwHand;
    }

    // "crouchthrow_left_12" -> clip "crouchthrow", facing left, frame 12
    bool TryGetFrame(out Clip clip, out int frame, out bool right)
    {
        clip = null; frame = 0; right = true;
        if (body.sprite == null) return false;
        string[] part = body.sprite.name.Split('_');
        if (part.Length != 3 || !int.TryParse(part[2], out frame)) return false;
        right = part[1] == "right";
        foreach (Clip c in data.clips)
            if (c.name == part[0]) { clip = c; break; }
        return clip != null && frame < clip.right.Length;
    }

    void Hide() { heldWeapon.enabled = false; handOverlay.enabled = false; }
}
