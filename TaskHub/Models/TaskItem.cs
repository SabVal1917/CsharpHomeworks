namespace TaskHub.Models;


public class TaskItem {
    public const int MaxTitleLength = 100;
    public Guid Id { get; set; }
    private string _title = string.Empty;
    public string Title { 
        get 
        {
            return _title;
        }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Название задачи не может быть пустым.");
            if (value.Length > MaxTitleLength)
                throw new ArgumentException($"Слишком длинное название.");
            _title = value;
        }
    }
    public string Description { get; set; } = string.Empty;
    public Priority Priority { get; set; }
    public DateTime Deadline { get; set; }
    public DateTime CreatedAt { get; set; }
    public TaskItemStatus Status { get; set; }

    public TaskItem()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.Now;
        Status = TaskItemStatus.New;
        Priority = Priority.Medium;
    }
    public TaskItem(string title, string description, Priority priority, DateTime deadline) : this()
    {
        Title = title;
        Description = description;
        Priority = priority;
        Deadline = deadline;
    }
    public bool IsOverdue()
    {
        return Deadline < DateTime.Now && Status != TaskItemStatus.Done;
    }

    public override string ToString()
    {
        return $"[{Id}] {Title} | {Priority} | {Status} | Deadline: {Deadline:g}";
    }
}