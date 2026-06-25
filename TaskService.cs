using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using MiniTaskManager.Data;
using MiniTaskManager.Entities;
using MiniTaskManager.Enums;


namespace MiniTaskManager.Services;

public class TaskService
{
    // Ensure the database is created when the service initializes
    public TaskService()
    {
        using var context = new TaskDbContext();
        context.Database.EnsureCreated();
    }

    // 1. Add Task
    public async Task AddTaskAsync(string title, string description, Priority priority)
    {
        using var context = new TaskDbContext();
        
        var task = new TodoTask
        {
            Title = title,
            Description = description,
            TaskPriority = priority
        };

        context.Tasks.Add(task);
        await context.SaveChangesAsync();
    }

    // 2. View All Tasks
    public async Task<List<TodoTask>> GetAllTasksAsync()
    {
        using var context = new TaskDbContext();
        return await context.Tasks.OrderByDescending(t => t.TaskPriority).ToListAsync();
    }

    // 3. Get Filtered Tasks (Completed or Pending)
    public async Task<List<TodoTask>> GetTasksByStatusAsync(bool isCompleted)
    {
        using var context = new TaskDbContext();
        return await context.Tasks
            .Where(t => t.IsCompleted == isCompleted)
            .OrderByDescending(t => t.TaskPriority)
            .ToListAsync();
    }

    // 4. Search Tasks by Title
    public async Task<List<TodoTask>> SearchTasksAsync(string keyword)
    {
        using var context = new TaskDbContext();
        return await context.Tasks
            .Where(t => t.Title.ToLower().Contains(keyword.ToLower()))
            .ToListAsync();
    }

    // 5. Mark Task as Completed
    public async Task<bool> MarkAsCompletedAsync(int id)
    {
        using var context = new TaskDbContext();
        var task = await context.Tasks.FindAsync(id);
        
        if (task == null) return false;

        task.IsCompleted = true;
        task.CompletedAt = DateTime.Now;
        
        await context.SaveChangesAsync();
        return true;
    }

    // 6. Update Task
    public async Task<bool> UpdateTaskAsync(int id, string newTitle, string newDescription, Priority newPriority)
    {
        using var context = new TaskDbContext();
        var task = await context.Tasks.FindAsync(id);

        if (task == null) return false;

        task.Title = newTitle;
        task.Description = newDescription;
        task.TaskPriority = newPriority;

        await context.SaveChangesAsync();
        return true;
    }

    // 7. Delete Task
    public async Task<bool> DeleteTaskAsync(int id)
    {
        using var context = new TaskDbContext();
        var task = await context.Tasks.FindAsync(id);

        if (task == null) return false;

        context.Tasks.Remove(task);
        await context.SaveChangesAsync();
        return true;
    }
}
