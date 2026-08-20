using HkSzBim.Domain.Enums;

namespace HkSzBim.Application.DTOs;

public class LarkOrderDto
{
    public string OrderCode { get; set; } = string.Empty;
    public string ProjectCode { get; set; } = string.Empty;
    public string PhaseName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.未收;
    public DateTime? DueDate { get; set; }
    public DateTime UpdatedAt { get; set; }
}

public class OrderDto
{
    public int Id { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public string ProjectCode { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    public string PhaseName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string PaymentStatus { get; set; } = string.Empty;
    public DateTime? DueDate { get; set; }
    public DateTime SyncedAt { get; set; }
}

public class OrderSyncResultDto
{
    public int Inserted { get; set; }
    public int Updated { get; set; }
    public int Unmatched { get; set; }
    public DateTime SyncedAt { get; set; }
    public bool Mock { get; set; }
}