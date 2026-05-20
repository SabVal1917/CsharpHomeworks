using TaskHub.Models;

namespace TaskHub.Services;

public class TaskManager 
{
    private readonly List<TaskItem> _tasks = new();
    public IReadOnlyList<TaskItem> Tasks => _tasks;
    public void AddTask(TaskItem task) { 
        if (task == null)
            throw new ArgumentNullException(nameof(task), "Задача не может быть null.");
        _tasks.Add(task);
    }
    public void ShowAllTasks()
    {
        if (_tasks.Count == 0) {
            Console.WriteLine("Список задач пуст");
            return;
        }
        Console.WriteLine("Список задач: ");
        for (int i = 0; i < _tasks.Count; i++) {
            Console.WriteLine($"{i + 1}). {_tasks[i]}");
        }

    }
}