using System.Net.Http.Headers;
using System.Security.Claims;
using GymShop.Web.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Caching.Memory;

namespace GymShop.Web.Services;

/// <summary>
/// The login session is an ASP.NET cookie (HttpOnly, SameSite=Lax, Secure when COOKIE_SECURE=true). It holds the user's
/// name/id plus the API's JWT as a claim, so server code (including a Blazor circuit, which has no HttpContext) can attach
/// the token to API calls. Cookies can only be set on a real HTTP response, which is why login/register/logout are
/// static-SSR form posts on the /account page, not circuit event handlers.
/// </summary>
public static class AuthCookie
{
    public const string Scheme = CookieAuthenticationDefaults.AuthenticationScheme;
    public const string CookieName = "gs_session";
    public static readonly TimeSpan Lifetime = TimeSpan.FromDays(7); // same as the API's JWT

    public static Task SignInAsync(HttpContext http, AuthResponse auth)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, auth.User.Id.ToString()),
            new(ClaimTypes.Name, auth.User.DisplayName),
            new(ClaimTypes.Email, auth.User.Email),
            new(ApiClient.TokenClaim, auth.Token),
        };
        var principal = new ClaimsPrincipal(new ClaimsIdentity(claims, Scheme));
        return http.SignInAsync(Scheme, principal, new AuthenticationProperties { IsPersistent = true, ExpiresUtc = DateTimeOffset.UtcNow.Add(Lifetime) });
    }

    public static Task SignOutAsync(HttpContext http) => http.SignOutAsync(Scheme);

    /// <summary>
    /// After /api/admin/reset the users are recreated, so old tokens stop working. Like the Next.js app's /auth/me route,
    /// drop the session when the API says the token is no longer valid. Checked at most every 10 s per token,
    /// and not for static files.
    /// </summary>
    public static async Task ValidateAsync(CookieValidatePrincipalContext ctx)
    {
        var token = ctx.Principal?.FindFirst(ApiClient.TokenClaim)?.Value;
        if (token is null) { await Reject(ctx); return; }
        if (Path.HasExtension(ctx.HttpContext.Request.Path)) return;

        var cache = ctx.HttpContext.RequestServices.GetRequiredService<IMemoryCache>();
        if (cache.TryGetValue(token, out bool valid) && valid) return;

        var factory = ctx.HttpContext.RequestServices.GetRequiredService<IHttpClientFactory>();
        using var req = new HttpRequestMessage(HttpMethod.Get, "/api/auth/me");
        req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        try
        {
            using var res = await factory.CreateClient(Program.ApiHttpClient).SendAsync(req, ctx.HttpContext.RequestAborted);
            if (!res.IsSuccessStatusCode) { await Reject(ctx); return; }
            cache.Set(token, true, TimeSpan.FromSeconds(10));
        }
        catch (HttpRequestException) { /* backend down: keep the session rather than log everyone out */ }
    }

    private static async Task Reject(CookieValidatePrincipalContext ctx)
    {
        ctx.RejectPrincipal();
        await ctx.HttpContext.SignOutAsync(Scheme);
    }
}
