# Guidelines

Conventions backed by **≥2** real, verbatim code examples. Anything with fewer is omitted below.

## Organize backend HTTP endpoints by domain and expose route mapping through endpoint-focused extension methods.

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

## Represent API and chat contracts with typed C# records.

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

## Use EF Core DbContext and DbSet declarations for persistence, and keep schema evolution represented through migrations.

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

## Centralize shared policies and feature-flag identifiers in named static classes and constants.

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

## Pass service dependencies through constructor parameters, including primary-constructor parameters where used.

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
