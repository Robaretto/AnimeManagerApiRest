// -----------------------------
// Usings necesarios
// -----------------------------
using AnimeManagerApi.Data;                        // Tu carpeta Data (AppDbContext)
using AnimeManagerApi.Models;                      // Tus modelos (ApplicationUser, Anime, etc.)
using AnimeManagerApi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;               // Para Identity (usuarios y roles)
using Microsoft.EntityFrameworkCore;               // Para EF Core
using Microsoft.IdentityModel.Tokens;              // Para validación de JWT
using Microsoft.OpenApi.Models;                    // 🔹 Necesario para Swagger + JWT
using System.Text;                                 // Para Encoding.UTF8.GetBytes


var builder = WebApplication.CreateBuilder(args);

// -----------------------------
// Configuración de la base de datos
// -----------------------------
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// -----------------------------
// Configuración de Identity
// -----------------------------
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// -----------------------------
// Configuración de JWT
// -----------------------------
var jwtConfig = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtConfig["Key"] ?? throw new InvalidOperationException("JWT Key not found."));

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
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtConfig["Issuer"],
        ValidAudience = jwtConfig["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ClockSkew = TimeSpan.Zero // 🔹 Evita retrasos en expiración del token
    };
});

// -----------------------------
// Configuración de controladores y Swagger
// -----------------------------
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
// -----------------------------
// Configuración de cCLoudinary
// -----------------------------
builder.Services.AddScoped<ImageService>();


builder.Services.AddSwaggerGen(c =>
{
    // 🔹 Definición de seguridad para JWT
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Ingrese el token JWT en este formato: Bearer {tu token}"
    });

    // 🔹 Requisito global de seguridad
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
            new string[] {}
        }
    });
});

var app = builder.Build();

// -----------------------------
// Middleware
// -----------------------------
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// 🔹 Importante: primero autenticación y luego autorización
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// ==========================
// Inicializar roles y admin
// ==========================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await SeedRoles.InitializeAsync(services);
    await SeedAdmin.InitializeAsync(services);
}
using (var scope = app.Services.CreateScope())
{
    await SeedRoles.InitializeAsync(scope.ServiceProvider);
}
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await SeedData.InitializeAsync(services);
}
app.Run();