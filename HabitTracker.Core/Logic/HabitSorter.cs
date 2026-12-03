using HabitTracker.Core.Models;

namespace HabitTracker.Core.Logic;

public static class HabitSorter
{
    // Невыполненные раньше; внутри — по убыванию серии, затем по названию без учёта регистра.
    // Обобщённая версия позволяет сортировать и карточки ViewModel теми же правилами.
    public static IReadOnlyList<T> SortForToday<T>(
        IReadOnlyList<T> items, Func<T, bool> isDoneToday, Func<T, int> effectiveStreak, Func<T, string> name)
        => items.OrderBy(x => isDoneToday(x) ? 1 : 0)
            .ThenByDescending(effectiveStreak)
            .ThenBy(name, StringComparer.OrdinalIgnoreCase)
            .ToList();

    public static IReadOnlyList<Habit> SortHabits(IReadOnlyList<Habit> habits, DateTime today)
        => SortForToday(habits,
            h => HabitRules.IsDoneToday(h, today),
            h => HabitRules.GetEffectiveStreak(h, today).EffectiveStreak,
            h => h.Name);
}