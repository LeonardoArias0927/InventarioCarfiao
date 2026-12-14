using Finanzauto.Configuration.DatabaseProvider;
using Finanzauto.Plaza.API.Configuration;
using Finanzauto.Plaza.API.Controllers;
using Finanzauto.Plaza.API.Filters;
using Finanzauto.Plaza.API.Hubs;
using Finanzauto.Plaza.API.Middleware;
using Finanzauto.Plaza.API.Services;
using Finanzauto.Plaza.Application;
using Finanzauto.Plaza.Application.Contracts.Services;
using Finanzauto.Plaza.Application.Models.Services.CreditSimulator;
using Finanzauto.Plaza.Identity;
using Finanzauto.Plaza.Identity.Persistence;
using Finanzauto.Plaza.Infrastructure;
using Finanzauto.Plaza.Infrastructure.Persistence;

using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.EntityFrameworkCore;

using Serilog;
using Serilog.Events;

using WebsiteForms.Helpers;

try
{
    //Serilog.Debugging.SelfLog.Enable(Console.Error); // descomentar si un sink no escribe

    var builder = WebApplication.CreateBuilder(args);

    // Config local (no versionada): secretos y overrides de la maquina de cada dev
    builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);

    // Logger bootstrap: captura fallos durante el arranque
    Log.Logger = new LoggerConfiguration()
        .ReadFrom.Configuration(builder.Configuration)
        .Enrich.FromLogContext()
        .CreateLogger();

    Log.Information("Starting up the application");

builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddSignalR();
builder.Services.AddScoped<IDashboardNotifier, DashboardNotifier>();
builder.Services.AddScoped<IMinioService, MinioService>();
    builder.Host.UseSerilog((context, loggerConfig) =>
        loggerConfig.ReadFrom.Configuration(context.Configuration));

    builder.Host.ConfigureAppConfiguration((hostingContext, config) =>
    {
        var envName = hostingContext.HostingEnvironment.EnvironmentName;
        config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
        .AddJsonFile($"appsettings.{envName}.json", optional: true, reloadOnChange: true)
        .AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);
    });

    // Secretos y ajustes JWT: .env junto a la aplicación (ver .env.sample). Va después de los JSON para tener prioridad
    builder.Configuration.AddDotEnvFile(Path.Combine(builder.Environment.ContentRootPath, ".env"));

    //var cultureInfo = new CultureInfo("es-CO");
    //cultureInfo.NumberFormat.CurrencySymbol = "$";
    //cultureInfo.NumberFormat.NumberDecimalSeparator = ",";
    //cultureInfo.NumberFormat.NumberGroupSeparator = ".";

    //CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
    //CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;
    builder.Configuration.AddSqlServer(builder.Configuration.GetConnectionString("ConnectionString"), "p.Configurations", TimeSpan.FromSeconds(5));

    // Add services to the container.
    builder.Services.AddHttpContextAccessor();
    builder.Services.AddControllers(options => options.Filters.Add<LogActionFilter>());
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.ConfigureSwagger();
    builder.Services.AddExternalApiRateLimiting();

    builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();

    builder.Services.AddSignalR();
    builder.Services.AddScoped<IDashboardNotifier, DashboardNotifier>();

    builder.Services.Configure<CreditSimulatorSettings>(builder.Configuration.GetSection(nameof(CreditSimulatorSettings)));

    builder.Services.AddInfrastructureServices(builder.Configuration);
    builder.Services.AddApplicationServices();
    builder.Services.ConfigureIdentityServices(builder.Configuration);

    builder.Services.AddSingleton<ILondonService>(sp => new LondonService(
    new HttpClient(),
    sp,
    sp.GetRequiredService<ILogger<LondonService>>()));

    var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("CorsPolicy", builder => builder
        .WithOrigins(allowedOrigins)
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials()
        );
    });

    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (!app.Environment.IsDevelopment())
    {
    }

    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("./v1/swagger.json", "Plaza API V1");
    });


    app.UseMiddleware<ExceptionMiddleware>();

    // Antes de autorizar: el preflight OPTIONS no lleva token y con la política global recibiría 401
    app.UseCors("CorsPolicy");
    app.UseRateLimiter(); // después de CORS para que el 429 sea legible desde el navegador

    app.UseAuthentication();

    app.UseAuthorization();
    app.UseMiddleware<JwtMiddleware>();

    // Después de la autenticación: el User ya está resuelto
    app.UseMiddleware<LogUserNameMiddleware>();
    app.UseSerilogRequestLogging(options =>
    {
        options.GetLevel = (httpContext, elapsed, ex) =>
        {
            // Denuncias: este log guarda IP y usuario; no persistirlo por el anonimato del reportante
            if (httpContext.Request.Path.StartsWithSegments(EthicsHotlineController.ReportPath)) return LogEventLevel.Verbose;
            if (ex is not null || httpContext.Response.StatusCode >= 500) return LogEventLevel.Error;
            if (httpContext.Response.StatusCode >= 400) return LogEventLevel.Warning;
            return LogEventLevel.Verbose; // < Information => los 2xx NO se persisten
        };

        options.MessageTemplate =
            "{RemoteIpAddress} {RequestScheme} {RequestHost} {RequestMethod} {RequestPath} responded {StatusCode} in {Elapsed:0.0000} ms";

        options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
        {
            diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value);
            diagnosticContext.Set("RequestScheme", httpContext.Request.Scheme);
            diagnosticContext.Set("RemoteIpAddress", httpContext.Connection.RemoteIpAddress?.ToString());
            diagnosticContext.Set("RequestUrl", httpContext.Request.GetDisplayUrl());
            diagnosticContext.Set("RequestMethod", httpContext.Request.Method);
            diagnosticContext.Set("StatusCode", httpContext.Response.StatusCode);
        };
    });

    app.MapControllers();
    app.MapHub<DashboardHub>("/hubs/dashboard");
    app.MapHub<DashboardHub>("/api/hubs/dashboard");

    //Executing database migrations while the application starts
    using (var scope = app.Services.CreateScope())
    {
        var service = scope.ServiceProvider;
        var loggerFactory = service.GetRequiredService<ILoggerFactory>();
        try
        {
            var context = service.GetRequiredService<PlazaDbContext>();
            await context.Database.MigrateAsync();
            await PlazaDbContextSeed.SeedAsync(context, loggerFactory, builder.Configuration);
            // PlazaIdentityContext no tiene migraciones (esquema SIS gestionado aparte): no se migra aquí.

        }
        catch (Exception ex)
        {
            var logger = loggerFactory.CreateLogger<Program>();
            logger.LogError(ex, "Migration error");
        }
    }

    app.Run();
}
catch (Exception exe)
{
    Log.Fatal(exe, "There was a problem starting the application");
    throw;
}
finally
{
    Log.CloseAndFlush();
}
