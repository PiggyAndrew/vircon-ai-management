namespace HkSzBim.Domain.Entities;

/// <summary>项目 Wiki 页面（版本化知识库，WYSIWYG）。</summary>
public class WikiPage
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public int Version { get; set; } = 1;
    public Guid? AuthorId { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}