using TaskHub.Models;
using TaskHub.Services;

namespace TaskHub;
internal class Program
{
    static void Main(string[] args)
    {
        TaskManager taskManger = new TaskManager();
        bool isRunning = true;
        Console.WriteLine("Добро пожаловать в таск-менеджер! ");

        while (isRunning)
        {
            ShowMenu();
            Console.WriteLine("Введите команду");
            string? input = Console.ReadLine();
            ExecuteCommand(input, taskManger, ref isRunning);
            Console.WriteLine();
        }
    }


    static void ShowMenu()
    {
        Console.WriteLine("Поддерживаемы команды:");
        Console.WriteLine("1. Создать задачу");
        Console.WriteLine("2. Показать все задачи");
        Console.WriteLine("0. Выход");
        Console.WriteLine();
    }
    static void ExecuteCommand(string? input, TaskManager taskManager, ref bool isRunning) {
        switch (input)
        {
            case "1":
                CreateTask(taskManager);
                break;
            case "2":
                taskManager.ShowAllTasks();
                break;
            case "0":
                isRunning = false;
                Console.WriteLine("Работа приложения завершена.");
                break;
            default:
                Console.WriteLine("Такого пункта меню нет. Повторите ввод.");
                break;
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
};


