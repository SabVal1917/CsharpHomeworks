using TaskHub.Models;

namespace TaskHub.Services;

public static class StatisticsService
{
    public static void ShowStatistics(IReadOnlyList<TaskItem> tasks)
    {
        int totalCount = tasks.Count;
        int completedCount = tasks.Count(task => task.Status == TaskItemStatus.Done);
        int overdueCount = tasks.Count(task => task.IsOverdue());

        Dictionary<Priority, int> priorityStatistics = GetPriorityStatistics(tasks);

        Console.WriteLine("Статистика задач:");
        Console.WriteLine($"Общее количество задач: {totalCount}");
        Console.WriteLine($"Количество выполненных задач: {completedCount}");
        Console.WriteLine($"Количество просроченных задач: {overdueCount}");
        Console.WriteLine();
        Console.WriteLine("Статистика по приоритетам:");

        foreach (var item in priorityStatistics)
        {
            Console.WriteLine($"{GetPriorityName(item.Key)}: {item.Value}");
        }
    }

    private static Dictionary<Priority, int> GetPriorityStatistics(IReadOnlyList<TaskItem> tasks)
    {
        Dictionary<Priority, int> statistics = new()
        {
            [Priority.Low] = 0,
            [Priority.Medium] = 0,
            [Priority.High] = 0
        };

        foreach (TaskItem task in tasks)
        {
            statistics[task.Priority]++;
        }
        return statistics;
    }

    private static string GetPriorityName(Priority priority)
    {
        return priority switch
        {
            Priority.Low => "Низкий",
            Priority.Medium => "Средний",
            Priority.High => "Высокий",
            _ => "Неизвестный"
        };
    }
}