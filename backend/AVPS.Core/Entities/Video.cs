
namespace AVPS.Core.Entities;

public class Video
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string OriginalFileName { get; set; } = string.Empty;

    public string StoredFileName { get; set; } = string.Empty;

    public string StoragePath { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public long FileSizeBytes { get; set; }

    public decimal? DurationSeconds { get; set; }

    public int? Width { get; set; }

    public int? Height { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public ICollection<ProcessingJob> ProcessingJobs { get; set; }
        = new List<ProcessingJob>();
}
