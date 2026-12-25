using GymManagement.Application;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Api.Controllers;

[Route("api/v1/members")]
public class MembersController(MemberService svc) : ApiBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? search) => R(await svc.ListAsync(GymId, search));

    [HttpGet("{id:long}")]
    public async Task<IActionResult> Get(long id) => R(await svc.GetAsync(GymId, id));

    [HttpPost]
    public async Task<IActionResult> Create(MemberRequest r) => R(await svc.CreateAsync(GymId, r), 201);

    [HttpPut("{id:long}")]
    public async Task<IActionResult> Update(long id, MemberRequest r) => R(await svc.UpdateAsync(GymId, id, r));

    [HttpPut("{id:long}/active")]
    public async Task<IActionResult> SetActive(long id, SetActiveRequest r) =>
        R(await svc.SetActiveAsync(GymId, id, r.IsActive));
}