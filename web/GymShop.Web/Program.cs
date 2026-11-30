using GymShop.Web.Components;
using GymShop.Web.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

builder.Services.AddRazorComponents().AddInteractiveServerComponents();

// --- The C# API (same one the Next.js app used). The browser never talks to it: this server does, with the user's JWT. ---
builder.Services.AddHttpClient(Program.ApiHttpClient, c =>
{
    c.BaseAddress = new Uri(config["API_URL"] ?? "http://localhost:5081");
    c.Timeout = TimeSpan.FromMinutes(2); // the chatbot streams for a while
});
builder.Services.AddScoped(sp => new ApiClient(
    sp.GetRequiredService<IHttpClientFactory>().CreateClient(Program.ApiHttpClient),
    sp.GetRequiredService<AuthenticationStateProvider>()));
builder.Services.AddScoped<CartState>(); // one per circuit
builder.Services.AddMemoryCache();

// --- Login session: HttpOnly cookie that carries the API's JWT (see AuthCookie) ---
builder.Services.AddAuthentication(AuthCookie.Scheme)
    .AddCookie(o =>
    {
        o.Cookie.Name = AuthCookie.CookieName;
        o.Cookie.HttpOnly = true;
        o.Cookie.SameSite = SameSiteMode.Lax;
        // Set COOKIE_SECURE=true when serving over HTTPS.
        o.Cookie.SecurePolicy = config.GetValue("COOKIE_SECURE", false) ? CookieSecurePolicy.Always : CookieSecurePolicy.SameAsRequest;
        o.ExpireTimeSpan = AuthCookie.Lifetime;
        o.LoginPath = "/account";
        o.Events.OnValidatePrincipal = AuthCookie.ValidateAsync;
        // This is a browser app, not an API: never answer with a redirect/401 from inside a circuit negotiation.
    });
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

var app = builder.Build();

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapProductImage();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

app.Run();

public partial class Program
{
    public const string ApiHttpClient = "api";
}
