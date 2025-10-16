using Godot;

public partial class ClockHUD : Label
{
    private TimeManager tm;

    public override void _Ready()
    {
        tm = GetNode<TimeManager>("../../TimeManager");
        if (tm != null)
        {
            tm.TimeUpdated += OnTimeUpdated;
            Text = tm.GetTimeString();
        }
    }

    private void OnTimeUpdated(int day, int hour, int minute)
    {
        Text = $"Year 731 Day {day:00} {hour:00}:{minute:00}";
    }
}