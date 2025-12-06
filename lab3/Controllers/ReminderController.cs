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
[Route("api/reminders")]
public class ReminderController(IReminderService reminderService, IUserService userService) : ControllerBase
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
        if (userId is null) return Unauthorized();

        var result = await reminderService.GetById(id, userId.Value, ct);
        return result.ToActionResult();
    }

    [HttpGet("subscription/{subscriptionId:int}")]
    public async Task<ActionResult> GetBySubscription(int subscriptionId, CancellationToken ct)
    {
        var userId = await GetUserIdByAuth0IdAsync(ct);
        if (userId is null) return Unauthorized();

        var result = await reminderService.GetAllBySubscriptionId(subscriptionId, userId.Value, ct);
        return result.ToActionResult();
    }

    [HttpPost]
    public async Task<ActionResult> Create([FromBody] ReminderDto dto, CancellationToken ct)
    {
        var userId = await GetUserIdByAuth0IdAsync(ct);
        if (userId is null) return Unauthorized();
        
        var model = new Reminder
        {
            SubscriptionId = dto.SubscriptionId,
            ReminderDaysBefore = dto.ReminderDaysBefore,
            IsEnabled = dto.IsEnabled,
            LastSentDate = dto.LastSentDate
        };

        var result = await reminderService.Create(model, userId.Value, ct);
        return result.ToActionResult();
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, [FromBody] ReminderDto dto, CancellationToken ct)
    {
        var userId = await GetUserIdByAuth0IdAsync(ct);
        if (userId is null) return Unauthorized();

        var model = new Reminder
        {
            ReminderId = id,
            SubscriptionId = dto.SubscriptionId,
            ReminderDaysBefore = dto.ReminderDaysBefore,
            IsEnabled = dto.IsEnabled,
            LastSentDate = dto.LastSentDate
        };

        var result = await reminderService.Update(model, userId.Value, ct);
        return result.ToActionResult();
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Delete(int id, CancellationToken ct)
    {
        var userId = await GetUserIdByAuth0IdAsync(ct);
        if (userId is null) return Unauthorized();

        var result = await reminderService.Delete(id, userId.Value, ct);
        return result.ToActionResult();
    }
}