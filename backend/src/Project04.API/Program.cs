using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Serilog;
using Project04.API.Filters;
using Project04.API.Middleware;
using Project04.Application;
using Project04.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Load .env file - walk up from current dir until we find it
var searchDir = new DirectoryInfo(Directory.GetCurrentDirectory());
while (searchDir != null)
{
    var envFile = Path.Combine(searchDir.FullName, ".env");
    if (File.Exists(envFile))
    {
        DotNetEnv.Env.Load(envFile);
        break;
    }
    searchDir = searchDir.Parent;
}

// Map environment variables to configuration
builder.Configuration["ConnectionStrings:DefaultConnection"] =
    Environment.GetEnvironmentVariable("CONNECTION_STRING") ?? builder.Configuration["ConnectionStrings:DefaultConnection"];
builder.Configuration["Jwt:Secret"] =
    Environment.GetEnvironmentVariable("JWT_SECRET") ?? builder.Configuration["Jwt:Secret"];
builder.Configuration["Jwt:Issuer"] =
    Environment.GetEnvironmentVariable("JWT_ISSUER") ?? builder.Configuration["Jwt:Issuer"];
builder.Configuration["Jwt:Audience"] =
    Environment.GetEnvironmentVariable("JWT_AUDIENCE") ?? builder.Configuration["Jwt:Audience"];

// Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();
builder.Host.UseSerilog();

// Add layers
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// JWT Authentication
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
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Secret"]!)),
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();
builder.Services.AddHttpContextAccessor();

// Controllers
builder.Services.AddControllers(options =>
{
    options.Filters.Add<ApiResultFilter>();
});

// OpenAPI + Scalar
builder.Services.AddOpenApi();

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();

// Auto-migrate database + seed
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<Project04.Infrastructure.Persistence.AppDbContext>();
    await db.Database.MigrateAsync();

    var roleManager = scope.ServiceProvider.GetRequiredService<Microsoft.AspNetCore.Identity.RoleManager<Project04.Domain.Entities.Role>>();
    string[] roles = ["User", "Admin", "SuperAdmin"];
    foreach (var role in roles)
        if (!await roleManager.RoleExistsAsync(role))
            await roleManager.CreateAsync(new Project04.Domain.Entities.Role { Name = role });

    // Seed pet categories & templates
    if (!db.PetCategories.Any())
    {
        var kopekler = new Project04.Domain.Entities.PetCategory { Name = "Kopekler", Icon = "🐕", DisplayOrder = 1 };
        var kediler = new Project04.Domain.Entities.PetCategory { Name = "Kediler", Icon = "🐈", DisplayOrder = 2 };
        var kuslar = new Project04.Domain.Entities.PetCategory { Name = "Kuslar", Icon = "🐦", DisplayOrder = 3 };
        var baliklar = new Project04.Domain.Entities.PetCategory { Name = "Baliklar", Icon = "🐟", DisplayOrder = 4 };
        var tavsanlar = new Project04.Domain.Entities.PetCategory { Name = "Tavsanlar", Icon = "🐇", DisplayOrder = 5 };

        db.PetCategories.AddRange(kopekler, kediler, kuslar, baliklar, tavsanlar);
        await db.SaveChangesAsync();

        db.PetTemplates.AddRange(
            // Kopekler
            new Project04.Domain.Entities.PetTemplate { CategoryId = kopekler.Id, Name = "Golden Retriever", Description = "Sadik ve sevecen bir dost", BaseHungerRate = 6, BaseHappinessRate = 4 },
            new Project04.Domain.Entities.PetTemplate { CategoryId = kopekler.Id, Name = "Husky", Description = "Enerjik ve oyuncu", BaseHungerRate = 7, BaseHappinessRate = 6 },
            new Project04.Domain.Entities.PetTemplate { CategoryId = kopekler.Id, Name = "Poodle", Description = "Zeki ve zarif", BaseHungerRate = 4, BaseHappinessRate = 5 },
            new Project04.Domain.Entities.PetTemplate { CategoryId = kopekler.Id, Name = "Bulldog", Description = "Sakin ve sevimli", BaseHungerRate = 5, BaseHappinessRate = 3 },
            // Kediler
            new Project04.Domain.Entities.PetTemplate { CategoryId = kediler.Id, Name = "British Shorthair", Description = "Sakin ve asil", BaseHungerRate = 4, BaseHappinessRate = 4 },
            new Project04.Domain.Entities.PetTemplate { CategoryId = kediler.Id, Name = "Siyam", Description = "Konuskan ve merakli", BaseHungerRate = 4, BaseHappinessRate = 6 },
            new Project04.Domain.Entities.PetTemplate { CategoryId = kediler.Id, Name = "Tekir", Description = "Bagimsiz ve guclu", BaseHungerRate = 3, BaseHappinessRate = 3 },
            new Project04.Domain.Entities.PetTemplate { CategoryId = kediler.Id, Name = "Scottish Fold", Description = "Tatli ve uysal", BaseHungerRate = 4, BaseHappinessRate = 5 },
            // Kuslar
            new Project04.Domain.Entities.PetTemplate { CategoryId = kuslar.Id, Name = "Muhabbet Kusu", Description = "Neselı ve konuskan", BaseHungerRate = 3, BaseHappinessRate = 5 },
            new Project04.Domain.Entities.PetTemplate { CategoryId = kuslar.Id, Name = "Papagan", Description = "Renkli ve zeki", BaseHungerRate = 4, BaseHappinessRate = 6 },
            new Project04.Domain.Entities.PetTemplate { CategoryId = kuslar.Id, Name = "Kanarya", Description = "Melodili ve huzurlu", BaseHungerRate = 2, BaseHappinessRate = 3 },
            // Baliklar
            new Project04.Domain.Entities.PetTemplate { CategoryId = baliklar.Id, Name = "Japon Baligi", Description = "Zarif ve rahatlatici", BaseHungerRate = 2, BaseHappinessRate = 2 },
            new Project04.Domain.Entities.PetTemplate { CategoryId = baliklar.Id, Name = "Beta", Description = "Renkli ve gosterisli", BaseHungerRate = 2, BaseHappinessRate = 3 },
            new Project04.Domain.Entities.PetTemplate { CategoryId = baliklar.Id, Name = "Palyaco Baligi", Description = "Neseli Nemo!", BaseHungerRate = 2, BaseHappinessRate = 2 },
            // Tavsanlar
            new Project04.Domain.Entities.PetTemplate { CategoryId = tavsanlar.Id, Name = "Holland Lop", Description = "Minyon ve sevimli", BaseHungerRate = 4, BaseHappinessRate = 5 },
            new Project04.Domain.Entities.PetTemplate { CategoryId = tavsanlar.Id, Name = "Angora", Description = "Tuylu ve zarif", BaseHungerRate = 5, BaseHappinessRate = 4 },
            new Project04.Domain.Entities.PetTemplate { CategoryId = tavsanlar.Id, Name = "Mini Rex", Description = "Yumusak ve uysal", BaseHungerRate = 3, BaseHappinessRate = 4 }
        );
        await db.SaveChangesAsync();
    }
}

// Middleware pipeline
app.UseMiddleware<GlobalExceptionHandlerMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
