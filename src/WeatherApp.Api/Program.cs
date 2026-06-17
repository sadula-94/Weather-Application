using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using Serilog;
using Swashbuckle.AspNetCore.SwaggerUI;
using WeatherApp.Api.Api;
using WeatherApp.Api.Configuration;
using WeatherApp.Api.Data;
using WeatherApp.Api.Middleware;
using WeatherApp.Api.Repositories;
using WeatherApp.Api.Services;

// ── Bootstrap Serilog from configuration ─────────────────────────────────────
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // ── Serilog ──────────────────────────────────────────────────────────────
    builder.Host.UseSerilog((ctx, services, cfg) =>
        cfg.ReadFrom.Configuration(ctx.Configuration)
           .ReadFrom.Services(services)
           .Enrich.FromLogContext());

    // ── Options ──────────────────────────────────────────────────────────────
    builder.Services.Configure<WeatherApiOptions>(
        builder.Configuration.GetSection(WeatherApiOptions.SectionName));

    // ── Database ──────────────────────────────────────────────────────────────
    builder.Services.AddDbContext<ApplicationDbContext>(options =>
        options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")
                          ?? "Data Source=weather.db"));

    // ── Repositories & Services ────────────────────────────────────────────────
    builder.Services.AddScoped<ISearchHistoryRepository, SearchHistoryRepository>();

    builder.Services.AddHttpClient<IWeatherService, WeatherService>(client =>
    {
        client.Timeout = TimeSpan.FromSeconds(10);
    });

    // ── CORS ───────────────────────────────────────────────────────────────────
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("ReactDevServer", policy =>
            policy.WithOrigins("http://localhost:5173")
                  .AllowAnyHeader()
                  .AllowAnyMethod());
    });

    // ── OpenAPI / Scalar ───────────────────────────────────────────────────────
    builder.Services.AddOpenApi();

    // ──────────────────────────────────────────────────────────────────────────
    var app = builder.Build();

    // ── Auto-migrate (Development only) ────────────────────────────────────────
    if (app.Environment.IsDevelopment())
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();
    }

    // ── Middleware pipeline ─────────────────────────────────────────────────────
    app.UseMiddleware<ExceptionHandlingMiddleware>();

    app.UseSerilogRequestLogging();

    app.UseCors("ReactDevServer");

    app.UseHttpsRedirection();

    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();

        // Scalar UI  →  http://localhost:{port}/scalar/v1
        app.MapScalarApiReference(options =>
        {
            options.Title = "Weather API";
            options.Theme = ScalarTheme.Default;
        });

        // Swagger UI  →  http://localhost:{port}/swagger
        app.UseSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/openapi/v1.json", "Weather API v1");
            options.RoutePrefix = "swagger";
            options.DocumentTitle = "Weather API – Swagger UI";
            options.EnableTryItOutByDefault();
        });
    }

    // ── Endpoints ──────────────────────────────────────────────────────────────
    app.MapWeatherEndpoints();

    await app.RunAsync();
}
catch (Exception ex) when (ex is not HostAbortedException)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    await Log.CloseAndFlushAsync();
}

