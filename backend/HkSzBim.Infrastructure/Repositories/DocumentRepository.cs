using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Entities;
using HkSzBim.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HkSzBim.Infrastructure.Repositories;

public class DocumentRepository : IDocumentRepository
{
    private readonly HkSzBimDbContext _db;

    public DocumentRepository(HkSzBimDbContext db) => _db = db;

    public async Task<IReadOnlyList<Document>> GetByProjectAsync(int projectId, CancellationToken ct = default) =>
        await _db.Documents
            .Where(d => d.ProjectId == projectId)
            .OrderByDescending(d => d.UploadedAt)
            .ToListAsync(ct);

    public async Task AddAsync(Document document, CancellationToken ct = default)
    {
        _db.Documents.Add(document);
        await _db.SaveChangesAsync(ct);
    }
}