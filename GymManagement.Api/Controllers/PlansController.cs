using GymManagement.Application;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Api.Controllers;

[Route("api/v1/plans")]
public class PlansController(PlanService svc) : ApiBase
{
    [HttpGet]
    public async Task<IActionResult> List() => R(await svc.ListAsync());

    [HttpPost]
    public async Task<IActionResult> Create(PlanRequest r) => R(await svc.CreateAsync(r), 201);

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, PlanRequest r) => R(await svc.UpdateAsync(id, r));

    [HttpPut("{id:long}/active")]
    public async Task<IActionResult> SetActive(long id, SetActiveRequest r) =>
        R(await svc.SetActiveAsync(id, r.IsActive));
}