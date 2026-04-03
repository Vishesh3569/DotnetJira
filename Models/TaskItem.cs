namespace ProjectManagerAPI.Models;

public class TaskItem
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Order { get; set; } // Controls the visual top-to-bottom order
    
    // Concurrency Token: Prevents two users from moving the task simultaneously
    public byte[] RowVersion { get; set; } = null!; 

    public Guid ColumnId { get; set; }
    public Column? Column { get; set; }
}