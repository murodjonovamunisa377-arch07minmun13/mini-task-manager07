// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MiniTaskManager.Entities;
using MiniTaskManager.Enums;
using MiniTaskManager.Services;

namespace MiniTaskManager;

class Program
{
    private static readonly TaskService _taskService = new();

    static async Task Main(string[] args)
    {
        bool running = true;

        while (running)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=====================================");
            Console.WriteLine("      🎯 MINI TASK MANAGER v1.0      ");
            Console.WriteLine("=====================================");
            Console.ResetColor();

            Console.WriteLine("1. Add New Task");
            Console.WriteLine("2. View All Tasks");
            Console.WriteLine("3. View Pending Tasks");
            Console.WriteLine("4. View Completed Tasks");
            Console.WriteLine("5. Search Tasks by Title");
            Console.WriteLine("6. Mark Task as Completed");
            Console.WriteLine("7. Update Task Details");
            Console.WriteLine("8. Delete a Task");
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("9. Exit Application");
            Console.ResetColor();
            Console.WriteLine("=====================================");
            Console.Write("Select an operation (1-9): ");

            string? choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1": await AddTaskMenu(); break;
                case "2": await DisplayTasksList(() => _taskService.GetAllTasksAsync(), "ALL TASKS"); break;
                case "3": await DisplayTasksList(() => _taskService.GetTasksByStatusAsync(false), "PENDING TASKS"); break;
                case "4": await DisplayTasksList(() => _taskService.GetTasksByStatusAsync(true), "COMPLETED TASKS"); break;
                case "5": await SearchTasksMenu(); break;
                case "6": await MarkCompletedMenu(); break;
                case "7": await UpdateTaskMenu(); break;
                case "8": await DeleteTaskMenu(); break;
                case "9": running = false; break;
                default:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("Invalid selection. Press any key to retry...");
                    Console.ReadKey();
                    break;
            }
        }
    }

    private static async Task AddTaskMenu()
    {
        Console.WriteLine("--- Create New Task ---");
        Console.Write("Enter Task Title: ");
        string title = Console.ReadLine() ?? "Untitled Task";
        
        Console.Write("Enter Task Description: ");
        string description = Console.ReadLine() ?? string.Empty;

        Console.Write("Priority Level (1 = Low, 2 = Medium, 3 = High): ");
        if (!int.TryParse(Console.ReadLine(), out int priorityVal) || priorityVal < 1 || priorityVal > 3)
        {
            priorityVal = 2; // Defaults back down to Medium
        }

        await _taskService.AddTaskAsync(title, description, (Priority)priorityVal);
        
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\nTask logged successfully! Press any key to continue...");
        Console.ReadKey();
    }

    private static async Task DisplayTasksList(Func<Task<List<TodoTask>>> fetchMethod, string sectionHeader)
    {
        Console.WriteLine($"--- {sectionHeader} ---");
        var tasks = await fetchMethod();

        if (tasks.Count == 0)
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("No records found in this context category.");
            Console.ResetColor();
        }
        else
        {
            foreach (var task in tasks)
            {
                string statusIndicator = task.IsCompleted ? "[✓ DONE]" : "[ PENDING ]";
                Console.ForegroundColor = task.IsCompleted ? ConsoleColor.DarkGreen : ConsoleColor.Yellow;
                
                Console.WriteLine($"ID: {task.Id} | {statusIndicator} Priority: {task.TaskPriority}");
                Console.ResetColor();
                Console.WriteLine($"Title: {task.Title}");
                Console.WriteLine($"Details: {task.Description}");
                Console.WriteLine(new string('-', 40));
            }
        }

        Console.WriteLine("\nPress any key to return to main menu...");
        Console.ReadKey();
    }

    private static async Task SearchTasksMenu()
    {
        Console.Write("Enter text keyword search string: ");
        string phrase = Console.ReadLine() ?? string.Empty;
        await DisplayTasksList(() => _taskService.SearchTasksAsync(phrase), $"SEARCH RESULTS FOR '{phrase}'");
    }

    private static async Task MarkCompletedMenu()
    {
        Console.Write("Enter targeted Task ID to mark as complete: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            bool success = await _taskService.MarkAsCompletedAsync(id);
            Console.ForegroundColor = success ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine(success ? "Task marked completed successfully!" : "Task entry ID location not found.");
        }
        Console.ReadKey();
    }

    private static async Task UpdateTaskMenu()
    {
        Console.Write("Enter target Task ID to modify: ");
        if (!int.TryParse(Console.ReadLine(), out int id)) return;

        Console.Write("Enter New Title: ");
        string title = Console.ReadLine() ?? "Modified Task Name";
        
        Console.Write("Enter New Description: ");
        string desc = Console.ReadLine() ?? string.Empty;

        Console.Write("Enter New Priority (1 = Low, 2 = Medium, 3 = High): ");
        int.TryParse(Console.ReadLine(), out int priorityVal);

        bool success = await _taskService.UpdateTaskAsync(id, title, desc, (Priority)priorityVal);
        Console.ForegroundColor = success ? ConsoleColor.Green : ConsoleColor.Red;
        Console.WriteLine(success ? "Task entry adjusted cleanly." : "Failed adjustment processing logic.");
        Console.ReadKey();
    }

    private static async Task DeleteTaskMenu()
    {
        Console.Write("Enter system task target ID to permanently remove: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            bool success = await _taskService.DeleteTaskAsync(id);
            Console.ForegroundColor = success ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine(success ? "Record purged from database registry file." : "Failed data eradication.");
        }
        Console.ReadKey();
    }
}
