var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Bind to Railway's PORT env variable (falls back to 5030 for local dev)
var port = Environment.GetEnvironmentVariable("PORT") ?? "5030";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

var app = builder.Build();

app.MapControllers();

app.Run();