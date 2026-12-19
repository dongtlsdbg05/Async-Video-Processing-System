
using AVPS.Core.Enums;

namespace AVPS.Core.Entities;

public class ProcessingJob
{
    public Guid Id { get; set; } = Guid.NewGuid();

    // Video được yêu cầu xử lý
    public Guid VideoId { get; set; }

    public Video Video { get; set; } = null!;

    // Trạng thái và tiến độ xử lý
    public ProcessingStatus Status { get; set; } = ProcessingStatus.Pending;

    public int Progress { get; set; } = 0;

    // Thời gian xử lý
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? StartedAtUtc { get; set; }

    public DateTime? CompletedAtUtc { get; set; }

    // Thông tin lỗi nếu xử lý thất bại
    public string? ErrorMessage { get; set; }

    // Kết quả đầu ra
    public ICollection<ProcessingResult> ProcessingResults { get; set; }
        = new List<ProcessingResult>();
}
