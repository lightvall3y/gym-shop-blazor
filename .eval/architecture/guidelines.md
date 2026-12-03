# Guidelines

Conventions backed by **≥2** real, verbatim code examples. Anything with fewer is omitted below.

## Organize API endpoint groups as static endpoint classes and expose their route mapping through endpoint-mapping methods.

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

## Represent persisted data through the EF Core context and its entity sets, with schema changes maintained as migrations.

- `backend/src/GymShop.Api/Data/AppDbContext.cs`:

  ```
  public class AppDbContext(DbContextOptions<AppDbContext> options)
  ```

- `backend/src/GymShop.Api/Data/AppDbContext.cs`:

  ```
  public DbSet<Category> Categories => Set<Category>();
  ```

- `backend/src/GymShop.Api/Data/Migrations/20261127124616_InitialCreate.cs`:

  ```
  public partial class InitialCreate : Migration
  ```

- `backend/src/GymShop.Api/Data/Migrations/20261127133957_AddFeatureFlags.cs`:

  ```
  public partial class AddFeatureFlags : Migration
  ```

## Use records for compact data contracts such as chat events and user or authentication responses.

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

## Keep shared policy text and bug-flag identifiers in static holders with named constants.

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
