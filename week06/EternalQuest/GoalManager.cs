using System;
using System.Collections.Generic;
using System.IO;

public class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        bool running = true;

        while (running)
        {
            DisplayPlayerInfo();

            Console.WriteLine("Menu Options:");
            Console.WriteLine("  1. Create New Goal");
            Console.WriteLine("  2. List Goals");
            Console.WriteLine("  3. Save Goals");
            Console.WriteLine("  4. Load Goals");
            Console.WriteLine("  5. Record Event");
            Console.WriteLine("  6. Quit");
            Console.Write("Select a choice from the menu: ");

            string choice = Console.ReadLine()?.Trim();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    CreateGoal();
                    break;
                case "2":
                    ListGoalDetails();
                    break;
                case "3":
                    SaveGoals();
                    break;
                case "4":
                    LoadGoals();
                    break;
                case "5":
                    RecordEvent();
                    break;
                case "6":
                    Console.WriteLine("Goodbye! Keep progressing on your Eternal Quest.");
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid option. Please choose a number from 1 to 6.");
                    break;
            }
        }
    }

    public void DisplayPlayerInfo()
    {
        int level = GetLevel();
        string rank = GetRankTitle(level);
        int pointsToNext = (level * 500) - _score;
        if (pointsToNext < 0)
        {
            pointsToNext = 0;
        }

        Console.WriteLine();
        Console.WriteLine($"You have {_score} points. | Level {level}: {rank} ({pointsToNext} pts to Level {level + 1})");
        Console.WriteLine();
    }

    public void ListGoalNames()
    {
        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetShortName()}");
        }
    }

    public void ListGoalDetails()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals have been created yet.");
            return;
        }

        Console.WriteLine("The goals are:");
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void CreateGoal()
    {
        Console.WriteLine("The types of Goals are:");
        Console.WriteLine("  1. Simple Goal");
        Console.WriteLine("  2. Eternal Goal");
        Console.WriteLine("  3. Checklist Goal");
        Console.WriteLine("  4. Negative Goal (Bad Habit Tracker)");
        Console.Write("Which type of goal would you like to create? ");

        string typeChoice = Console.ReadLine()?.Trim();

        if (typeChoice != "1" && typeChoice != "2" && typeChoice != "3" && typeChoice != "4")
        {
            Console.WriteLine("Invalid goal type.");
            return;
        }

        Console.Write("What is the name of your goal? ");
        string name = Console.ReadLine()?.Trim() ?? "";

        Console.Write("What is a short description of it? ");
        string description = Console.ReadLine()?.Trim() ?? "";

        string pointsPrompt = typeChoice == "4"
            ? "How many penalty points should be deducted each time? "
            : "What is the amount of points associated with this goal? ";
        int points = ReadPositiveInt(pointsPrompt);

        if (typeChoice == "1")
        {
            _goals.Add(new SimpleGoal(name, description, points));
        }
        else if (typeChoice == "2")
        {
            _goals.Add(new EternalGoal(name, description, points));
        }
        else if (typeChoice == "3")
        {
            int target = ReadPositiveInt("How many times does this goal need to be accomplished for a bonus? ");
            int bonus = ReadPositiveInt("What is the bonus for accomplishing it that many times? ");
            _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
        }
        else if (typeChoice == "4")
        {
            _goals.Add(new NegativeGoal(name, description, points));
        }

        Console.WriteLine("Goal created successfully!");
    }

    public void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals available to record. Create a goal first.");
            return;
        }

        ListGoalNames();
        Console.Write("Which goal did you accomplish? ");

        if (!int.TryParse(Console.ReadLine(), out int index) || index < 1 || index > _goals.Count)
        {
            Console.WriteLine("Invalid goal selection.");
            return;
        }

        int previousLevel = GetLevel();
        int pointsEarned = _goals[index - 1].RecordEvent();
        _score += pointsEarned;

        if (_score < 0)
        {
            _score = 0;
        }

        int newLevel = GetLevel();
        if (newLevel > previousLevel)
        {
            Console.WriteLine($"*** LEVEL UP! You are now Level {newLevel}: {GetRankTitle(newLevel)}! ***");
        }

        Console.WriteLine($"You now have {_score} points.");
    }

    public void SaveGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(filename))
        {
            Console.WriteLine("Filename cannot be empty.");
            return;
        }

        using (StreamWriter outputFile = new StreamWriter(filename))
        {
            outputFile.WriteLine(_score);
            foreach (Goal goal in _goals)
            {
                outputFile.WriteLine(goal.GetStringRepresentation());
            }
        }

        Console.WriteLine($"Goals saved to '{filename}'.");
    }

    public void LoadGoals()
    {
        Console.Write("What is the filename for the goal file? ");
        string filename = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(filename) || !File.Exists(filename))
        {
            Console.WriteLine($"File '{filename}' was not found.");
            return;
        }

        string[] lines = File.ReadAllLines(filename);
        if (lines.Length == 0)
        {
            Console.WriteLine("The file is empty.");
            return;
        }

        _goals.Clear();
        int.TryParse(lines[0], out _score);

        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i];
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            int colonIndex = line.IndexOf(':');
            if (colonIndex < 0)
            {
                continue;
            }

            string goalType = line.Substring(0, colonIndex);
            string data = line.Substring(colonIndex + 1);
            string[] parts = data.Split('|');

            if (goalType == "SimpleGoal" && parts.Length >= 4)
            {
                string name = parts[0];
                string desc = parts[1];
                int points = int.Parse(parts[2]);
                bool isComplete = bool.Parse(parts[3]);
                _goals.Add(new SimpleGoal(name, desc, points, isComplete));
            }
            else if (goalType == "EternalGoal" && parts.Length >= 3)
            {
                string name = parts[0];
                string desc = parts[1];
                int points = int.Parse(parts[2]);
                _goals.Add(new EternalGoal(name, desc, points));
            }
            else if (goalType == "ChecklistGoal" && parts.Length >= 6)
            {
                string name = parts[0];
                string desc = parts[1];
                int points = int.Parse(parts[2]);
                int bonus = int.Parse(parts[3]);
                int target = int.Parse(parts[4]);
                int amountCompleted = int.Parse(parts[5]);
                _goals.Add(new ChecklistGoal(name, desc, points, target, bonus, amountCompleted));
            }
            else if (goalType == "NegativeGoal" && parts.Length >= 4)
            {
                string name = parts[0];
                string desc = parts[1];
                int points = int.Parse(parts[2]);
                int timesRecorded = int.Parse(parts[3]);
                _goals.Add(new NegativeGoal(name, desc, points, timesRecorded));
            }
        }

        Console.WriteLine($"Loaded {_goals.Count} goals from '{filename}'.");
    }

    private int GetLevel()
    {
        return (_score / 500) + 1;
    }

    private string GetRankTitle(int level)
    {
        switch (level)
        {
            case 1:
                return "Seeker";
            case 2:
                return "Apprentice";
            case 3:
                return "Explorer";
            case 4:
                return "Guardian";
            case 5:
                return "Champion";
            default:
                return "Eternal Legend";
        }
    }

    private int ReadPositiveInt(string prompt)
    {
        Console.Write(prompt);
        int value;
        while (!int.TryParse(Console.ReadLine(), out value) || value <= 0)
        {
            Console.Write("Please enter a valid positive number: ");
        }
        return value;
    }
}
