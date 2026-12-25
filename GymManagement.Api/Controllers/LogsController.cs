using GymManagement.Application;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Api.Controllers;

[Route("api/v1/logs")]
public class LogsController(IAppLogger log) : ApiBase
{
    [HttpGet]
    public async Task<IActionResult> Recent([FromQuery] int take = 100) =>
        R(await log.RecentAsync(Math.Clamp(take, 1, 500)));
}