using Tasky.Domain.Entities;

namespace Exporter.Abstractions;

public interface IExporter
{
    string Format { get; }           // e.g. "json", "csv"
    string FileExtension { get; }    // e.g. "json", "csv"
    byte[] Export(IEnumerable<TaskItem> tasks);
}