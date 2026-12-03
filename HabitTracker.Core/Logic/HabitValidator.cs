using System.Text.RegularExpressions;
using HabitTracker.Core.Models;

namespace HabitTracker.Core.Logic;

public static class HabitValidator
{
    public const int NameMin = 3, NameMax = 50, DescriptionMax = 200;

    // Обрезка пробелов + схлопывание повторных пробелов внутри
    public static string NormalizeName(string? name)
        => Regex.Replace((name ?? string.Empty).Trim(), @"\s+", " ");

    public static IReadOnlyDictionary<string, string> Validate(NewHabit request)
    {
        var errors = new Dictionary<string, string>();
        var name = NormalizeName(request.Name);

        if (name.Length == 0) errors["Name"] = "Введите название привычки";
        else if (name.Length < NameMin) errors["Name"] = "Название должно содержать не менее 3 символов";
        else if (name.Length > NameMax) errors["Name"] = "Название не должно превышать 50 символов";

        if ((request.Description ?? string.Empty).Trim().Length > DescriptionMax)
            errors["Description"] = "Описание не должно превышать 200 символов";

        if (!HabitIcons.All.Any(x => x.Key == request.IconKey)) errors["IconKey"] = "Выберите иконку из списка";
        if (!HabitColors.All.Any(x => x.Key == request.ColorKey)) errors["ColorKey"] = "Выберите цвет из списка";
        if (!HabitGoals.All.Contains(request.GoalDays)) errors["GoalDays"] = "Выберите цель из списка";

        return errors;
    }
}