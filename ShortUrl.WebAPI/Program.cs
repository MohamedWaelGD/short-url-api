using Scalar.AspNetCore;
using Serilog;
using ShortUrl.Application;
using ShortUrl.Application.Abstractions;
using ShortUrl.Domain.Entities;
using ShortUrl.Infrastructure;
using ShortUrl.Infrastructure.Persistence;
using ShortUrl.WebAPI.Middleware;
using ShortUrl.WebAPI.OpenApi;
using ShortUrl.WebAPI.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((_, configuration) => configuration
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .WriteTo.Console());

builder.Services.AddControllers();
builder.Services.AddHttpContextAccessor();
builder.Services.AddOpenApi(options => options.AddDocumentTransformer<BearerSecuritySchemeTransformer>());
builder.Services.AddAuthorization();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

builder.Services.AddApplication();
builder.Services.AddInfrastructure(connectionString);
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

builder.Services
    .AddIdentityApiEndpoints<ApplicationUser>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

var app = builder.Build();

app.UseSerilogRequestLogging();
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference("/scalar");
}

app.UseAuthentication();
app.UseAuthorization();

var authGroup = app.MapGroup("api/auth").WithTags("Auth");
authGroup.MapIdentityApi<ApplicationUser>();
app.MapControllers();

app.Run();
