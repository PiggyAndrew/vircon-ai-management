using HkSzBim.Domain.Enums;

namespace HkSzBim.Domain.Entities;

public class Document
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public DocType DocType { get; set; }
    public string? StorageKey { get; set; }
    public DocStatus DocStatus { get; set; } = DocStatus.已收;
    public Guid? UploadedBy { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
}
