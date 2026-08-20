namespace HkSzBim.Application.DTOs;

public class TimesheetDto
{
    public int Id { get; set; }
    public Guid UserId { get; set; }
    public string UserDisplayName { get; set; } = string.Empty;
    public int ProjectId { get; set; }
    public string ProjectCode { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    public int? TaskId { get; set; }
    public DateTime WorkDate { get; set; }
    public decimal Hours { get; set; }
    public string? Note { get; set; }
}

public class CreateTimesheetRequest
{
    public int ProjectId { get; set; }
    public int? TaskId { get; set; }
    public DateTime WorkDate { get; set; }
    public decimal Hours { get; set; }
    public string? Note { get; set; }
}