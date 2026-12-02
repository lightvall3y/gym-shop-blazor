# Guidelines

Conventions backed by **≥2** real, verbatim code examples. Anything with fewer is omitted below.

## Define related REST routes in static endpoint classes and expose their registration through mapping extension methods.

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

## Use records for compact API data-transfer types and chat event payloads.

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

## Keep database schema changes represented by EF Core migrations and the database context.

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

## Keep deterministic seed setup and stable ID generation centralized rather than scattering seeded identifiers.

- `backend/src/GymShop.Api/Data/Seeder.cs`:

  ```
  public static class Seeder
  ```

- `backend/src/GymShop.Api/Services/Ids.cs`:

  ```
  public static class Ids
  ```

- `backend/src/GymShop.Api/Services/Ids.cs`:

  ```
  public static Guid From(string key) => new(MD5.HashData(Encoding.UTF8.GetBytes(key)));
  ```
