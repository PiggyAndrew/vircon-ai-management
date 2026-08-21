using System.Security.Claims;
using HkSzBim.Application.Common;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HkSzBim.Api.Controllers;

[Route("api/documents")]
[Authorize]
public class DocumentsController : ApiControllerBase
{
    private const string UploaderRoles = $"{Roles.CompanyAdmin},{Roles.HkManager},{Roles.SzMember}";

    private readonly IDocumentService _documents;
    private readonly IReadinessService _readiness;
    private readonly IProjectService _projects;

    public DocumentsController(IDocumentService documents, IReadinessService readiness, IProjectService projects)
    {
        _documents = documents;
        _readiness = readiness;
        _projects = projects;
    }

    [HttpPost("upload")]
    [RequestSizeLimit(200 * 1024 * 1024)]
    [Authorize(Roles = UploaderRoles)]
    public async Task<IActionResult> Upload([FromForm] int projectId, [FromForm] string? docType, IFormFile? file)
    {
        var gate = await RequireModuleAsync(_projects, projectId, ProjectModules.Documents);
        if (gate is not null) return gate;
        try
        {
            if (file is null || file.Length == 0)
                return BadRequest(new { error = new { code = 400, message = "请选择要上传的文件" } });

            var command = new DocumentUploadCommand
            {
                ProjectId = projectId,
                FileName = file.FileName,
                DocType = docType,
                Content = file.OpenReadStream(),
                Size = file.Length,
                ContentType = file.ContentType,
                UploadedBy = CurrentUserId()
            };

            var result = await _documents.UploadAsync(command);
            return Ok(result);
        }
        catch (BusinessException ex)
        {
            return Error(ex);
        }
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] int projectId)
    {
        var gate = await RequireModuleAsync(_projects, projectId, ProjectModules.Documents);
        if (gate is not null) return gate;
        try
        {
            var result = await _documents.ListAsync(projectId);
            return Ok(result);
        }
        catch (BusinessException ex)
        {
            return Error(ex);
        }
    }

    [HttpGet("readiness/{projectId:int}")]
    public async Task<IActionResult> Readiness(int projectId)
    {
        try
        {
            var result = await _readiness.GetReadinessAsync(projectId);
            return Ok(result);
        }
        catch (BusinessException ex)
        {
            return Error(ex);
        }
    }

    private Guid CurrentUserId() =>
        Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : Guid.Empty;
}