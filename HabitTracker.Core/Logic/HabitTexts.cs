namespace HabitTracker.Core.Logic;

public static class HabitTexts
{
    // Склонение: 1 день, 2–4 дня, 5+ дней (с учётом 11–14, 111 и т.п.)
    public static string DaysWord(int n)
    {
        int abs = Math.Abs(n), last = abs % 10, lastTwo = abs % 100;
        if (last == 1 && lastTwo != 11) return "день";
        if (last is 2 or 3 or 4 && lastTwo is not (12 or 13 or 14)) return "дня";
        return "дней";
    }

    public static string DaysText(int n) => $"{n} {DaysWord(n)}";
    public static string StreakText(int n) => $"Серия: {DaysText(n)}";
    public static string ProgressText(int effective, int goal) => $"{effective} из {goal} дн.";
}