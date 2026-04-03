namespace ProjectManagerAPI.Models;

public class Workspace
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation Property: A workspace has many boards
    public ICollection<Board> Boards { get; set; } = new List<Board>();
}