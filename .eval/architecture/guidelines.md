# Guidelines

Conventions backed by **≥2** real, verbatim code examples. Anything with fewer is omitted below.

## Group API routes by feature in static endpoint classes and expose route registration through Map extension methods.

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

- `backend/src/GymShop.Api/Endpoints/OrderEndpoints.cs`:

  ```
  public static class OrderEndpoints
  ```

- `backend/src/GymShop.Api/Endpoints/OrderEndpoints.cs`:

  ```
  public static void MapOrders(this IEndpointRouteBuilder app)
  ```

## Represent lightweight transport and event data with C# records.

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

## Keep shared policy text and named feature-flag values in static classes as constants.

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
