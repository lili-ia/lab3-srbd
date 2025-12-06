using lab3.Common;
using lab3.Dtos;
using lab3.Extensions;
using lab3.Models;
using lab3.Persistence;
using lab3.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace lab3.Services;

public class SubscriptionService(
    ApplicationDbContext db,
    ILogger<SubscriptionService> logger,
    IConfiguration configuration)
    : ISubscriptionService
{
    private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")!;

    public async Task<Result<SubscriptionDto>> GetById(int id, int userId, CancellationToken ct)
    {
        var sub = await db.Subscriptions
            .AsNoTracking()
            .Include(s => s.Reminders)
            .Where(s => s.SubscriptionId == id && s.UserId == userId)
            .Select(s => s.ToDto())
            .FirstOrDefaultAsync(ct);
        
        if (sub is null)
            return Result<SubscriptionDto>.FailureResult("Subscription not found.", ErrorType.NotFound);
        
        return Result<SubscriptionDto>.SuccessResult(sub);
    }

    public async Task<Result<List<SubscriptionDto>>> GetAllForUser(int userId, CancellationToken ct)
    {
        var subs = await db.Subscriptions
            .AsNoTracking()
            .Include(s => s.Reminders)
            .Where(s => s.UserId == userId)
            .Select(s => s.ToDto())
            .ToListAsync(ct);

        return Result<List<SubscriptionDto>>.SuccessResult(subs);
    }

    public async Task<Result<SubscriptionDto>> Create(Subscription subscription, CancellationToken ct)
    {
        try
        {
            await db.Subscriptions.AddAsync(subscription, ct);
            await db.SaveChangesAsync(ct);

            return Result<SubscriptionDto>.SuccessResult(subscription.ToDto());
        }
        catch (DbUpdateException ex) when (ex.InnerException is NpgsqlException { SqlState: "23505" })
        {
            return Result<SubscriptionDto>.FailureResult(
                "User already has a subscription with this service name.",
                ErrorType.Conflict);
        }
        catch (DbUpdateException ex) when (ex.InnerException is NpgsqlException { SqlState: "P1001" })
        {
            return Result<SubscriptionDto>.FailureResult(
                "You cannot create subscriptions on weekends.",
                ErrorType.Forbidden);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Database update error.");
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating subscription.");
            return Result<SubscriptionDto>.InternalServerError();
        }

    }

    public async Task<Result<SubscriptionDto>> Update(Subscription subscription, int userId, CancellationToken ct)
    {
        var exists = await db.Subscriptions
            .AnyAsync(s => s.SubscriptionId == subscription.SubscriptionId && s.UserId == userId, ct);

        if (!exists)
            return Result<SubscriptionDto>.FailureResult("Subscription not found or access denied.", ErrorType.NotFound);
        
        try
        {
            db.Subscriptions.Update(subscription);
            await db.SaveChangesAsync(ct);

            return Result<SubscriptionDto>.SuccessResult(subscription.ToDto());
        }
        catch (DbUpdateException ex) 
            when (ex.InnerException is NpgsqlException pgEx 
                  && pgEx.SqlState == "23505" 
                  && pgEx.Message.Contains("unique_subscription_per_user"))
        {
            return Result<SubscriptionDto>.FailureResult(
                "User already has a subscription with this service name.",
                ErrorType.Conflict);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating subscription.");
            return Result<SubscriptionDto>.InternalServerError();
        }
    }

    public async Task<Result> Delete(int id, int userId, CancellationToken ct)
    {
        var rows = await db.Subscriptions
            .Where(s => s.SubscriptionId == id && s.UserId == userId)
            .ExecuteDeleteAsync(ct);

        if (rows == 0)
            return Result.FailureResult("Subscription not found or access denied.", ErrorType.NotFound);

        return Result.NoContentResult();
    }

    public async Task<Result<Dictionary<string, string?>>> AnalyzeCurrency(string currency, CancellationToken ct)
    {
        try
        {
            await using var conn = new NpgsqlConnection(_connectionString);
            await conn.OpenAsync(ct);

            await using var cmd = new NpgsqlCommand("CALL update_currency_leader_info(@currency)", conn);
            cmd.Parameters.AddWithValue("currency", currency);
            await cmd.ExecuteNonQueryAsync(ct);

            await using var selectCmd = new NpgsqlCommand(
                "SELECT leader_user_id, leader_username, last_analysis_date FROM currency_analytics WHERE currency_code = @currency",
                conn);
            selectCmd.Parameters.AddWithValue("currency", currency);

            await using var reader = await selectCmd.ExecuteReaderAsync(ct);
            if (!await reader.ReadAsync(ct))
            {
                return Result<Dictionary<string, string?>>.FailureResult(
                    "No leader found for this currency.",
                    ErrorType.NotFound);
            }
            
            var result = new Dictionary<string, string?>
            {
                { "leaderId", reader["leader_user_id"].ToString() },
                { "leaderName", reader["leader_username"].ToString() },
                { "lastAnalysis", reader["last_analysis_date"].ToString() },
            };
            return Result<Dictionary<string, string?>>.SuccessResult(result);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching  subscription leadership data.");
            return Result<Dictionary<string, string?>>.InternalServerError();
        }
    }

    public async Task<Result<int>> GetSubscriptionCount(int userId, CancellationToken ct)
    {
        try
        {
            await using var conn = new NpgsqlConnection(_connectionString);
            await conn.OpenAsync(ct);

            await using var cmd = new NpgsqlCommand("SELECT get_subscription_count(@userId)", conn);
            cmd.Parameters.AddWithValue("userId", userId);

            var count = (int)(await cmd.ExecuteScalarAsync(ct) ?? 0);
            return Result<int>.SuccessResult(count);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching  subscriptions count.");
            return Result<int>.InternalServerError();
        }
    }
    
    public async Task<Result<List<UserSubscriptionRanking>>> GetUserSubscriptionRanking(CancellationToken ct)
    {
        try
        {
            var list = new List<UserSubscriptionRanking>();
            await using var conn = new NpgsqlConnection(_connectionString);
            await conn.OpenAsync(ct);

            await using var cmd = new NpgsqlCommand("SELECT * FROM get_user_subscription_ranking()", conn);

            await using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                list.Add(new UserSubscriptionRanking
                {
                    UserId = reader.GetInt32(reader.GetOrdinal("user_id")),
                    Username = reader.GetString(reader.GetOrdinal("username")),
                    SubscriptionCount = reader.GetInt32(reader.GetOrdinal("subscription_count")),
                    Rank = reader.GetInt32(reader.GetOrdinal("user_rank"))
                });

            }
            return Result<List<UserSubscriptionRanking>>.SuccessResult(list);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching  subscription ranking count.");
            return Result<List<UserSubscriptionRanking>>.InternalServerError();
        }
    }
}