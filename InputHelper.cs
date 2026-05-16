namespace TaskHub;

public static class InputHelper
{
    public static string ReadLine(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? "";
    }

    public static int ReadInt(string prompt)
    {
        Console.Write(prompt);
        return int.Parse(Console.ReadLine() ?? "0");
    }

    public static Priority ReadPriority() =>
        Enum.Parse<Priority>(ReadLine("Приоритет (Low/Medium/High): "), true);

    public static Status ReadStatus() =>
        Enum.Parse<Status>(ReadLine("Статус (New/InProgress/Done): "), true);

    public static DateTime ReadDeadline() =>
        DateTime.Parse(ReadLine("Дедлайн (dd.mm.yyyy hh:mm): "));

    public static void PrintTasks(IEnumerable<TaskItem> tasks)
    {
        foreach (var t in tasks)
            Console.WriteLine(t);
        if (!tasks.Any())
            Console.WriteLine("Список пуст");
    }
}
