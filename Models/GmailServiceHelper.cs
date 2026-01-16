using GmailOAuth2._0.Models;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Gmail.v1;
using Google.Apis.Gmail.v1.Data;
using Google.Apis.Services;
using Google.Apis.Util.Store;
using Microsoft.AspNetCore.Authentication;
using MimeKit;
using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

public class GmailServiceHelper
{
    public GmailServiceHelper(){}

    private async Task<GmailService> GetGmailServiceAsync(HttpContext context)
    {

        if (!context.Request.Cookies.TryGetValue("UserInfo", out string userInfoJson) || string.IsNullOrEmpty(userInfoJson))
        {
            throw new Exception("No hay información de usuario almacenada. Inicia sesión nuevamente.");
        }

        var userInfo = System.Text.Json.JsonSerializer.Deserialize<MailResponseDTO>(userInfoJson);

        if (userInfo == null || string.IsNullOrEmpty(userInfo.AccessToken))
        {
            throw new Exception("No se encontró un token válido en la cookie.");
        }

        var credential = GoogleCredential
            .FromAccessToken(userInfo.AccessToken)
            .CreateScoped(new[]
            {
                "https://www.googleapis.com/auth/gmail.send"
            });

       return new GmailService(new BaseClientService.Initializer
        {
            HttpClientInitializer = credential,
            ApplicationName = "Gmail API .NET Core"
        });
    }

    private Message CreateEmail(string to, string from, string subject, string bodyText)
    {
        var emailMessage = new MimeMessage();
        emailMessage.From.Add(new MailboxAddress("", from));
        emailMessage.To.Add(new MailboxAddress("", to));
        emailMessage.Subject = subject;
        emailMessage.Body = new TextPart("plain") { Text = bodyText };

        using (var memoryStream = new MemoryStream())
        {
            emailMessage.WriteTo(memoryStream);
            var rawMessage = Convert.ToBase64String(memoryStream.ToArray())
                .Replace('+', '-')
                .Replace('/', '_')
                .Replace("=", "");

            return new Message { Raw = rawMessage };
        }
    }

    public async Task<bool> SendEmailAsync(HttpContext context, string to, string from, string subject, string bodyText)
    {
        try
        {
            var service = await GetGmailServiceAsync(context);
            var emailMessage = CreateEmail(to, from, subject, bodyText);

            var request = service.Users.Messages.Send(emailMessage, "me");
            var response = await request.ExecuteAsync();

            Console.WriteLine("Email enviado con éxito. ID del mensaje: " + response.Id);
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error enviando el email: " + ex.Message);
            return false;
        }
    }
}