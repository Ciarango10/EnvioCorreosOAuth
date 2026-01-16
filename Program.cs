using Google.Apis.Auth.AspNetCore3;
using Google.Apis.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Collections.Generic;
using System.Threading.Tasks;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddAuthentication(o =>
{
    o.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
    o.DefaultChallengeScheme = GoogleOpenIdConnectDefaults.AuthenticationScheme;
})
.AddCookie()
.AddGoogleOpenIdConnect(options =>
{
    options.ClientId = "936096638973-o5n3dp9brrll9jjkuvoqq377i1rbo58m.apps.googleusercontent.com";
    options.ClientSecret = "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";
    options.SaveTokens = true;
    options.Scope.Add("https://www.googleapis.com/auth/gmail.send");
})
.AddOpenIdConnect("Microsoft", options =>
{
    options.Authority = "https://login.microsoftonline.com/common/v2.0";
    options.Events.OnRedirectToIdentityProvider = context =>
    {
        context.ProtocolMessage.Prompt = "select_account";
        return Task.CompletedTask;
    };
    options.ClientId = "75e334ca-0e22-4adb-b7a3-729f9b627344";
    options.ClientSecret = "RgL8Q~MR2p.PHlzIjtUKZxIf.Z~TXz0U.wQjZcN9";
    options.CallbackPath = "/signin-microsoft";
    options.ResponseType = "code";
    options.SaveTokens = true;
    options.Scope.Add("openid");
    options.Scope.Add("profile");
    options.Scope.Add("email");
    options.Scope.Add("https://graph.microsoft.com/Mail.Send");
    options.Scope.Add("https://graph.microsoft.com/Mail.Read");
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidAudiences = new[] { "75e334ca-0e22-4adb-b7a3-729f9b627344" },
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true
    };
});

builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<GmailServiceHelper>();
builder.Services.AddHttpClient<OutlookServiceHelper>();  
builder.Services.AddHttpContextAccessor();

var app = builder.Build();

app.UseStaticFiles();
app.MapControllers();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Email}/{id?}");

app.Run();