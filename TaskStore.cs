namespace TaskHub;

public class TaskStore
{
    private readonly Repository<TaskItem> _repo = new();
    private int _nextId = 1;

    public IReadOnlyList<TaskItem> All => _repo.Items;

    public TaskItem Create(string title, string description, Priority priority, DateTime deadline, Status status)
    {
        var task = new TaskItem
        {
            Id = _nextId++,
            Title = title,
            Description = description,
            Priority = priority,
            Deadline = deadline,
            Status = status
        };
        _repo.Add(task);
        return task;
    }

    public TaskItem? FindById(int id) => _repo.Items.FirstOrDefault(t => t.Id == id);

    public bool Delete(int id)
    {
        var task = FindById(id);
        return task != null && _repo.Remove(task);
    }

    public IEnumerable<TaskItem> Done() => _repo.Items.Where(t => t.IsDone);
    public IEnumerable<TaskItem> NotDone() => _repo.Items.Where(t => !t.IsDone);
    public IEnumerable<TaskItem> HighPriority() => _repo.Items.Where(t => t.Priority == Priority.High);
    public IEnumerable<TaskItem> Overdue() => _repo.Items.Where(t => t.IsOverdue);

    public IEnumerable<TaskItem> SearchByTitle(string text) =>
        _repo.Items.Where(t => t.Title.Contains(text, StringComparison.OrdinalIgnoreCase));

    public IEnumerable<TaskItem> SearchByStatus(Status status) =>
        _repo.Items.Where(t => t.Status == status);

    public IEnumerable<TaskItem> SearchByPriority(Priority priority) =>
        _repo.Items.Where(t => t.Priority == priority);

    public void Load(IEnumerable<TaskItem> tasks)
    {
        _repo.ReplaceAll(tasks);
        _nextId = _repo.Items.Count == 0 ? 1 : _repo.Items.Max(t => t.Id) + 1;
    }
}
