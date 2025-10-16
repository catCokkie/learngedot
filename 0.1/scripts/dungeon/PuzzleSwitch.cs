using Godot;

public partial class PuzzleSwitch : Area2D
{
    [Signal]
    public delegate void SwitchedEventHandler();

    public void Interact(Node by)
    {
        EmitSignal(SignalName.Switched);
    }
}