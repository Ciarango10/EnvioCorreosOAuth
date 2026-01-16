using GmailOAuth2._0.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;

[Route("email")]
[ApiController]
public class EmailController : ControllerBase
{
    private readonly GmailServiceHelper _gmailService;
    private readonly OutlookServiceHelper _outlookService;

    public EmailController(GmailServiceHelper gmailService, OutlookServiceHelper outlookService)
    {
        _gmailService = gmailService;
        _outlookService = outlookService;
    }

    [HttpGet("getUserEmail")]
    public IActionResult GetUserEmail()
    {
        if (!Request.Cookies.TryGetValue("UserInfo", out string userInfoJson))
            return Unauthorized("Usuario no autenticado.");

        var userInfo = JsonSerializer.Deserialize<MailResponseDTO>(userInfoJson);

        if (userInfo == null || string.IsNullOrEmpty(userInfo.Email))
            return Unauthorized("No se encontró el email del usuario.");

        return Ok(new { email = userInfo.Email });
    }

    [HttpPost("send")]
    public async Task<IActionResult> SendEmail([FromBody] EmailRequest request)
    {
        if (!Request.Cookies.TryGetValue("UserInfo", out string userInfoJson))
            return Unauthorized("No hay información de usuario en las cookies.");

        var userInfo = JsonSerializer.Deserialize<MailResponseDTO>(userInfoJson);

        if (string.IsNullOrEmpty(userInfo?.AccessToken))
            return Unauthorized("No se encontró un token válido.");

        string from = userInfo.Email;
        string to = request.To;  
        string subject = request.Subject;
        string body = request.Body;

        bool success = await _gmailService.SendEmailAsync(HttpContext, to, from, subject, body);

        return success ? Ok("✅ Correo enviado con éxito.") : BadRequest("❌ Error al enviar el correo.");
    }

    [HttpPost("send-outlook")]
    public async Task<IActionResult> SendOutlookEmail([FromBody] EmailRequest request)
    {
        if (!Request.Cookies.TryGetValue("UserInfo", out string userInfoJson))
            return Unauthorized("No hay información de usuario en las cookies.");

        var userInfo = JsonSerializer.Deserialize<MailResponseDTO>(userInfoJson);

        if (string.IsNullOrEmpty(userInfo?.AccessToken))
            return Unauthorized("No se encontró un token válido.");

        string from = userInfo.Email;
        string to = request.To;
        string subject = request.Subject;
        string body = request.Body;

        bool success = await _outlookService.SendEmailAsync(HttpContext, to, from, subject, body);

        return success ? Ok("✅ Correo enviado con éxito desde Outlook.") : BadRequest("❌ Error al enviar el correo.");
    }
}