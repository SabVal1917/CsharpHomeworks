using TaskHub.Models;

namespace TaskHub.Services;

public class DeadlineWatcher : IDisposable
{
    private readonly TaskManager _taskManager;
    private readonly CancellationTokenSource _cancellationTokenSource = new();
    private readonly HashSet<Guid> _notifiedTaskIds = new();
    private Task? _watcherTask;

    public DeadlineWatcher(TaskManager taskManager)
    {
        _taskManager = taskManager;
    }

    public void Start()
    {
        _watcherTask = Task.Run(async () =>
        {
            try
            {
                while (!_cancellationTokenSource.Token.IsCancellationRequested)
                {
                    CheckDeadlines();

                    await Task.Delay(5000, _cancellationTokenSource.Token);
                }
            }
            catch (OperationCanceledException)
            {

            }
        });
    }

    private void CheckDeadlines()
    {
        List<TaskItem> tasks = _taskManager.GetTasksSnapshot();
        var newOverdueTasks = tasks
            .Where(task => task.IsOverdue())
            .Where(task => !_notifiedTaskIds.Contains(task.Id))
            .ToList();

        if (newOverdueTasks.Count == 0)
            return;

        Console.WriteLine();
        Console.WriteLine("Обнаружены новые просроченные задачи:");

        foreach (TaskItem task in newOverdueTasks)
        {
            Console.WriteLine($"- {task.Title}, дедлайн: {task.Deadline:g}");
            _notifiedTaskIds.Add(task.Id);
        }

        Console.WriteLine();
    }

    public void Dispose()
    {
        _cancellationTokenSource.Cancel();
        _cancellationTokenSource.Dispose();
    }
}