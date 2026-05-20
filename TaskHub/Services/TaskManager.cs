using TaskHub.Models;

namespace TaskHub.Services;

public class TaskManager
{
    private readonly List<TaskItem> _tasks = new();
    private readonly object _lock = new();

    public IReadOnlyList<TaskItem> Tasks => GetTasksSnapshot();

    public List<TaskItem> GetTasksSnapshot()
    {
        lock (_lock)
        {
            return _tasks.ToList();
        }
    }

    public void AddTask(TaskItem task)
    {
        if (task == null)
            throw new ArgumentNullException(nameof(task), "Задача не может быть null.");

        lock (_lock)
        {
            _tasks.Add(task);
        }
    }

    public void ShowAllTasks()
    {
        ShowTasks(GetTasksSnapshot(), "Список задач:");
    }

    public void ShowCompletedTasks()
    {
        var tasks = GetTasksSnapshot()
            .Where(task => task.Status == TaskItemStatus.Done);

        ShowTasks(tasks, "Список выполненных задач:");
    }

    public void ShowUncompletedTasks()
    {
        var tasks = GetTasksSnapshot()
            .Where(task => task.Status != TaskItemStatus.Done);

        ShowTasks(tasks, "Список невыполненных задач:");
    }

    public void ShowHighPriorityTasks()
    {
        var tasks = GetTasksSnapshot()
            .Where(task => task.Priority == Priority.High);

        ShowTasks(tasks, "Задачи с высоким приоритетом:");
    }

    public bool DeleteTaskByNumber(int number)
    {
        lock (_lock)
        {
            int index = number - 1;
            if (index < 0 || index >= _tasks.Count)
                return false;
            _tasks.RemoveAt(index);
            return true;
        }
    }

    public bool ChangeStatusByNumber(int number, TaskItemStatus newStatus)
    {
        lock (_lock)
        {
            int index = number - 1;
            if (index < 0 || index >= _tasks.Count)
                return false;
            _tasks[index].Status = newStatus;
            return true;
        }
    }

    public List<TaskItem> SearchByTitle(string titlePart)
    {
        if (string.IsNullOrWhiteSpace(titlePart))
            return new List<TaskItem>();

        return Search(task =>
            task.Title.Contains(titlePart, StringComparison.OrdinalIgnoreCase));
    }

    public List<TaskItem> SearchByStatus(TaskItemStatus status)
    {
        return Search(task => task.Status == status);
    }

    public List<TaskItem> SearchByPriority(Priority priority)
    {
        return Search(task => task.Priority == priority);
    }

    public List<TaskItem> Search(Predicate<TaskItem> predicate)
    {
        if (predicate == null)
            throw new ArgumentNullException(nameof(predicate), "Условие поиска не может быть null.");

        lock (_lock)
        {
            return _tasks.FindAll(predicate);
        }
    }

    public void ShowTasks(IEnumerable<TaskItem> tasks, string message)
    {
        var taskList = tasks.ToList();

        if (taskList.Count == 0)
        {
            Console.WriteLine("Задачи не найдены.");
            return;
        }

        Console.WriteLine(message);
        for (int i = 0; i < taskList.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {taskList[i]}");
        }
    }

    public bool EditTaskByNumber(
        int number,
        string newTitle,
        string newDescription,
        Priority newPriority,
        TaskItemStatus newStatus
    )
    {
        lock (_lock)
        {
            int index = number - 1;
            if (index < 0 || index >= _tasks.Count)
                return false;

            TaskItem task = _tasks[index];

            task.Title = newTitle;
            task.Description = newDescription;
            task.Priority = newPriority;
            task.Status = newStatus;

            return true;
        }
    }

    public void ReplaceTasks(IEnumerable<TaskItem> tasks)
    {
        lock (_lock)
        {
            _tasks.Clear();
            _tasks.AddRange(tasks);
        }
    }
}