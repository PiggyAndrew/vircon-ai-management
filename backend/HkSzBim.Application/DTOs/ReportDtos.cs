namespace HkSzBim.Application.DTOs;

public class TeamMonthlyDto
{
    public int TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public int CompletedTasks { get; set; }
    public decimal StandardHours { get; set; }
    public decimal ActualHours { get; set; }
    public int OverdueCount { get; set; }
}

public class DailyTaskDto
{
    public string Date { get; set; } = string.Empty;
    public int Completed { get; set; }
}

public class MonthlyReportDto
{
    public int Year { get; set; }
    public int Month { get; set; }
    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int OverdueCount { get; set; }
    public decimal StandardHours { get; set; }
    public decimal ActualHours { get; set; }
    public List<TeamMonthlyDto> ByTeam { get; set; } = new();
    public List<DailyTaskDto> DailyCompleted { get; set; } = new();
}