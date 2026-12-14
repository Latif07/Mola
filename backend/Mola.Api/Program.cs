using Microsoft.EntityFrameworkCore;
using Mola.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// --- Servisler ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// EF Core (SQL Server). Bağlantı dizesi appsettings.json / user-secrets'ten gelir.
builder.Services.AddDbContext<MolaDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("MolaDb")));

// Web paneli (React) ve mobil uygulamaların API'ye erişebilmesi için CORS.
// NOT: Üretimde origin'leri daralt.
const string CorsPolicy = "MolaClients";
builder.Services.AddCors(o => o.AddPolicy(CorsPolicy, p =>
    p.AllowAnyHeader().AllowAnyMethod().AllowAnyOrigin()));

var app = builder.Build();

// --- Pipeline ---
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors(CorsPolicy);
app.UseAuthorization();
app.MapControllers();

app.Run();
