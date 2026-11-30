# Guidelines

Conventions backed by **≥2** real, verbatim code examples. Anything with fewer is omitted below.

## Group backend routes into static endpoint classes and expose route registration through Map extension methods.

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

## Keep feature-flag keys explicit and named, with a dedicated model for persisted flag data.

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
