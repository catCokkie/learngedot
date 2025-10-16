using Godot;
using System.Collections.Generic;

public partial class GameManager : Node
{
    private Dictionary<string, Variant> puzzleStates = new();

    public void SetPuzzleState(string name, Variant value)
    {
        puzzleStates[name] = value;
    }

    public Variant GetPuzzleState(string name)
    {
        return puzzleStates.TryGetValue(name, out var v) ? v : default;
    }
}