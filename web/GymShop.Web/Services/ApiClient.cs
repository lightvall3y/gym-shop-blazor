using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using GymShop.Web.Models;
using Microsoft.AspNetCore.Components.Authorization;

namespace GymShop.Web.Services;

/// <summary>An error response from the C# API (its body is <c>{ "error": "..." }</c>), or 502 if it can't be reached.</summary>
public class ApiException(string message, int status) : Exception(message)
{
    public int Status { get; } = status;
}

/// <summary>
/// Typed client for the C# API. Replaces the Next.js proxy: this code runs on the server (in the Blazor circuit or in a
/// static SSR request), reads the JWT from the signed-in user's cookie principal and sends it as a Bearer header.
/// The browser never talks to the API and never sees the token.
/// </summary>
public class ApiClient(HttpClient http, AuthenticationStateProvider auth)
{
    public const string TokenClaim = "access_token";
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    // ---------- Catalog ----------
    /// <param name="query">Already-encoded query string without the leading '?', e.g. "page=2&amp;category=shoes".</param>
    public Task<Paged<ProductSummary>> GetProductsAsync(string query) => GetAsync<Paged<ProductSummary>>($"/api/products?{query}");
    public Task<List<Category>> GetCategoriesAsync() => GetAsync<List<Category>>("/api/categories");

    /// <summary>Returns null when the product doesn't exist.</summary>
    public async Task<ProductDetail?> GetProductAsync(string slug)
    {
        try { return await GetAsync<ProductDetail>($"/api/products/{Uri.EscapeDataString(slug)}"); }
        catch (ApiException e) when (e.Status == 404) { return null; }
    }

    // ---------- Auth ----------
    public Task<AuthResponse> LoginAsync(string email, string password) => SendAsync<AuthResponse>(HttpMethod.Post, "/api/auth/login", new LoginRequest(email, password), withToken: false);
    public Task<AuthResponse> RegisterAsync(string displayName, string email, string password) => SendAsync<AuthResponse>(HttpMethod.Post, "/api/auth/register", new RegisterRequest(email, password, displayName), withToken: false);

    // ---------- Cart ----------
    public Task<Cart> GetCartAsync() => GetAsync<Cart>("/api/cart");
    /// <summary>Anonymous price check for the guest (localStorage) cart.</summary>
    public Task<Cart> QuoteAsync(List<CartItemInput> items) => SendAsync<Cart>(HttpMethod.Post, "/api/cart/quote", new CartItemsRequest(items), withToken: false);
    public Task<Cart> AddCartItemAsync(Guid variantId, int quantity) => SendAsync<Cart>(HttpMethod.Post, "/api/cart/items", new CartItemInput(variantId, quantity));
    public Task<Cart> SetCartQuantityAsync(Guid variantId, int quantity) => SendAsync<Cart>(HttpMethod.Patch, $"/api/cart/items/{variantId}", new QuantityRequest(quantity));
    public Task<Cart> MergeCartAsync(List<CartItemInput> items) => SendAsync<Cart>(HttpMethod.Post, "/api/cart/merge", new CartItemsRequest(items));

    // ---------- Orders ----------
    public Task<List<Order>> GetOrdersAsync() => GetAsync<List<Order>>("/api/orders");
    public Task<Order> PlaceOrderAsync(Shipping shipping) => SendAsync<Order>(HttpMethod.Post, "/api/orders", new PlaceOrderRequest(shipping));
    public Task<Order> CancelOrderAsync(Guid orderId) => SendAsync<Order>(HttpMethod.Post, $"/api/orders/{orderId}/cancel", new { });

    // ---------- Chat (SSE) ----------
    /// <summary>
    /// Streams the chatbot's server-sent events. The JWT (if any) unlocks the order tools.
    /// Yields <see cref="ChatEvent"/>s until the stream ends; throws <see cref="ApiException"/> for non-2xx replies (400 etc.).
    /// </summary>
    public async IAsyncEnumerable<ChatEvent> ChatAsync(Guid? sessionId, string message, [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken ct = default)
    {
        using var req = await BuildAsync(HttpMethod.Post, "/api/chat", new ChatRequest(sessionId, message), withToken: true);
        HttpResponseMessage res;
        try { res = await http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct); }
        catch (HttpRequestException) { throw new ApiException("Backend unavailable.", 502); }
        using (res)
        {
            if (!res.IsSuccessStatusCode) throw await ToExceptionAsync(res);
            await using var stream = await res.Content.ReadAsStreamAsync(ct);
            using var reader = new StreamReader(stream);
            while (await reader.ReadLineAsync(ct) is { } line)
            {
                if (!line.StartsWith("data:")) continue; // frames are "data: {json}" separated by a blank line
                var evt = JsonSerializer.Deserialize<ChatEvent>(line[5..].Trim(), Json);
                if (evt is not null) yield return evt;
            }
        }
    }

    // ---------- Plumbing ----------
    public Task<T> GetAsync<T>(string path) => SendAsync<T>(HttpMethod.Get, path, null);

    private async Task<T> SendAsync<T>(HttpMethod method, string path, object? body, bool withToken = true)
    {
        using var req = await BuildAsync(method, path, body, withToken);
        HttpResponseMessage res;
        try { res = await http.SendAsync(req); }
        catch (HttpRequestException) { throw new ApiException("Backend unavailable.", 502); }
        using (res)
        {
            if (!res.IsSuccessStatusCode) throw await ToExceptionAsync(res);
            return (await res.Content.ReadFromJsonAsync<T>(Json))!;
        }
    }

    private async Task<HttpRequestMessage> BuildAsync(HttpMethod method, string path, object? body, bool withToken)
    {
        var req = new HttpRequestMessage(method, path);
        if (body is not null) req.Content = JsonContent.Create(body, options: Json);
        if (withToken && await GetTokenAsync() is { } token) req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return req;
    }

    private async Task<string?> GetTokenAsync() =>
        (await auth.GetAuthenticationStateAsync()).User.FindFirst(TokenClaim)?.Value;

    private static async Task<ApiException> ToExceptionAsync(HttpResponseMessage res)
    {
        string? message = null;
        try { message = (await res.Content.ReadFromJsonAsync<JsonElement>(Json)).GetProperty("error").GetString(); }
        catch { /* not a JSON error body */ }
        return new ApiException(message ?? $"Request failed ({(int)res.StatusCode}).", (int)res.StatusCode);
    }
}
