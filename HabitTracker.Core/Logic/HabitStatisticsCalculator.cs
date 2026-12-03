using HabitTracker.Core.Models;

namespace HabitTracker.Core.Logic;

public static class HabitStatisticsCalculator
{
    public static HabitStatistics Calculate(IReadOnlyList<Habit> habits, DateTime today)
    {
        var rows = habits.Select(h =>
            {
                var (eff, _) = HabitRules.GetEffectiveStreak(h, today);
                return new HabitProgressRow(h.Id, h.Name,
                    HabitIcons.GetGlyph(h.IconKey), HabitColors.GetHex(h.ColorKey),
                    eff, h.GoalDays, HabitRules.GetProgress(eff, h.GoalDays),
                    HabitRules.IsDoneToday(h, today), eff >= h.GoalDays);
            })
            .OrderByDescending(r => r.Progress)                 // порядок: прогресс ↓, затем название
            .ThenBy(r => r.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (rows.Count == 0)
            return new HabitStatistics(0, 0, 0, 0, 0, 0, rows);

        return new HabitStatistics(
            TotalHabits: rows.Count,
            DoneToday: rows.Count(r => r.IsDoneToday),
            GoalsReached: rows.Count(r => r.IsGoalReached),
            AverageProgressPercent: Math.Round(rows.Average(r => r.Progress) * 100, 1, MidpointRounding.AwayFromZero),
            LongestCurrentStreak: rows.Max(r => r.EffectiveStreak),
            LongestEverStreak: habits.Max(h => h.BestStreak),
            Rows: rows);
    }
}