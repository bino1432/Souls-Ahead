using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// The player's knight: runs, jumps, rolls on the ground and dashes in the air.
/// Speeds are in world units per second (1 unit = 216 artwork pixels).
/// The transform sits at the feet.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    enum State { Idle, Run, Air, Land, Roll, Dash }

    [Serializable]
    class Clip
    {
        public Sprite[] left, right;
    }

    // Frames of the jump clip.
    const int LaunchFrame = 4, LastFallFrame = 17, LandFrame = 18;
    const float LaunchSeconds = 0.09f;

    // Vertical speed below which each airborne frame gives way to the next, from frame 7 to 16.
    static readonly float[] AirFrameSpeeds = { 6.9f, 4.2f, 2.1f, 0.55f, -0.9f, -2.3f, -4.2f, -6.5f, -8.8f, -11.1f };

    const float GroundTolerance = 0.04f, GroundProbeLength = 30f, MinGroundNormalY = 0.7f;

    [Header("Run")]
    [SerializeField] float runSpeed = 3f;
    [SerializeField] float groundResponse = 18f;
    [SerializeField] float airResponse = 9f;

    [Header("Jump")]
    [SerializeField] float jumpSpeed = 12.7f;
    [SerializeField] float gravity = 33.8f;
    [SerializeField, Tooltip("Gravity while rising after jump is released, for short hops.")]
    float releasedGravity = 60f;
    [SerializeField, Tooltip("Seconds a button press is remembered if it comes slightly early.")]
    float inputBuffer = 0.13f;
    [SerializeField, Tooltip("Seconds after leaving the ground when a jump still counts.")]
    float coyoteTime = 0.09f;

    [Header("Roll (ground) and dash (air), invincible throughout")]
    [SerializeField] float rollSpeed = 4.9f;
    [SerializeField] float rollSeconds = 0.75f;
    [SerializeField] float dashSpeed = 7.6f;
    [SerializeField] float dashSeconds = 0.5f;

    [Header("Animation")]
    [SerializeField, Range(1, 60)] int framesPerSecond = 24;
    [SerializeField, Range(1, 60)] int idleFramesPerSecond = 12;
    [SerializeField] SpriteRenderer body;
    [SerializeField] SpriteRenderer shadow;
    [SerializeField] Clip idle, run, jump, roll, dash;

    [Header("Controls")]
    [SerializeField] InputAction moveAction;
    [SerializeField] InputAction jumpAction;
    [SerializeField] InputAction rollAction;

    readonly RaycastHit2D[] hits = new RaycastHit2D[8];
    Rigidbody2D rb;
    ContactFilter2D solid;
    State state;
    float stateTime;
    float jumpPressed, rollPressed, lastGrounded;
    float groundY, verticalSpeed;
    int facing = 1;
    bool canDash = true;

    /// <summary>True during the whole roll or dash. Attacks should check this before dealing damage.</summary>
    public bool IsInvincible => state is State.Roll or State.Dash;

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
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        solid = new ContactFilter2D { useTriggers = false };
        solid.SetLayerMask(Physics2D.GetLayerCollisionMask(gameObject.layer));
        groundY = rb.position.y;
    }

    void OnEnable()
    {
        moveAction.Enable();
        jumpAction.Enable();
        rollAction.Enable();
        jumpPressed = rollPressed = lastGrounded = float.NegativeInfinity;
    }

    void OnDisable()
    {
        moveAction.Disable();
        jumpAction.Disable();
        rollAction.Disable();
    }

    void Update()
    {
        if (jumpAction.WasPressedThisFrame()) jumpPressed = Time.time;
        if (rollAction.WasPressedThisFrame()) rollPressed = Time.time;
    }

    void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;
        stateTime += dt;

        Vector2 velocity = rb.linearVelocity;
        float input = moveAction.ReadValue<float>();
        int direction = Mathf.Abs(input) < 0.3f ? 0 : (int)Mathf.Sign(input);

        bool grounded = FindGround() && velocity.y <= 0.01f;
        if (grounded)
        {
            lastGrounded = Time.time;
            canDash = true;
            if (state == State.Air) Enter(State.Land);
        }

        bool rollWanted = Time.time - rollPressed < inputBuffer;
        if (rollWanted && !IsInvincible && (grounded || canDash))
        {
            rollPressed = float.NegativeInfinity;
            if (direction != 0) facing = direction;
            if (!grounded) canDash = false;
            Enter(grounded ? State.Roll : State.Dash);
        }

        if (state == State.Roll && stateTime >= rollSeconds) Enter(State.Idle);
        if (state == State.Dash && stateTime >= dashSeconds) Enter(State.Air, LaunchSeconds);

        if (state == State.Roll) velocity.x = facing * RollSpeedNow();
        else if (state == State.Dash) velocity.x = facing * DashSpeedNow();
        else velocity.x = Run(velocity.x, direction, grounded, dt);

        bool jumpWanted = Time.time - jumpPressed < inputBuffer && Time.time - lastGrounded < coyoteTime;
        if (jumpWanted && !IsInvincible)
        {
            jumpPressed = lastGrounded = float.NegativeInfinity;
            velocity.y = jumpSpeed;
            grounded = false;
            Enter(State.Air);
        }
        else if (state == State.Dash || grounded) velocity.y = 0f;
        else velocity.y -= (velocity.y > 0f && !jumpAction.IsPressed() ? releasedGravity : gravity) * dt;

        rb.linearVelocity = velocity;
        verticalSpeed = velocity.y;
    }

    float Run(float speed, int direction, bool grounded, float dt)
    {
        if (direction != 0) facing = direction;

        if (!grounded)
        {
            // Skip the launch frames when falling off a ledge or out of a roll.
            if (state != State.Air) Enter(State.Air, LaunchSeconds);
        }
        else if (state != State.Land || direction != 0 || stateTime > (jump.right.Length - LandFrame) / (float)framesPerSecond)
        {
            Enter(direction != 0 ? State.Run : State.Idle);
        }

        return Mathf.Lerp(speed, direction * runSpeed, 1f - Mathf.Exp(-(grounded ? groundResponse : airResponse) * dt));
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
            case State.Roll: Show(roll, frame); break;
            case State.Dash: Show(dash, frame); break;
            case State.Land: Show(jump, LandFrame + frame); break;
            case State.Air: Show(jump, AirFrame(time, frame)); break;
        }
        PlaceShadow();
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
        float width = IsInvincible ? 1.25f : state == State.Run ? 1.53f : 1.39f;
        Vector2 size = shadow.sprite.bounds.size;

        shadow.transform.position = new Vector3(transform.position.x + facing * 0.03f, groundY - 0.014f, transform.position.z);
        shadow.transform.localScale = new Vector3(width * shrink / size.x, 0.26f * shrink / size.y, 1f);
        shadow.color = new Color(1f, 1f, 1f, 0.45f + 0.55f * shrink);
    }
}
