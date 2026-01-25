using Godot;

public partial class MovingPlatform : AnimatableBody2D
{
    [Export] public float MoveDistance = 100f;
    [Export] public float MoveSpeed = 10f;

    private Vector2 _startPosition;
    private float _time = 0f;

    public override void _Ready()
    {
        _startPosition = Position;
    }

    public override void _PhysicsProcess(double delta)
    {
        _time += (float)delta * MoveSpeed;

        float offset = Mathf.Sin(_time) * MoveDistance;
        Position = _startPosition + new Vector2(0, offset);
    }
}
