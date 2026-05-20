using System.Net.NetworkInformation;
using TaskHub.Models;
using TaskHub.Services;

namespace TaskHub;
internal class Program
{
    private const string FilePath = "tasks.json";
    static async Task Main(string[] args)
    {
        TaskManager taskManager = new TaskManager();
        Console.WriteLine("Добро пожаловать в таск-менеджер! ");
        using DeadlineWatcher deadlineWatcher = new DeadlineWatcher(taskManager);
        deadlineWatcher.Start();

        bool isRunning = true;

        while (isRunning)
        {
            ShowMenu();
            Console.WriteLine("Введите команду");
            string? input = Console.ReadLine();
            isRunning = await ExecuteCommand(input, taskManager);
            Console.WriteLine();
        }
    }


    static void ShowMenu()
    {
        Console.WriteLine("Поддерживаемы команды:");
        Console.WriteLine("1. Создать задачу");
        Console.WriteLine("2. Показать все задачи");
        Console.WriteLine("3. Показать выполненные задачи");
        Console.WriteLine("4. Показать невыполненные задачи");
        Console.WriteLine("5. Показать задачи с высоким приоритетом");
        Console.WriteLine("6. Удалить задачу");
        Console.WriteLine("7. Изменить статус задачи");
        Console.WriteLine("8. Найти задачу по названию");
        Console.WriteLine("9. Полностью изменить задачу");
        Console.WriteLine("10. Показать статистику");
        Console.WriteLine("11. Сохранить задачи в файл");
        Console.WriteLine("12. Загрузить задачи из файла");
        Console.WriteLine("13. Найти задачи по статусу");
        Console.WriteLine("14. Найти задачи по приоритету");
        Console.WriteLine("0. Выход");
        Console.WriteLine();
    }
    static async Task<bool> ExecuteCommand(string? input, TaskManager taskManager) {
        switch (input)
        {
            case "1":
                CreateTask(taskManager);
                return true;
            case "2":
                taskManager.ShowAllTasks();
                return true;
            case "3":
                taskManager.ShowCompletedTasks();
                return true;
            case "4":
                taskManager.ShowUncompletedTasks();
                return true;

            case "5":
                taskManager.ShowHighPriorityTasks();
                return true;

            case "6":
                DeleteTask(taskManager);
                return true;
            case "7":
                ChangeTaskStatus(taskManager);
                return true;
            case "8":
                SearchTaskByTitle(taskManager);
                return true;
            case "9":
                EditTask(taskManager);
                return true;
            case "10":
                StatisticsService.ShowStatistics(taskManager.Tasks);
                return true;
            case "11":
                await SaveTasks(taskManager);
                return true;

            case "12":
                await LoadTasks(taskManager);
                return true;
            case "13":
                SearchTaskByStatus(taskManager);
                return true;

            case "14":
                SearchTaskByPriority(taskManager);
                return true;
            case "0":
                Console.WriteLine("Работа приложения завершена.");
                return false;
            default:
                Console.WriteLine("Такого пункта меню нет. Повторите ввод.");
                return true;
        }
    }
    static void CreateTask(TaskManager taskManager) {
        try
        {
            Console.Write("Введите название задачи: ");
            string? title = Console.ReadLine();

            Console.Write("Введите описание задачи: ");
            string? description = Console.ReadLine();

            Priority priority = ReadPriority();

            Console.Write("Введите дедлайн в формате дд.мм.гггг чч:мм: ");
            string? deadlineInput = Console.ReadLine();

            if (!DateTime.TryParse(deadlineInput, out DateTime deadline))
            {
                Console.WriteLine("Некорректный формат даты.");
                return;
            }

            TaskItem task = new TaskItem(
                title ?? string.Empty,
                description ?? string.Empty,
                priority,
                deadline
            );

            taskManager.AddTask(task);

            Console.WriteLine("Задача создана.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка ввода: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Произошла ошибка: {ex.Message}");
        }
    }

    static Priority ReadPriority()
    {
        while (true)
        {
            Console.WriteLine("Выберите приоритет:");
            Console.WriteLine("1. Низкий");
            Console.WriteLine("2. Средний");
            Console.WriteLine("3. Высокий");
            Console.Write("Ваш выбор: ");

            string? input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    return Priority.Low;
                case "2":
                    return Priority.Medium;
                case "3":
                    return Priority.High;
                default:
                    Console.WriteLine("Некорректный приоритет. Повторите ввод.");
                    Console.WriteLine();
                    break;
            }
        }
    }
    static TaskItemStatus ReadStatus()
    {
        while (true)
        {
            Console.WriteLine("Выберите статус:");
            Console.WriteLine("1. Новая");
            Console.WriteLine("2. В работе");
            Console.WriteLine("3. Выполнена");
            Console.Write("Ваш выбор: ");

            string? input = Console.ReadLine();

            switch (input)
            {
                case "1":
                    return TaskItemStatus.New;
                case "2":
                    return TaskItemStatus.InProgress;
                case "3":
                    return TaskItemStatus.Done;
                default:
                    Console.WriteLine("Некорректный статус. Повторите ввод.");
                    Console.WriteLine();
                    break;
            }
        }
    }
    static void DeleteTask(TaskManager taskManager)
    {
        taskManager.ShowAllTasks();
        Console.Write("Введите номер задачи для удаления: ");
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int number))
        {
            Console.WriteLine("Некорректный номер задачи.");
            return;
        }
        bool isDeleted = taskManager.DeleteTaskByNumber(number);

        if (isDeleted)
            Console.WriteLine("Задача удалена.");
        else
            Console.WriteLine("Задача с таким номером не найдена.");
    }
    static void ChangeTaskStatus(TaskManager taskManager)
    {
        taskManager.ShowAllTasks();

        Console.Write("Введите номер задачи для изменения статуса: ");
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int number))
        {
            Console.WriteLine("Некорректный номер задачи.");
            return;
        }

        TaskItemStatus newStatus = ReadStatus();

        bool isChanged = taskManager.ChangeStatusByNumber(number, newStatus);

        if (isChanged)
            Console.WriteLine("Статус задачи изменён.");
        else
            Console.WriteLine("Задача с таким номером не найдена.");
    }
    static void SearchTaskByTitle(TaskManager taskManager)
    {
        Console.WriteLine("Введите название или часть названия задачи: ");
        string? input = Console.ReadLine();

        var tasks = taskManager.SearchByTitle(input ?? string.Empty);
        
        taskManager.ShowTasks(tasks, "Найденные задачи: ");
    }
    static void EditTask(TaskManager taskManager)
    {
        taskManager.ShowAllTasks();
        Console.Write("Введите номер задачи для редактирования: ");
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int number))
        {
            Console.WriteLine("Некорректный номер задачи.");
            return;
        }

        Console.Write("Введите новое название задачи: ");
        string? newTitle = Console.ReadLine();

        Console.Write("Введите новое описание задачи: ");
        string? newDescription = Console.ReadLine();

        Priority newPriority = ReadPriority();

        TaskItemStatus newStatus = ReadStatus();

        try
        {
            bool isEdited = taskManager.EditTaskByNumber(
                number,
                newTitle ?? string.Empty,
                newDescription ?? string.Empty,
                newPriority,
                newStatus
            );

            if (isEdited)
                Console.WriteLine("Задача изменена.");
            else
                Console.WriteLine("Задача с таким номером не найдена.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка ввода: {ex.Message}");
        }
    }
    static async Task SaveTasks(TaskManager taskManager)
    {
        try
        {
            string filePath = ReadFilePath();
            await FileStorage.SaveAsync(taskManager.Tasks, filePath);

            Console.WriteLine("Задачи сохранены в файл.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Не удалось сохранить задачи: {ex.Message}");
        }
    }
    static async Task LoadTasks(TaskManager taskManager)
    {
        try
        {
            string filePath = ReadFilePath();
            List<TaskItem> loadedTasks = await FileStorage.LoadAsync(filePath);
            taskManager.ReplaceTasks(loadedTasks);
            Console.WriteLine("Задачи загружены из файла.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Не удалось загрузить задачи: {ex.Message}");
        }
    }
    static string GetProjectDirectory()
    {
        DirectoryInfo? directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory != null && !directory.GetFiles("*.csproj").Any())
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? AppContext.BaseDirectory;
    }

    static string GetDefaultFilePath()
    {
        return Path.Combine(GetProjectDirectory(), FilePath);
    }
    static string ReadFilePath()
    {
        string defaultPath = GetDefaultFilePath();
        Console.WriteLine($"Путь по умолчанию: {defaultPath}");
        Console.Write("Введите путь к файлу или нажмите Enter для пути по умолчанию: ");
        string? input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input))
            return defaultPath;

        return input;
    }
    static void SearchTaskByStatus(TaskManager taskManager)
    {
        TaskItemStatus status = ReadStatus();
        taskManager.ShowTasks(taskManager.SearchByStatus(status), "Результаты поиска по статусу:");
    }
    static void SearchTaskByPriority(TaskManager taskManager)
    {
        Priority priority = ReadPriority();
        taskManager.ShowTasks(taskManager.SearchByPriority(priority), "Результаты поиска по приоритету:");
    }
};  


