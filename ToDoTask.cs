using System;
using MiniTaskManager.Enums;

namespace MiniTaskManager.Entities;

public class TodoTask
{
    // EF Core automatically recognizes 'Id' as the Primary Key
    public int Id { get; set; }
    
    public string Title { get; set; } = string.Empty;
    
    public string Description { get; set; } = string.Empty;
    
    public bool IsCompleted { get; set; } = false;
    
    public Priority TaskPriority { get; set; } = Priority.Medium;
    
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    
    public DateTime? CompletedAt { get; set; } // Nullable, only set when task is done
}
