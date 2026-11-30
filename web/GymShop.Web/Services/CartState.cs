using System.Text.Json;
using GymShop.Web.Models;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;

namespace GymShop.Web.Services;

/// <summary>
/// Port of cart-provider.tsx. One instance per Blazor circuit (scoped), shared by the header, product pages and cart page.
/// Signed-in users have a server-side cart. Guests keep a list in localStorage that is priced by the anonymous
/// /cart/quote endpoint, then merged into the server cart on login (the next circuit's first load).
/// Components subscribe to <see cref="Changed"/> and must call <c>InvokeAsync(StateHasChanged)</c> in the handler.
/// </summary>
public class CartState(ApiClient api, AuthenticationStateProvider auth, IJSRuntime js)
{
    private const string LsKey = "gs_cart";
    public const int MaxPerLine = 10;
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private Task? _init;

    public Cart Cart { get; private set; } = Cart.Empty;
    /// <summary>False until the first load finished (localStorage can only be read once the circuit is connected).</summary>
    public bool Loaded { get; private set; }
    public event Action? Changed;

    /// <summary>Loads the cart once. Call from OnAfterRenderAsync or an event handler (needs JS interop). Safe to call repeatedly.</summary>
    public Task EnsureLoadedAsync() => _init ??= LoadAsync();

    public async Task RefreshAsync()
    {
        try
        {
            Cart = await IsSignedInAsync()
                ? await api.GetCartAsync()
                : await QuoteGuestAsync(await ReadLocalAsync());
        }
        catch { Cart = Cart.Empty; }
        Loaded = true;
        Changed?.Invoke();
    }

    /// <summary>Resolves to an error message, or null on success.</summary>
    public async Task<string?> AddAsync(Guid variantId, int quantity = 1)
    {
        await EnsureLoadedAsync();
        try
        {
            if (await IsSignedInAsync())
            {
                Cart = await api.AddCartItemAsync(variantId, quantity);
                Changed?.Invoke();
                return null;
            }
            var existing = (await ReadLocalAsync()).FirstOrDefault(i => i.VariantId == variantId)?.Quantity ?? 0;
            return await GuestSetAsync(variantId, existing + quantity);
        }
        catch (ApiException e) { return e.Message; }
        catch { return "Could not update the cart."; }
    }

    /// <summary>Resolves to an error message, or null on success. Quantity 0 removes the line.</summary>
    public async Task<string?> SetQuantityAsync(Guid variantId, int quantity)
    {
        await EnsureLoadedAsync();
        try
        {
            if (await IsSignedInAsync())
            {
                Cart = await api.SetCartQuantityAsync(variantId, quantity);
                Changed?.Invoke();
                return null;
            }
            return await GuestSetAsync(variantId, quantity);
        }
        catch (ApiException e) { return e.Message; }
        catch { return "Could not update the cart."; }
    }

    // ---------------------------------------------------------------

    private async Task LoadAsync()
    {
        try
        {
            var guestItems = await ReadLocalAsync();
            if (await IsSignedInAsync() && guestItems.Count > 0)
            {
                try
                {
                    Cart = await api.MergeCartAsync(guestItems);
                    await js.InvokeVoidAsync("localStorage.removeItem", LsKey);
                    Loaded = true;
                    Changed?.Invoke();
                    return;
                }
                catch { /* fall through to a plain refresh */ }
            }
        }
        catch { /* localStorage unavailable: carry on with the server cart */ }
        await RefreshAsync();
    }

    private async Task<string?> GuestSetAsync(Guid variantId, int quantity)
    {
        var items = (await ReadLocalAsync()).Where(i => i.VariantId != variantId).ToList();
        if (quantity > 0) items.Add(new CartItemInput(variantId, Math.Min(quantity, MaxPerLine)));
        var quoted = await QuoteGuestAsync(items);

        string? error = quantity > MaxPerLine ? $"You can order at most {MaxPerLine} of the same item." : null;
        var line = quoted.Items.FirstOrDefault(l => l.VariantId == variantId);
        if (line is not null && line.Quantity > line.Stock)
        {
            error = line.Stock == 0
                ? $"{line.ProductName} ({line.Size}) is out of stock."
                : $"Only {line.Stock} left of {line.ProductName} ({line.Size}).";
            items = items.Where(i => i.VariantId != variantId).ToList();
            if (line.Stock > 0) items.Add(new CartItemInput(variantId, line.Stock));
            quoted = await QuoteGuestAsync(items);
        }
        await WriteLocalAsync(items);
        Cart = quoted;
        Changed?.Invoke();
        return error;
    }

    private async Task<Cart> QuoteGuestAsync(List<CartItemInput> items) => items.Count > 0 ? await api.QuoteAsync(items) : Cart.Empty;

    private async Task<bool> IsSignedInAsync() => (await auth.GetAuthenticationStateAsync()).User.Identity?.IsAuthenticated == true;

    private async Task<List<CartItemInput>> ReadLocalAsync()
    {
        try
        {
            var raw = await js.InvokeAsync<string?>("localStorage.getItem", LsKey);
            return string.IsNullOrEmpty(raw) ? [] : JsonSerializer.Deserialize<List<CartItemInput>>(raw, Json) ?? [];
        }
        catch { return []; }
    }

    private ValueTask WriteLocalAsync(List<CartItemInput> items) =>
        js.InvokeVoidAsync("localStorage.setItem", LsKey, JsonSerializer.Serialize(items, Json));
}
