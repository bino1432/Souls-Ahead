using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// The player's knight: runs, crouches, jumps, throws, rolls on the ground and dashes in the air.
/// Speeds are in world units per second (1 unit = 216 artwork pixels).
/// The transform sits at the feet.
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlayerController : MonoBehaviour
{
    enum State { Idle, Run, Crouch, Stand, Air, Land, Roll, Dash, Throw, RunThrow, CrouchThrow, AirThrow }

    [Serializable]
    class Clip
    {
        public Sprite[] left, right;
    }

    // Frames of the jump clip.
    const int LaunchFrame = 4, LastFallFrame = 17, LandFrame = 18;
    const float LaunchSeconds = 0.09f;

    // Frames of the crouch clip: down first, then a breathing loop. Standing up plays the first ones backwards.
    const int CrouchLoopFrame = 4, StandFrames = 4;

    // The throws share their timing: these offsets switch between them without losing the weapon.
    // The standing and crouching clips are longer, so they start later: every throw plays at the same speed
    // and lets go at the same moment.
    const int StandThrowStartFrame = 4, CrouchThrowStartFrame = 1;
    const int RunToStandThrow = 4, RunToAirThrow = 1, RunToCrouchThrow = 1;
    const int AirThrowReleasedFrame = 9, LandedThrowFrame = 10;
    const int StandThrowReleasedFrame = 12, RunThrowReleasedFrame = 8, CrouchThrowReleasedFrame = 9;

    // Vertical speed below which each airborne frame gives way to the next, from frame 7 to 16.
    static readonly float[] AirFrameSpeeds = { 8f, 4.9f, 2.5f, 0.65f, -1.1f, -2.7f, -4.9f, -7.6f, -10.3f, -12.9f };

    // Frames of the run clip, and of the running throw, where each foot touches the floor.
    const int FirstStepFrame = 1, SecondStepFrame = 9;
    const float LandingVolume = 1.4f;

    const float GroundTolerance = 0.04f, GroundProbeLength = 30f, MinGroundNormalY = 0.7f;

    [Header("Run")]
    [SerializeField] float runSpeed = 4.5f;
    [SerializeField] float groundResponse = 18f;
    [SerializeField] float airResponse = 9f;

    [Header("Crouch")]
    [SerializeField, Tooltip("Height of the hitbox while crouching or rolling.")]
    float crouchHeight = 1.5f;
    [SerializeField, Range(1, 60), Tooltip("Speed of the drawings that go down and stand up.")]
    int crouchFramesPerSecond = 60;

    [Header("Jump")]
    [SerializeField] float jumpSpeed = 14.8f;
    [SerializeField] float gravity = 46f;
    [SerializeField, Tooltip("Gravity while rising after jump is released, for short hops.")]
    float releasedGravity = 82f;
    [SerializeField, Tooltip("Seconds a button press is remembered if it comes slightly early.")]
    float inputBuffer = 0.13f;
    [SerializeField, Tooltip("Seconds after leaving the ground when a jump still counts.")]
    float coyoteTime = 0.09f;

    [Header("Roll (ground) and dash (air)")]
    [SerializeField] float rollSpeed = 6.5f;
    [SerializeField] float rollSeconds = 0.75f;
    [SerializeField] float dashSpeed = 9.5f;
    [SerializeField] float dashSeconds = 0.5f;

    [Header("Throw")]
    [SerializeField, Min(0.1f), Tooltip("Seconds each throw lasts, which is also the wait between throws. The animation speeds up to match.")]
    float throwSeconds = 0.48f;

    [Header("Animation")]
    [SerializeField, Range(1, 60)] int framesPerSecond = 24;
    [SerializeField, Range(1, 60)] int idleFramesPerSecond = 12;
    [SerializeField] SpriteRenderer body;
    [SerializeField] SpriteRenderer shadow;
    [SerializeField] Clip idle, run, crouch, jump, roll, dash;
    [SerializeField] Clip standThrow, runThrow, crouchThrow, airThrow;

    [Header("Sounds")]
    [SerializeField] SoundEffect stepSound;
    [SerializeField] SoundEffect jumpSound;

    [Header("Controls")]
    [SerializeField] InputAction moveAction;
    [SerializeField] InputAction jumpAction;
    [SerializeField] InputAction rollAction;
    [SerializeField] InputAction crouchAction;
    [SerializeField] InputAction throwAction;

    readonly RaycastHit2D[] hits = new RaycastHit2D[8];
    Rigidbody2D rb;
    BoxCollider2D box;
    FightIntro intro;
    PlayerHealth health;
    Vector2 standingSize, standingOffset;
    ContactFilter2D solid;
    State state;
    float stateTime;
    float jumpPressed, rollPressed, throwPressed, lastGrounded;
    float groundY, verticalSpeed, appliedPush;
    int facing = 1;
    bool canDash = true;
    bool onFirstFoot;

    bool IsRolling => state is State.Roll or State.Dash;

    /// <summary>Speed something else gives the knight, in units per second, positive to the right.</summary>
    public float Push { get; set; }

    // The controls do nothing until the introductions end, or after losing the last life.
    bool HasControl => FightIntro.FightStarted && (health == null || !health.IsDead);
    bool CrouchHeld => HasControl && crouchAction.IsPressed();
    bool ThrowHeld => HasControl && throwAction.IsPressed();

    bool IsThrowing => state is State.Throw or State.RunThrow or State.CrouchThrow or State.AirThrow;

    void Reset()
    {
        moveAction = new InputAction("Move", InputActionType.Value, expectedControlType: "Axis");
        moveAction.AddCompositeBinding("1DAxis").With("Negative", "<Keyboard>/a").With("Positive", "<Keyboard>/d");
        moveAction.AddCompositeBinding("1DAxis").With("Negative", "<Gamepad>/dpad/left").With("Positive", "<Gamepad>/dpad/right");
        moveAction.AddBinding("<Gamepad>/leftStick/x");

        jumpAction = new InputAction("Jump", InputActionType.Button);
        jumpAction.AddBinding("<Keyboard>/space");
        jumpAction.AddBinding("<Keyboard>/w");
        jumpAction.AddBinding("<Gamepad>/buttonSouth");

        rollAction = new InputAction("Roll", InputActionType.Button);
        rollAction.AddBinding("<Keyboard>/shift");
        rollAction.AddBinding("<Gamepad>/buttonEast");

        crouchAction = new InputAction("Crouch", InputActionType.Button);
        crouchAction.AddBinding("<Keyboard>/s");
        crouchAction.AddBinding("<Gamepad>/dpad/down");
        crouchAction.AddBinding("<Gamepad>/leftStick/down");

        throwAction = new InputAction("Throw", InputActionType.Button);
        throwAction.AddBinding("<Keyboard>/c");
        throwAction.AddBinding("<Mouse>/leftButton");
        throwAction.AddBinding("<Gamepad>/buttonWest");
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        box = GetComponent<BoxCollider2D>();
        intro = GetComponent<FightIntro>();
        health = GetComponent<PlayerHealth>();
        standingSize = box.size;
        standingOffset = box.offset;
        solid = new ContactFilter2D { useTriggers = false };
        solid.SetLayerMask(Physics2D.GetLayerCollisionMask(gameObject.layer));
        groundY = rb.position.y;
    }

    void OnEnable()
    {
        moveAction.Enable();
        jumpAction.Enable();
        rollAction.Enable();
        crouchAction.Enable();
        throwAction.Enable();
        jumpPressed = rollPressed = throwPressed = lastGrounded = float.NegativeInfinity;
    }

    void OnDisable()
    {
        moveAction.Disable();
        jumpAction.Disable();
        rollAction.Disable();
        crouchAction.Disable();
        throwAction.Disable();
    }

    void Update()
    {
        if (!HasControl) return;
        if (jumpAction.WasPressedThisFrame()) jumpPressed = Time.time;
        if (rollAction.WasPressedThisFrame()) rollPressed = Time.time;
        if (throwAction.WasPressedThisFrame()) throwPressed = Time.time;
    }

    void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;
        // The idle animation starts from its first frame when the introduction ends.
        stateTime = intro != null && intro.IsPlaying ? 0f : stateTime + dt;

        Vector2 velocity = rb.linearVelocity;
        velocity.x -= appliedPush;
        float input = HasControl ? moveAction.ReadValue<float>() : 0f;
        int direction = Mathf.Abs(input) < 0.3f ? 0 : (int)Mathf.Sign(input);

        bool grounded = FindGround() && velocity.y <= 0.01f;
        if (grounded)
        {
            lastGrounded = Time.time;
            canDash = true;
            if (state is State.Air or State.AirThrow) stepSound.Play(LandingVolume);
            if (state == State.Air || (state == State.AirThrow && HasReleased)) Enter(State.Land);
            else if (state == State.AirThrow) Enter(State.Throw, ThrowTime(standThrow, LandedThrowFrame));
        }

        if (IsThrowing && grounded && !HasReleased)
        {
            // Too early to interrupt the throw: remember the press until the weapon leaves the hand.
            if (Time.time - rollPressed < inputBuffer) rollPressed = Time.time;
            if (Time.time - jumpPressed < inputBuffer) jumpPressed = Time.time;
        }

        bool rollWanted = Time.time - rollPressed < inputBuffer;
        if (rollWanted && !IsRolling && (grounded ? !IsThrowing || HasReleased : canDash))
        {
            rollPressed = float.NegativeInfinity;
            if (direction != 0) facing = direction;
            if (!grounded) canDash = false;
            Enter(grounded ? State.Roll : State.Dash);
        }

        // Holding the button keeps throwing.
        bool throwWanted = ThrowHeld || Time.time - throwPressed < inputBuffer;
        if (throwWanted && !IsRolling && !IsThrowing)
        {
            throwPressed = float.NegativeInfinity;
            if (direction != 0) facing = direction;
            Enter(!grounded ? State.AirThrow
                : CrouchHeld ? State.CrouchThrow
                : direction != 0 ? State.RunThrow
                : State.Throw);
        }
        if (IsThrowing) ContinueThrow(direction, grounded);

        if (state == State.Roll && stateTime >= rollSeconds) Enter(State.Idle);
        if (state == State.Dash && stateTime >= dashSeconds) Enter(State.Air, LaunchSeconds);

        if (state == State.Roll) velocity.x = facing * RollSpeedNow();
        else if (state == State.Dash) velocity.x = facing * DashSpeedNow();
        else if (IsThrowing) velocity.x = Approach(velocity.x, ThrowDirection(direction), grounded, dt);
        else velocity.x = Run(velocity.x, direction, grounded, dt);

        bool jumpWanted = Time.time - jumpPressed < inputBuffer && Time.time - lastGrounded < coyoteTime;
        if (jumpWanted && !IsRolling && (!IsThrowing || state is State.Throw or State.RunThrow || (state == State.CrouchThrow && HasReleased)))
        {
            jumpPressed = lastGrounded = float.NegativeInfinity;
            velocity.y = jumpSpeed;
            grounded = false;
            jumpSound.Play();
            if (state == State.RunThrow) Enter(State.AirThrow, ThrowTime(airThrow, ThrowFrame(stateTime) + RunToAirThrow));
            else if (state == State.Throw) Enter(State.AirThrow, ThrowTime(airThrow, ThrowFrame(stateTime) + RunToAirThrow - RunToStandThrow));
            else Enter(State.Air);
        }
        else if (state == State.Dash || grounded) velocity.y = 0f;
        else velocity.y -= (velocity.y > 0f && !jumpAction.IsPressed() ? releasedGravity : gravity) * dt;

        appliedPush = Push;
        velocity.x += appliedPush;
        rb.linearVelocity = velocity;
        verticalSpeed = velocity.y;
        SetHitboxHeight(state is State.Crouch or State.CrouchThrow or State.Roll ? crouchHeight : standingSize.y);
    }

    float Run(float speed, int direction, bool grounded, float dt)
    {
        if (direction != 0) facing = direction;

        if (!grounded)
        {
            // Skip the launch frames when falling off a ledge or out of a roll.
            if (state != State.Air) Enter(State.Air, LaunchSeconds);
        }
        else if (CrouchHeld)
        {
            // Crouching holds position; left and right only turn the knight.
            Enter(State.Crouch);
            direction = 0;
        }
        else if (direction != 0) Enter(State.Run);
        else if (state == State.Crouch) Enter(State.Stand);
        else if (!IsFinishing()) Enter(State.Idle);

        return Approach(speed, direction, grounded, dt);
    }

    float Approach(float speed, int direction, bool grounded, float dt)
    {
        return Mathf.Lerp(speed, direction * runSpeed, 1f - Mathf.Exp(-(grounded ? groundResponse : airResponse) * dt));
    }

    void ContinueThrow(int direction, bool grounded)
    {
        // On the ground the knight can start, stop or turn at any time: same moment of the matching throw.
        if (direction != 0 && (state is State.Throw or State.RunThrow)) facing = direction;
        if (CrouchHeld && state == State.RunThrow) Enter(State.CrouchThrow, ThrowTime(crouchThrow, ThrowFrame(stateTime) + RunToCrouchThrow));
        else if (CrouchHeld && state == State.Throw) Enter(State.CrouchThrow, ThrowTime(crouchThrow, ThrowFrame(stateTime) + RunToCrouchThrow - RunToStandThrow));
        else if (state == State.Throw && direction != 0) Enter(State.RunThrow, ThrowTime(runThrow, ThrowFrame(stateTime) - RunToStandThrow));
        else if (state == State.RunThrow && direction == 0) Enter(State.Throw, ThrowTime(standThrow, ThrowFrame(stateTime) + RunToStandThrow));

        if (!grounded && state != State.AirThrow) Enter(State.Air, LaunchSeconds);
        else if (stateTime >= throwSeconds)
        {
            if (state == State.AirThrow) Enter(State.Air, LaunchSeconds);
            else if (state == State.RunThrow) Enter(State.Run);
            else if (state == State.Throw) Enter(State.Idle);
            else if (CrouchHeld) Enter(State.Crouch, CrouchSeconds(CrouchLoopFrame));
            else Enter(State.Stand);
        }
    }

    // The knight keeps running, drifts in the air, and stands still for the other throws.
    int ThrowDirection(int direction)
    {
        return state == State.RunThrow ? facing : state == State.AirThrow ? direction : 0;
    }

    Clip ThrowClip()
    {
        return state switch
        {
            State.RunThrow => runThrow,
            State.CrouchThrow => crouchThrow,
            State.AirThrow => airThrow,
            _ => standThrow
        };
    }

    // Every throw shows as many frames as the running throw, in throwSeconds. These convert between time and frames.
    float ThrowFrame(float time) => StartFrame(ThrowClip()) + time / throwSeconds * runThrow.right.Length;

    float ThrowTime(Clip clip, float frame) => Mathf.Max(0f, frame - StartFrame(clip)) / runThrow.right.Length * throwSeconds;

    int StartFrame(Clip clip) => clip == standThrow ? StandThrowStartFrame : clip == crouchThrow ? CrouchThrowStartFrame : 0;

    /// <summary>True once the weapon has left the hand in the current throw.</summary>
    bool HasReleased => ThrowFrame(stateTime) >= state switch
    {
        State.RunThrow => RunThrowReleasedFrame,
        State.CrouchThrow => CrouchThrowReleasedFrame,
        State.AirThrow => AirThrowReleasedFrame,
        _ => StandThrowReleasedFrame
    };

    float Seconds(int frames) => frames / (float)framesPerSecond;

    float CrouchSeconds(int frames) => frames / (float)crouchFramesPerSecond;

    /// <summary>True while a landing or standing-up animation still has frames to show.</summary>
    bool IsFinishing()
    {
        return state switch
        {
            State.Land => stateTime < Seconds(jump.right.Length - LandFrame),
            State.Stand => stateTime < CrouchSeconds(StandFrames),
            _ => false
        };
    }

    // Keeps the feet in place.
    void SetHitboxHeight(float height)
    {
        if (Mathf.Approximately(box.size.y, height)) return;
        box.size = new Vector2(standingSize.x, height);
        box.offset = new Vector2(standingOffset.x, standingOffset.y - (standingSize.y - height) / 2f);
    }

    // Slow push off, fast tumble, slow stand up.
    float RollSpeedNow()
    {
        float t = stateTime / rollSeconds;
        return rollSpeed * (t < 0.12f ? 0.48f : t < 0.85f ? 1f : 0.4f);
    }

    float DashSpeedNow()
    {
        float t = stateTime / dashSeconds;
        return dashSpeed * (t is < 0.1f or >= 0.8f ? 0.55f : 1f);
    }

    void Enter(State next, float startTime = 0f)
    {
        if (state == next) return;
        state = next;
        stateTime = startTime;
    }

    /// <summary>Finds the floor below, for landing and for the shadow. True when standing on it.</summary>
    bool FindGround()
    {
        float nearest = float.PositiveInfinity;
        int count = rb.Cast(Vector2.down, solid, hits, GroundProbeLength);
        for (int i = 0; i < count; i++)
            if (hits[i].normal.y > MinGroundNormalY)
                nearest = Mathf.Min(nearest, hits[i].distance);

        if (float.IsPositiveInfinity(nearest)) return false;
        groundY = rb.position.y - nearest;
        return nearest < GroundTolerance;
    }

    void LateUpdate()
    {
        // Physics runs in steps; add the time since the last one so drawings change evenly.
        float time = stateTime + (Time.time - Time.fixedTime);
        int frame = (int)(time * framesPerSecond);

        switch (state)
        {
            case State.Idle: Show(idle, (int)(time * idleFramesPerSecond) % idle.right.Length); break;
            case State.Run: Show(run, frame % run.right.Length); break;
            case State.Crouch: Show(crouch, CrouchFrame(time)); break;
            case State.Stand: Show(crouch, Mathf.Max(0, StandFrames - 1 - (int)(time * crouchFramesPerSecond))); break;
            case State.Roll: Show(roll, frame); break;
            case State.Dash: Show(dash, frame); break;
            case State.Land: Show(jump, LandFrame + frame); break;
            case State.Air: Show(jump, AirFrame(time, frame)); break;
            default: Show(ThrowClip(), (int)ThrowFrame(time)); break;
        }
        PlaySteps(state == State.Run ? frame % run.right.Length : state == State.RunThrow ? (int)ThrowFrame(time) : 0);
        PlaceShadow();
    }

    void PlaySteps(int runFrame)
    {
        bool firstFoot = runFrame is >= FirstStepFrame and < SecondStepFrame;
        bool running = state is State.Run or State.RunThrow;
        if (running && firstFoot != onFirstFoot) stepSound.Play();
        onFirstFoot = running && firstFoot;
    }

    int CrouchFrame(float time)
    {
        int frame = (int)(time * crouchFramesPerSecond);
        if (frame < CrouchLoopFrame) return frame;
        float loopTime = time - CrouchSeconds(CrouchLoopFrame);
        return CrouchLoopFrame + (int)(loopTime * idleFramesPerSecond) % (crouch.right.Length - CrouchLoopFrame);
    }

    int AirFrame(float time, int frame)
    {
        if (time < LaunchSeconds) return LaunchFrame + frame;
        for (int i = 0; i < AirFrameSpeeds.Length; i++)
            if (verticalSpeed > AirFrameSpeeds[i])
                return LaunchFrame + 3 + i;
        return LastFallFrame;
    }

    void Show(Clip clip, int frame)
    {
        Sprite[] sprites = facing > 0 ? clip.right : clip.left;
        body.sprite = sprites[Mathf.Min(frame, sprites.Length - 1)];
    }

    void PlaceShadow()
    {
        float height = Mathf.Max(0f, transform.position.y - groundY);
        float shrink = Mathf.Max(0.6f, 1f - height / 6.5f);
        float width = IsRolling ? 1.25f : state == State.Run ? 1.53f : 1.39f;
        Vector2 size = shadow.sprite.bounds.size;

        shadow.transform.position = new Vector3(transform.position.x + facing * 0.03f, groundY - 0.014f, transform.position.z);
        shadow.transform.localScale = new Vector3(width * shrink / size.x, 0.26f * shrink / size.y, 1f);
        shadow.color = new Color(1f, 1f, 1f, 0.45f + 0.55f * shrink);
    }
}
