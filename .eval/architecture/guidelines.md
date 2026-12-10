# Guidelines

Conventions backed by **≥2** real, verbatim code examples. Anything with fewer is omitted below.

## Organize backend REST routes into focused endpoint modules and expose route registration through mapping methods.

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

## Use C# records for compact event and data-transfer shapes.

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

## Group related domain policies, constants, and helpers in static classes.

- `backend/src/GymShop.Api/Chat/StorePolicy.cs`:

  ```
  public static class StorePolicy
  ```

- `backend/src/GymShop.Api/Services/BugFlags.cs`:

  ```
  public static class Bug
  ```

- `backend/src/GymShop.Api/Services/ConnectionStrings.cs`:

  ```
  public static class ConnectionStrings
  ```

- `backend/src/GymShop.Api/Services/Ids.cs`:

  ```
  public static class Ids
  ```

## Represent database schema changes as separate EF Core migration types.

- `backend/src/GymShop.Api/Data/Migrations/20261127124616_InitialCreate.cs`:

  ```
  public partial class InitialCreate : Migration
  ```

- `backend/src/GymShop.Api/Data/Migrations/20261127133957_AddFeatureFlags.cs`:

  ```
  public partial class AddFeatureFlags : Migration
  ```

## Give configurable bug flags stable named keys, and model persisted feature flags explicitly.

- `backend/src/GymShop.Api/Domain/FeatureFlag.cs`:

  ```
  public class FeatureFlag
  ```

- `backend/src/GymShop.Api/Domain/FeatureFlag.cs`:

  ```
  public string Key { get; set; } = "";
  ```

- `backend/src/GymShop.Api/Services/BugFlags.cs`:

  ```
  public static class Bug
  ```

- `backend/src/GymShop.Api/Services/BugFlags.cs`:

  ```
  public const string CartTotalWrong = "cart_total_wrong";
  ```
