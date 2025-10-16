using Godot;

public partial class TimeManager : Node
{
    [Signal]
    public delegate void TimeUpdatedEventHandler(int day, int hour, int minute);

    public int Year = 731;
    public int Day = 1;
    public int Hour = 6;
    public int Minute = 0;

    public float SecondsPerGameMinute = 1.0f;
    private double _accum = 0.0;
    public bool Paused = false;

    public override void _Process(double delta)
    {
        if (Paused) return;
        _accum += delta;
        while (_accum >= SecondsPerGameMinute)
        {
            _accum -= SecondsPerGameMinute;
            Minute += 1;
            if (Minute >= 60)
            {
                Minute = 0;
                Hour += 1;
                if (Hour >= 24)
                {
                    Hour = 0;
                    Day += 1;
                }
            }
            EmitSignal(SignalName.TimeUpdated, Day, Hour, Minute);
        }
    }

    public void SetPaused(bool p) => Paused = p;

    public string GetTimeString() => $"Year {Year} Day {Day:00} {Hour:00}:{Minute:00}";
}