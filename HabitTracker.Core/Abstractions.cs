using HabitTracker.Core.Models;

namespace HabitTracker.Core;

public interface IClock
{
    DateTime Today { get; }   // локальная дата без времени
}

public interface IHabitRepository
{
    Task<IReadOnlyList<Habit>> GetAllAsync();
    Task<Habit?> GetByIdAsync(int id);
    Task<int> InsertAsync(Habit habit);   // возвращает Id
    Task UpdateAsync(Habit habit);
    Task DeleteAsync(int id);
}

public interface IHabitService
{
    Task<IReadOnlyList<Habit>> GetAllAsync();
    Task<Habit> AddAsync(NewHabit request);
    Task<MarkResult> MarkCompletedTodayAsync(int habitId);
    Task DeleteAsync(int habitId);
    Task<HabitStatistics> GetStatisticsAsync();
}