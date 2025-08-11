using System.Text;
using FirstAllyBanking.Core.Context;
using FirstAllyBanking.Core.Helpers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using StackExchange.Redis;

namespace FirstAllyBanking.API.Extensions
{
    public static class RegisterInternalService
    {
        public static void ConfigureInternalService(this IServiceCollection services, IConfiguration configuration)
        {

            #region EFCore
            services.AddDbContext<FirstAllyBankingDBContext>((sp, options) =>
            {
                var interceptor = sp.GetRequiredService<AuditInterceptor>();
                var connectionString = configuration["AppSettings:ConnectionString"];
                var maxRetryCount = 3;
                var maxRetryDelay = TimeSpan.FromSeconds(10);

                options.UseSqlServer(connectionString, sqlOptions =>
                {
                    sqlOptions.EnableRetryOnFailure(maxRetryCount, maxRetryDelay, null);
                })
                .AddInterceptors(interceptor);
            });
            #endregion

            #region Swagger
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "FirstAlly Banking Middleware",
                    Version = "v1",
                    Description = "FirstAlly Banking"
                });
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    In = ParameterLocation.Header,
                    Description = "Please enter a valid token",
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                });
            });
            #endregion

            #region JWT
            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(configuration["Jwt:Key"]))
                };
            });

            #endregion

            #region Redis

            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = configuration["AppSettings:RedisConnectionString"];
                options.InstanceName = "FirstAllyBanking:AccountInfo";
            });

            #endregion

            #region Opentelemetry
            services.AddOpenTelemetry()
                .WithTracing(tracerProviderBuilder =>
                    tracerProviderBuilder
                        .SetResourceBuilder(
                        ResourceBuilder.CreateDefault()
                            .AddService("FirstAllyBanking"))
                        .ConfigureResource(resourceBuilder =>
                        {
                            resourceBuilder.AddService("FirstAllyBanking");
                        })
                        .AddAspNetCoreInstrumentation()
                        .AddHttpClientInstrumentation()
                        .AddConsoleExporter()
                );
            #endregion
        }
    }
}
