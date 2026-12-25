using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Api;

[ApiController, Authorize(Roles = "Admin")]
public abstract class ApiBase : ControllerBase
{
    protected long GymId => User.GetGymId();

    protected IActionResult R(object? data, int status = 200) =>
        StatusCode(status, ApiResult.Ok(data, status, HttpContext.TraceIdentifier));
}