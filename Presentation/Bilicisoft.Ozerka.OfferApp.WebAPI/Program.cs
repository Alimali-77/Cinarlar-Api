using Bilicisoft.External.SPK.Application.Utility;
using Bilicisoft.External.SPK.WebAPI.Utility;
using Bilicisoft.Ozerka.OfferApp.Application;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Bilicisoft.Ozerka.OfferApp.Infrastructure;
using Bilicisoft.Ozerka.OfferApp.Infrastructure.Services.Storage.Local;
using Bilicisoft.Ozerka.OfferApp.Persistance;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
using Bilicisoft.Ozerka.OfferApp.Persistance.SeedData;
using Bilicisoft.Ozerka.OfferApp.WebAPI.Filters;
using Bilicisoft.Ozerka.OfferApp.WebAPI.Middeleware;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Security.Claims;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ---------- Configure Services ----------
builder.Services.AddPersistanceServices(); // This includes AuthService registration
builder.Services.AddInfrastructureService();
builder.Services.AddApplicationServices(); // This includes MediatR 12.x registration
builder.Services.AddScoped<IClientUtility, ClientUtility>();

// Add Storage service
builder.Services.AddStorage<LocalStorage>();

// Logging configuration
builder.Services.AddLogging(logging =>
{
    logging.AddConsole();
    logging.AddDebug();
    logging.SetMinimumLevel(LogLevel.Debug);
});

// CORS settings
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyHeader()
              .AllowAnyMethod()
              .AllowAnyOrigin();
    });
});

// Exception handling middleware
builder.Services.AddScoped<ExceptionMiddeleware>();

// Controller registration
builder.Services.AddControllers(options =>
{
    options.Filters.Add<RolePermissionFilter>();
});

// Add MVC services
builder.Services.AddMvc();

// Swagger/OpenAPI configuration
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Bilicisoft Offer App API", Version = "v1" });

    // Add JWT authentication support in Swagger UI
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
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

// JWT Authentication configuration
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options => // Default Bearer scheme
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateAudience = true,
        ValidateIssuer = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidAudience = builder.Configuration["Token:Audience"],
        ValidIssuer = builder.Configuration["Token:Issuer"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Token:SecurityKey"])),
        LifetimeValidator = (notBefore, expires, securityToken, validationParameters) =>
            expires != null ? expires > DateTime.UtcNow : false,
        NameClaimType = ClaimTypes.Name
    };
})
.AddJwtBearer("User", options => // Additional User scheme
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateAudience = true,
        ValidateIssuer = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidAudience = builder.Configuration["Token:Audience"],
        ValidIssuer = builder.Configuration["Token:Issuer"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Token:SecurityKey"])),
        LifetimeValidator = (notBefore, expires, securityToken, validationParameters) =>
            expires != null ? expires > DateTime.UtcNow : false,
        NameClaimType = ClaimTypes.Name
    };
});

var app = builder.Build();

// ---------- Configure Middleware Pipeline ----------
// Custom exception handling middleware
app.UseMiddleware<ExceptionMiddeleware>();

// Enable Swagger
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Bilicisoft Offer App API V1");
    c.RoutePrefix = "swagger";
});

// Configure default files and static files for Angular SPA
app.UseDefaultFiles();
app.UseStaticFiles();

// CORS policy
app.UseCors("AllowAll");

// Routing, Authentication and Authorization
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// Map controllers
app.MapControllers();

// SPA Fallback routing
app.MapFallbackToFile("index.html");

// ---------- Seed Data ----------
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();

    try
    {
        var context = services.GetRequiredService<BilicisoftSPKDbContext>();
        var userManager = services.GetRequiredService<UserManager<User>>();
        var roleManager = services.GetRequiredService<RoleManager<Role>>();

        // Seed Il and Ilce data FIRST
        logger.LogInformation("Starting Il and Ilce seed data...");
        await IlIlceSeedData.SeedAsync(context);
        logger.LogInformation("Il and Ilce seed data completed successfully.");

        // Create ADMIN role if it doesn't exist
        if (!roleManager.Roles.Any(r => r.Name == "ADMIN"))
        {
            var adminRole = new Role
            {
                Name = "ADMIN",
                NormalizedName = "ADMIN"
            };
            await roleManager.CreateAsync(adminRole);
            logger.LogInformation("ADMIN role created successfully.");
        }

        // Create admin user if it doesn't exist  
        var adminUser = userManager.Users.FirstOrDefault(u => u.UserName == "admin@bilicisoft.com");
        if (adminUser == null)
        {
            adminUser = new User
            {
                UserName = "admin@bilicisoft.com",
                Email = "admin@bilicisoft.com",
                AdSoyad = "admin@bilicisoft.com",
                EmailConfirmed = true,
                PhoneNumber = "",
                Unvan = "Admin",
                Durum = CommonStatus.Active
            };

            var createResult = await userManager.CreateAsync(adminUser, "Ankara12345!");
            if (createResult.Succeeded)
            {
                await userManager.AddToRoleAsync(adminUser, "ADMIN");
                logger.LogInformation("Admin user created and assigned to ADMIN role successfully.");
            }
            else
            {
                foreach (var error in createResult.Errors)
                {
                    logger.LogError("Error creating admin user: {ErrorDescription}", error.Description);
                }
            }
        }
        else
        {
            var roles = await userManager.GetRolesAsync(adminUser);
            if (!roles.Contains("ADMIN"))
            {
                await userManager.AddToRoleAsync(adminUser, "ADMIN");
                logger.LogInformation("Admin user assigned to ADMIN role successfully.");
            }
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred while seeding data.");
        throw;
    }
}

app.Run();