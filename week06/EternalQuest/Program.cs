/*
 * CSE 210: Programming with Classes
 * Week 06 Project: Eternal Quest Program
 * Student: Emmanuel Okorie
 *
 * Exceeding Requirements & Creativity:
 * 1. Leveling & Rank Gamification System:
 *    - Players automatically level up every 500 points and unlock progressive ranks
 *      (Seeker, Apprentice, Explorer, Guardian, Champion, Eternal Legend).
 *    - Displays current level, rank title, points remaining to the next level, and
 *      celebrates with a level-up message whenever a new level threshold is crossed.
 *
 * 2. NegativeGoal Class (Bad Habit Tracker):
 *    - Added a fourth polymorphic goal class derived from Goal to track bad habits
 *      the user wants to eliminate. Recording an event deducts penalty points from
 *      the score, tracks slip-up count, displays with a [-] indicator, and saves/loads
 *      alongside all other goal types.
 *
 * 3. Defensive Input & File Handling:
 *    - Validates all numeric user inputs and checks File.Exists() before loading to
 *      prevent runtime crashes from invalid menu choices or missing files.
 */

using System;

class Program
{
    static void Main(string[] args)
    {
        GoalManager manager = new GoalManager();
        manager.Start();
    }
}
