using System;

public class NegativeGoal : Goal
{
    private int _timesRecorded;

    public NegativeGoal(string name, string description, int penaltyPoints, int timesRecorded = 0)
        : base(name, description, penaltyPoints)
    {
        _timesRecorded = timesRecorded;
    }

    public override int RecordEvent()
    {
        _timesRecorded++;
        Console.WriteLine($"Habit recorded. You lost {_points} points. Keep trying to break this habit!");
        return -_points;
    }

    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString()
    {
        return $"[-] {_shortName} ({_description}) -- Slip-ups recorded: {_timesRecorded}";
    }

    public override string GetStringRepresentation()
    {
        return $"NegativeGoal:{_shortName}|{_description}|{_points}|{_timesRecorded}";
    }
}
