var builder = WebApplication.CreateBuilder(args);
var allowedOrigins = (Environment.GetEnvironmentVariable("ALLOWED_ORIGINS")
                      ?? "http://localhost:8081")
    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins(allowedOrigins)
        .WithMethods("GET", "POST", "PUT", "OPTIONS")
        .WithHeaders("Content-Type", "Authorization")));

var app = builder.Build();
app.UseCors();

app.MapGet("/health", () => Results.Ok(new { status = "UP" }));
app.MapGet("/api/v1/cohorts", () => Results.Ok(Array.Empty<object>()));
app.MapGet("/api/v1/participants", () => Results.Ok(Array.Empty<object>()));

app.Run();
