using lab3.Common;
using lab3.Dtos;
using lab3.Models;

namespace lab3.Services.Interfaces;

public interface IReminderService
{
    Task<Result<ReminderDto>> GetById(int id, int forUserId, CancellationToken ct);

    Task<Result<List<ReminderDto>>> GetAllBySubscriptionId(int subscriptionId, int forUserId, CancellationToken ct);
    
    Task<Result<ReminderDto>> Create(Reminder reminder, int forUserId, CancellationToken ct);
    
    Task<Result<ReminderDto>> Update(Reminder reminder, int forUserId, CancellationToken ct);
    
    Task<Result> Delete(int id, int forUserId, CancellationToken ct);
}