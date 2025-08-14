using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.FeatureManagement;
using MediatR;

using Tasky.Application;
using Tasky.Application.Common;
using Tasky.Application.Tasks.Commands.CreateTask;
using Tasky.Application.Tasks.Commands.CompleteTask;
using Tasky.Application.Tasks.Commands.DeleteTask;
using Tasky.Application.Tasks.Queries.GetTaskById;
using Tasky.Application.Tasks.Queries.ListTasks;
using Tasky.Domain.Entities;
using Tasky.Infrastructure;
using Tasky.Presentation.Plugins;     // PluginLoadContext
using Exporter.Abstractions;          // IExporter

// Build host
var builder = Host.CreateApplicationBuilder(args);

// Config
builder.Configuration.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

// DI (note: call these on IServiceCollection; do NOT chain)
builder.Services.AddLogging();
builder.Services.AddFeatureManagement();

// App layers
builder.Services.AddApplication();
builder.Services.AddInfrastructure();

var host = builder.Build();

// Resolve services
using var scope = host.Services.CreateScope();
var services       = scope.ServiceProvider;
var mediator       = services.GetRequiredService<IMediator>();
var featureManager = services.GetRequiredService<IFeatureManager>();
var config         = services.GetRequiredService<IConfiguration>();

// Plugins
var pluginsDir = config.GetSection("Plugins").GetValue<string>("Path") ?? "plugins";
var exporters  = LoadExporters(pluginsDir); // scan *.dll for IExporter

Console.WriteLine("Tasky (Clean Architecture) – Console Task Manager\n");

bool exit = false;

while (!exit)
{
    var prioritizationOn = await featureManager.IsEnabledAsync(FeatureFlags.TaskPrioritization);

    Console.WriteLine("Choose an option:");
    Console.WriteLine("1) Create task");
    Console.WriteLine("2) List tasks");
    Console.WriteLine("3) View task by Id");
    Console.WriteLine("4) Mark complete");
    Console.WriteLine("5) Delete task");
    Console.WriteLine("6) Export (e.g., 'export json')");
    Console.WriteLine("0) Exit");
    Console.Write("=> ");

    var input = Console.ReadLine()?.Trim() ?? string.Empty;

    if (input.Equals("0")) { exit = true; continue; }

    // Support typing "export json"
    if (input.StartsWith("export", StringComparison.OrdinalIgnoreCase))
    {
        var parts = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length < 2) { Console.WriteLine("Specify format. Example: export json\n"); continue; }
        var format = parts[1];

        var exporter = exporters.FirstOrDefault(e => string.Equals(e.Format, format, StringComparison.OrdinalIgnoreCase));
        if (exporter is null)
        {
            Console.WriteLine($"No exporter for '{format}'. Available: {string.Join(", ", exporters.Select(e => e.Format))}\n");
            continue;
        }

        var tasks = await mediator.Send(new ListTasksQuery());
        Directory.CreateDirectory("exports");
        var file = Path.Combine("exports", $"tasks-{DateTime.UtcNow:yyyyMMdd-HHmmss}.{exporter.FileExtension}");
        await File.WriteAllBytesAsync(file, exporter.Export(tasks));
        Console.WriteLine($"Exported {tasks.Count} tasks to {file}\n");
        continue;
    }

    switch (input)
    {
        case "1":
            Console.Write("Description: ");
            var desc = Console.ReadLine()?.Trim() ?? string.Empty;

            TaskPriority? prio = null;
            if (prioritizationOn)
            {
                Console.Write("Priority (Low/Medium/High or blank): ");
                var p = (Console.ReadLine() ?? string.Empty).Trim();
                if (Enum.TryParse<TaskPriority>(p, true, out var parsed)) prio = parsed;
            }

            var id = await mediator.Send(new CreateTaskCommand(desc, prio));
            Console.WriteLine($"Created task {id}\n");
            break;

        case "2":
            var items = await mediator.Send(new ListTasksQuery());
            if (items.Count == 0) { Console.WriteLine("(no tasks)\n"); break; }

            Console.WriteLine(prioritizationOn
                ? "ID                                 | Description                  | Priority | Status"
                : "ID                                 | Description                  | Status");

            foreach (var t in items)
            {
                var status = t.IsCompleted ? "Done" : "Open";
                if (prioritizationOn)
                    Console.WriteLine($"{t.Id} | {t.Description,-28} | {t.Priority?.ToString() ?? "-", -8} | {status}");
                else
                    Console.WriteLine($"{t.Id} | {t.Description,-28} | {status}");
            }
            Console.WriteLine();
            break;

        case "3":
            Console.Write("Task Id: ");
            if (Guid.TryParse(Console.ReadLine(), out var tid))
            {
                var task = await mediator.Send(new GetTaskByIdQuery(tid));
                if (task is null) Console.WriteLine("Not found\n");
                else
                {
                    Console.WriteLine($"Id: {task.Id}");
                    Console.WriteLine($"Desc: {task.Description}");
                    Console.WriteLine($"Created: {task.CreatedAtUtc:u}");
                    Console.WriteLine($"Completed: {task.IsCompleted}");
                    if (prioritizationOn) Console.WriteLine($"Priority: {task.Priority?.ToString() ?? "-"}");
                    Console.WriteLine();
                }
            }
            else Console.WriteLine("Invalid Id\n");
            break;

        case "4":
            Console.Write("Task Id: ");
            if (Guid.TryParse(Console.ReadLine(), out var cid))
            {
                var ok = await mediator.Send(new CompleteTaskCommand(cid));
                Console.WriteLine(ok ? "Marked complete\n" : "Not found\n");
            }
            else Console.WriteLine("Invalid Id\n");
            break;

        case "5":
            Console.Write("Task Id: ");
            if (Guid.TryParse(Console.ReadLine(), out var did))
            {
                var ok = await mediator.Send(new DeleteTaskCommand(did));
                Console.WriteLine(ok ? "Deleted\n" : "Not found\n");
            }
            else Console.WriteLine("Invalid Id\n");
            break;

        case "6":
            Console.WriteLine($"Available exporters: {(exporters.Count == 0 ? "-" : string.Join(", ", exporters.Select(e => e.Format)))}");
            Console.WriteLine("Usage: export <format> (e.g., export json)\n");
            break;

        default:
            Console.WriteLine("Unknown command. Try again.\n");
            break;
    }
}

// -------- helpers --------

static List<IExporter> LoadExporters(string pluginsDir)
{
    var exporters = new List<IExporter>();

    try
    {
        if (!Directory.Exists(pluginsDir))
        {
            Console.WriteLine($"Plugins directory '{pluginsDir}' not found.");
            return exporters;
        }

        foreach (var dll in Directory.EnumerateFiles(pluginsDir, "*.dll", SearchOption.TopDirectoryOnly))
        {
            try
            {
                var fullPath = Path.GetFullPath(dll);
                var ctx = new PluginLoadContext(fullPath); // keep alive for app lifetime if you want unload, store contexts.

                var asm = ctx.LoadFromAssemblyPath(fullPath);
                var types = asm.GetTypes().Where(t => !t.IsAbstract && typeof(IExporter).IsAssignableFrom(t));
                foreach (var t in types)
                {
                    if (Activator.CreateInstance(t) is IExporter exporter)
                        exporters.Add(exporter);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to load plugin '{dll}': {ex.Message}");
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Plugin scan error: {ex.Message}");
    }

    return exporters;
}
