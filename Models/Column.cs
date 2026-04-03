namespace ProjectManagerAPI.Models;

public class Column
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Order { get; set; } // Controls the visual left-to-right order
    
    public Guid BoardId { get; set; }
    public Board? Board { get; set; }

    // Navigation Property: A column has many tasks
    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}