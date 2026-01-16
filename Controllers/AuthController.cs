using Google.Apis.Auth.AspNetCore3;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using GmailOAuth2._0.Models;
using System.Security.Claims;
using System.Text.Json;

[Route("auth")]
[ApiController]
public class AuthController : Controller
{
    [HttpGet("login")]
    public async Task Login()
    {
        await HttpContext.ChallengeAsync(GoogleOpenIdConnectDefaults.AuthenticationScheme,
            new AuthenticationProperties { RedirectUri = "/auth/getInfo" });
    }

    [HttpGet("login-microsoft")]
    public async Task LoginMicrosoft()
    {
        await HttpContext.ChallengeAsync("Microsoft", new AuthenticationProperties { RedirectUri = "/auth/getInfo" });
    }

    [HttpGet("getInfo")]
    public async Task<IActionResult> GetInfo()
    {
        var googleAuthResult = await HttpContext.AuthenticateAsync(GoogleOpenIdConnectDefaults.AuthenticationScheme);
        var microsoftAuthResult = await HttpContext.AuthenticateAsync("Microsoft");

        ClaimsPrincipal? userPrincipal = null;
        string? token = null;

        if (googleAuthResult.Succeeded && googleAuthResult.Principal != null)
        {
            userPrincipal = googleAuthResult.Principal;
            token = await HttpContext.GetTokenAsync(GoogleOpenIdConnectDefaults.AuthenticationScheme, "access_token");
        }
        else if (microsoftAuthResult.Succeeded && microsoftAuthResult.Principal != null)
        {
            userPrincipal = microsoftAuthResult.Principal;
            token = await HttpContext.GetTokenAsync("Microsoft", "access_token");
        }

        if (userPrincipal == null || string.IsNullOrEmpty(token))
        {
            return Unauthorized("Error en la autenticación.");
        }

        var userEmail = userPrincipal.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;
        var userName = userPrincipal.Claims.FirstOrDefault(c => c.Type == "name")?.Value
            ?? $"{userPrincipal.FindFirst(ClaimTypes.GivenName)?.Value} {userPrincipal.FindFirst(ClaimTypes.Surname)?.Value}";

        if (string.IsNullOrEmpty(userEmail))
        {
            return BadRequest("No se pudo obtener el email del usuario.");
        }

        var userDto = new MailResponseDTO
        {
            AccessToken = token,
            Email = userEmail,
            Name = userName ?? "Usuario desconocido"
        };

        string userJson = JsonSerializer.Serialize(userDto);

        // Guardar en una cookie segura
        Response.Cookies.Append("UserInfo", userJson, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = DateTimeOffset.UtcNow.AddYears(1)
        });

        return Redirect("/");
    }

    [HttpGet("logout")]
    public async Task Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        Response.Cookies.Delete("UserInfo");
        Response.Redirect("/");
    }
}