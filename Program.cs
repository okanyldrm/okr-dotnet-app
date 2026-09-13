var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Test amaçlı olduğu için Swagger her ortamda açık
app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/api/test", () => Results.Ok(new
{
    message = "API çalışıyor",
    timestamp = DateTime.UtcNow
}))
.WithName("Test");

app.Run();
