# Guidelines

Conventions backed by **≥2** real, verbatim code examples. Anything with fewer is omitted below.

## Keep API route definitions organized by feature in static endpoint classes, and expose route registration through Map... extension methods.

- `backend/src/GymShop.Api/Admin/AdminEndpoints.cs`:

  ```
  public static void MapAdmin(this IEndpointRouteBuilder app)
  ```

- `backend/src/GymShop.Api/Endpoints/AuthEndpoints.cs`:

  ```
  public static void MapAuth(this IEndpointRouteBuilder app)
  ```

- `backend/src/GymShop.Api/Endpoints/CatalogEndpoints.cs`:

  ```
  public static void MapCatalog(this IEndpointRouteBuilder app)
  ```

- `backend/src/GymShop.Api/Endpoints/OrderEndpoints.cs`:

  ```
  public static void MapOrders(this IEndpointRouteBuilder app)
  ```

## Represent compact API, chat-event, and authentication data contracts with records.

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

## Put reusable policy and feature-flag values in named static classes and constants rather than scattering their definitions.

- `backend/src/GymShop.Api/Chat/StorePolicy.cs`:

  ```
  public static class StorePolicy
  ```

- `backend/src/GymShop.Api/Chat/StorePolicy.cs`:

  ```
  public const string Returns =
  ```

- `backend/src/GymShop.Api/Services/BugFlags.cs`:

  ```
  public static class Bug
  ```

- `backend/src/GymShop.Api/Services/BugFlags.cs`:

  ```
  public const string CartTotalWrong = "cart_total_wrong";
  ```

## Use named constants for business rules and service-wide identifiers or thresholds.

- `backend/src/GymShop.Api/Endpoints/CartEndpoints.cs`:

  ```
  private const int MaxPerLine = 10;
  ```

- `backend/src/GymShop.Api/Services/PricingService.cs`:

  ```
  public const decimal FreeShippingThreshold = 100m;
  ```

- `backend/src/GymShop.Api/Services/TokenService.cs`:

  ```
  public const string Issuer = "gymshop-api";
  ```
