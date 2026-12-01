# Guidelines

Conventions backed by **≥2** real, verbatim code examples. Anything with fewer is omitted below.

## Group API routes by domain in static endpoint classes and expose route registration through Map* extension methods.

- `backend/src/GymShop.Api/Admin/AdminEndpoints.cs`:

  ```
  public static class AdminEndpoints
  ```

- `backend/src/GymShop.Api/Admin/AdminEndpoints.cs`:

  ```
  public static void MapAdmin(this IEndpointRouteBuilder app)
  ```

- `backend/src/GymShop.Api/Endpoints/AuthEndpoints.cs`:

  ```
  public static class AuthEndpoints
  ```

- `backend/src/GymShop.Api/Endpoints/AuthEndpoints.cs`:

  ```
  public static void MapAuth(this IEndpointRouteBuilder app)
  ```

- `backend/src/GymShop.Api/Endpoints/CatalogEndpoints.cs`:

  ```
  public static class CatalogEndpoints
  ```

- `backend/src/GymShop.Api/Endpoints/CatalogEndpoints.cs`:

  ```
  public static void MapCatalog(this IEndpointRouteBuilder app)
  ```

## Use records for compact data-transfer and event-shaped types.

- `backend/src/GymShop.Api/Chat/ChatService.cs`:

  ```
  public record ChatEvent(string Type, string? Text = null, Guid? SessionId = null);
  ```

- `backend/src/GymShop.Api/Services/Dtos.cs`:

  ```
  public record UserDto(Guid Id, string Email, string DisplayName);
  ```

- `backend/src/GymShop.Api/Services/Dtos.cs`:

  ```
  public record AuthResponse(string Token, UserDto User);
  ```

## Represent fixed domain values and identifiers as named constants rather than scattering literals.

- `backend/src/GymShop.Api/Endpoints/CartEndpoints.cs`:

  ```
  private const int MaxPerLine = 10;
  ```

- `backend/src/GymShop.Api/Services/BugFlags.cs`:

  ```
  public const string CartTotalWrong = "cart_total_wrong";
  ```

- `backend/src/GymShop.Api/Services/PricingService.cs`:

  ```
  public const decimal FreeShippingThreshold = 100m;
  ```

- `backend/src/GymShop.Api/Services/TokenService.cs`:

  ```
  public const string Issuer = "gymshop-api";
  ```

## Use primary constructors to declare dependencies on services and configuration where appropriate.

- `backend/src/GymShop.Api/Chat/ChatService.cs`:

  ```
  public class ChatService(
  ```

- `backend/src/GymShop.Api/Services/PricingService.cs`:

  ```
  public class PricingService(AppDbContext db, BugFlags flags)
  ```

- `backend/src/GymShop.Api/Services/TokenService.cs`:

  ```
  public class TokenService(IConfiguration config)
  ```
