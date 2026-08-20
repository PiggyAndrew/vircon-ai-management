using HkSzBim.Domain.Enums;

namespace HkSzBim.Domain.Entities;

public class OrderSync
{
    public int Id { get; set; }
    public string OrderCode { get; set; } = string.Empty;
    public string ProjectCode { get; set; } = string.Empty;
    public string PhaseName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.未收;
    public DateTime? DueDate { get; set; }
    public DateTime SyncedAt { get; set; } = DateTime.UtcNow;
}
