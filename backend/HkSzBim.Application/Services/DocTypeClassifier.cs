using HkSzBim.Domain.Constants;
using HkSzBim.Domain.Enums;

namespace HkSzBim.Application.Services;

public static class DocTypeClassifier
{
    private static readonly IReadOnlyDictionary<string, DocType> ExtensionMap = new Dictionary<string, DocType>(StringComparer.OrdinalIgnoreCase)
    {
        ["pdf"] = DocType.规范,
        ["doc"] = DocType.规范,
        ["docx"] = DocType.规范,
        ["dwg"] = DocType.其他,
        ["xlsx"] = DocType.其他,
        ["jpg"] = DocType.其他,
        ["png"] = DocType.其他
    };

    public static string GetExtension(string fileName) =>
        Path.GetExtension(fileName).TrimStart('.');

    public static bool IsAllowed(string fileName) =>
        DocReadinessTemplate.AllowedExtensions.Contains(GetExtension(fileName), StringComparer.OrdinalIgnoreCase);

    public static DocType Classify(string fileName, string? explicitDocType = null)
    {
        if (!string.IsNullOrWhiteSpace(explicitDocType)
            && Enum.TryParse<DocType>(explicitDocType, ignoreCase: true, out var parsed)
            && Enum.IsDefined(typeof(DocType), parsed))
            return parsed;

        return ExtensionMap.TryGetValue(GetExtension(fileName), out var docType) ? docType : DocType.其他;
    }
}