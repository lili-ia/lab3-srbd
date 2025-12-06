using lab3.Common;
using lab3.Dtos;
using lab3.Models;

namespace lab3.Services.Interfaces;

public interface ISubscriptionService
{
    Task<Result<SubscriptionDto>> GetById(int id, int userId, CancellationToken ct);

    Task<Result<List<SubscriptionDto>>> GetAllForUser(int userId, CancellationToken ct);

    Task<Result<SubscriptionDto>> Create(Subscription subscription, CancellationToken ct);

    Task<Result<SubscriptionDto>> Update(Subscription subscription, int userId, CancellationToken ct);

    Task<Result> Delete(int id, int userId, CancellationToken ct);

    Task<Result<Dictionary<string, string?>>> AnalyzeCurrency(string currency, CancellationToken ct);

    Task<Result<int>> GetSubscriptionCount(int userId, CancellationToken ct);

    Task<Result<List<UserSubscriptionRanking>>> GetUserSubscriptionRanking(CancellationToken ct);
}
