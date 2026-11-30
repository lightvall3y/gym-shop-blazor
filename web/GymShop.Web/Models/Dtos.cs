namespace GymShop.Web.Models;

// Mirrors backend/src/GymShop.Api/Services/Dtos.cs (JSON is camelCase; System.Text.Json web defaults handle it).

public record User(Guid Id, string Email, string DisplayName);
public record AuthResponse(string Token, User User);
public record RegisterRequest(string Email, string Password, string DisplayName);
public record LoginRequest(string Email, string Password);

public record Category(string Slug, string Name);
public record Variant(Guid Id, string Sku, string Size, string Color, int Stock);
public record ProductSummary(string Slug, string Name, string Brand, string Gender, decimal Price, string Category, bool InStock, bool Featured);
public record ProductDetail(
    string Slug, string Name, string Description, string Brand, string Gender, decimal Price,
    string Category, string CategorySlug, List<Variant> Variants);
public record Paged<T>(List<T> Items, int Total, int Page, int PageSize);

public record CartLine(
    Guid VariantId, string ProductSlug, string ProductName, string Size, string Color,
    decimal UnitPrice, int Quantity, decimal LineTotal, int Stock);
public record Cart(List<CartLine> Items, decimal Subtotal, decimal Shipping, decimal Total, int ItemCount)
{
    public static Cart Empty => new([], 0, 0, 0, 0);
}
public record CartItemInput(Guid VariantId, int Quantity);
public record CartItemsRequest(List<CartItemInput> Items);
public record QuantityRequest(int Quantity);

public record Shipping(string Name, string Address, string City, string PostalCode, string Country);
public record PlaceOrderRequest(Shipping Shipping);
public record OrderItem(string ProductName, string ProductSlug, string Size, string Color, decimal UnitPrice, int Quantity);
/// <summary>Status is one of "Placed", "Shipped", "Delivered", "Cancelled".</summary>
public record Order(
    Guid Id, string Number, string Status, DateTime CreatedAt, decimal Subtotal, decimal Shipping, decimal Total,
    string? TrackingNumber, Shipping ShippingTo, List<OrderItem> Items);

public record ChatRequest(Guid? SessionId, string Message);
/// <summary>One server-sent event from POST /api/chat. Type: session | text | tool | error | done.</summary>
public record ChatEvent(string Type, string? Text = null, Guid? SessionId = null);
