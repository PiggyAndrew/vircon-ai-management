using HkSzBim.Application.Common;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Entities;
using HkSzBim.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HkSzBim.Infrastructure.Services;

/// <summary>Wiki 页面服务（项目知识库，版本化）。</summary>
public class WikiService : IWikiService
{
    private readonly HkSzBimDbContext _db;

    public WikiService(HkSzBimDbContext db) => _db = db;

    public async Task<IReadOnlyList<WikiPageDto>> ListAsync(int projectId, CancellationToken ct = default)
    {
        if (await _db.Projects.FirstOrDefaultAsync(p => p.Id == projectId, ct) is null)
            throw new BusinessException(404, "项目不存在");

        var pages = await _db.WikiPages.AsNoTracking()
            .Where(w => w.ProjectId == projectId)
            .OrderBy(w => w.Id)
            .ToListAsync(ct);
        return await BuildDtosAsync(pages, ct);
    }

    public async Task<WikiPageDto?> GetAsync(int id, CancellationToken ct = default)
    {
        var page = await _db.WikiPages.AsNoTracking().FirstOrDefaultAsync(w => w.Id == id, ct);
        if (page is null) return null;
        return (await BuildDtosAsync(new[] { page }, ct)).First();
    }

    public async Task<WikiPageDto> SaveAsync(
        int projectId, SaveWikiPageRequest request, int? id, Guid? authorId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            throw new BusinessException(400, "页面标题不能为空");

        if (id.HasValue)
        {
            var page = await _db.WikiPages.FirstOrDefaultAsync(w => w.Id == id.Value, ct);
            if (page is null)
                throw new BusinessException(404, "页面不存在");
            page.Title = request.Title.Trim();
            page.Content = request.Content ?? string.Empty;
            page.Version += 1;
            page.AuthorId = authorId ?? page.AuthorId;
            page.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync(ct);
            return (await BuildDtosAsync(new[] { page }, ct)).First();
        }

        if (await _db.Projects.FirstOrDefaultAsync(p => p.Id == projectId, ct) is null)
            throw new BusinessException(404, "项目不存在");
        if (await _db.WikiPages.AnyAsync(w => w.ProjectId == projectId && w.Title == request.Title.Trim(), ct))
            throw new BusinessException(409, $"页面「{request.Title}」已存在");

        var entity = new WikiPage
        {
            ProjectId = projectId,
            Title = request.Title.Trim(),
            Content = request.Content ?? string.Empty,
            Version = 1,
            AuthorId = authorId,
            UpdatedAt = DateTime.UtcNow
        };
        _db.WikiPages.Add(entity);
        await _db.SaveChangesAsync(ct);

        return (await BuildDtosAsync(new[] { entity }, ct)).First();
    }

    private async Task<List<WikiPageDto>> BuildDtosAsync(IReadOnlyCollection<WikiPage> pages, CancellationToken ct)
    {
        if (pages.Count == 0)
            return new List<WikiPageDto>();

        var userIds = pages.Where(p => p.AuthorId.HasValue).Select(p => p.AuthorId!.Value).Distinct().ToList();
        var users = await _db.Users.AsNoTracking()
            .Where(u => userIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id,
                u => string.IsNullOrEmpty(u.DisplayName) ? u.UserName ?? string.Empty : u.DisplayName, ct);

        return pages.Select(p => new WikiPageDto
        {
            Id = p.Id,
            ProjectId = p.ProjectId,
            Title = p.Title,
            Content = p.Content,
            Version = p.Version,
            AuthorId = p.AuthorId,
            AuthorName = p.AuthorId.HasValue ? users.GetValueOrDefault(p.AuthorId.Value) : null,
            UpdatedAt = p.UpdatedAt
        }).ToList();
    }
}