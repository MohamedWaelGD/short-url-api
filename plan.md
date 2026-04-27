# ShortURL API Implementation Plan

This plan is based on `prd.md` and the current workspace state. The repository already contains `ShortUrl.Domain`, `ShortUrl.Application`, `ShortUrl.Infrastructure`, and `ShortUrl.WebAPI` projects, but the solution file currently references only `short-url-api/short-url-api.csproj`. The implementation should first align the solution and project references, then build the API in Clean Architecture layers.

## Assumptions

- Use the existing `ShortUrl.WebAPI` project as the API entry point, even though the PRD names it `ShortUrl.Api`.
- Use ASP.NET Core Identity with EF Core and PostgreSQL for user registration/login.
- Use built-in ASP.NET Core Identity API endpoints with bearer-token authentication for protected short URL management endpoints.
- Store short codes lowercase and compare them case-insensitively.
- Use SQL Server LocalDB instead of PostgreSQL with `ConnectionStrings:DefaultConnection`.
- Build public short URLs from the current request scheme and host.
- Return `404 Not Found` for inactive public redirects, matching the safer option in the PRD.
- No automated tests are required in this phase, but the solution should build successfully.

## Open Questions

- Confirmed: use built-in ASP.NET Core Identity API endpoints.
- Confirmed: use `ConnectionStrings:DefaultConnection`.
- Confirmed: derive public short URLs from the current request host.

## Phase 1: Solution and Project Setup

- Update `short-url-api.slnx` to include the Clean Architecture projects:
  - `ShortUrl.Domain`
  - `ShortUrl.Application`
  - `ShortUrl.Infrastructure`
  - `ShortUrl.WebAPI`
- Remove or ignore the unrelated `short-url-api` legacy project unless it is required by the user.
- Add project references:
  - `ShortUrl.Application` references `ShortUrl.Domain`.
  - `ShortUrl.Infrastructure` references `ShortUrl.Application` and `ShortUrl.Domain`.
  - `ShortUrl.WebAPI` references `ShortUrl.Application` and `ShortUrl.Infrastructure`.
- Add required NuGet packages:
  - `MediatR`
  - `FluentValidation`
  - `FluentValidation.DependencyInjectionExtensions`
  - `Microsoft.EntityFrameworkCore`
  - `Microsoft.EntityFrameworkCore.Design`
  - `Microsoft.EntityFrameworkCore.SqlServer`
  - `Microsoft.AspNetCore.Identity.EntityFrameworkCore`
  - `Serilog.AspNetCore`
  - `Scalar.AspNetCore`
  - `Microsoft.AspNetCore.OpenApi`

## Phase 2: Domain Layer

- Add `ShortUrl.Domain/Common` primitives if needed, keeping them minimal.
- Add `ShortUrl.Domain/Entities/ShortUrl.cs` with:
  - `Id`
  - `UserId`
  - `OriginalUrl`
  - `ShortCode`
  - `AccessCount`
  - `ExpiresAt`
  - `IsActive`
  - `CreatedAt`
  - `UpdatedAt`
- Add domain behavior:
  - `IsExpired(DateTimeOffset now)`
  - `IncreaseAccessCount()`
  - `Update(string originalUrl, DateTimeOffset? expiresAt, bool isActive)`
- Keep constructors/factory methods responsible for valid initial state.

## Phase 3: Application Layer

- Add a small Result Pattern under `ShortUrl.Application/Common`:
  - `Result`
  - `Result<T>`
  - `Error`
- Add application abstractions:
  - `IApplicationDbContext`
  - `ICurrentUserService`
  - `IShortCodeGenerator`
  - `IDateTimeProvider`
  - optional `IShortUrlBuilder` for response URL generation if needed.
- Add DTOs:
  - `ShortUrlDto`
  - `PagedResult<T>` or equivalent pagination model.
- Add commands and handlers:
  - `CreateShortUrlCommand`
  - `UpdateShortUrlCommand`
  - `DeleteShortUrlCommand`
  - `RedirectShortUrlCommand`
- Add queries and handlers:
  - `GetShortUrlByCodeQuery`
  - `GetShortUrlsQuery`
- Add FluentValidation validators for create/update requests:
  - `OriginalUrl` is required.
  - URL must be absolute.
  - URL scheme must be `http` or `https`.
- Enforce ownership in authenticated handlers by filtering on `UserId` from `ICurrentUserService`.
- Ensure redirect command:
  - Finds by lowercase short code.
  - Returns not found when missing or inactive.
  - Returns expired when `ExpiresAt <= now`.
  - Increments `AccessCount` only for a valid public redirect.

## Phase 4: Infrastructure Layer

- Add Identity user entity, preferably `ApplicationUser : IdentityUser<Guid>`.
- Add EF Core `ApplicationDbContext` deriving from `IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>`.
- Configure `ShortUrl` entity mapping:
  - Table: `short_urls`
  - `id` UUID primary key.
  - `user_id` UUID required.
  - `original_url` text required.
  - `short_code` varchar(20) required.
  - `access_count` bigint default 0.
  - `expires_at` timestamptz nullable.
  - `is_active` boolean default true.
  - `created_at` timestamptz required.
  - `updated_at` timestamptz nullable.
  - Unique index on `short_code`.
  - Index on `user_id`.
- Add SQL Server registration in `DependencyInjection.cs`.
- Add Identity authentication registration in `DependencyInjection.cs`.
- Add infrastructure services:
  - random lowercase alphanumeric short code generator, 6 to 8 characters.
  - UTC date/time provider.
- Add EF Core migration for Identity tables and `short_urls`.

## Phase 5: Web API Layer

- Replace template WeatherForecast files/controllers.
- Configure `Program.cs`:
  - Serilog request logging.
  - Controllers.
  - OpenAPI.
  - Scalar at `/scalar`.
  - Authentication and authorization middleware.
  - Application and Infrastructure dependency injection.
- Add current user service using `IHttpContextAccessor`.
- Add global error/exception handling middleware or use controller mapping helpers for `Result` errors.
- Add authenticated controller `ShortUrlsController` at `/api/short-urls`:
  - `POST /api/short-urls`
  - `PUT /api/short-urls/{shortCode}`
  - `GET /api/short-urls/{shortCode}`
  - `GET /api/short-urls?pageNumber=1&pageSize=10&search=google&isActive=true`
  - `DELETE /api/short-urls/{shortCode}`
- Add public redirect endpoint:
  - `GET /{shortCode}`
  - Returns `302 Found` with `Location` for valid URLs.
  - Returns `404 Not Found` for missing/inactive URLs.
  - Returns `410 Gone` for expired URLs.
- Add authentication endpoints according to the selected approach from Open Questions.

## Phase 6: Configuration

- Update `appsettings.json` and `appsettings.Development.json` with:
  - `ConnectionStrings:DefaultConnection` using `Server=(localdb)\\MSSQLLocalDB;Database=ShortURLDb;Trusted_Connection=True;TrustServerCertificate=True;`.
  - Serilog configuration if not configured fully in code.
- Ensure dates are always produced and compared in UTC.

## Phase 7: Verification

- Run restore/build:
  - `dotnet restore`
  - `dotnet build`
- Apply or generate migration after the model is complete:
  - `dotnet ef migrations add InitialCreate --project ShortUrl.Infrastructure --startup-project ShortUrl.WebAPI`
- Manually verify core flows if a PostgreSQL instance is available:
  - Register user.
  - Login and obtain bearer token.
  - Create short URL.
  - Get by code as owner.
  - List own URLs.
  - Update own URL.
  - Redirect publicly and confirm access count increments.
  - Expired URL returns `410 Gone`.
  - Delete own URL.

## Implementation Order

1. Align solution/projects and package references.
2. Implement Domain entity.
3. Implement Application result pattern, abstractions, CQRS handlers, DTOs, and validators.
4. Implement Infrastructure EF Core, Identity, mappings, services, and migrations.
5. Implement WebAPI configuration, auth, controllers, redirect endpoint, OpenAPI, and Scalar.
6. Build and fix compile errors.
7. Run migration generation and document any environment-specific database steps.
