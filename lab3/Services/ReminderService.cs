
using lab3.Common;
using lab3.Dtos;
using lab3.Extensions;
using lab3.Models;
using lab3.Persistence;
using lab3.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace lab3.Services;

public class ReminderService(ApplicationDbContext db, ILogger<ReminderService> logger) : IReminderService
{
    public async Task<Result<ReminderDto>> GetById(int id, int forUserId, CancellationToken ct)
    {
        var reminder = await db.Reminders
            .AsNoTracking()
            .Where(r => r.ReminderId == id && r.Subscription.UserId == forUserId)
            .Select(r => r.ToDto())
            .FirstOrDefaultAsync(ct);
        
        if (reminder is null)
            return Result<ReminderDto>.FailureResult("Reminder not found.", ErrorType.NotFound);
        
        return Result<ReminderDto>.SuccessResult(reminder);
    }

    public async Task<Result<List<ReminderDto>>> GetAllBySubscriptionId(int subscriptionId, int forUserId, CancellationToken ct)
    {
        var reminders =  await  db.Reminders
            .AsNoTracking()
            .Where(r => r.SubscriptionId == subscriptionId && r.Subscription.UserId == forUserId)
            .Select(r => r.ToDto())
            .ToListAsync(ct);
        
        return Result<List<ReminderDto>>.SuccessResult(reminders);
    }

    public async Task<Result<ReminderDto>> Create(Reminder reminder, int forUserId, CancellationToken ct)
    {
        var allowed = await db.Subscriptions
            .AnyAsync(s => s.SubscriptionId == reminder.SubscriptionId &&
                           s.UserId == forUserId, ct);

        if (!allowed)
            return Result<ReminderDto>.FailureResult(
                "You are not allowed to create a reminder to this subscription.", 
                ErrorType.Forbidden);

        try
        {
            await db.Reminders.AddAsync(reminder, ct);
            await db.SaveChangesAsync(ct);

            var dto = reminder.ToDto();
            return Result<ReminderDto>.SuccessResult(dto);
        }
        catch (DbUpdateException ex) when (ex.InnerException is NpgsqlException { SqlState: "23505" })
        {
            return Result<ReminderDto>.FailureResult(
                "You already have a similar reminder for this subscription.",
                ErrorType.Forbidden);
        }
        catch (DbUpdateException ex) when (ex.InnerException is NpgsqlException { SqlState: "P0001" })
        {
            return Result<ReminderDto>.FailureResult(
                "You can not add more than 3 reminders to subscription.",
                ErrorType.Forbidden);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred: {Message}", ex.Message);
            return Result<ReminderDto>.InternalServerError();
        }
    }

    public async Task<Result<ReminderDto>> Update(Reminder reminder, int forUserId, CancellationToken ct)
    {
        var allowed = await db.Reminders
            .AnyAsync(r => r.ReminderId == reminder.ReminderId &&
                           r.Subscription.UserId == forUserId, ct);

        if (!allowed)
            return Result<ReminderDto>.FailureResult(
                "You are not allowed to update a reminder to this subscription.", 
                ErrorType.Forbidden);
        
        try
        {
            db.Reminders.Update(reminder);
            await db.SaveChangesAsync(ct);
            
            var dto = reminder.ToDto();
            return Result<ReminderDto>.SuccessResult(dto);
        }
        catch (DbUpdateException ex) when (ex.InnerException is NpgsqlException { SqlState: "23505" })
        {
            return Result<ReminderDto>.FailureResult(
                "You already have a similar reminder for this subscription.",
                ErrorType.Forbidden);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred: {Message}", ex.Message);
            return Result<ReminderDto>.InternalServerError();
        }
    }

    public async Task<Result> Delete(int id, int forUserId, CancellationToken ct)
    {
        var allowed = await db.Reminders
            .AnyAsync(r => r.ReminderId == id &&
                           r.Subscription.UserId == forUserId, ct);

        if (!allowed)
            return Result.FailureResult(
                "You are not allowed to delete a reminder to this subscription.", 
                ErrorType.Forbidden);
        
        try
        {
            var rowsAffected = await db.Reminders
                .Where(r => r.ReminderId == id)
                .ExecuteDeleteAsync(ct);

            if (rowsAffected == 0)
                return Result.FailureResult("Reminder not found.", ErrorType.NotFound);

            return Result.NoContentResult();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred: {Message}", ex.Message);
            return Result.InternalServerError();
        }
    }
}

