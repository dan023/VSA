namespace VSA.Entities;

public class Task
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsCompleted { get; set; }
    public DateTime Start { get; set; }
    public DateTime? End { get; set; }

    public Guid AssigneeId { get; set; }
    public User Assignee { get; set; } = null!;
}