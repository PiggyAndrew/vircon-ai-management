using HkSzBim.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace HkSzBim.Api.Controllers;

[ApiController]
public abstract class ApiControllerBase : ControllerBase
{
    protected IActionResult Error(BusinessException ex) =>
        StatusCode(ex.StatusCode, new { error = new { code = ex.StatusCode, message = ex.Message } });
}