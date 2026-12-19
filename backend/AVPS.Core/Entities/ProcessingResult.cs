
namespace AVPS.Core.Entities;

public class ProcessingResult
{
    public Guid Id { get; set; } = Guid.NewGuid();

    // Job đã tạo ra kết quả này
    public Guid ProcessingJobId { get; set; }

    public ProcessingJob ProcessingJob { get; set; } = null!;

    // Thông tin file đầu ra
    public string OutputPath { get; set; } = string.Empty;

    public string OutputFormat { get; set; } = string.Empty;

    public long OutputFileSizeBytes { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
}
