using Microsoft.EntityFrameworkCore;
using MiniTaskManager.Entities;

namespace MiniTaskManager.Data;

public class TaskDbContext : DbContext
{
    // This tells EF Core to create a table named "Tasks" based on our TodoTask entity
    public DbSet<TodoTask> Tasks => Set<TodoTask>();

    // This method configures the database connection
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // We specify that we are using SQLite and name our local database file "tasks.db"
        optionsBuilder.UseSqlite("Data Source=tasks.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Optional but good practice: Ensure the Title is required in the database schema
        modelBuilder.Entity<TodoTask>()
            .Property(t => t.Title)
            .IsRequired();
    }
}
