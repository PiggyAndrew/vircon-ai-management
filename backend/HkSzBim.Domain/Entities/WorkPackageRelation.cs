namespace HkSzBim.Domain.Entities;

/// <summary>
/// 工作包关系：前置/后置/阻塞/被阻塞/复制。
/// relationType 取值 precedes / follows / blocks / is_blocked_by / duplicates / duplicated_by。
/// </summary>
public class WorkPackageRelation
{
    public int Id { get; set; }
    public int FromId { get; set; }
    public int ToId { get; set; }
    public string RelationType { get; set; } = "precedes";
}