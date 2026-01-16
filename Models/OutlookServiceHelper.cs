using GmailOAuth2._0.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

public class OutlookServiceHelper
{
    private readonly HttpClient _httpClient;

    public OutlookServiceHelper(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    private async Task<string> GetAccessTokenAsync(HttpContext context)
    {
        if (!context.Request.Cookies.TryGetValue("UserInfo", out string userInfoJson) || string.IsNullOrEmpty(userInfoJson))
        {
            throw new Exception("No hay información de usuario almacenada. Inicia sesión nuevamente.");
        }

        var userInfo = JsonSerializer.Deserialize<MailResponseDTO>(userInfoJson);

        if (userInfo == null || string.IsNullOrEmpty(userInfo.AccessToken))
        {
            throw new Exception("No se encontró un token válido en la cookie.");
        }

        return userInfo.AccessToken;
    }

    public async Task<bool> SendEmailAsync(HttpContext context, string to, string from, string subject, string body)
    {
        try
        {
            string accessToken = await GetAccessTokenAsync(context);

            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            var emailContent = new
            {
                message = new
                {
                    subject = subject,
                    body = new
                    {
                        contentType = "Text",
                        content = body
                    },
                    toRecipients = new[]
                    {
                        new { emailAddress = new { address = to } }
                    }
                }
            };

            var jsonContent = new StringContent(JsonSerializer.Serialize(emailContent), Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("https://graph.microsoft.com/v1.0/me/sendMail", jsonContent);

            if (!response.IsSuccessStatusCode)
            {
                throw new Exception($"Error enviando correo: {response.ReasonPhrase}");
            }

            Console.WriteLine("✅ Correo enviado con éxito a través de Outlook.");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Error enviando el correo: {ex.Message}");
            return false;
        }
    }
}