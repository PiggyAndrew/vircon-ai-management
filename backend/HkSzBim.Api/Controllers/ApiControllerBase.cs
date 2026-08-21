using HkSzBim.Application.Common;
using HkSzBim.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HkSzBim.Api.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected IActionResult Error(BusinessException ex) =>
        StatusCode(ex.StatusCode, new { error = new { code = ex.StatusCode, message = ex.Message } });

    /// <summary>模块门卫：校验项目是否启用指定模块（对齐 OpenProject enabled_modules 权限联动）。
    /// 返回 null 表示允许；返回 IActionResult 表示被拒（403）。projectId 为空时放行。</summary>
    protected async Task<IActionResult?> RequireModuleAsync(
        IProjectService projects, int? projectId, string moduleKey, CancellationToken ct = default)
    {
        if (!projectId.HasValue) return null;
        var enabled = await projects.IsModuleEnabledAsync(projectId.Value, moduleKey, ct);
        return enabled ? null : StatusCode(403, new { error = new { code = 403, message = "该项目未启用此模块" } });
    }
}