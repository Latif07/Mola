using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Mola.Api.Auth;
using Mola.Api.Data;
using Mola.Api.Models;
using Mola.Api.Validation;
using Mola.Api.Security;

var builder = WebApplication.CreateBuilder(args);

// Fail fast: outside Development the JWT key must be a real secret.
StartupGuards.EnsureJwtKey(builder.Configuration, builder.Environment);

// --- Servisler ---
builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(TurkishValidationResponse.Apply)
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    // Swagger'da "Authorize" ile JWT girilebilsin.
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Token'ı doğrudan girin (başına 'Bearer ' eklemeden)."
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
});

// EF Core (SQL Server). Bağlantı dizesi appsettings.json / user-secrets'ten gelir.
builder.Services.AddDbContext<MolaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MolaDb")));

// ASP.NET Core Identity (ebeveyn hesapları).
builder.Services.AddIdentityCore<AppUser>(o =>
{
    o.User.RequireUniqueEmail = true;
    o.Password.RequiredLength = 8;
    o.Lockout.AllowedForNewUsers = true;
    o.Lockout.MaxFailedAccessAttempts = 5;
    o.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
})
.AddRoles<IdentityRole<Guid>>()
.AddEntityFrameworkStores<MolaDbContext>()
.AddErrorDescriber<TurkishIdentityErrors>();

builder.Services.AddScoped<TokenService>();
builder.Services.AddSingleton<PairingCodeGenerator>();
builder.Services.AddSingleton<LoginGate>();
builder.Services.AddThrottling(builder.Configuration);

// JWT doğrulama.
var jwt = builder.Configuration.GetSection("Jwt");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt["Issuer"],
            ValidateAudience = true,
            ValidAudience = jwt["Audience"],
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });
builder.Services.AddAuthorization();

// Web paneli (React) ve mobil uygulamaların API'ye erişebilmesi için CORS.
// Origin'ler "Cors:AllowedOrigins" ayarından gelir (bkz. backend/README.md).
const string CorsPolicy = "MolaClients";
var corsOrigins = StartupGuards.ReadCorsOrigins(builder.Configuration, builder.Environment);
builder.Services.AddCors(o => o.AddPolicy(CorsPolicy, p =>
{
    p.AllowAnyHeader().AllowAnyMethod();
    // Development with no configured origins stays open for local work.
    if (corsOrigins.Length == 0 && builder.Environment.IsDevelopment()) p.AllowAnyOrigin();
    else p.WithOrigins(corsOrigins);
}));

var app = builder.Build();

// --- Pipeline ---
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors(CorsPolicy);
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

// Exposed for the integration tests.
public partial class Program;
