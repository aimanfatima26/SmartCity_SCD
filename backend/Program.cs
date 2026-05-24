using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using SmartCity.API.Data;
using SmartCity.API.Mappings;
using SmartCity.API.Services;

/**
 * @file Program.cs
 * @brief Entry point and configuration for the Smart City Issue Management API.
 * 
 * This file is responsible for:
 * - Setting up the WebApplication builder.
 * - Configuring Dependency Injection (DI) for Services, Database, and Mappings.
 * - Defining Security and Authentication (JWT).
 * - Setting up the Middleware Pipeline (CORS, Swagger, Routing).
 * - Initializing and Seeding the Database.
 * 
 * @author Smart City Development Team
 * @version 1.0
 * @date 2024
 */

var builder = WebApplication.CreateBuilder(args);

// =============================================================================
// SECTION 1: DATABASE & INFRASTRUCTURE CONFIGURATION
// =============================================================================

/** 
 * Configures the SQL Server Database Context.
 * Uses 'DefaultConnection' from appsettings.json and enables retry logic for resilience.
 */
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        sql => sql.EnableRetryOnFailure(3))
           .ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning)));

/** 
 * Registers AutoMapper for Object-to-Object mapping.
 * Scans the 'MappingProfile' class to find all map definitions.
 */
builder.Services.AddAutoMapper(typeof(MappingProfile));

// =============================================================================
// SECTION 2: BUSINESS LOGIC SERVICES (DI REGISTRATION)
// =============================================================================

/**
 * Registers application services with a 'Scoped' lifetime.
 * A new instance is created per HTTP request.
 */
builder.Services.AddScoped<IAuthService,      AuthService>();
builder.Services.AddScoped<IUserService,      UserService>();
builder.Services.AddScoped<IIssueService,     IssueService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<ISettingService,   SettingService>();

// =============================================================================
// SECTION 3: AUTHENTICATION & SECURITY (JWT)
// =============================================================================

var jwtKey      = builder.Configuration["Jwt:Key"]!;
var jwtIssuer   = builder.Configuration["Jwt:Issuer"]!;
var jwtAudience = builder.Configuration["Jwt:Audience"]!;

/**
 * Configures JWT Bearer Authentication.
 * Defines how tokens are validated (Issuer, Audience, Lifetime, and Signing Key).
 */
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme    = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer           = true,
        ValidateAudience         = true,
        ValidateLifetime         = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer              = jwtIssuer,
        ValidAudience            = jwtAudience,
        IssuerSigningKey         = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ClockSkew                = TimeSpan.Zero  // Enforce strict expiration without grace period
    };

    /** Provides a custom response for unauthorized requests (401). */
    options.Events = new JwtBearerEvents
    {
        OnChallenge = context =>
        {
            context.HandleResponse();
            context.Response.StatusCode  = 401;
            context.Response.ContentType = "application/json";
            return context.Response.WriteAsync(
                """{"message":"Unauthorized. Please provide a valid Bearer token."}""");
        }
    };
});

builder.Services.AddAuthorization();

// =============================================================================
// SECTION 4: CROSS-ORIGIN RESOURCE SHARING (CORS)
// =============================================================================

var allowedOrigins = builder.Configuration
    .GetSection("Cors:AllowedOrigins")
    .Get<string[]>() ?? Array.Empty<string>();

builder.Services.AddCors(options =>
{
    /** Strict policy for production environments. */
    options.AddPolicy("SmartCityPolicy", policy =>
    {
        policy
            .WithOrigins(allowedOrigins)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });

    /** Permissive policy for local development testing. */
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

// =============================================================================
// SECTION 5: CONTROLLERS & API DOCUMENTATION (SWAGGER)
// =============================================================================

builder.Services.AddControllers()
    .AddJsonOptions(opts =>
    {
        // Maintains PascalCase naming from DTOs in the final JSON response
        opts.JsonSerializerOptions.PropertyNamingPolicy = null;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title       = "🏙️ Smart City Issue Management API",
        Version     = "v1",
        Description = "Comprehensive REST API for urban problem reporting, analytics, and citizen engagement.",
        Contact = new OpenApiContact
        {
            Name  = "Smart City IT Support",
            Email = "support@smartcity.gov"
        }
    });

    /** Configures Swagger to support the JWT Bearer Authorization header. */
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name         = "Authorization",
        Type         = SecuritySchemeType.ApiKey,
        Scheme       = "Bearer",
        BearerFormat = "JWT",
        In           = ParameterLocation.Header,
        Description  = "Enter JWT token as: Bearer {your-token}"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });

    /** Includes XML documentation comments in the Swagger UI. */
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath)) c.IncludeXmlComments(xmlPath);
});

// =============================================================================
// SECTION 6: APP BUILDING & DATABASE INITIALIZATION
// =============================================================================

var app = builder.Build();

/** 
 * Scoped Database Management.
 * Performs migrations and seeds the database with initial state on startup.
 */
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        db.Database.Migrate();
        DbInitializer.Initialize(db);
        app.Logger.LogInformation("✅ Database migrated and initialized successfully.");
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "❌ Startup Error: Database migration or seeding failed.");
    }
}

// =============================================================================
// SECTION 7: MIDDLEWARE REQUEST PIPELINE
// =============================================================================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Smart City API v1");
        c.RoutePrefix = "swagger"; 
        c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
    });

    app.UseCors("AllowAll");
}
else
{
    app.UseCors("SmartCityPolicy");
    app.UseHsts();
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Logger.LogInformation("🚀 Smart City API is running and ready to handle urban reports.");
app.Run();
