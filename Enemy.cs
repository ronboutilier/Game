using Godot;

public partial class Enemy : CharacterBody2D
{
    [Export] public float MoveSpeed = 100f;
    [Export] public float PatrolDistance = 200f;

    private Vector2 _startPosition;
    private int _direction = 1;

    public override void _Ready()
    {
        _startPosition = Position;
    }

    public override void _PhysicsProcess(double delta)
    {
        // Calculate distance from start
        float distanceFromStart = Position.X - _startPosition.X;

        // Reverse direction if reached patrol limits
        if (distanceFromStart >= PatrolDistance)
            _direction = -1;
        else if (distanceFromStart <= -PatrolDistance)
            _direction = 1;

        // Move
        Velocity = new Vector2(_direction * MoveSpeed, Velocity.Y);

        // Apply gravity
        if (!IsOnFloor())
            Velocity = new Vector2(Velocity.X, Velocity.Y + 1300f * (float)delta);

        MoveAndSlide();
    }
}
