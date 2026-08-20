namespace HkSzBim.Application.DTOs;

public enum DashboardRating
{
    Green = 0,
    Yellow = 1,
    Red = 2
}

public class DashboardSummaryDto
{
    public int TotalTasks { get; set; }
    public int InProgress { get; set; }
    public int Done { get; set; }
    public int DoneThisWeek { get; set; }
    public int Overdue { get; set; }
}

public class ProjectBriefDto
{
    public int ProjectId { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

public class MatrixCellDto
{
    public int ProjectId { get; set; }
    public int TaskCount { get; set; }
    public int DoneCount { get; set; }
    public decimal CompletionRate { get; set; }
    public int OverdueCount { get; set; }
    public string Rating { get; set; } = string.Empty;
}

public class TeamMatrixRowDto
{
    public int TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public string Kind { get; set; } = string.Empty;
    public int PairTeamId { get; set; }
    public List<MatrixCellDto> Cells { get; set; } = new();
}

public class DashboardMatrixDto
{
    public List<ProjectBriefDto> Projects { get; set; } = new();
    public List<TeamMatrixRowDto> Rows { get; set; } = new();
}

public class DashboardOverviewDto
{
    public DashboardSummaryDto Summary { get; set; } = new();
    public DashboardMatrixDto Matrix { get; set; } = new();
    public DateTime GeneratedAt { get; set; }
}

public class DashboardUpdatePayload
{
    public string Event { get; set; } = "dashboard.updated";
    public DateTime At { get; set; }
    public List<string> ProjectCodes { get; set; } = new();
    public string? Reason { get; set; }
}