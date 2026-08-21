using HkSzBim.Application.Common;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HkSzBim.Api.Controllers;

/// <summary>工作包配置（类型/状态/优先级/版本/类别/工作流/自定义字段），对齐统一契约 §6。</summary>
[Route("api")]
[Authorize]
public class WorkPackageSettingsController : ApiControllerBase
{
    private readonly IWorkPackageSettingsService _settings;

    public WorkPackageSettingsController(IWorkPackageSettingsService settings) => _settings = settings;

    [HttpGet("work_package_types")]
    public async Task<IActionResult> ListTypes()
    {
        try { return Ok(await _settings.ListTypesAsync()); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpPost("work_package_types")]
    public async Task<IActionResult> AddType([FromBody] WorkPackageTypeDto request)
    {
        try { return Ok(await _settings.AddTypeAsync(request)); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpGet("statuses")]
    public async Task<IActionResult> ListStatuses()
    {
        try { return Ok(await _settings.ListStatusesAsync()); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpPost("statuses")]
    public async Task<IActionResult> AddStatus([FromBody] WpStatusDto request)
    {
        try { return Ok(await _settings.AddStatusAsync(request)); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpPut("statuses/{id:int}")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] WpStatusDto request)
    {
        try { return Ok(await _settings.UpdateStatusAsync(id, request)); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpGet("priorities")]
    public async Task<IActionResult> ListPriorities()
    {
        try { return Ok(await _settings.ListPrioritiesAsync()); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpGet("versions")]
    public async Task<IActionResult> ListVersions([FromQuery] int? projectId)
    {
        try { return Ok(await _settings.ListVersionsAsync(projectId)); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpPost("versions")]
    public async Task<IActionResult> AddVersion([FromBody] CreateWpVersionRequest request)
    {
        try { return Ok(await _settings.AddVersionAsync(request)); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpGet("categories")]
    public async Task<IActionResult> ListCategories([FromQuery] int? projectId)
    {
        try { return Ok(await _settings.ListCategoriesAsync(projectId)); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpPost("categories")]
    public async Task<IActionResult> AddCategory([FromBody] CreateWpCategoryRequest request)
    {
        try { return Ok(await _settings.AddCategoryAsync(request)); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpGet("workflows")]
    public async Task<IActionResult> ListWorkflows()
    {
        try { return Ok(await _settings.ListWorkflowsAsync()); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpPut("workflows")]
    public async Task<IActionResult> UpdateWorkflows([FromBody] UpdateWorkflowRequest request)
    {
        try { return Ok(await _settings.UpdateWorkflowsAsync(request)); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpGet("custom_fields")]
    public async Task<IActionResult> ListCustomFields()
    {
        try { return Ok(await _settings.ListCustomFieldsAsync()); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpPost("custom_fields")]
    public async Task<IActionResult> AddCustomField([FromBody] CreateCustomFieldRequest request)
    {
        try { return Ok(await _settings.AddCustomFieldAsync(request)); }
        catch (BusinessException ex) { return Error(ex); }
    }
}