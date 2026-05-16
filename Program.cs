namespace TaskHub;

class Program
{
    private static TaskStore _store = new();
    private static FileStorage _storage = new("tasks.json");
    private static DeadlineWatcher? _watcher;

    static async Task Main()
    {
        _watcher = new DeadlineWatcher(_store, t =>
            Console.WriteLine($"\n[!] Просрочена: {t.Title} (дедлайн {t.Deadline:dd.mm.yyyy hh:mm})\n"));

        var menu = new Dictionary<int, MenuHandler>
        {
            [1] = CreateTask,
            [2] = ShowAll,
            [3] = ShowDone,
            [4] = ShowNotDone,
            [5] = ShowHighPriority,
            [6] = EditTask,
            [7] = DeleteTask,
            [8] = SearchTasks,
            [9] = ShowStatistics,
            [10] = SaveTasks,
            [11] = LoadTasks,
            [0] = Exit
        };

        while (true)
        {
            PrintMenu();
            var choice = InputHelper.ReadInt("Выбор: ");
            if (!menu.TryGetValue(choice, out var action))
            {
                Console.WriteLine("Нет такого пункта");
                continue;
            }
            await action();
            if (choice == 0) break;
        }

        _watcher.Dispose();
        _storage.Dispose();
    }

    static void PrintMenu()
    {
        Console.WriteLine("\n=== TaskHub ===");
        Console.WriteLine("1. Создать задачу");
        Console.WriteLine("2. Все задачи");
        Console.WriteLine("3. Выполненные");
        Console.WriteLine("4. Невыполненные");
        Console.WriteLine("5. Высокий приоритет");
        Console.WriteLine("6. Редактировать");
        Console.WriteLine("7. Удалить");
        Console.WriteLine("8. Поиск");
        Console.WriteLine("9. Статистика");
        Console.WriteLine("10. Сохранить");
        Console.WriteLine("11. Загрузить");
        Console.WriteLine("0. Выход");
    }

    static Task CreateTask()
    {
        var title = InputHelper.ReadLine("Название: ");
        var desc = InputHelper.ReadLine("Описание: ");
        var priority = InputHelper.ReadPriority();
        var deadline = InputHelper.ReadDeadline();
        var status = InputHelper.ReadStatus();
        var task = _store.Create(title, desc, priority, deadline, status);
        Console.WriteLine($"Создана: {task}");
        return Task.CompletedTask;
    }

    static Task ShowAll()
    {
        InputHelper.PrintTasks(_store.All);
        return Task.CompletedTask;
    }

    static Task ShowDone()
    {
        InputHelper.PrintTasks(_store.Done());
        return Task.CompletedTask;
    }

    static Task ShowNotDone()
    {
        InputHelper.PrintTasks(_store.NotDone());
        return Task.CompletedTask;
    }

    static Task ShowHighPriority()
    {
        InputHelper.PrintTasks(_store.HighPriority());
        return Task.CompletedTask;
    }

    static Task EditTask()
    {
        var id = InputHelper.ReadInt("ID: ");
        var task = _store.FindById(id);
        if (task == null)
        {
            Console.WriteLine("Не найдена");
            return Task.CompletedTask;
        }
        task.Title = InputHelper.ReadLine("Название: ");
        task.Description = InputHelper.ReadLine("Описание: ");
        task.Priority = InputHelper.ReadPriority();
        task.Status = InputHelper.ReadStatus();
        Console.WriteLine($"Обновлена: {task}");
        return Task.CompletedTask;
    }

    static Task DeleteTask()
    {
        var id = InputHelper.ReadInt("ID: ");
        Console.WriteLine(_store.Delete(id) ? "Удалена" : "Не найдена");
        return Task.CompletedTask;
    }

    static Task SearchTasks()
    {
        Console.WriteLine("1. По названию  2. По статусу  3. По приоритету");
        var type = InputHelper.ReadInt("Тип: ");
        IEnumerable<TaskItem> result = type switch
        {
            1 => _store.SearchByTitle(InputHelper.ReadLine("Название: ")),
            2 => _store.SearchByStatus(InputHelper.ReadStatus()),
            3 => _store.SearchByPriority(InputHelper.ReadPriority()),
            _ => Enumerable.Empty<TaskItem>()
        };
        InputHelper.PrintTasks(result);
        return Task.CompletedTask;
    }

    static async Task ShowStatistics()
    {
        var stats = await StatisticsService.GetAsync(_store);
        foreach (var pair in stats)
            Console.WriteLine($"{pair.Key}: {pair.Value}");
    }

    static async Task SaveTasks()
    {
        try
        {
            await _storage.SaveAsync(_store.All);
            Console.WriteLine("Сохранено в tasks.json");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка сохранения: {ex.Message}");
        }
    }

    static async Task LoadTasks()
    {
        try
        {
            var tasks = await _storage.LoadAsync();
            _store.Load(tasks);
            Console.WriteLine($"Загружено: {tasks.Count}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Ошибка загрузки: {ex.Message}");
        }
    }

    static Task Exit()
    {
        Console.WriteLine("Выход");
        return Task.CompletedTask;
    }
}
