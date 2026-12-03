using System.Globalization;
using HabitTracker.Core.Logic;

namespace HabitTracker.Core.Models;

// ToString нужен, чтобы Picker показывал Title без ItemDisplayBinding
// (совместимо с компилируемыми привязками)
public sealed record PickerOption(string Key, string Title)
{
    public override string ToString() => Title;
}

public static class HabitIcons
{
    public const string Default = "book";
    private const string DefaultGlyph = "📚";

    public static readonly IReadOnlyList<(string Key, string Glyph, string Title)> All = new[]
    {
        ("water", "💧", "Вода"), ("run", "🏃", "Бег"), ("book", "📚", "Чтение"),
        ("yoga", "🧘", "Медитация"), ("sleep", "💤", "Сон"), ("food", "🥗", "Питание"),
        ("write", "✍️", "Письмо"), ("music", "🎸", "Музыка"),
    };

    public static readonly IReadOnlyList<PickerOption> Options =
        All.Select(x => new PickerOption(x.Key, $"{x.Glyph} {x.Title}")).ToList();

    // Неизвестный ключ → значение по умолчанию (устойчивость к «испорченным» данным)
    public static string GetGlyph(string? key)
    {
        foreach (var item in All)
            if (item.Key == key) return item.Glyph;
        return DefaultGlyph;
    }
}

public static class HabitColors
{
    public const string Default = "blue";
    private const string DefaultHex = "#2563EB";

    public static readonly IReadOnlyList<(string Key, string Hex, string Title)> All = new[]
    {
        ("blue", "#2563EB", "Синий"), ("green", "#16A34A", "Зелёный"),
        ("orange", "#EA580C", "Оранжевый"), ("red", "#DC2626", "Красный"),
        ("purple", "#7C3AED", "Фиолетовый"), ("teal", "#0D9488", "Бирюзовый"),
        ("pink", "#DB2777", "Розовый"), ("gray", "#475569", "Серый"),
    };

    public static readonly IReadOnlyList<PickerOption> Options =
        All.Select(x => new PickerOption(x.Key, x.Title)).ToList();

    public static string GetHex(string? key)
    {
        foreach (var item in All)
            if (item.Key == key) return item.Hex;
        return DefaultHex;
    }
}

public static class HabitGoals
{
    public const int Default = 21;
    public static readonly IReadOnlyList<int> All = new[] { 7, 14, 21, 30, 66, 100 };

    public static readonly IReadOnlyList<PickerOption> Options =
        All.Select(g => new PickerOption(
            g.ToString(CultureInfo.InvariantCulture),
            $"{g} {HabitTexts.DaysWord(g)}")).ToList();
}