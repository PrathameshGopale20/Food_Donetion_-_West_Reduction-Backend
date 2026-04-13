using BhojanBandhu.API.Services;
using Food_Backend.Data;
using Food_Backend.Interfaces;
using Food_Backend.Middlewares;
using Food_Backend.Repositories;
using Food_Backend.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text.Json.Serialization;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// =============================
// Add services
// =============================

builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
});
builder.Services.AddEndpointsApiExplorer();

// =============================
// Swagger + JWT support
// =============================
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Food Backend API",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter JWT token like: Bearer {your_token}"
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
            new string[] {}
        }
    });
});

// =============================
// Database (PostgreSQL)
// =============================
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

// =============================
// Dependency Injection
// =============================

// Services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IFoodDonationService, FoodDonationService>();
builder.Services.AddScoped<IExpiryPredictionService, ExpiryPredictionService>();
builder.Services.AddScoped<INgoRecommendationService, NgoRecommendationService>();
builder.Services.AddScoped<IAnalyticsService, AnalyticsService>();
builder.Services.AddScoped<INGOProfileService, NGOProfileService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<INotificationService, NotificationService>();

// Repositories
builder.Services.AddScoped<IFoodDonationRepository, FoodDonationRepository>();
builder.Services.AddScoped<INGOProfileRepository, NGOProfileRepository>();
builder.Services.AddScoped<IVolunteerAssignmentRepository, VolunteerAssignmentRepository>();
builder.Services.AddScoped<IImpactMetricRepository, ImpactMetricRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();

builder.Services.AddHostedService<ExpiryAlertBackgroundService>();

// =============================
// JWT Authentication
// =============================
var jwtKey = builder.Configuration["JwtKey"];

if (string.IsNullOrEmpty(jwtKey))
{
    throw new Exception("JWT Key is missing in appsettings.json");
}

builder.Services.AddAuthentication("Bearer")
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey =
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };
});


// =============================
// Authorization (Roles support)
// =============================
builder.Services.AddAuthorization();

// =============================
// CORS (Ionic / Angular)
// =============================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod());
});



var app = builder.Build();

// =============================
// Middleware pipeline
// =============================

//app.UseMiddleware<ExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// CORS before HTTPS redirect so OPTIONS preflight (e.g. with Authorization) is not broken.
app.UseCors("AllowAll");

app.UseHttpsRedirection();

app.UseAuthentication();   // 🔐 MUST be before Authorization
app.UseAuthorization();

app.MapControllers();

app.Run();
