using System.Security.Claims;
using lab3.Common;
using lab3.Dtos;
using lab3.Models;
using lab3.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace lab3.Controllers;

[ApiController]
[Authorize]
[Route("api/subscriptions")]
public class SubscriptionController(ISubscriptionService service, IUserService userService) : ControllerBase
{
    private async Task<int?> GetUserIdByAuth0IdAsync(CancellationToken ct)
    {
        var auth0Id = User.FindFirstValue("sub");
        if (auth0Id is null) return null;

        return await userService.GetIdByAuth0Id(auth0Id, ct);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult> GetById(int id, CancellationToken ct)
    {
        var userId = await GetUserIdByAuth0IdAsync(ct);
        if (userId == null) return Unauthorized();

        var result = await service.GetById(id, userId.Value, ct);
        return result.ToActionResult();
    }

    [HttpGet]
    public async Task<ActionResult> GetAllForCurrentUser(CancellationToken ct)
    {
        var userId = await GetUserIdByAuth0IdAsync(ct);
        if (userId == null) return Unauthorized();

        var result = await service.GetAllForUser(userId.Value, ct);
        return result.ToActionResult();
    }

    [HttpPost]
    public async Task<ActionResult> Create([FromBody] SubscriptionDto dto, CancellationToken ct)
    {
        var userId = await GetUserIdByAuth0IdAsync(ct);
        if (userId == null) return Unauthorized();

        var model = new Subscription
        {
            UserId = userId.Value,
            ServiceName = dto.ServiceName,
            Cost = dto.Cost,
            Currency = dto.Currency,
            BillingCycle = dto.BillingCycle.ToLower(),
            StartDate = DateTime.SpecifyKind(dto.StartDate, DateTimeKind.Utc),
            NextRenewalDate = DateTime.SpecifyKind(dto.NextRenewalDate, DateTimeKind.Utc),
            IsActive = dto.IsActive,
            Notes = dto.Notes
        };

        var result = await service.Create(model, ct);
        return result.ToActionResult();
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, [FromBody] SubscriptionDto dto, CancellationToken ct)
    {
        var userId = await GetUserIdByAuth0IdAsync(ct);
        if (userId == null) return Unauthorized();

        var model = new Subscription
        {
            SubscriptionId = id,
            UserId = userId.Value,
            ServiceName = dto.ServiceName,
            Cost = dto.Cost,
            Currency = dto.Currency,
            BillingCycle = dto.BillingCycle.ToLower(),
            StartDate = DateTime.SpecifyKind(dto.StartDate, DateTimeKind.Utc),
            NextRenewalDate = DateTime.SpecifyKind(dto.NextRenewalDate, DateTimeKind.Utc),
            IsActive = dto.IsActive,
            Notes = dto.Notes
        };

        var result = await service.Update(model, userId.Value, ct);
        return result.ToActionResult();
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id, CancellationToken ct)
    {
        var userId = await GetUserIdByAuth0IdAsync(ct);
        if (userId == null) return Unauthorized();

        var result = await service.Delete(id, userId.Value, ct);
        return result.ToActionResult();
    }
    
    [HttpGet("analyze-currency")]
    public async Task<IActionResult> AnalyzeCurrency([FromQuery] string currency, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(currency))
            return BadRequest("Currency is required.");

        var currencyCode = currency.ToUpper();

        var result = await service.AnalyzeCurrency(currencyCode, ct);
        return result.ToActionResult();
    }
    
    [HttpGet("summary")]
    public async Task<IActionResult> GetSubscriptionCount(CancellationToken ct)
    {
        var userId = await GetUserIdByAuth0IdAsync(ct);
        if (userId == null) return Unauthorized();
        
        var result = await service.GetSubscriptionCount(userId.Value, CancellationToken.None);
        return result.ToActionResult();
    }
    
    [HttpGet("ranking")]
    public async Task<IActionResult> GetSubscriptionRanking()
    {
        var result = await service.GetUserSubscriptionRanking(CancellationToken.None);
        return result.ToActionResult();
    }
}