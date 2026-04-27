Technical PRD: ShortURL API

1. Project Overview
   Build a ShortURL REST API using .NET 10, Clean Architecture, CQRS with MediatR, PostgreSQL, and authenticated user ownership.
   The system allows authenticated users to create and manage short URLs. Public users can access a short code and be redirected to the original URL. Each redirect increases the URL access count.

2. Core Features
   Authentication
   Users must be authenticated to manage short URLs.
   Authenticated users can:
   Create Short URLUpdate Short URLGet Short URL by CodeGet All Own Short URLsDelete Short URL
   Public users can:
   Redirect using short code
   No admin role is required.

3. Short URL Rules
   Short Code Generation
   The short code is generated randomly by the system.
   Example:
   http://localhost:8657/abc123
   Rules:
   Short code must be unique globallyShort code is not case-sensitiveUser cannot manually create custom aliasUser cannot change short code after creation
   Recommended generated format:
   6 to 8 charactersLowercase letters + numbersExample: a7x92k

4. URL Validation
   When creating or updating a short URL:
   Original URL is requiredOriginal URL must be a valid real URLURL must start with http:// or https://
   Invalid examples:
   google.comabcftp://example.com
   Valid examples:
   https://google.comhttp://example.com/page

5. Expiration Rules
   Expiration is optional per short URL.
   expiresAt can be nullIf expiresAt is null, URL never expiresIf expiresAt is in the past, redirect returns 410 Gone
   When redirecting expired URL:
   410 Gone

6. Access Count Rules
   Access count increases only when the public redirect endpoint is used.
   Example:
   GET /abc123
   Behavior:
   Find short URL by codeCheck if existsCheck if activeCheck if expiredIncrease accessCount by 1Redirect user to original URL
   No IP/browser/country tracking is required.
   Repeated visits should always increase the count.

7. API Endpoints
   Authenticated Endpoints
   Base path:
   /api/short-urls

Create Short URL
POST /api/short-urlsAuthorization: Bearer {token}
Request:
{ "originalUrl": "https://example.com", "expiresAt": "2026-12-31T23:59:59Z", "isActive": true}
Response:
{ "id": "uuid", "originalUrl": "https://example.com", "shortCode": "abc123", "shortUrl": "http://localhost:8657/abc123", "accessCount": 0, "expiresAt": "2026-12-31T23:59:59Z", "isActive": true, "createdAt": "2026-04-27T10:00:00Z", "updatedAt": null}

Update Short URL
PUT /api/short-urls/{shortCode}Authorization: Bearer {token}
Request:
{ "originalUrl": "https://new-example.com", "expiresAt": null, "isActive": true}
Rules:
User can update only his own short URLShort code cannot be changed

Get Short URL by Code
GET /api/short-urls/{shortCode}Authorization: Bearer {token}
Rules:
Returns short URL detailsDoes not increase access countUser can get only his own short URL

Get All Short URLs
GET /api/short-urlsAuthorization: Bearer {token}
Optional filters:
GET /api/short-urls?pageNumber=1&pageSize=10&search=google&isActive=true

Delete Short URL
DELETE /api/short-urls/{shortCode}Authorization: Bearer {token}
Rules:
Hard deleteUser can delete only his own short URL

8. Public Redirect Endpoint
   GET /{shortCode}
   Example:
   GET /abc123
   Behavior:
   If not found: 404 Not FoundIf expired: 410 GoneIf inactive: 404 Not Found or 403 ForbiddenIf valid: increase access count and redirect
   Recommended redirect response:
   302 FoundLocation: https://example.com

9. Database Schema
   Users
   Can use ASP.NET Core Identity.
   AspNetUsers

ShortUrls Table
CREATE TABLE short_urls ( id UUID PRIMARY KEY, user_id UUID NOT NULL, original_url TEXT NOT NULL, short_code VARCHAR(20) NOT NULL, access_count BIGINT NOT NULL DEFAULT 0, expires_at TIMESTAMPTZ NULL, is_active BOOLEAN NOT NULL DEFAULT TRUE, created_at TIMESTAMPTZ NOT NULL, updated_at TIMESTAMPTZ NULL, CONSTRAINT uq_short_urls_short_code UNIQUE (short_code));
Recommended indexes:
CREATE UNIQUE INDEX ix_short_urls_short_code_lowerON short_urls (LOWER(short_code));CREATE INDEX ix_short_urls_user_idON short_urls (user_id);
Because short code is not case-sensitive, always store it lowercase.

10. Clean Architecture Structure
    src├── ShortUrl.Api│ ├── Controllers│ ├── Middleware│ ├── Extensions│ └── Program.cs│├── ShortUrl.Application│ ├── ShortUrls│ │ ├── Commands│ │ │ ├── CreateShortUrl│ │ │ ├── UpdateShortUrl│ │ │ └── DeleteShortUrl│ │ ├── Queries│ │ │ ├── GetShortUrlByCode│ │ │ └── GetShortUrls│ │ ├── Dtos│ │ └── Validators│ ├── Abstractions│ └── Common│├── ShortUrl.Domain│ ├── Entities│ ├── Common│ └── ValueObjects│└── ShortUrl.Infrastructure ├── Persistence ├── Identity ├── Services └── Logging

11. Domain Entity
    public class ShortUrl{ public Guid Id { get; private set; } public Guid UserId { get; private set; } public string OriginalUrl { get; private set; } public string ShortCode { get; private set; } public long AccessCount { get; private set; } public DateTimeOffset? ExpiresAt { get; private set; } public bool IsActive { get; private set; } public DateTimeOffset CreatedAt { get; private set; } public DateTimeOffset? UpdatedAt { get; private set; } public bool IsExpired(DateTimeOffset now) => ExpiresAt.HasValue && ExpiresAt.Value <= now; public void IncreaseAccessCount() => AccessCount++; public void Update(string originalUrl, DateTimeOffset? expiresAt, bool isActive) { OriginalUrl = originalUrl; ExpiresAt = expiresAt; IsActive = isActive; UpdatedAt = DateTimeOffset.UtcNow; }}

12. CQRS Use Cases
    Commands
    CreateShortUrlCommandUpdateShortUrlCommandDeleteShortUrlCommandRedirectShortUrlCommand
    Queries
    GetShortUrlByCodeQueryGetShortUrlsQuery
    The redirect can be implemented as a command because it modifies data by increasing accessCount.

13. Required Packages
    MediatRFluentValidationMicrosoft.EntityFrameworkCoreNpgsql.EntityFrameworkCore.PostgreSQLMicrosoft.AspNetCore.Identity.EntityFrameworkCoreSerilog.AspNetCoreScalar.AspNetCoreMicrosoft.AspNetCore.OpenApi

14. Result Pattern
    Use Result Pattern for application responses.
    Example errors:
    ShortUrl.NotFoundShortUrl.ExpiredShortUrl.InactiveShortUrl.ForbiddenShortUrl.CodeAlreadyExistsValidation.InvalidUrl

15. OpenAPI and Scalar
    Use OpenAPI with Scalar for API documentation.
    Recommended route:
    /scalar
    Swagger/OpenAPI should include:
    Authentication endpointsShort URL management endpointsPublic redirect endpointRequest/response examplesError responses

16. Non-Functional Requirements
    Use PostgreSQLUse EF Core migrationsUse Serilog for structured loggingUse UTC datesUse lowercase short codesUse FluentValidation for request validationUse authentication for management APIsKeep redirect endpoint publicUse hard deleteNo tests required in this phaseNo Docker Compose required

17. MVP Scope
    Included:
    User login/registerCreate short URLUpdate short URLGet short URL by short codeGet all current user's short URLsDelete short URLPublic redirect by short codeIncrease access count on redirectOptional expirationOpenAPI + ScalarSerilogPostgreSQL
    Not included:
    Admin dashboardAnalytics historyIP/browser trackingCustom aliasQR code generationRate limitingUnit/integration testsDocker Compose
