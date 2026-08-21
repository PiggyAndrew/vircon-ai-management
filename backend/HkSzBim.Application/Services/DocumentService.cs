using HkSzBim.Application.Common;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Constants;
using HkSzBim.Domain.Entities;
using HkSzBim.Domain.Enums;

namespace HkSzBim.Application.Services;

public class DocumentService : IDocumentService
{
    private readonly IProjectRepository _projects;
    private readonly IDocumentRepository _documents;
    private readonly IStorageService _storage;

    public DocumentService(
        IProjectRepository projects,
        IDocumentRepository documents,
        IStorageService storage)
    {
        _projects = projects;
        _documents = documents;
        _storage = storage;
    }

    public async Task<DocumentDto> UploadAsync(DocumentUploadCommand command, CancellationToken ct = default)
    {
        var extension = DocTypeClassifier.GetExtension(command.FileName);
        if (!DocTypeClassifier.IsAllowed(command.FileName))
            throw new BusinessException(400, "不支持的文件类型：仅允许 dwg/pdf/doc/docx/xlsx/jpg/png");

        if (command.Size > DocReadinessTemplate.MaxFileSizeBytes)
            throw new BusinessException(400, "文件大小超过 200MB 上限");

        var project = await _projects.GetByIdAsync(command.ProjectId, ct);
        if (project is null)
            throw new BusinessException(404, "项目不存在");

        var docType = DocTypeClassifier.Classify(command.FileName, command.DocType);
        var storageKey = DocumentFileName.BuildStorageKey(project.Identifier, docType.ToString(), command.FileName);

        await _storage.UploadAsync(storageKey, command.Content, command.ContentType, command.Size, ct);

        var document = new Document
        {
            ProjectId = command.ProjectId,
            FileName = DocumentFileName.Normalize(command.FileName),
            DocType = docType,
            StorageKey = storageKey,
            DocStatus = DocStatus.已收,
            UploadedBy = command.UploadedBy,
            UploadedAt = DateTime.UtcNow
        };

        await _documents.AddAsync(document, ct);

        var url = await _storage.GetUrlAsync(storageKey, ct);
        return ToDto(document, url);
    }

    public async Task<IReadOnlyList<DocumentDto>> ListAsync(int projectId, CancellationToken ct = default)
    {
        var project = await _projects.GetByIdAsync(projectId, ct);
        if (project is null)
            throw new BusinessException(404, "项目不存在");

        var docs = await _documents.GetByProjectAsync(projectId, ct);
        var result = new List<DocumentDto>(docs.Count);
        foreach (var doc in docs)
        {
            var url = string.IsNullOrEmpty(doc.StorageKey)
                ? null
                : await _storage.GetUrlAsync(doc.StorageKey, ct);
            result.Add(ToDto(doc, url));
        }

        return result;
    }

    private static DocumentDto ToDto(Document doc, string? url) => new()
    {
        Id = doc.Id,
        ProjectId = doc.ProjectId,
        FileName = doc.FileName,
        DocType = (int)doc.DocType,
        DocTypeName = doc.DocType.ToString(),
        StorageKey = doc.StorageKey,
        DocStatus = (int)doc.DocStatus,
        DocStatusName = doc.DocStatus.ToString(),
        UploadedBy = doc.UploadedBy,
        UploadedAt = doc.UploadedAt,
        Url = url
    };
}