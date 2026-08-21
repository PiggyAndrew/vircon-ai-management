namespace HkSzBim.Domain.Entities;

/// <summary>自定义字段定义（text / number / date / select / bool，选项存 JSON 数组）。</summary>
public class CustomField
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string FieldType { get; set; } = "text";
    /// <summary>选项（select 类型）：JSON 字符串数组。</summary>
    public string? PossibleValues { get; set; }
}