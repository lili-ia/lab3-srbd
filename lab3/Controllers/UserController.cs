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
[Route("api/users")]
public class UserController(IUserService service) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult> Login([FromBody] LoginUserRequest req, CancellationToken ct)
    {
        var auth0Id = User.FindFirstValue("sub");

        if (auth0Id is null)
            return Unauthorized();
        
        var user = new User
        {
            Auth0Id = auth0Id,
            Username = req.Username,
            Email = req.Email,
        };

        var result = await service.Create(user, ct);

        return result.ErrorType == ErrorType.Conflict ? NoContent() : result.ToActionResult();
    }

    [HttpDelete]
    public async Task<ActionResult> Delete(CancellationToken ct)
    {
        var auth0Id = User.FindFirstValue("sub");

        if (auth0Id is null)
            return Unauthorized();
        
        var result = await service.Delete(auth0Id, ct);
        return result.ToActionResult();
    }
}