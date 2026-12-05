using System;

public class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;

    public ChecklistGoal(string name, string description, int points, int target, int bonus, int amountCompleted = 0)
        : base(name, description, points)
    {
        _target = target;
        _bonus = bonus;
        _amountCompleted = amountCompleted;
    }

    public override int RecordEvent()
    {
        if (IsComplete())
        {
            Console.WriteLine("This checklist goal is already fully completed.");
            return 0;
        }

        _amountCompleted++;
        int earned = _points;

        if (_amountCompleted >= _target)
        {
            earned += _bonus;
            Console.WriteLine($"Congratulations! You completed the checklist goal and earned {_points} points plus a {_bonus} point bonus ({earned} total)!");
        }
        else
        {
            Console.WriteLine($"Congratulations! You have earned {_points} points! Progress: {_amountCompleted}/{_target}.");
        }

        return earned;
    }

    public override bool IsComplete()
    {
        return _amountCompleted >= _target;
    }

    public override string GetDetailsString()
    {
        return $"{base.GetDetailsString()} -- Currently completed: {_amountCompleted}/{_target}";
    }

    public override string GetStringRepresentation()
    {
        return $"ChecklistGoal:{_shortName}|{_description}|{_points}|{_bonus}|{_target}|{_amountCompleted}";
    }
}
