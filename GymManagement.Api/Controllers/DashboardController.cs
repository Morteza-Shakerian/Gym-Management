using GymManagement.Application;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Api.Controllers;

[Route("api/v1/dashboard")]
public class DashboardController(DashboardService svc) : ApiBase
{
    [HttpGet]
    public async Task<IActionResult> Get() => R(await svc.GetAsync(GymId));
}