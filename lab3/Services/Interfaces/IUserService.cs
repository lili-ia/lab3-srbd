using lab3.Common;
using lab3.Models;

namespace lab3.Services.Interfaces;

public interface IUserService
{
    Task<Result<User>> Create(User user, CancellationToken ct);
    
    Task<Result> Delete(string auth0Id, CancellationToken ct);

    Task<int?> GetIdByAuth0Id(string auth0Id, CancellationToken ct);
}