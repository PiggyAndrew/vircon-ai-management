namespace HkSzBim.Application.Services;

public static class DocumentFileName
{
    public static string Normalize(string fileName)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var safe = string.Concat(fileName.Select(c => invalid.Contains(c) ? '_' : c).ToArray()).Trim();
        return string.IsNullOrWhiteSpace(safe) ? "file" : safe;
    }

    public static string BuildStorageKey(string projectCode, string docTypeName, string fileName)
    {
        var timestamp = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss");
        return $"{projectCode}/{docTypeName}_{timestamp}_{Normalize(fileName)}";
    }
}