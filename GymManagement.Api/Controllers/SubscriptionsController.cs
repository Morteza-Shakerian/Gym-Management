using GymManagement.Application;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Api.Controllers;

[Route("api/v1/subscriptions")]
public class SubscriptionsController(SubscriptionService svc) : ApiBase
{
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] long? memberId) => R(await svc.ListAsync(GymId, memberId));

    [HttpPost]
    public async Task<IActionResult> Create(CreateSubscriptionRequest r) => R(await svc.CreateAsync(GymId, r), 201);

    [HttpPost("{id:long}/cancel")]
    public async Task<IActionResult> Cancel(long id) => R(await svc.CancelAsync(GymId, id));
}