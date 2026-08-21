namespace HkSzBim.Domain.Entities;

/// <summary>自定义字段值（挂在工作包上，键为 CustomFieldId）。</summary>
public class CustomValue
{
    public int Id { get; set; }
    public int CustomFieldId { get; set; }
    public int? WorkPackageId { get; set; }
    public string? Value { get; set; }
}