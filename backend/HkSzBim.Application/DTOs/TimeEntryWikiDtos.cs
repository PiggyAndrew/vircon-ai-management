namespace HkSzBim.Application.DTOs;

// ---------- 时间追踪（TimeEntry，替代旧 Timesheet 体系） ----------

public class TimeEntryListQuery
{
    public int? WorkPackageId { get; set; }
    public int? ProjectId { get; set; }
    public Guid? UserId { get; set; }
    public DateTime? From { get; set; }
    public DateTime? To { get; set; }
}

public class CreateTimeEntryRequest
{
    public int WorkPackageId { get; set; }
    public int ProjectId { get; set; }
    public decimal Hours { get; set; }
    public DateTime SpentOn { get; set; }
    public int? ActivityId { get; set; }
    public string? Comment { get; set; }
}

public class TimeEntryDto
{
    public int Id { get; set; }
    public int WorkPackageId { get; set; }
    public string? WorkPackageSubject { get; set; }
    public int ProjectId { get; set; }
    public Guid UserId { get; set; }
    public string UserDisplayName { get; set; } = string.Empty;
    public DateTime SpentOn { get; set; }
    public decimal Hours { get; set; }
    public int? ActivityId { get; set; }
    public string? Comment { get; set; }
    public DateTime CreatedAt { get; set; }
}

/// <summary>工时汇总（按项目/工作包/用户，GET /api/time_entries/spent_time）。</summary>
public class SpentTimeRowDto
{
    public int ProjectId { get; set; }
    public int? WorkPackageId { get; set; }
    public Guid? UserId { get; set; }
    public decimal Hours { get; set; }
}

// ---------- Wiki ----------

public class WikiPageDto
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int Version { get; set; }
    public Guid? AuthorId { get; set; }
    public string? AuthorName { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class SaveWikiPageRequest
{
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
}