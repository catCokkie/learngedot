using Godot;

public partial class Player : CharacterBody2D
{
    private Area2D interactArea;
    private const float SPEED = 120.0f;

    public override void _Ready()
    {
        interactArea = GetNode<Area2D>("InteractArea");
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 dir = Vector2.Zero;
        if (Input.IsKeyPressed(Key.W) || Input.IsKeyPressed(Key.Up)) dir.Y -= 1;
        if (Input.IsKeyPressed(Key.S) || Input.IsKeyPressed(Key.Down)) dir.Y += 1;
        if (Input.IsKeyPressed(Key.A) || Input.IsKeyPressed(Key.Left)) dir.X -= 1;
        if (Input.IsKeyPressed(Key.D) || Input.IsKeyPressed(Key.Right)) dir.X += 1;

        if (dir.Length() > 0) dir = dir.Normalized();
        Velocity = dir * SPEED;
        MoveAndSlide();

        if (Input.IsKeyPressed(Key.E))
        {
            TryInteract();
        }
    }

    private void TryInteract()
    {
        if (interactArea == null) return;
        var areas = interactArea.GetOverlappingAreas();
        foreach (var area in areas)
        {
            area.Call("interact", this);
            break;
        }
    }
}