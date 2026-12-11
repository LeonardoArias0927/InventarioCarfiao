using Finanzauto.Plaza.Application.Models.Identity;
using Finanzauto.Plaza.Application.Contracts.Identity;
using Finanzauto.Plaza.Identity.Models;
using Finanzauto.Plaza.Identity.Persistence;
using Finanzauto.Plaza.Identity.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Finanzauto.Plaza.Identity.Configurations;

namespace Finanzauto.Plaza.Identity
{
    public static class IdentityServiceRegistration
    {
        public static IServiceCollection ConfigureIdentityServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<JWTSettings>(configuration.GetSection("JwtSettings"));

            services.AddDbContext<PlazaIdentityContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("IdentityConnectionString"),
                b => b.MigrationsAssembly(typeof(PlazaIdentityContext).Assembly.FullName)));

            services.AddIdentity<ApplicationUser, IdentityRole>()
                .AddEntityFrameworkStores<PlazaIdentityContext>()
                .AddDefaultTokenProviders()
                .AddErrorDescriber<IdentityErrorConfiguration>();

            services.AddTransient<IAuthService, AuthService>();

            // La clave NO va en el repo: se lee del archivo .env de la API (ver .env.sample)
            var jwt = configuration.GetSection("JwtSettings").Get<JWTSettings>();
            var key = Encoding.UTF8.GetBytes(jwt?.Key ?? "");
            // 64 = salida de "openssl rand -base64 48" (384 bits); deja fuera GUIDs (36) como la clave expuesta en el pentest
            if (key.Length < 64)
                throw new InvalidOperationException("JwtSettings:Key no configurada o débil (mínimo 64 caracteres). Definir JwtSettings__Key en el archivo .env (generar con: openssl rand -base64 48).");

            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = jwt.Issuer,
                ValidateAudience = true,
                ValidAudience = jwt.Audience,
                ValidateLifetime = true,
                RequireExpirationTime = true,
                ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                ClockSkew = TimeSpan.Zero
            };

            services.AddSingleton(tokenValidationParameters);

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.TokenValidationParameters = tokenValidationParameters;
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];

                        if (!string.IsNullOrEmpty(accessToken))
                            context.Token = accessToken;

                        return Task.CompletedTask;
                    }
                };
            });

            // Pentest H-02: todo endpoint sin atributo exige token; lo público se marca con [AllowAnonymous]
            services.AddAuthorizationBuilder()
                .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

            return services;
        }
    }
}