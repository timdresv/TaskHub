namespace TaskHub;

public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public Priority Priority { get; set; }
    public DateTime Deadline { get; set; }
    public Status Status { get; set; }

    public bool IsDone => Status == Status.Done;
    public bool IsOverdue => !IsDone && Deadline < DateTime.Now;

    public override string ToString() =>
        $"[{Id}] {Title} | {Priority} | {Status} | до {Deadline:dd.mm.yyyy hh:mm}";
}
