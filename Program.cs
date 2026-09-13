using Microsoft.EntityFrameworkCore;
using OkrDotnetApp.Data;
using OkrDotnetApp.Endpoints;

var builder = WebApplication.CreateBuilder(args);

// Local: dotnet user-secrets, Dokploy: ConnectionStrings__DefaultConnection ortam değişkeni
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException("ConnectionStrings:DefaultConnection tanımlı değil.");
}

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString).UseSnakeCaseNamingConvention());

// Dokploy: Cors__AllowedOrigins__0=https://react-domain ortam değişkeni
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod()));

builder.Services.AddProblemDetails();
builder.Services.AddValidation();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseCors();

// Test amaçlı olduğu için Swagger her ortamda açık
app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/api/test", () => Results.Ok(new
{
    message = "API çalışıyor",
    timestamp = DateTime.UtcNow
}))
.WithName("Test");

app.MapObjectiveEndpoints();

app.Run();
