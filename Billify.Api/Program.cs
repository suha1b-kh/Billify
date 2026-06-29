using Billify.Application.Common.Behaviours;
using Billify.Application.Mappings;
using Billify.Infrastructure;
using Billify.Infrastructure.Middleware;
using Billify.Api.Middleware;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Serilog;
using Serilog.Events;
using System.Text;

// ── Bootstrap logger (captures startup errors before host is built) ──────────
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("System", LogEventLevel.Warning)
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateBootstrapLogger();

Log.Information("=================================================");
Log.Information("  Billify API  |  Starting up...  |  {Time}", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss UTC"));
Log.Information("=================================================");

try
{
    var builder = WebApplication.CreateBuilder(args);

    // ── Serilog (full, reads from appsettings) ────────────────────────────────
    builder.Host.UseSerilog((ctx, services, cfg) => cfg
        .MinimumLevel.Information()
        .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
        .MinimumLevel.Override("Microsoft.EntityFrameworkCore.Database.Command", LogEventLevel.Warning)
        .Enrich.FromLogContext()
        .Enrich.WithProperty("Application", "Billify.Api")
        .WriteTo.Console(outputTemplate:
            "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
        .WriteTo.File("logs/billify-.log",
            rollingInterval: RollingInterval.Day,
            outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}"));

    // ── Infrastructure ────────────────────────────────────────────────────────
    builder.Services.AddInfrastructure(builder.Configuration);
    builder.Services.AddScoped<Billify.Application.Common.Interfaces.IRealtimeNotifier, Billify.Api.Services.SignalRRealtimeNotifier>();

    // ── Application (MediatR, Validation, AutoMapper) ─────────────────────────
    var applicationAssembly = typeof(Billify.Application.Features.Plans.Commands.CreatePlan.CreatePlanCommand).Assembly;
    builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(applicationAssembly));
    builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehaviour<,>));
    builder.Services.AddValidatorsFromAssembly(applicationAssembly);
    builder.Services.AddAutoMapper(typeof(MappingProfile));

    // ── JWT Authentication ────────────────────────────────────────────────────
    var jwtKey = builder.Configuration["Jwt:Key"]
        ?? throw new InvalidOperationException("JWT Key not configured in appsettings.json.");

    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer            = true,
                ValidateAudience          = true,
                ValidateLifetime          = true,
                ValidateIssuerSigningKey  = true,
                ValidIssuer               = builder.Configuration["Jwt:Issuer"],
                ValidAudience             = builder.Configuration["Jwt:Audience"],
                IssuerSigningKey          = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
            };
            // Allow SignalR to receive token from query string
            options.Events = new JwtBearerEvents
            {
                OnMessageReceived = context =>
                {
                    var accessToken = context.Request.Query["access_token"];
                    if (!string.IsNullOrEmpty(accessToken) &&
                        context.HttpContext.Request.Path.StartsWithSegments("/hubs"))
                        context.Token = accessToken;
                    return Task.CompletedTask;
                }
            };
        });

    builder.Services.AddAuthorization();

    // ── CORS ──────────────────────────────────────────────────────────────────
    var corsOrigins = builder.Configuration["CORS_ORIGINS"]?.Split(',', StringSplitOptions.RemoveEmptyEntries)
        ?? Array.Empty<string>();
    var defaultOrigins = new[] { "http://localhost:5173", "http://localhost:5000" };
    var allOrigins = defaultOrigins.Concat(corsOrigins).ToArray();

    builder.Services.AddCors(options =>
        options.AddDefaultPolicy(policy =>
            policy.WithOrigins(allOrigins)
                  .AllowAnyHeader().AllowAnyMethod().AllowCredentials()));

    // ── SignalR ───────────────────────────────────────────────────────────────
    builder.Services.AddSignalR();

    // ── Controllers ───────────────────────────────────────────────────────────
    builder.Services.AddControllers();

    // ── Swagger ───────────────────────────────────────────────────────────────
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo { Title = "Billify API", Version = "v1", Description = "Multi-Tenant Subscription Billing SaaS" });
        c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            In          = ParameterLocation.Header,
            Description = "Enter: Bearer {your_jwt_token}",
            Name        = "Authorization",
            Type        = SecuritySchemeType.ApiKey,
            Scheme      = "Bearer"
        });
        c.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } },
                Array.Empty<string>()
            }
        });
    });

    // ── Health Checks ─────────────────────────────────────────────────────────
    builder.Services.AddHealthChecks()
        .AddNpgSql(builder.Configuration.GetConnectionString("DefaultConnection")!);

    // ─────────────────────────────────────────────────────────────────────────
    var app = builder.Build();
    // ─────────────────────────────────────────────────────────────────────────

    app.UseMiddleware<GlobalExceptionMiddleware>();
    app.UseMiddleware<TenantResolutionMiddleware>();
    app.UseDefaultFiles();
    app.UseStaticFiles();
    app.UseCors();

    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Billify API v1");
        c.RoutePrefix = "swagger";
    });

    app.UseSerilogRequestLogging(opts =>
    {
        opts.MessageTemplate = "HTTP {RequestMethod} {RequestPath} → {StatusCode} ({Elapsed:0.0}ms)";
    });

    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();
    app.MapHub<Billify.Api.Hubs.RevenueHub>("/hubs/revenue");
    app.MapHealthChecks("/health");

    // ── Database migration + seed ──────────────────────────────────────────
    using (var scope = app.Services.CreateScope())
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<Billify.Infrastructure.Persistence.AppDbContext>();

        await dbContext.Database.MigrateAsync();
        Log.Information("Database migrated successfully.");

        await Billify.Infrastructure.DbSeeder.SeedAsync(dbContext);
        Log.Information("Database seeded with test data.");
    }

    Log.Information("Billify API ready.");
    Log.Information("  → Swagger : http://localhost:5000/swagger");
    Log.Information("  → Health  : http://localhost:5000/health");
    Log.Information("  → SignalR : ws://localhost:5000/hubs/revenue");
    Log.Information("  → Admin UI: http://localhost:5000");
    Log.Information("  → Login   : admin@billify.com / Admin@123");

    app.Run();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "Billify API terminated unexpectedly.");
}
finally
{
    Log.Information("Billify API shutting down.");
    Log.CloseAndFlush();
}
