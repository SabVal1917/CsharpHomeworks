using System.Reflection.PortableExecutable;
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
        ShowTasks(_tasks, "Список задач: ");
    }

    public void ShowCompletedTasks()
    {
        ShowTasks(_tasks.Where(task => task.Status == TaskItemStatus.Done), "Список выполненных задач: ");
    }
    public void ShowUncompletedTasks()
    {
        ShowTasks(_tasks.Where(task => task.Status != TaskItemStatus.Done), "Список невыполненных задач: ");
    }
    public void ShowHighPriorityTasks()
    {
        ShowTasks(_tasks.Where(task => task.Priority == Priority.High), "Задачи с высоким приоритетом:");
    }
    public bool DeleteTaskByNumber(int number)
    {
        int index = number - 1;
        if (index < 0 || index >= _tasks.Count)
            return false;
        _tasks.RemoveAt(index);
        return true;
    }

    public bool ChangeStatusByNumber(int number, TaskItemStatus newStatus)
    {
        int index = number - 1;
        if (index < 0 || index >= _tasks.Count)
            return false;
        _tasks[index].Status = newStatus;
        return true;
    }

    public List<TaskItem> SearchByTitle(string titlePart)
    {
        if (string.IsNullOrWhiteSpace(titlePart))
            return new List<TaskItem>();
        return _tasks.Where(task => task.Title.Contains(titlePart, StringComparison.OrdinalIgnoreCase)).ToList();
    }



    public void ShowTasks(IEnumerable<TaskItem> tasks, string message) {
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

}