namespace TaskHub;

public static class StatisticsService
{
    public static async Task<Dictionary<string, int>> GetAsync(TaskStore store)
    {
        await Task.Delay(100);

        var items = store.All;
        var stats = new Dictionary<string, int>
        {
            ["Всего"] = items.Count,
            ["Выполнено"] = items.Count(t => t.IsDone),
            ["Просрочено"] = items.Count(t => t.IsOverdue),
            ["Low"] = items.Count(t => t.Priority == Priority.Low),
            ["Medium"] = items.Count(t => t.Priority == Priority.Medium),
            ["High"] = items.Count(t => t.Priority == Priority.High)
        };
        return stats;
    }
}
