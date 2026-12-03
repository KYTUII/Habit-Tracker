using HabitTracker.Core.Models;

namespace HabitTracker.Core.Logic;

public static class HabitRules
{
    public const int MaxHabits = 30;

    // Правила R1–R7 (таблица 6.1). «Вчера» — календарно, не через 24 часа.
    public static MarkResult MarkCompletedToday(Habit habit, DateTime today)
    {
        var last = habit.LastCompletedDate?.Date;

        if (last is null)                          // R1
            habit.CurrentStreak = 1;
        else if (last == today)                    // R2 — ничего не меняем
            return new MarkResult(MarkOutcome.AlreadyDoneToday, habit);
        else if (last > today)                     // R5 — данные не меняем
            throw new HabitException(HabitErrorKind.ClockMovedBack, "Дата устройства раньше последней отметки");
        else if (last == today.AddDays(-1))        // R3
            habit.CurrentStreak += 1;
        else                                       // R4 — серия прервана
            habit.CurrentStreak = 1;

        habit.LastCompletedDate = today;
        if (habit.CurrentStreak > habit.BestStreak)          // R6
            habit.BestStreak = habit.CurrentStreak;

        var outcome = habit.CurrentStreak == habit.GoalDays  // R7 — ровно один раз
            ? MarkOutcome.GoalReached : MarkOutcome.Completed;
        return new MarkResult(outcome, habit);
    }

    // Эффективная серия для экрана (6.2): в БД серия не обнуляется при пропуске
    public static (int EffectiveStreak, bool IsBroken) GetEffectiveStreak(Habit habit, DateTime today)
    {
        var last = habit.LastCompletedDate?.Date;
        if (last is null) return (0, false);
        if (last >= today.AddDays(-1)) return (habit.CurrentStreak, false); // сегодня, вчера и «будущее»
        return (0, true);
    }

    public static double GetProgress(int effectiveStreak, int goalDays)
        => goalDays <= 0 ? 0 : Math.Min((double)effectiveStreak / goalDays, 1.0);

    public static int GetPercent(double progress)
        => (int)Math.Round(progress * 100, MidpointRounding.AwayFromZero);

    public static bool IsDoneToday(Habit habit, DateTime today)
        => habit.LastCompletedDate?.Date == today;
}