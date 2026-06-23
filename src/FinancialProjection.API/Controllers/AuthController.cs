using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinancialProjection.API.Data;
using FinancialProjection.API.DTOs;
using FinancialProjection.API.Models;
using FinancialProjection.API.Services;

namespace FinancialProjection.API.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController(AppDbContext db, TokenService tokenService, IConfiguration config) : ControllerBase
{
    [HttpGet("google")]
    public IActionResult LoginWithGoogle()
    {
        var properties = new AuthenticationProperties { RedirectUri = "/api/v1/auth/callback" };
        return Challenge(properties, GoogleDefaults.AuthenticationScheme);
    }

    [HttpGet("callback")]
    public async Task<IActionResult> Callback()
    {
        var result = await HttpContext.AuthenticateAsync("ExternalCookie");
        if (!result.Succeeded)
            return BadRequest($"Google authentication failed: {result.Failure?.Message ?? result.Failure?.GetType().Name ?? "no cookie"}");

        var googleId = result.Principal!.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var email = result.Principal.FindFirstValue(ClaimTypes.Email)!;
        var displayName = result.Principal.FindFirstValue(ClaimTypes.Name);

        var user = await db.Users.FirstOrDefaultAsync(u => u.GoogleId == googleId);
        if (user is null)
        {
            user = new ApplicationUser
            {
                Email = email,
                DisplayName = displayName,
                GoogleId = googleId,
                CreatedAt = DateTime.UtcNow
            };
            db.Users.Add(user);
        }
        else
        {
            user.Email = email;
            user.DisplayName = displayName;
        }

        await db.SaveChangesAsync();

        var token = tokenService.GenerateToken(user);
        var frontendUrl = config["Cors:AllowedOrigins:0"] ?? "http://localhost:5173";
        return Redirect($"{frontendUrl}/callback?token={Uri.EscapeDataString(token)}");
    }

    [HttpPost("logout")]
    public IActionResult Logout() => Ok(new { message = "Logged out — clear your token client-side." });

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> Me()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)
                  ?? User.FindFirstValue("sub");
        if (userId is null) return Unauthorized();

        var user = await db.Users.FindAsync(userId);
        if (user is null) return Unauthorized();

        return Ok(new UserDto(user.Id, user.Email, user.DisplayName));
    }
}
