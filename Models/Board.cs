namespace ProjectManagerAPI.Models;

public class Board
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    
    // Foreign Key
    public Guid WorkspaceId { get; set; }
    public Workspace? Workspace { get; set; } // Navigation back to parent

    // Navigation Property: A board has many columns
    public ICollection<Column> Columns { get; set; } = new List<Column>();
}