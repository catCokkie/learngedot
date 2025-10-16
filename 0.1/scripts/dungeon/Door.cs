using Godot;

public partial class Door : StaticBody2D
{
    private bool opened = false;
    private CollisionShape2D collider;

    public override void _Ready()
    {
        collider = GetNode<CollisionShape2D>("CollisionShape2D");
    }

    public void Open()
    {
        if (opened) return;
        opened = true;
        Visible = false;
        if (collider != null)
        {
            collider.Disabled = true;
        }
    }
}