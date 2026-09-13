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

builder.Services.AddProblemDetails();
builder.Services.AddValidation();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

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
