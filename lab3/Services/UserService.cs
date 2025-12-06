using lab3.Common;
using lab3.Models;
using lab3.Persistence;
using lab3.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace lab3.Services;

public class UserService(ApplicationDbContext context, ILogger<UserService> logger) : IUserService
{
    public async Task<Result<User>> Create(User user, CancellationToken ct)
    {
        try
        {
            await context.Users.AddAsync(user, ct);
            await context.SaveChangesAsync(ct);

            return Result<User>.SuccessResult(user);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException pgEx && pgEx.SqlState == "23505")
        {
            var error = pgEx.ConstraintName switch
            {
                "users_username_key" => "Username already exists.",
                "users_email_key" => "Email already exists.",
                _ => "User already exists (unique constraint violated)."
            };

            return Result<User>.FailureResult(error, ErrorType.Conflict);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred: {Message}", ex.Message);
            return Result<User>.InternalServerError();
        }
    }

    public async Task<Result> Delete(string auth0Id, CancellationToken ct)
    {
        var rows = await context.Users
            .Where(u => u.Auth0Id == auth0Id)
            .Where(u => u.Auth0Id == auth0Id)
            .ExecuteDeleteAsync(ct);

        if (rows == 0)
            return Result.FailureResult("User not found.", ErrorType.NotFound);

        return Result.NoContentResult();
    }

    public async Task<int?> GetIdByAuth0Id(string auth0Id, CancellationToken ct)
    {
        return await context.Users
            .AsNoTracking()
            .Where(u => u.Auth0Id == auth0Id)
            .Select(u => u.UserId)
            .FirstOrDefaultAsync(ct);
    }
}