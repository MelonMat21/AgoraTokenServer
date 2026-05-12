var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Bind Railway env vars to config
var appId = Environment.GetEnvironmentVariable("APP_ID");
var appCertificate = Environment.GetEnvironmentVariable("APP_CERTIFICATE");

builder.Configuration.AddInMemoryCollection(new Dictionary<string, string?>
{
    { "Agora:AppId", appId },
    { "Agora:AppCertificate", appCertificate }
});

// Bind to Railway's PORT env variable (falls back to 5030 for local dev)
var port = Environment.GetEnvironmentVariable("PORT") ?? "5030";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");

var app = builder.Build();

app.MapControllers();

app.Run();
