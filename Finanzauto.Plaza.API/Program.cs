using Finanzauto.Configuration.DatabaseProvider;
using Finanzauto.Plaza.API.Configuration;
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

using Microsoft.EntityFrameworkCore;

using WebsiteForms;
using WebsiteForms.Helpers;

var builder = WebApplication.CreateBuilder(args);

builder.Host.ConfigureAppConfiguration((hostingContext, config) =>
{
    var env = hostingContext.HostingEnvironment;
    var envName = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIROMENT");
    config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"appsettings.{envName}.json", optional: true, reloadOnChange: true);
});

//var cultureInfo = new CultureInfo("es-CO");
//cultureInfo.NumberFormat.CurrencySymbol = "$";
//cultureInfo.NumberFormat.NumberDecimalSeparator = ",";
//cultureInfo.NumberFormat.NumberGroupSeparator = ".";

//CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
//CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;
builder.Configuration.AddSqlServer(builder.Configuration.GetConnectionString("ConnectionString"), "p.Configurations", TimeSpan.FromSeconds(5));

// Add services to the container.
builder.Services.AddHttpContextAccessor();
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.ConfigureSwagger();

builder.Services.AddTransient<AppSettings, AppSettings>();
builder.Services.AddTransient<JwtUtils>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddSignalR();
builder.Services.AddScoped<IDashboardNotifier, DashboardNotifier>();
builder.Services.AddSingleton<ILondonService>(sp => new LondonService(
    new HttpClient(),
    sp,
    sp.GetRequiredService<ILogger<LondonService>>()));

builder.Services.Configure<CreditSimulatorSettings>(builder.Configuration.GetSection(nameof(CreditSimulatorSettings)));

builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.ConfigureIdentityServices(builder.Configuration);



var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsPolicy", builder => builder
    .WithOrigins(allowedOrigins)
    .AllowAnyMethod()
    .AllowAnyHeader()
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

app.UseAuthentication();

app.UseAuthorization();
app.UseMiddleware<JwtMiddleware>();
app.UseCors("CorsPolicy");

app.MapControllers();
app.MapHub<DashboardHub>("/hubs/dashboard");

//Executing database migrations while the application starts
using (var scope = app.Services.CreateScope())
{
    var service = scope.ServiceProvider;
    var loggerFactory = service.GetRequiredService<ILoggerFactory>();
    try
    {
        var context = service.GetRequiredService<PlazaDbContext>();
        await context.Database.MigrateAsync();
        await PlazaDbContextSeed.SeedAsync(context, loggerFactory);

        var contextIdentity = service.GetRequiredService<PlazaIdentityContext>();
        await contextIdentity.Database.MigrateAsync();

    }
    catch (Exception ex)
    {
        var logger = loggerFactory.CreateLogger<Program>();
        logger.LogError(ex, "Migration error");
    }
}


app.Run();
