namespace HkSzBim.Application.DTOs;

public class DocumentUploadCommand
{
    public int ProjectId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string? DocType { get; set; }
    public Stream Content { get; set; } = Stream.Null;
    public long Size { get; set; }
    public string ContentType { get; set; } = "application/octet-stream";
    public Guid UploadedBy { get; set; }
}

public class DocumentDto
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public int DocType { get; set; }
    public string DocTypeName { get; set; } = string.Empty;
    public string? StorageKey { get; set; }
    public int DocStatus { get; set; }
    public string DocStatusName { get; set; } = string.Empty;
    public Guid? UploadedBy { get; set; }
    public DateTime UploadedAt { get; set; }
    public string? Url { get; set; }
}

public class ReadinessItemDto
{
    public int DocType { get; set; }
    public string DocTypeName { get; set; } = string.Empty;
    public int Status { get; set; }
    public string StatusName { get; set; } = string.Empty;
}

public class ProjectReadinessDto
{
    public int ProjectId { get; set; }
    public int Readiness { get; set; }
    public List<ReadinessItemDto> Items { get; set; } = new();
    public bool GatePassed { get; set; }
}