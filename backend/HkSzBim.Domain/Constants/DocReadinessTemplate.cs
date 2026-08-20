using HkSzBim.Domain.Enums;

namespace HkSzBim.Domain.Constants;

public static class DocReadinessTemplate
{
    public static readonly DocType[] RequiredDocTypes =
    [
        DocType.建筑图,
        DocType.结构图,
        DocType.机电图,
        DocType.规范,
        DocType.其他
    ];

    public const double GateThreshold = 95;

    public const int MaxFileSizeBytes = 200 * 1024 * 1024;

    public static readonly string[] AllowedExtensions = ["dwg", "pdf", "doc", "docx", "xlsx", "jpg", "png"];
}