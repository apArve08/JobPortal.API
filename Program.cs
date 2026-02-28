using System.Text;
using FluentValidation;
using FluentValidation.AspNetCore;
using JobPortal.API.Data;
using JobPortal.API.Helpers;
using JobPortal.API.Mappings;
using JobPortal.API.Middleware;
using JobPortal.API.Repositories;
using JobPortal.API.Repositories.Interfaces;
using JobPortal.API.Services;
using JobPortal.API.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ═══════════════════════════════════════════════════════════════════════════
// 1. DATABASE
// ═══════════════════════════════════════════════════════════════════════════
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

// Pomelo is used instead of the official Oracle MySQL provider because it:
//   • Supports .NET 8 EF Core features fully
//   • Is actively maintained and widely used in production
//   • Has better support for MySQL 8+ features
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString),
        mySqlOptions =>
        {
            // Automatically retry on transient failures (network hiccups)
            mySqlOptions.EnableRetryOnFailure(
                maxRetryCount: 3,
                maxRetryDelay: TimeSpan.FromSeconds(10),
                errorNumbersToAdd: null);
        }));

// ═══════════════════════════════════════════════════════════════════════════
// 2. REPOSITORY + UNIT OF WORK (Scoped = one instance per HTTP request)
// ═══════════════════════════════════════════════════════════════════════════
// Using Scoped lifetime because:
//   • DbContext is Scoped — all repos must share the SAME DbContext instance
//     within a request so the EF change tracker works correctly.
//   • Transient would create a new DbContext per repository = multiple trackers.
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// ═══════════════════════════════════════════════════════════════════════════
// 3. JWT AUTHENTICATION
// ═══════════════════════════════════════════════════════════════════════════
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"]
    ?? throw new InvalidOperationException("JwtSettings:SecretKey is not configured.");

builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,             // Reject expired tokens
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
            // Zero tolerance for clock skew — token expires exactly on time
            ClockSkew = TimeSpan.Zero
        };

        // Surface clean 401/403 responses even when token validation fails
        options.Events = new JwtBearerEvents
        {
            OnChallenge = context =>
            {
                context.HandleResponse();
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                context.Response.ContentType = "application/json";
                return context.Response.WriteAsync(
                    """{"success":false,"message":"You must be logged in to access this resource."}""");
            },
            OnForbidden = context =>
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                context.Response.ContentType = "application/json";
                return context.Response.WriteAsync(
                    """{"success":false,"message":"You do not have permission to perform this action."}""");
            }
        };
    });

builder.Services.AddAuthorization();

// ═══════════════════════════════════════════════════════════════════════════
// 4. HELPERS (Singleton — stateless, safe to reuse across all requests)
// ═══════════════════════════════════════════════════════════════════════════
builder.Services.AddSingleton<JwtHelper>();

// ═══════════════════════════════════════════════════════════════════════════
// 4b. APPLICATION SERVICES (Scoped — one instance per HTTP request)
// ═══════════════════════════════════════════════════════════════════════════
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IJobService, JobService>();
builder.Services.AddScoped<ICompanyService, CompanyService>();
builder.Services.AddScoped<IApplicationService, ApplicationService>();
builder.Services.AddScoped<ISavedJobService, SavedJobService>();
builder.Services.AddScoped<IStatisticsService, StatisticsService>();
builder.Services.AddScoped<IProfileService, ProfileService>();

// ═══════════════════════════════════════════════════════════════════════════
// 5. AUTOMAPPER
// ═══════════════════════════════════════════════════════════════════════════
// Scans the executing assembly for all Profile subclasses
builder.Services.AddAutoMapper(typeof(MappingProfile).Assembly);

// ═══════════════════════════════════════════════════════════════════════════
// 6. FLUENT VALIDATION
// ═══════════════════════════════════════════════════════════════════════════
// Scans the assembly for all AbstractValidator<T> subclasses automatically
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// ═══════════════════════════════════════════════════════════════════════════
// 7. CONTROLLERS (no minimal API — using full MVC controllers as specified)
// ═══════════════════════════════════════════════════════════════════════════
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Return enum values as strings ("Active") not integers (1) in JSON responses
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

// ═══════════════════════════════════════════════════════════════════════════
// 8. SWAGGER / OPENAPI
// ═══════════════════════════════════════════════════════════════════════════
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Job Portal API",
        Version = "v1",
        Description = "Backend API for the Job Portal application."
    });

    // Add JWT Authorization button in Swagger UI so you can test protected endpoints
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token. Example: eyJhbGci..."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// ═══════════════════════════════════════════════════════════════════════════
// 9. CORS
// ═══════════════════════════════════════════════════════════════════════════
// Allow the Next.js dev server to call the API.
// Production origins should be tightened to the actual deployed domain.
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowNextJs", policy =>
        policy
            .WithOrigins("http://localhost:3001", "https://localhost:3001")
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials()); // Required if using httpOnly cookies for JWT
});

// ═══════════════════════════════════════════════════════════════════════════
// BUILD
// ═══════════════════════════════════════════════════════════════════════════
var app = builder.Build();

// ── Middleware pipeline order matters ─────────────────────────────────────
// Rule: Exception handling must be FIRST so it wraps everything else.
// Authentication must come BEFORE Authorization.

// 1. Global exception handler — outermost wrapper
app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    // 2. Swagger UI — only exposed in development
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Job Portal API v1");
        options.RoutePrefix = string.Empty; // Swagger UI at https://localhost:PORT/
    });
}

// 3. HTTPS redirect — disabled in Development to avoid redirect loops on http://localhost:5000
if (!app.Environment.IsDevelopment())
    app.UseHttpsRedirection();

// 4. CORS — must be before Authentication/Authorization
app.UseCors("AllowNextJs");

// 5. Authentication (validates JWT token, populates HttpContext.User)
app.UseAuthentication();

// 6. Authorization (checks [Authorize] attributes against HttpContext.User)
app.UseAuthorization();

// 7. Route to controllers
app.MapControllers();

// ── Auto-apply migrations on startup (development convenience) ────────────
// In production, run migrations via CI/CD pipeline, not on startup.
if (app.Environment.IsDevelopment())
{
    try
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();
    }
    catch (Exception ex)
    {
        // Log the error but do NOT crash — lets Swagger still load even if
        // MySQL isn't running yet (e.g., first run before DB is created)
        var logger = app.Services.GetRequiredService<ILogger<Program>>();
        logger.LogWarning(ex, "Database migration failed on startup. Ensure MySQL is running and the connection string is correct.");
    }
}

app.Run();
