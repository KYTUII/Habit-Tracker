namusing HabitTracker.Core.Logic;
using HabitTracker.Core.Models;

namespace HabitTracker.Core;

public class HabitService : IHabitService
{
    private readonly IHabitRepository _repository;
    private readonly IClock _clock;

    public HabitService(IHabitRepository repository, IClock clock)
    {
        _repository = repository;
        _clock = clock;
    }

    public Task<IReadOnlyList<Habit>> GetAllAsync() => _repository.GetAllAsync();

    public async Task<Habit> AddAsync(NewHabit request)
    {
        var errors = HabitValidator.Validate(request);
        if (errors.Count > 0)
            throw new HabitException(HabitErrorKind.ValidationFailed, "Нарушены правила ввода", errors);

        var all = await _repository.GetAllAsync();

        if (all.Count >= HabitRules.MaxHabits)
            throw new HabitException(HabitErrorKind.LimitReached, "Достигнут предел количества привычек");

        var name = HabitValidator.NormalizeName(request.Name);
        if (all.Any(h => string.Equals(h.Name, name, StringComparison.OrdinalIgnoreCase)))
            throw new HabitException(HabitErrorKind.DuplicateName, "Привычка с таким названием уже есть");

        var habit = new Habit
        {
            Name = name,
            Description = (request.Description ?? string.Empty).Trim(),
            IconKey = request.IconKey,
            ColorKey = request.ColorKey,
            GoalDays = request.GoalDays,
            CreatedAt = _clock.Today
        };
        habit.Id = await _repository.InsertAsync(habit);
        return habit;
    }

    public async Task<MarkResult> MarkCompletedTodayAsync(int habitId)
    {
        var habit = await _repository.GetByIdAsync(habitId)
            ?? throw new HabitException(HabitErrorKind.NotFound, "Привычка не найдена");

        var result = HabitRules.MarkCompletedToday(habit, _clock.Today);

        if (result.Outcome != MarkOutcome.AlreadyDoneToday)
            await _repository.UpdateAsync(habit);   // сначала БД — источник истины

        return result;
    }

    public Task DeleteAsync(int habitId) => _repository.DeleteAsync(habitId);

    public async Task<HabitStatistics> GetStatisticsAsync()
        => HabitStatisticsCalculator.Calculate(await _repository.GetAllAsync(), _clock.Today);
}