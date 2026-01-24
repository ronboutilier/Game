using Godot;

public partial class PlayerController : CharacterBody2D
{
    // ===== Movement feel =====
    [Export] public float MoveSpeed = 260f;
    [Export] public float Acceleration = 2200f;
    [Export] public float Friction = 2600f;

    // ===== Jump feel =====
    [Export] public float JumpVelocity = 430f;     // positive “strength”
    [Export] public float Gravity = 1300f;

    // “Feels good” features
    [Export] public float CoyoteTime = 0.10f;      // jump shortly after leaving ground
    [Export] public float JumpBuffer = 0.10f;      // press jump shortly before landing
    [Export] public float JumpCutMultiplier = 0.45f; // release jump early -> shorter jump

    // ===== Abilities (Metroidvania flags) =====
    [Export] public bool CanDoubleJump = false;    // later
    [Export] public bool CanDash = false;          // later

    private float _coyoteTimer;
    private float _jumpBufferTimer;

    private bool _hasDoubleJumped;
    
    [Export] public NodePath AnimatedSpritePath;
    private AnimatedSprite2D _anim;


    public override void _Ready()
    {
        _anim = GetNodeOrNull<AnimatedSprite2D>(AnimatedSpritePath);

        GD.Print("READY: PlayerController");
    }
    
    private void UpdateAnimation(float xInput)
    {
        if (_anim == null) return;

        // Flip
        if (Mathf.Abs(xInput) > 0.01f)
            _anim.FlipH = xInput < 0;

        // Air animations
        if (!IsOnFloor())
        {
            if (Velocity.Y < 0)
                _anim.Play("jump");
            else
                _anim.Play("fall");
            return;
        }

        // Ground animations
        if (Mathf.Abs(Velocity.X) > 10f) _anim.Play("run");
        else _anim.Play("idle");
    }


    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;

        // --- Input ---
        float xInput = Input.GetAxis("ui_left", "ui_right");

        bool jumpPressed = Input.IsActionJustPressed("jump");
        bool jumpReleased = Input.IsActionJustReleased("jump");

        // --- Timers (coyote + buffer) ---
        if (IsOnFloor())
        {
            _coyoteTimer = CoyoteTime;
            _hasDoubleJumped = false;
        }
        else
        {
            _coyoteTimer = Mathf.Max(0f, _coyoteTimer - dt);
        }

        if (jumpPressed)
            _jumpBufferTimer = JumpBuffer;
        else
            _jumpBufferTimer = Mathf.Max(0f, _jumpBufferTimer - dt);

        // --- Horizontal movement (accel/friction) ---
        float targetVx = xInput * MoveSpeed;

        if (Mathf.Abs(xInput) > 0.001f)
            Velocity = new Vector2(Mathf.MoveToward(Velocity.X, targetVx, Acceleration * dt), Velocity.Y);
        else
            Velocity = new Vector2(Mathf.MoveToward(Velocity.X, 0f, Friction * dt), Velocity.Y);

        // --- Gravity ---
        if (!IsOnFloor())
            Velocity = new Vector2(Velocity.X, Velocity.Y + Gravity * dt);
        else if (Velocity.Y > 0f)
            Velocity = new Vector2(Velocity.X, 0f);

        // --- Jump decision ---
        bool canGroundJump = _coyoteTimer > 0f;
        bool wantsJump = _jumpBufferTimer > 0f;

        if (wantsJump && canGroundJump)
        {
            DoJump();
        }
        else if (wantsJump && CanDoubleJump && !_hasDoubleJumped && !IsOnFloor() && _coyoteTimer <= 0f)
        {
            // not active yet unless you toggle CanDoubleJump in Inspector
            _hasDoubleJumped = true;
            DoJump();
        }

        // --- Variable jump height ---
        if (jumpReleased && Velocity.Y < 0f)
            Velocity = new Vector2(Velocity.X, Velocity.Y * JumpCutMultiplier);

        MoveAndSlide();
        
        UpdateAnimation(xInput);

    }

    private void DoJump()
    {
        Velocity = new Vector2(Velocity.X, -JumpVelocity); // Godot: up is negative Y
        _coyoteTimer = 0f;
        _jumpBufferTimer = 0f;
    }
    

}
