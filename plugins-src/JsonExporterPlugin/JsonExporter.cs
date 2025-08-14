using System.Text.Json;
using Exporter.Abstractions;
using Tasky.Domain.Entities;

namespace JsonExporterPlugin;

public class JsonExporter : IExporter
{
    public string Format => "json";
    public string FileExtension => "json";

    public byte[] Export(IEnumerable<TaskItem> tasks)
    {
        var payload = tasks.Select(t => new
        {
            t.Id,
            t.Description,
            t.IsCompleted,
            CreatedAtUtc = t.CreatedAtUtc,
            Priority = t.Priority?.ToString()
        });

        return JsonSerializer.SerializeToUtf8Bytes(payload, new JsonSerializerOptions
        {
            WriteIndented = true
        });
    }
}